exec((__import__('pathlib').Path(__file__).parent/'patch_shop16.py').read_text().split("edit(P+'BattleShop.cs'")[0])
edit(P+'LegionGameController.cs','header,status,bossText,aimText;','header,status,bossText,aimText,battleCoinText,commandDetailTitle,commandDetailText;')
edit(P+'LegionGameController.cs','commandLabels=new TMP_Text[8],commandLevels=new TMP_Text[8];','commandLabels=new TMP_Text[8];\n        private RectTransform commandDetails;private LegionUiIcon commandDetailIcon;private bool shopAdBusy;')
edit(P+'LegionGameController.cs','World.Exploded+=OnExplosion;','World.ExplosionArtRequested+=OnExplosion;')
edit(P+'LegionGameController.cs','deathFade=gameObject.AddComponent<LegionDeathFade>();','deathFade=gameObject.AddComponent<LegionDeathFade>();explosionSprites=gameObject.AddComponent<LegionExplosionSprites>();')
edit(P+'LegionGameController.cs','header=ui.Text(top,"",0.04f,0.50f,0.72f,0.43f,34);','battleCoinText=ui.Text(top,"",.04f,.61f,.69f,.32f,42,LegionUi.Amber);header=ui.Text(top,"",.04f,.32f,.72f,.26f,28);')
edit(P+'LegionGameController.cs','0.04f,0.12f,0.93f,0.33f,25','0.04f,0.12f,0.93f,0.18f,23')
edit(P+'LegionGameController.cs','commandLabels[i]=ui.Text(r,"空槽",.05f,.29f,.90f,.37f,27,LegionUi.Accent,TextAlignmentOptions.Center);\n                commandIcons[i]=ui.Icon(r,LegionUiIcon.Kind.Command,.25f,.68f,.5f,.25f);\n                commandLevels[i]=ui.Text(r,"",.05f,.055f,.90f,.23f,20,LegionUi.Muted,TextAlignmentOptions.Center);','commandLabels[i]=ui.Text(r,"空槽",.03f,.025f,.94f,.22f,23,LegionUi.TextInk,TextAlignmentOptions.Center);\n                commandIcons[i]=ui.Icon(r,LegionUiIcon.Kind.Command,.08f,.27f,.84f,.672f);')
edit(P+'LegionGameController.cs','cancelAimButton=ui.Button(ui.Root,"取消瞄准",.76f,.08f,.22f,.045f,CancelAim);cancelAimButton.gameObject.SetActive(false);','''commandDetails=ui.Box(ui.Root,"CommandDetails",.04f,.175f,.92f,.155f,LegionUi.Panel);
            commandDetailIcon=ui.Icon(commandDetails,LegionUiIcon.Kind.Command,.025f,.20f,.16f,.64f);
            commandDetailTitle=ui.Text(commandDetails,"",.21f,.67f,.74f,.25f,34,LegionUi.Amber);
            commandDetailText=ui.Text(commandDetails,"",.21f,.25f,.74f,.39f,27);
            cancelAimButton=ui.Button(commandDetails,"取消瞄准",.65f,.035f,.30f,.20f,CancelAim,true,25);
            commandDetails.gameObject.SetActive(false);''')
edit(P+'LegionGameController.cs','header.text=(World.IsChallenge','battleCoinText.text="战币 "+World.BattleCoins;\n            header.text=(World.IsChallenge')
edit(P+'LegionGameController.cs','+"     战币 "+World.BattleCoins','')
edit(P+'LegionGameController.cs','commandLabels[i].text=name.Length>2?name.Insert(2,"\\n"):name;\n                commandLevels[i].text=card!=null?"Lv."+World.Profile.CommandLevel(card.id):"";','commandLabels[i].text=name;')
edit(P+'LegionGameController.cs','Boot.UI.Unregister(modal.GetComponent<UiPanel>())','Boot.UI?.Unregister(modal.GetComponent<UiPanel>())')
edit(P+'LegionGameController.cs','button.interactable=!World.IsShopping||World.Cards.CanPurchase(i);','button.interactable=!shopAdBusy&&(!World.IsShopping||World.Cards.CanPurchase(i));')
edit(P+'LegionGameController.cs','new Color(.91f,.72f,.37f):offer.rarity==CardRarity.Rare?new Color(.42f,.69f,.91f):new Color(.78f,.81f,.78f)','new Color(1f,.85f,.16f):offer.rarity==CardRarity.Rare?new Color(.79f,.43f,1f):new Color(.30f,.68f,1f)')
start='''            if(World.IsShopping){ui.Button(modal,"继续战斗",.06f,.105f,.88f,.055f,()=>World.LeaveShop());}
            ui.Button(modal,"免费刷新  "+World.Cards.FreeRolls+" / 1",0.06f,0.035f,0.53f,0.065f,()=>World.Cards.Roll(),!World.Cards.IsInitialRecruit&&!World.Cards.IsLegendary&&World.Cards.FreeRolls>0);
            ui.Text(modal,World.Cards.IsInitialRecruit?"每次增援1名单位":World.IsShopping?"战币仅本局有效":"本局免费刷新一次",0.62f,0.035f,0.32f,0.065f,24,LegionUi.Muted);'''
