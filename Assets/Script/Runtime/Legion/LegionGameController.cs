using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionGameController:MonoBehaviour
    {
        public TMP_FontAsset font;public Camera battleCamera;
        public CombatWorld World {get;private set;}
        private LegionUi ui;private TMP_Text header,status,bossText,aimText,battleCoinText,commandDetailTitle,commandDetailText;private Image xp,bossHealth;
        private readonly LegionUiIcon[] commandIcons=new LegionUiIcon[8];
        private readonly TMP_Text[] commandLabels=new TMP_Text[8];
        private RectTransform commandDetails;private LegionUiIcon commandDetailIcon;private bool shopAdBusy;
        private TMP_Text resultNotice;
        private Button cancelAimButton;
        private readonly LegionUnitView[] units=new LegionUnitView[CombatWorld.EntityCapacity];
        private readonly LegionEffectView[] bullets=new LegionEffectView[CombatWorld.ProjectileCapacity],warnings=new LegionEffectView[CombatWorld.HazardCapacity];
        private GameObject effectPrefab;private LegionEffectView aimView;private RectTransform modal;
        private readonly object choiceOwner=new object(),manualOwner=new object(),aimOwner=new object(),backgroundOwner=new object(),resultOwner=new object();
        private float accumulator,uiTimer;private int shownOffer=-1,aimSlot=-1,moveFinger=-1;private bool mouseMoving,manualPaused,backgroundPaused,ended;private Vector2 aimScreen,aimStart;private bool aimReleased,aimDragged;
        private readonly List<string> journal=new List<string>(4096);
        private AudioClip warningSound,selectSound;private Enemy66Feedback teachingFeedback;private Battle68Hud battleHud;private Battle68DamageNumbers damageNumbers;private LegionDeathBurst69 deathBursts;
        private GameBootstrap Boot=>GameBootstrap.Instance;
        private ExperiencePickupView90 pickupView90;
        private bool cameraZoomDragging;
        public void SetCameraZoomDragging(bool value){cameraZoomDragging=value;if(value)ClearMove();}
        private void Start()
        {
            if(Boot==null||Boot.LegionConfig==null){UnityEngine.SceneManagement.SceneManager.LoadScene("Bootstrap");return;}
            int stage=0;for(int i=0;i<Boot.LegionConfig.Data.stages.Length;i++)if(Boot.LegionConfig.Data.stages[i].id==Boot.Levels.SelectedLevelId)stage=i;
            // An editor-loaded gameplay scene must not start or charge admission behind the base UI.
            if(!Boot.LegionMeta.PendingAdmission){enabled=false;return;}
            if(UnityEngine.SceneManagement.SceneManager.GetSceneByName("LegionBase").isLoaded){enabled=false;return;}
            if(!Boot.LegionMeta.ConsumeAdmission(stage,out bool challenge,out string challengeDay)){Boot.Scenes.Load("LegionBase");return;}
            uint seed=Boot.LegionMeta.PendingSeed;if(seed==0){byte[] bytes=new byte[4];using(var rng=System.Security.Cryptography.RandomNumberGenerator.Create())rng.GetBytes(bytes);seed=BitConverter.ToUInt32(bytes,0);if(seed==0)seed=1;}
            Boot.LegionMeta.PendingSeed=seed;World=new CombatWorld(Boot.LegionConfig,Boot.LegionMeta.Profile,stage,seed,null,challenge,challengeDay);
            World.ProjectileOrigin=source=>units[source.slot]!=null?units[source.slot].FireOrigin(source):source.position;
            battleCamera.orthographicSize=Boot.LegionMeta.Profile.cameraSize;
            warningSound=Boot.Assets.Load<AudioClip>("Legion/Audio/Warning");selectSound=Boot.Assets.Load<AudioClip>("Legion/Audio/Confirm");
            World.Trace+=(name,detail)=>{if(journal.Count>=4096)journal.RemoveAt(1);journal.Add(World.GameTime.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+"|"+name+"|"+detail);if(name=="warning"||name=="boss_enter")LegionSfx.Play(Sfx.Warning,.65f);else if(name=="card_pick"||name=="fusion")LegionSfx.Play(Sfx.Upgrade,.5f);else if(name=="command")LegionSfx.Play(Sfx.Command,.5f);else if(name=="experience_pickup")LegionSfx.Play(Sfx.Pickup,.16f);};
            effectPrefab=Boot.Assets.Load<GameObject>("Legion/Effects/Effect");
            foreach(var d in Boot.LegionConfig.Data.units)Boot.Pools.Prewarm(Boot.Assets.Load<GameObject>(d.prefabKey),d.IsBoss?1:d.IsEnemy?12:5);
            Boot.Pools.Prewarm(effectPrefab,64);
            combatVfx=gameObject.AddComponent<LegionCombatVfx>();combatVfx.material=effectPrefab.GetComponent<LegionEffectView>().line.sharedMaterial;deathFade=gameObject.AddComponent<LegionDeathFade>();explosionSprites=gameObject.AddComponent<LegionExplosionSprites>();
            alliedVfx73=gameObject.AddComponent<AlliedAttackVfx73>();alliedVfx73.FireOrigin=World.FireOrigin;
            enemyMelee77=gameObject.AddComponent<EnemyMeleeVfx77>();
            deathBursts=gameObject.AddComponent<LegionDeathBurst69>();deathBursts.world=World;
            teachingFeedback=gameObject.AddComponent<Enemy66Feedback>();teachingFeedback.world=World;teachingFeedback.viewCamera=battleCamera;
            World.Healed+=OnHeal;World.ExplosionArtRequested+=OnExplosion;World.MeleeAttacked+=OnMelee;World.SniperFired+=OnSniper;
            World.WeaponFired+=(source,target)=>{alliedVfx73.Muzzle(source,target,World.GameTime);if(!source.IsEnemy)LegionSfx.Play(source.definition.kind==UnitKind.ArmorBreaker?Sfx.Piercing:source.definition.kind==UnitKind.Grenadier?Sfx.Grenade:Sfx.Rifle,.2f);};
            World.MeleeAttacked+=(source,target)=>{if(!source.IsEnemy)LegionSfx.Play(Sfx.Melee,.14f);};
            World.Healed+=(source,target)=>LegionSfx.Play(Sfx.Heal,.18f);
            World.ExplosionArtRequested+=(position,radius,kind)=>LegionSfx.Play(Sfx.Explosion,.28f);
            World.ProjectileImpacted+=(source,position)=>LegionSfx.Play(Sfx.Impact,.08f);
            World.ProjectileImpacted+=(source,point)=>alliedVfx73.Impact(source,point,World.GameTime);
            World.Spawned+=OnSpawn;World.Died+=OnDeath;World.Discovered+=OnDiscover;World.Finished+=OnFinish;
            ui=new LegionUi(transform,font);BuildHud();battleHud=GetComponentInChildren<Battle68Hud>(true);damageNumbers=gameObject.AddComponent<Battle68DamageNumbers>();damageNumbers.world=World;World.EnemyDamaged+=damageNumbers.Emit;BuildTerrain();World.StartRun();RefreshHud();
        }
        private void OnSpawn(UnitRuntime u)
        {var go=Boot.Pools.Spawn(Boot.Assets.Load<GameObject>(u.definition.prefabKey),u.position,Quaternion.identity,transform);var view=go.GetComponent<LegionUnitView>();view.Bind(u);units[u.slot]=view;}
        private void OnDeath(UnitRuntime u){if(u.hp<=0&&!u.isDecoy)LegionSfx.Play(u.IsEnemy?Sfx.EnemyDeath:Sfx.AllyDeath,u.IsEnemy?.12f:.6f);if(teachingFeedback!=null&&teachingFeedback.Pop(u))Boot.Audio.PlayClip(selectSound,.1f);if(deathBursts!=null)deathBursts.Emit(u,World.GameTime);if(u.IsBoss&&u.hp<=0&&combatVfx!=null)combatVfx.Emit(LegionCombatVfx.Kind.Shards,u.position,u.position,World.GameTime,LegionCombatVfx.BodyColor(u.definition.kind),1,u.entityId);if(units[u.slot]!=null){if(!u.IsEnemy&&!u.isDecoy&&u.hp<=0&&deathFade!=null)deathFade.Capture(units[u.slot],u.position.y);Boot.Pools.Release(units[u.slot].gameObject);units[u.slot]=null;}}
        private void OnDiscover(string id){Boot.LegionMeta.Discover(id);}
        private void OnFinish(RunResult result)
        {
            Boot.LegionMeta.ClaimRun(result);LegionSfx.Play(result.victory?Sfx.Victory:Sfx.Defeat,.7f);ended=true;CancelAim();ClearMove();Boot.Pause.SetPaused(resultOwner,true);
            try{string dir=Path.Combine(Application.persistentDataPath,"legion-replays");Directory.CreateDirectory(dir);File.WriteAllLines(Path.Combine(dir,result.runId+".log"),journal);var files=new DirectoryInfo(dir).GetFiles("*.log");Array.Sort(files,(a,b)=>b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));for(int i=20;i<files.Length;i++)files[i].Delete();}catch(Exception e){Debug.LogWarning("Local replay could not be saved: "+e.Message);}
            ShowResult();
        }
        private void BuildHud()
        {
            var top=ui.Box(ui.Root,"Telemetry",0,0.875f,1,0.125f,LegionUi.Ink);battleCoinText=ui.Text(top,"",.04f,.61f,.69f,.32f,42,LegionUi.Amber);header=ui.Text(top,"",.04f,.32f,.72f,.26f,28);ui.Button(top,"暂停",0.79f,0.52f,0.18f,0.36f,ShowPause);
            bossText=ui.Text(top,"",0.04f,0.12f,0.93f,0.18f,23,LegionUi.Accent);ui.Box(top,"ExperienceTrack",0.04f,0.035f,0.92f,0.035f,LegionUi.Panel);xp=ui.Fill(top,"Experience",0.04f,0.035f,0.92f,0.035f,0,LegionUi.Accent);
            bossHealth=ui.Fill(top,"BossHealth",0.04f,0.09f,0.92f,0.018f,1,new Color(0.7f,0.40f,0.31f));bossHealth.enabled=false;
            top.GetComponentInChildren<BattleHudZoom80>(true)?.Bind(this,Boot.LegionMeta.Profile);
            var bottom=ui.Box(ui.Root,"CommandDeck",0,0,1,.125f,LegionUi.Ink);status=ui.Text(bottom,"",.04f,.78f,.92f,.20f,27,LegionUi.Muted);
            int capacity=World.Cards.CommandCapacity;
            const float width=.11f,gap=.012f;
            float start=.03f;
            for(int i=0;i<8;i++)
            {
                var r=ui.Box(bottom,"Command"+i,start+i*(width+gap),.03f,width,0,LegionUi.Panel);
                r.pivot=new Vector2(.5f,0);
                var aspect=UiSceneComponent.Get<AspectRatioFitter>(r.gameObject);aspect.aspectMode=AspectRatioFitter.AspectMode.WidthControlsHeight;aspect.aspectRatio=.8f;
                r.GetComponent<Image>().pixelsPerUnitMultiplier=10;
                var pointer=UiSceneComponent.Get<LegionCommandPointer>(r.gameObject);pointer.owner=this;pointer.slot=i;
                commandLabels[i]=ui.Text(r,"空",.08f,.08f,.84f,.84f,44,LegionUi.TextInk,TextAlignmentOptions.Midline);
                commandLabels[i].fontSizeMin=30;commandLabels[i].fontSizeMax=44;commandLabels[i].enableWordWrapping=false;commandLabels[i].overflowMode=TextOverflowModes.Overflow;
                commandIcons[i]=ui.Icon(r,LegionUiIcon.Kind.Command,.104f,.104f,.792f,.792f);
                r.gameObject.SetActive(i<capacity);
            }
            aimText=ui.Text(ui.Root,"按下并拖动控制方向 · 松开停止",.06f,.13f,.88f,.03f,23,LegionUi.Muted,TextAlignmentOptions.Center);
            commandDetails=ui.Box(ui.Root,"CommandDetails",.04f,.175f,.92f,.155f,LegionUi.Panel);
            commandDetailIcon=ui.Icon(commandDetails,LegionUiIcon.Kind.Command,.025f,.20f,.16f,.64f);
            commandDetailTitle=ui.Text(commandDetails,"",.21f,.67f,.74f,.25f,34,LegionUi.Amber);
            commandDetailText=ui.Text(commandDetails,"",.21f,.25f,.74f,.39f,27);
            cancelAimButton=ui.Button(commandDetails,"×",.65f,.035f,.30f,.20f,CancelAim,true,25);
            commandDetails.gameObject.SetActive(false);
            Canvas.ForceUpdateCanvases();
        }
        private void BuildTerrain()
        {
            var sprite=Boot.Assets.Load<Sprite>(LegionBiome.GroundKey(World.Stage.index))??Boot.Assets.Load<Sprite>("Art/Shop10/Ground");
            terrainSprite=sprite;StreamTerrain();
            // Open arenas: terrain is decorative and never spawns blocking scenery.
        }
        private void Update()
        {
            if(World==null)return;
            if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame){if(Boot.UI.IsOpen("LegionSettings")){var settings=FindObjectOfType<LegionSettingsSession>();if(settings!=null)settings.Close();}else if(aimSlot>=0)CancelAim();else if(manualPaused)Resume();else if(!World.IsChoosing&&!ended)ShowPause();}
            ReadInput();
            if(!Boot.Pause.IsPaused&&!World.IsChoosing&&!ended)
            {
                accumulator+=Mathf.Min(Time.unscaledDeltaTime,0.25f);
                while(accumulator>=CombatWorld.TickInterval&&!World.IsChoosing&&!ended){World.Tick();accumulator-=CombatWorld.TickInterval;}
            }
            Boot.Pause.SetPaused(choiceOwner,World.IsChoosing);
            if(World.IsChoosing)
            {
                ClearMove();CancelAim();int offer=World.Cards.Revision*17+World.Cards.Offers[0].instanceId+(World.Cards.PendingCommand!=null?1000000:0)+(World.Cards.PendingRecruit!=null?2000000:0);
                if(offer!=shownOffer){shownOffer=offer;ShowChoices();}
            }
            else if(shownOffer>=0){shownOffer=-1;if(!manualPaused&&!ended)CloseModal();}
            uiTimer-=Time.unscaledDeltaTime;if(uiTimer<=0){uiTimer=0.1f;RefreshHud();}
            if(aimSlot>=0){var point=ScreenWorld(aimScreen);var card=World.Cards.Commands[aimSlot];if(card!=null){aimView.Geometry(World.CommandGeometry(card.id,point),LegionUi.Accent);if(battleHud!=null)battleHud.Preview(World,card.id,point);aimText.text=card.id=="C25"?"集结旗 · 点击地图目的地 · 全军2倍移速集结":card.displayName+" · "+(card.id=="C32"?"招募 ":World.IsGlobalCommand(card.id)?"全军 ":"范围内 ")+World.CommandTargetCount(card.id,point)+" 单位 · 拖回底栏取消";}}
        }
        private void LateUpdate()
        {
            if(World==null)return;
            if(pickupView90==null)pickupView90=gameObject.AddComponent<ExperiencePickupView90>();pickupView90.Present(World);
            StreamTerrain();UpdateSupportVfx();if(deathFade!=null)deathFade.Present(Time.unscaledDeltaTime,World.Anchor.y,!ended&&(World.IsChoosing||manualPaused||backgroundPaused));
            battleCamera.orthographicSize=Boot.LegionMeta.Profile.cameraSize;
            var desired=new Vector3(World.Anchor.x,World.Anchor.y-.4f,-10);battleCamera.transform.position=Vector3.Lerp(battleCamera.transform.position,desired,1-Mathf.Exp(-8*Time.unscaledDeltaTime));
            World.ViewHalfExtents=new Vector2(7.2f*Mathf.Min(9f/16f,battleCamera.aspect),7.2f);
            float alpha=World.IsChoosing||Boot.Pause.IsPaused?1:accumulator/CombatWorld.TickInterval;
            foreach(var view in units)if(view!=null)view.Present(alpha,World.GameTime,World.Anchor.y,World.AnchorVelocity);
            for(int i=0;i<bullets.Length;i++){var p=World.Projectiles[i];if(p.active){if(bullets[i]==null)bullets[i]=Effect();bullets[i].Projectile(p,World.GameTime);}else if(bullets[i]!=null){Boot.Pools.Release(bullets[i].gameObject);bullets[i]=null;}}
            for(int i=0;i<warnings.Length;i++){var h=World.Hazards[i];if(h.active){if(warnings[i]==null)warnings[i]=Effect();float progress=Mathf.InverseLerp(h.start,h.trigger,World.GameTime);warnings[i].Hazard(h,World.GameTime,h.executed?new Color(0.62f,0.46f,0.28f):Color.Lerp(new Color(0.65f,0.5f,0.25f),new Color(0.95f,0.30f,0.24f),progress));}else if(warnings[i]!=null){Boot.Pools.Release(warnings[i].gameObject);warnings[i]=null;}}
        }
        private LegionEffectView Effect()=>Boot.Pools.Spawn(effectPrefab,Vector3.zero,Quaternion.identity,transform).GetComponent<LegionEffectView>();
        private void RefreshHud()
        {
            battleCoinText.text="战币 "+World.BattleCoins;
            header.text=(World.IsChallenge?"每日挑战":World.Stage.displayName)+"   "+TimeSpan.FromSeconds(World.GameTime).ToString(@"mm\:ss");
            status.text="人口 "+World.Population+" / "+World.Build.PopulationCap;status.color=new Color(.32f,.94f,1f);
            xp.fillAmount=Mathf.Clamp01(World.Experience/CombatMath.ExperienceNeeded(World.Level));
            bossText.text=World.SpawningFinished?"停止增援 · 肃清剩余敌人":World.Stage.index<2?"坚持到增援结束，肃清敌人即可胜利":"等待关底Boss增援";
            bossHealth.enabled=false;
            foreach(var u in World.Entities)if(u.Alive&&u.IsBoss){var delta=u.position-World.Anchor;string dir=Mathf.Abs(delta.x)>Mathf.Abs(delta.y)?(delta.x>0?"东侧":"西侧"):(delta.y>0?"北侧":"南侧");bossText.text=dir+" "+u.definition.displayName+"   "+Mathf.CeilToInt(u.hp)+" / "+Mathf.CeilToInt(u.maxHp);bossHealth.enabled=true;bossHealth.fillAmount=u.hp/u.maxHp;}
            for(int i=0;i<8;i++)
            {
                // A profile capacity change can arrive while the previous scene is unloading.
                if(commandIcons[i]==null||commandLabels[i]==null)continue;
                commandIcons[i].transform.parent.gameObject.SetActive(i<World.Cards.CommandCapacity);
                var card=World.Cards.Commands[i];string name=card!=null?"":"空";
                commandIcons[i].enabled=card!=null;if(card!=null){commandIcons[i].kind=LegionCardArt.Symbol(card.id);commandIcons[i].color=Color.white;commandIcons[i].SetVerticesDirty();}
                commandLabels[i].text=name;
            }
        }
        private void CloseModal(){if(modal!=null){if(Boot!=null)Boot.UI?.Unregister(modal.GetComponent<UiPanel>());modal.gameObject.SetActive(false);if(Application.isPlaying)Destroy(modal.gameObject);else DestroyImmediate(modal.gameObject);modal=null;}}
        private void ShowChoices()
        {
            CloseModal();modal=ui.Modal("LegionChoice",World.Cards.PendingRecruit!=null?"RecruitPicker":World.Cards.PendingCommand!=null?"CommandReplacement":World.IsShopping?"BattleShop":"RewardChoice");UiSceneComponent.Get<LegionChoiceGuard>(modal.gameObject);
            if(World.Cards.PendingRecruit!=null)
            {
                int token=World.Cards.PendingRecruit.instanceId;
                ui.Text(modal,"精英征召 · 自选兵种",.07f,.85f,.86f,.08f,48);
                ui.Text(modal,"选择1名单位加入 · 人口 "+World.Population+" / "+World.Build.PopulationCap,.07f,.77f,.86f,.05f,28,LegionUi.Accent);
                int total=World.Stage.index<8?6:7;
                for(int i=0;i<total;i++)
                {
                    int index=i;var d=World.Config.Unit("U0"+(i+1));float x=.07f+i%2*.45f,y=.59f-i/2*.17f;
                    var button=ui.Button(modal,d.displayName+"\n生命 "+d.hp.ToString("0")+" · 火力 "+d.attack.ToString("0.#"),x,y,.41f,.14f,()=>World.Cards.ChooseRecruitUnit(index,token),World.Cards.CanRecruitUnit(i),27);
                    ui.Portrait(button.transform,d.PortraitKey,.02f,.1f,.25f,.8f);
                    var text=button.GetComponentInChildren<TMP_Text>();text.rectTransform.anchorMin=new Vector2(.29f,.04f);text.rectTransform.anchorMax=new Vector2(.97f,.96f);
                }
                ui.Text(modal,"本次选择不消耗经验，战斗继续暂停。",.07f,.055f,.86f,.05f,27,LegionUi.Muted);return;
            }
            if(World.Cards.PendingCommand!=null)
            {
                ui.Text(modal,"指令槽已满",0.07f,0.82f,0.86f,0.08f,52);ui.Text(modal,"新指令："+World.Cards.PendingCommand.displayName+"\n"+World.Cards.PendingCommand.description,0.07f,0.59f,0.86f,0.20f,34);
                for(int i=0;i<World.Cards.CommandCapacity;i++){int slot=i;ui.Button(modal,"替换："+World.Cards.Commands[i].displayName,.07f+i%2*.45f,.46f-i/2*.10f,.41f,.085f,()=>World.Cards.ResolveReplacement(slot));}
                ui.Button(modal,"放弃新指令",0.07f,0.035f,0.86f,0.08f,()=>World.Cards.ResolveReplacement(-1));return;
            }
            ui.Text(modal,World.Cards.IsInitialRecruit?"开局增援":World.Cards.IsLegendary?"传奇补给":World.Cards.IsElite?"精英战利品 · 稀有":"战地商店  Lv."+World.Level,.07f,.86f,.86f,.075f,54);
            if(World.IsShopping)
            {
                ui.Text(modal,"战币 "+World.BattleCoins,.06f,.795f,.48f,.06f,46,LegionUi.Amber,TextAlignmentOptions.Left);
                ui.Text(modal,"人口 "+World.Population+" / "+World.Build.PopulationCap,.54f,.795f,.40f,.06f,34,LegionUi.TextInk,TextAlignmentOptions.Right);
            }
            else ui.Text(modal,"战斗已暂停 · 人口 "+World.Population+" / "+World.Build.PopulationCap+" · 选择一项",.07f,.81f,.86f,.04f,27,LegionUi.Accent);
            for(int i=0;i<3;i++)
            {
                int slot=i;var offer=World.Cards.Offers[i];float y=World.IsShopping?.60f-i*.21f:.57f-i*.225f;var r=ui.Box(modal,"Offer"+i,0.06f,y,0.88f,World.IsShopping?.19f:.205f,LegionUi.Panel);
                r.GetComponent<Ui61ShopRow>()?.Bind(offer,World);
                int instanceId=offer.instanceId;bool sold=World.IsShopping&&World.Cards.Sold[i];
                var button=UiSceneComponent.Get<Button>(r.gameObject);button.targetGraphic=r.GetComponent<Image>();button.interactable=!shopAdBusy&&(!World.IsShopping||World.Cards.CanPurchase(i));button.onClick.AddListener(()=>World.Cards.Choose(slot,instanceId));
                var offerColors=button.colors;offerColors.disabledColor=Color.white;button.colors=offerColors;
                string cat=offer.definition==null?"后勤":offer.definition.category==CardCategory.Recruit?"招募":offer.definition.category==CardCategory.Command?"指令":offer.definition.category==CardCategory.Legendary?"传奇":"强化";
                bool portrait=offer.definition!=null&&offer.definition.category==CardCategory.Recruit;
                if(offer.definition!=null)ui.CardArt(r,offer.definition,.025f,.15f,.21f,.48f);
                var rarityColor=offer.rarity==CardRarity.Legendary?new Color(1f,.85f,.16f):offer.rarity==CardRarity.Rare?new Color(.79f,.43f,1f):new Color(.30f,.68f,1f);
                ui.Frame(r,rarityColor);ui.Box(r,"RarityStripe",.025f,.97f,.32f,.006f,rarityColor);ui.Text(r,cat+" - "+offer.Name,0.045f,0.66f,0.74f,0.28f,34,rarityColor);ui.Text(r,offer.RarityName,.80f,.66f,.15f,.28f,29,rarityColor,TextAlignmentOptions.Right);ui.Text(r,CardPreview.Describe(World,offer),offer.definition!=null?.26f:.045f,0.17f,offer.definition!=null?.70f:.91f,0.5f,Boot.LegionMeta.Profile.largeText?34:30);
                if(World.IsShopping)
                {
                    if(sold)
                    {
                        var overlay=ui.Box(r,"SoldOverlay",0,0,1,1,new Color(0,0,0,.50f)).GetComponent<Image>();overlay.sprite=r.GetComponent<Image>().sprite;overlay.type=Image.Type.Sliced;overlay.raycastTarget=false;
                    }
                    bool insufficient=World.BattleCoins<World.Cards.Price(offer);
                    string label=sold?"已售罄":Ui61Shop.PriceLabel(World.Cards.Price(offer),!insufficient,insufficient?" · 战币不足":!World.Cards.CanApply(offer)?" · 当前条件不符":" · 点击购买");
                    ui.Text(r,label,.38f,.015f,.57f,.14f,25,sold||insufficient?new Color(1f,.30f,.34f):LegionUi.Amber,TextAlignmentOptions.Right);
                }
                if(offer.definition!=null&&offer.definition.category==CardCategory.Command&&World.Cards.EmptyCommandSlots<offer.Quantity)
                    ui.Text(r,"还剩"+World.Cards.EmptyCommandSlots+"个空余的卡槽",.045f,.015f,.9f,.13f,26,new Color(.95f,.38f,.34f));
                if(!World.IsShopping&&offer.definition!=null&&offer.definition.category==CardCategory.Upgrade)ui.Text(r,"已叠加 "+World.Build.Stack(offer.id)+" / "+offer.definition.maxStacks,0.045f,0.015f,0.9f,0.13f,23,LegionUi.Muted);
            }
            if(World.IsShopping)
            {
                ui.Button(modal,World.ShopInterestBonus>0?"继续战斗 · 理波财 +"+World.ShopInterestBonus+" 战币":"继续战斗",.06f,.105f,.88f,.055f,()=>World.LeaveShop(),!shopAdBusy);
                ui.Button(modal,"刷新\n"+World.Cards.RollPrice+"战币",.06f,.022f,.28f,.072f,()=>World.Cards.Roll(),!shopAdBusy&&World.Cards.CanRoll,27);
                bool ads=Boot.Platform!=null&&Boot.Platform.RewardedAdsAvailable;
                ui.Button(modal,"广告刷新\n"+(3-World.Cards.AdRolls)+" / 3",.36f,.022f,.28f,.072f,()=>RequestShopAd(false),!shopAdBusy&&ads&&World.Cards.CanAdRoll,27);
                ui.Button(modal,"全都要\n"+(World.Cards.AllTaken?"已使用":"看广告 · 1次"),.66f,.022f,.28f,.072f,()=>RequestShopAd(true),!shopAdBusy&&ads&&World.Cards.CanTakeAll,27);
            }
            else
            {
                ui.Button(modal,"免费刷新  "+World.Cards.FreeRolls+" / 1",.06f,.035f,.53f,.065f,()=>World.Cards.Roll(),!World.Cards.IsInitialRecruit&&!World.Cards.IsLegendary&&World.Cards.FreeRolls>0);
                if(World.Cards.IsInitialRecruit)ui.Text(modal,"每次增援1名单位",.62f,.035f,.32f,.065f,24,LegionUi.Muted);
            }
        }
        private void RequestShopAd(bool takeAll)
        {
            if(shopAdBusy||Boot.Platform==null||!Boot.Platform.RewardedAdsAvailable||!(takeAll?World.Cards.CanTakeAll:World.Cards.CanAdRoll))return;
            var run=World;int revision=run.Cards.Revision;bool handled=false;shopAdBusy=true;ShowChoices();
            try
            {
                Boot.Platform.ShowRewarded(takeAll?"battle_shop_all":"battle_shop_refresh",(success,transaction)=>
                {
                    if(handled)return;handled=true;if(this==null)return;shopAdBusy=false;
                    if(World!=run||ended)return;
                    if(success){if(takeAll)run.Cards.TakeAll(transaction,revision);else run.Cards.AdRoll(transaction,revision);}
                    if(run.IsChoosing)ShowChoices();
                });
            }
            catch(Exception e){shopAdBusy=false;Debug.LogWarning("Rewarded ad unavailable: "+e.Message);if(World==run&&run.IsChoosing)ShowChoices();}
        }
        public void ShowPause()
        {
            if(ended||World.IsChoosing)return;CancelAim();ClearMove();manualPaused=true;Boot.Pause.SetPaused(manualOwner,true);CloseModal();modal=ui.Modal("LegionPause");
            ui.Text(modal,"战术暂停",0.08f,0.78f,0.84f,0.1f,56);ui.Button(modal,"继续作战",0.08f,0.57f,0.84f,0.11f,Resume);
            ui.Button(modal,"撤离并结算",0.08f,0.40f,0.84f,0.11f,ShowQuitConfirmation);
            ui.Button(modal,"设置",0.08f,0.29f,0.84f,0.07f,()=>LegionSettingsWindow.Show(ui));
            ui.Text(modal,"按下并拖动控制方向；松开停止。\n点选指令后在战场释放，\n或从槽位拖动施放。",0.08f,0.08f,0.84f,0.16f,30,LegionUi.Muted);
        }
        private void ShowQuitConfirmation()
        {CloseModal();modal=ui.Modal("LegionQuit");ui.Text(modal,"确认撤离？",0.08f,0.7f,0.84f,0.1f,50);ui.Text(modal,"本局不支持中途续战。撤离或失败按存活时间折算金币，每局至少获得1金币；失败不掉落碎片。",0.08f,0.46f,0.84f,0.20f,34);ui.Button(modal,"继续战斗",0.08f,0.3f,0.4f,0.10f,Resume);ui.Button(modal,"确认撤离",0.52f,0.3f,0.4f,0.10f,()=>{manualPaused=false;Boot.Pause.SetPaused(manualOwner,false);World.Quit();});}
        private void Resume(){manualPaused=false;Boot.Pause.SetPaused(manualOwner,false);CloseModal();ClearMove();}
        private void ShowResult()
        {
            CloseModal();RectTransform content;modal=ui.Popup("LegionResult",out content,.92f,.82f);var result=World.Result;
            bool campaignComplete=result.victory&&!result.isChallenge&&result.stageIndex==ProgressionRules.StageCount-1;
            ui.Text(content,campaignComplete?"全章通关":result.victory?"通关成功":"作战失败",.07f,.85f,.86f,.09f,58);ui.Text(content,campaignComplete?"十章战线全部收复！可返回基地继续挑战旧关。":result.reason,.07f,.79f,.86f,.045f,30,LegionUi.Accent);
            ui.Text(content,"进度33% "+((result.starMask&1)!=0?"达成":"未达成")+"  /  进度67% "+((result.starMask&2)!=0?"达成":"未达成")+"  /  击败Boss "+((result.starMask&4)!=0?"达成":"未达成"),.07f,.73f,.86f,.05f,26,LegionUi.Accent);
            ui.Text(content,"存活 "+TimeSpan.FromSeconds(result.time).ToString(@"mm\:ss")+" · 生还 "+result.aliveAllies+"\n金币 +"+result.coinsAwarded+" · 随机碎片 +"+(result.fragmentTenthsAwarded/10)+"\n钻石 +"+result.diamondsAwarded+" · 胜利盲盒 +"+result.blindBoxesAwarded,.07f,.58f,.86f,.13f,29);
            string shards="";if(result.fragmentRewards!=null)foreach(var e in result.fragmentRewards.entries)if(e.kind==RewardKind.UnitFragment||e.kind==RewardKind.CommandFragment||e.kind==RewardKind.EnhancementFragment)shards+=e.name+" ×"+e.amount+"  ";
            ui.Text(content,result.victory?shards:"失败不获得碎片。",.07f,.49f,.86f,.07f,25,LegionUi.Accent);
            string stats="";for(int i=0;i<ProgressionRules.UnitCount;i++)if(result.survivorCounts[i]>0||result.damageByKind[i]>0||result.healingByKind[i]>0)stats+=Boot.LegionConfig.Unit("U0"+(i+1)).displayName+" x"+result.survivorCounts[i]+"   伤害 "+Mathf.RoundToInt(result.damageByKind[i])+"   治疗 "+Mathf.RoundToInt(result.healingByKind[i])+"\n";
            ui.Text(content,stats,.07f,.265f,.86f,.21f,26,LegionUi.Muted);
            ui.Button(content,"同种子再战 · 10体力",.07f,.16f,.41f,.08f,()=>Leave(true),!World.IsChallenge);ui.Button(content,"新战局 · 10体力",.52f,.16f,.41f,.08f,()=>Leave(false),!World.IsChallenge);
            resultNotice=ui.Text(content,"",.07f,.01f,.86f,.035f,24,LegionUi.Accent);ui.Button(content,"返回基地",.07f,.055f,.86f,.08f,()=>{ReleasePause();Boot.Scenes.Load("LegionBase");});
        }
        private void Leave(bool same){if(!Boot.LegionMeta.TryBeginRun(World.Stage.index,World.IsChallenge,same?World.Seed:0)){resultNotice.text=Boot.LegionMeta.LastMessage;return;}ReleasePause();if(!Boot.Levels.RestartCurrent())Boot.Scenes.Load("GamePlay");}
        private void ReleasePause(){Boot.Pause.SetPaused(choiceOwner,false);Boot.Pause.SetPaused(manualOwner,false);Boot.Pause.SetPaused(aimOwner,false);Boot.Pause.SetPaused(backgroundOwner,false);Boot.Pause.SetPaused(resultOwner,false);}
        private void OnDestroy()
        {
            MobileTouchFeedback94.HideJoystick();
            if(Boot==null)return;ReleaseSupportVfx();ReleasePause();foreach(var view in units)if(view!=null)Boot.Pools.Release(view.gameObject);foreach(var view in bullets)if(view!=null)Boot.Pools.Release(view.gameObject);foreach(var view in warnings)if(view!=null)Boot.Pools.Release(view.gameObject);if(aimView!=null)Boot.Pools.Release(aimView.gameObject);
        }
        private bool InBattle(Vector2 p)
        {
            var camera=ui.Root.GetComponentInParent<Canvas>().worldCamera;
            if(commandDetails!=null&&commandDetails.gameObject.activeInHierarchy&&RectTransformUtility.RectangleContainsScreenPoint(commandDetails,p,camera))return false;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(ui.Root,p,camera,out var local)||!ui.Root.rect.Contains(local))return false;
            var deck=ui.Root.Find("CommandDeck") as RectTransform;var top=ui.Root.Find("Telemetry") as RectTransform;
            float y=local.y-ui.Root.rect.yMin;
            return y>(deck!=null?deck.rect.height:0)+70*ui.Root.rect.width/1080f&&y<ui.Root.rect.height-(top!=null?top.rect.height:0);
        }
        private Vector2 ScreenWorld(Vector2 p){var v=battleCamera.ScreenToWorldPoint(new Vector3(p.x,p.y,10));return World.SafePosition(v);}
        private Vector2 moveOrigin;
        private void ClearMove(){mouseMoving=false;moveFinger=-1;World?.StopMoveInput();MobileTouchFeedback94.HideJoystick();}
        private void BeginMovePointer(Vector2 p){moveOrigin=p;World.StopMoveInput();MobileTouchFeedback94.BeginJoystick(p);}
        private void MovePointer(Vector2 p)
        {World.SetMoveInput(MobileTouchFeedback94.Direction(moveOrigin,p,12*Screen.width/1080f));MobileTouchFeedback94.DragJoystick(moveOrigin,p);}
        private void ReadInput()
        {
            if(cameraZoomDragging||ended||World.IsChoosing||manualPaused||backgroundPaused||Boot.UI.IsOpen("LegionSettings")){ClearMove();return;}
            bool touchHeld=false;
            if(Touchscreen.current!=null)
            {
                foreach(var touch in Touchscreen.current.touches)
                {
                    int id=touch.touchId.ReadValue();var phase=touch.phase.ReadValue();var p=touch.position.ReadValue();touchHeld|=touch.press.isPressed;
                    if(aimSlot>=0&&aimReleased){if(touch.press.isPressed)UpdateAim(p);if(phase==UnityEngine.InputSystem.TouchPhase.Ended&&InBattle(p))ReleaseAim(p);continue;}
                    if(aimSlot<0&&moveFinger<0&&phase==UnityEngine.InputSystem.TouchPhase.Began&&InBattle(p)){moveFinger=id;mouseMoving=false;BeginMovePointer(p);}
                    if(moveFinger==id){if(phase==UnityEngine.InputSystem.TouchPhase.Ended||phase==UnityEngine.InputSystem.TouchPhase.Canceled)ClearMove();else MovePointer(p);}
                }
                if(moveFinger>=0||touchHeld)return;
            }
            var mouse=Mouse.current;
            if(mouse!=null)
            {
                Vector2 p=mouse.position.ReadValue();
                if(aimSlot>=0&&aimReleased){UpdateAim(p);if(mouse.leftButton.wasReleasedThisFrame&&InBattle(p))ReleaseAim(p);return;}
                if(aimSlot<0&&mouse.leftButton.wasPressedThisFrame&&InBattle(p)){mouseMoving=true;moveFinger=-1;BeginMovePointer(p);}
                if(mouse.leftButton.wasReleasedThisFrame&&mouseMoving)ClearMove();
                if(mouseMoving){MovePointer(p);return;}
            }
            World.SetMoveInput(aimSlot>=0?Vector2.zero:Boot.Input.ReadMove());
        }
        public bool BeginAim(int slot,Vector2 screen)
        {
            if(World==null||ended||World.IsChoosing||manualPaused||backgroundPaused||slot<0||slot>=World.Cards.CommandCapacity||World.Cards.Commands[slot]==null)return false;
            if(aimSlot==slot){CancelAim();return false;}
            ClearMove();aimSlot=slot;aimStart=aimScreen=screen;aimReleased=aimDragged=false;Boot.Pause.SetPaused(aimOwner,true);
            var card=World.Cards.Commands[slot];commandDetailTitle.text="指令 - "+card.displayName;commandDetailText.text=card.description;commandDetailIcon.kind=LegionCardArt.Symbol(card.id);commandDetails.gameObject.SetActive(true);
            if(aimView==null)aimView=Effect();if(battleHud!=null)battleHud.Preview(World,card.id,ScreenWorld(screen));return true;
        }
        public void UpdateAim(Vector2 screen){aimScreen=screen;if(Vector2.Distance(screen,aimStart)>12*Screen.width/1080f)aimDragged=true;}
        public void ReleaseAim(Vector2 screen)
        {if(aimSlot<0)return;aimReleased=true;aimScreen=screen;if(InBattle(screen)){if(World.CastCommand(aimSlot,ScreenWorld(screen)))CancelAim();}else if(aimDragged||screen.y>Screen.height*.125f)CancelAim();}
        public void CancelAim(){if(battleHud!=null)battleHud.Hide();aimSlot=-1;aimReleased=false;if(commandDetails!=null)commandDetails.gameObject.SetActive(false);if(Boot!=null)Boot.Pause.SetPaused(aimOwner,false);if(aimView!=null){Boot.Pools.Release(aimView.gameObject);aimView=null;}if(aimText!=null)aimText.text="按下并拖动控制方向 · 松开停止";}
        private void OnApplicationPause(bool paused){backgroundPaused=paused;if(World==null||Boot==null)return;ClearMove();CancelAim();Boot.Pause.SetPaused(backgroundOwner,paused);}
        private void OnApplicationFocus(bool focused){OnApplicationPause(!focused);}
    }
}