edit(P+'LegionGameController.cs',start,'''            if(World.IsShopping)
            {
                ui.Button(modal,"继续战斗",.06f,.105f,.88f,.055f,()=>World.LeaveShop(),!shopAdBusy);
                ui.Button(modal,"刷新\\n"+World.Cards.RollPrice+"战币",.06f,.022f,.28f,.072f,()=>World.Cards.Roll(),!shopAdBusy&&World.Cards.CanRoll,27);
                bool ads=Boot.Platform!=null&&Boot.Platform.RewardedAdsAvailable;
                ui.Button(modal,"广告刷新\\n"+(3-World.Cards.AdRolls)+" / 3",.36f,.022f,.28f,.072f,()=>RequestShopAd(false),!shopAdBusy&&ads&&World.Cards.CanAdRoll,27);
                ui.Button(modal,"全都要\\n"+(World.Cards.AllTaken?"已使用":"看广告 · 1次"),.66f,.022f,.28f,.072f,()=>RequestShopAd(true),!shopAdBusy&&ads&&World.Cards.CanTakeAll,27);
            }
            else
            {
                ui.Button(modal,"免费刷新  "+World.Cards.FreeRolls+" / 1",.06f,.035f,.53f,.065f,()=>World.Cards.Roll(),!World.Cards.IsInitialRecruit&&!World.Cards.IsLegendary&&World.Cards.FreeRolls>0);
                if(World.Cards.IsInitialRecruit)ui.Text(modal,"每次增援1名单位",.62f,.035f,.32f,.065f,24,LegionUi.Muted);
            }''')
edit(P+'LegionGameController.cs','        public void ShowPause()','''        private void RequestShopAd(bool takeAll)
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
        public void ShowPause()''')
edit(P+'LegionGameController.cs','private bool InBattle(Vector2 p)=>p.x>=0','private bool InBattle(Vector2 p)=>(commandDetails==null||!commandDetails.gameObject.activeInHierarchy||!RectTransformUtility.RectangleContainsScreenPoint(commandDetails,p,ui.Root.GetComponentInParent<Canvas>().worldCamera))&&p.x>=0')
old='''public void BeginAim(int slot,Vector2 screen)
        {if(World==null||ended||World.IsChoosing||manualPaused||slot<0||slot>=World.Cards.CommandCapacity||World.Cards.Commands[slot]==null)return;ClearMove();aimSlot=slot;aimStart=aimScreen=screen;aimReleased=aimDragged=false;Boot.Pause.SetPaused(aimOwner,true);cancelAimButton.gameObject.SetActive(true);if(aimView==null)aimView=Effect();}'''
edit(P+'LegionGameController.cs',old,'''public bool BeginAim(int slot,Vector2 screen)
        {
            if(World==null||ended||World.IsChoosing||manualPaused||backgroundPaused||slot<0||slot>=World.Cards.CommandCapacity||World.Cards.Commands[slot]==null)return false;
            if(aimSlot==slot){CancelAim();return false;}
            ClearMove();aimSlot=slot;aimStart=aimScreen=screen;aimReleased=aimDragged=false;Boot.Pause.SetPaused(aimOwner,true);
            var card=World.Cards.Commands[slot];commandDetailTitle.text="指令 - "+card.displayName;commandDetailText.text=card.description;commandDetailIcon.kind=LegionCardArt.Symbol(card.id);commandDetails.gameObject.SetActive(true);
            if(aimView==null)aimView=Effect();return true;
        }''')
edit(P+'LegionGameController.cs','if(cancelAimButton!=null)cancelAimButton.gameObject.SetActive(false);','if(commandDetails!=null)commandDetails.gameObject.SetActive(false);')
edit(P+'LegionCommandPointer.cs','public LegionGameController owner;public int slot;','public LegionGameController owner;public int slot;private bool activeGesture;')
edit(P+'LegionCommandPointer.cs','owner.BeginAim(slot,data.position);','activeGesture=owner.BeginAim(slot,data.position);')
edit(P+'LegionCommandPointer.cs','owner.UpdateAim(data.position);','if(activeGesture)owner.UpdateAim(data.position);')
edit(P+'LegionCommandPointer.cs','owner.ReleaseAim(data.position);','if(activeGesture)owner.ReleaseAim(data.position);activeGesture=false;')
edit(P+'LegionGameController.WorldView.cs','private LegionDeathFade deathFade;','private LegionDeathFade deathFade;\n        private LegionExplosionSprites explosionSprites;')
edit(P+'LegionGameController.WorldView.cs','        private sealed class ExplosionVisual {public LegionEffectView view;public Vector2 center;public float radius,start,end;}\n','')
edit(P+'LegionGameController.WorldView.cs',';private readonly ExplosionVisual[] explosions=new ExplosionVisual[16]','')
p=R/(P+'LegionGameController.WorldView.cs');s=p.read_text();a=s.index('        private void OnExplosion(');b=s.index('        private readonly LineRenderer[] protectionFields',a);s=s[:a]+'''        private void OnExplosion(Vector2 center,float radius,bool poison)
        {if(explosionSprites!=null)explosionSprites.Emit(center,radius,World.GameTime,poison);}
'''+s[b:];s=s.replace('if(combatVfx!=null)combatVfx.Present(time);','if(combatVfx!=null)combatVfx.Present(time);if(explosionSprites!=null)explosionSprites.Present(time);');s='\n'.join(l for l in s.split('\n') if 'foreach(var v in explosions)' not in l);s=s.replace('    }\n}', '        private void ReleaseSupportVfx(){if(explosionSprites!=null)explosionSprites.Clear();}\n    }\n}');p.write_text(s,encoding='utf-8')
