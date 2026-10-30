using System;
using TMPro;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController:MonoBehaviour
    {
        public TMP_FontAsset font;
        private LegionUi ui;private RectTransform body;private TMP_Text wallet,notice,staminaCountdown,staminaValue;private RectTransform staminaFill;private int tab=1,chapter;private float nextRefresh;
        private LegionMetaService Meta=>GameBootstrap.Instance.LegionMeta;
        private LegionGameConfig Data=>GameBootstrap.Instance.LegionConfig.Data;
        private readonly UnityEngine.UI.Button[] navigation=new UnityEngine.UI.Button[4];
        private void Start()
        {
            if(GameBootstrap.Instance==null){UnityEngine.SceneManagement.SceneManager.LoadScene("Bootstrap");return;}
            ui=new LegionUi(transform,font);ui.Box(ui.Root,"Background",0,0,1,1,LegionUi.Ink);
            ui.Text(ui.Root,"别慌，我有一个军团",.05f,.925f,.9f,.048f,46);ui.Text(ui.Root,"前线指挥 / 十章战役",.055f,.888f,.9f,.03f,24,LegionUi.Accent);
            ui.Box(ui.Root,"HeaderRule",.05f,.873f,.17f,.003f,LegionUi.Amber);
            wallet=ui.Text(ui.Root,"",.05f,.79f,.9f,.072f,25);body=ui.Box(ui.Root,"Content",.04f,.17f,.92f,.60f,LegionUi.Paper);notice=ui.Text(ui.Root,"",.05f,.005f,.9f,.026f,22,LegionUi.Accent);
            string[] labels={"任务","出征","研发","补给"};var icons=new[]{LegionUiIcon.Kind.Task,LegionUiIcon.Kind.Expedition,LegionUiIcon.Kind.Research,LegionUiIcon.Kind.Supply};for(int i=0;i<labels.Length;i++){int n=i;navigation[i]=ui.Navigation(labels[i],icons[i],i,()=>{tab=n;Draw();});}
            Meta.Changed+=Draw;Meta.RefreshDay(DateTime.UtcNow);Draw();notice.text=Meta.RecoveryNotice;
            GameBootstrap.Instance.Audio.PlayMusicClip(GameBootstrap.Instance.Assets.Load<AudioClip>("Legion/Audio/Ambience"));
        }
        private void Update(){if(ui==null||Time.unscaledTime<nextRefresh)return;nextRefresh=Time.unscaledTime+1;string old=Meta.Profile.dayStamp;Meta.RefreshDay(DateTime.UtcNow);RefreshWallet();if(old!=Meta.Profile.dayStamp)Draw();}
        private void OnDestroy(){if(GameBootstrap.Instance!=null&&Meta!=null)Meta.Changed-=Draw;}
        private void RefreshWallet()
        {
            var p=Meta.Profile;
            if(staminaCountdown!=null)staminaCountdown.text=p.stamina<100?"下一点 "+TimeSpan.FromSeconds(ProgressionRules.RegenRemaining(p)).ToString(@"mm\:ss"):"体力已满";
            if(staminaValue!=null)staminaValue.text="体力 "+p.stamina+" / 100";
            if(staminaFill!=null)staminaFill.anchorMax=new Vector2(Mathf.Clamp01(p.stamina/100f),1);
            wallet.text="金币 "+p.coins+"    钻石 "+p.diamonds+"    免广券 "+p.adTickets+"\n体力 "+p.stamina+" / 100  · "+(p.stamina<100?"下次恢复 "+TimeSpan.FromSeconds(ProgressionRules.RegenRemaining(p)).ToString(@"mm\:ss"):"体力充足");
        }
        public void EnterStage(int index,uint seed=0){Enter(index,false,seed);}
        private void Enter(int index,bool challenge,uint seed=0)
        {
            if(!Meta.TryBeginRun(index,challenge,seed)){notice.text=Meta.LastMessage;return;}
            if(!GameBootstrap.Instance.Levels.Enter("chapter-"+(index/8+1),Data.stages[index].id)){Meta.CancelAdmission();notice.text="战场未能载入，体力已返还";}
        }
        private void Act(Func<bool> action){Meta.ClearMessage();bool result=action();notice.text=string.IsNullOrEmpty(Meta.LastMessage)?(result?"已完成":"条件尚未满足"):Meta.LastMessage;}
        private void Draw()
        {
            if(ui==null)return;staminaCountdown=staminaValue=null;staminaFill=null;foreach(Transform child in body){child.gameObject.SetActive(false);Destroy(child.gameObject);}RefreshWallet();
            for(int i=0;i<navigation.Length;i++)ui.SelectNavigation(navigation[i],i==tab);
            
            if(tab==0)DrawTasks();else if(tab==1)DrawExpedition();else if(tab==2)DrawResearch();else DrawSupply();
        }
        private void RewardAct(Func<bool> action){Meta.ClearReward();Act(action);if(Meta.LastReward!=null&&Meta.LastReward.entries.Count>0)LegionRewardPanel.Show(ui,Meta.LastReward);}
        private void DrawTasks()
        {
            var p=Meta.Profile;ui.Text(body,"每日任务",0,.93f,1,.07f,42);ui.Decoration(body,"Tasks",.76f,.92f,.21f,.085f);ui.Button(body,"每日限时挑战",0,.85f,1,.07f,ShowChallenge);
            for(int i=0;i<5;i++)
            {
                int n=i;var row=ui.Box(body,"DailyTask"+i,0,.742f-i*.098f,1,.09f,LegionUi.Panel);
                ui.Text(row,ProgressionRules.TaskNames[i]+"  "+p.dailyProgress[i]+" / "+ProgressionRules.TaskTargets[i]+"\n金币 +"+ProgressionRules.TaskCoins[i]+" · 活跃度 +20",.025f,.07f,.71f,.86f,26);
                bool ad=i==4&&p.dailyProgress[i]<3;
                ui.Button(row,ad?"观看广告":p.dailyClaimed[i]?"已提交":"提交",.76f,.10f,.22f,.80f,()=>{if(ad)RequestAd("daily-task",false,(tx,v)=>{Act(()=>Meta.ClaimAd(tx,20,0));});else RewardAct(()=>Meta.SubmitTask(n));},ad?GameBootstrap.Instance.Platform.RewardedAdsAvailable:!p.dailyClaimed[i]&&p.dailyProgress[i]>=ProgressionRules.TaskTargets[i]);
            }
            ui.Button(body,"分享游戏",0,.274f,.48f,.06f,()=>Act(Meta.ShareGame));ui.Button(body,"前往升级",.52f,.274f,.48f,.06f,()=>{tab=2;Draw();});
            ui.Text(body,"每日活跃 "+p.dailyActivity,0,.215f,1,.045f,28,LegionUi.Accent);
            ui.Text(body,"每周活跃 "+p.weeklyActivity,0,.078f,1,.04f,28,LegionUi.Accent);
            for(int i=0;i<4;i++)
            {
                int n=i;ui.Button(body,(p.dailyChestMask&(1<<i))!=0?"已领取":ProgressionRules.DailyThresholds[i]+"活跃\n"+ProgressionRules.DailyDiamonds[i]+"钻",i*.255f,.13f,.235f,.075f,()=>RewardAct(()=>Meta.ClaimActivityChest(false,n)),(p.dailyChestMask&(1<<i))==0&&p.dailyActivity>=ProgressionRules.DailyThresholds[i],24);
                ui.Button(body,(p.weeklyChestMask&(1<<i))!=0?"已领取":ProgressionRules.WeeklyThresholds[i]+"活跃\n"+ProgressionRules.WeeklyDiamonds[i]+"钻",i*.255f,0,.235f,.075f,()=>RewardAct(()=>Meta.ClaimActivityChest(true,n)),(p.weeklyChestMask&(1<<i))==0&&p.weeklyActivity>=ProgressionRules.WeeklyThresholds[i],24);
            }
        }
        private void DrawExpedition()
        {
            var p=Meta.Profile;ui.Text(body,"出征",0,.93f,.40f,.07f,42);ui.Decoration(body,"Expedition",.24f,.925f,.19f,.08f);
            var bar=ui.Box(body,"StaminaBar",.46f,.94f,.44f,.045f,LegionUi.Panel);staminaFill=ui.Box(bar,"Fill",0,0,Mathf.Clamp01(p.stamina/100f),1,new Color(.08f,.30f,.31f));staminaValue=ui.Text(bar,"体力 "+p.stamina+" / 100",.03f,0,.94f,1,24);
            staminaCountdown=ui.Text(body,"",.46f,.906f,.44f,.030f,22,LegionUi.Accent);staminaCountdown.name="StaminaCountdown";RefreshWallet();
            ui.Button(body,"+",.92f,.935f,.08f,.06f,ShowRefill,true,34);
            ui.Button(body,"<",0,.846f,.12f,.055f,()=>{chapter=(chapter+9)%10;Draw();});ui.Text(body,"第"+(chapter+1)+"章 · "+ProgressionRules.ChapterNames[chapter],.14f,.846f,.72f,.055f,27,LegionUi.Accent,TextAlignmentOptions.Center);ui.Button(body,">",.88f,.846f,.12f,.055f,()=>{chapter=(chapter+1)%10;Draw();});
            for(int i=0;i<8;i++)
            {
                int n=chapter*8+i,stars=p.stageStars[n];float y=.74f-i*.091f;bool unlocked=p.IsStageUnlocked(n);
                ui.Button(body,(i+1).ToString("00")+"  "+Data.stages[n].displayName+"\n"+(unlocked?"10体力 · "+(((stars&1)!=0)?"已通关":"未通关"):"通关上一关解锁"),0,y,.63f,.082f,()=>ConfirmStage(n),unlocked,27);
                StageChestIcon(n,y);
                ui.Button(body,"扫荡\n"+(p.sweepsToday<3?"直接领取":"广告 / 券"),.81f,y,.19f,.082f,()=>SweepStage(n),(stars&1)!=0&&p.sweepsToday<10&&p.stamina>=8,24);
            }
            ui.Text(body,"今日扫荡 "+p.sweepsToday+" / 10 · 前3次直接领取，后7次每次1广告\n副本旁为首通宝箱；胜利额外给盲盒，扫荡不给。",0,.005f,1,.06f,23,LegionUi.Muted);
        }
        private void StageChestIcon(int index,float y)
        {
            var p=Meta.Profile;int state=p.ChestClaimed(index)?2:(p.stageStars[index]&1)!=0?1:0;
            var color=state==1?new Color(.65f,.53f,.3f):state==2?new Color(.26f,.34f,.35f):LegionUi.Muted;
            var row=ui.Box(body,"StageChest"+index,.65f,y,.14f,.082f,LegionUi.Panel);var button=row.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=row.GetComponent<UnityEngine.UI.Image>();button.interactable=state==1;button.onClick.AddListener(()=>RewardAct(()=>Meta.ClaimStageChest(index)));
            ui.Decoration(row,"SupplyChest",.12f,.25f,.76f,.72f);
            ui.Box(row,"ChestBody",.25f,.41f,.50f,.24f,color);var lid=ui.Box(row,"ChestLid",.21f,state==2?.76f:.67f,.58f,.09f,color);if(state==2)lid.localRotation=Quaternion.Euler(0,0,18);
            ui.Text(row,state==1?"可打开":state==2?"已打开":"未打开",.025f,.02f,.95f,.30f,22,color,TextAlignmentOptions.Center);
        }
        private void ConfirmStage(int index)
        {
            RectTransform panel;var overlay=ui.Popup("LegionStageConfirm",out panel);ui.Text(panel,Data.stages[index].displayName,.08f,.73f,.84f,.10f,48);ui.Text(panel,"确认进入此副本？\n消耗10体力。胜利可获金币、随机碎片和1个盲盒。",.08f,.47f,.84f,.20f,32);
            ui.Button(panel,"取消",.08f,.14f,.39f,.14f,()=>ClosePanel(overlay));ui.Button(panel,"确认出征",.53f,.14f,.39f,.14f,()=>{ClosePanel(overlay);EnterStage(index);});
        }
        private void ShowRefill()
        {
            RectTransform panel;var overlay=ui.Popup("LegionRefill",out panel);ui.Text(panel,"补充体力",.08f,.73f,.84f,.10f,48);ui.Text(panel,"花费30钻石，将体力恢复至100。",.08f,.52f,.84f,.15f,34);ui.Button(panel,"返回",.08f,.14f,.39f,.14f,()=>ClosePanel(overlay));ui.Button(panel,"确认补满",.53f,.14f,.39f,.14f,()=>{if(Meta.RefillStamina())ClosePanel(overlay);else notice.text="钻石不足或体力已满";},Meta.Profile.stamina<100&&Meta.Profile.diamonds>=30);
        }
        private void SweepStage(int index){if(Meta.Profile.sweepsToday<3)RewardAct(()=>Meta.SweepReward(index));else RequestAd("sweep",true,(tx,v)=>RewardAct(()=>Meta.SweepReward(index,tx,v)));}
        private void ShowChallenge()
        {
            var p=Meta.Profile;var panel=ui.Modal("LegionChallenge");ui.Text(panel,"每日限时挑战",.08f,.82f,.84f,.09f,48);
            ui.Text(panel,"边境突围\n通关：50钻石 + 金币、随机碎片及盲盒\n消耗15体力，每日仅1次入场机会。\n失败或退出也会使用次数。\n通关第2关后开放。",.08f,.46f,.84f,.29f,32,LegionUi.Muted);
            ui.Button(panel,p.challengeDay==p.dayStamp?"今日次数已用完":"开始挑战",.08f,.32f,.84f,.08f,()=>Enter(2,true),p.challengeDay!=p.dayStamp&&(p.stageStars[1]&1)!=0);
            ui.Button(panel,"排行榜",.08f,.21f,.84f,.08f,ShowLeaderboard);ui.Button(panel,"返回",.08f,.10f,.84f,.08f,()=>ClosePanel(panel));
        }
        private void ShowLeaderboard()
        {
            var panel=ui.Modal("LegionLeaderboard");ui.Text(panel,"挑战排行榜",.08f,.80f,.84f,.10f,48);var p=Meta.Profile;
            ui.Text(panel,"本机挑战记录\n"+(p.bestChallengeTime>0?"最佳通关 "+TimeSpan.FromSeconds(p.bestChallengeTime).ToString(@"mm\:ss")+" · "+p.bestChallengeDay:"暂无挑战通关记录")+"\n\n联网排名服务尚未接入，不生成虚拟对手。",.08f,.40f,.84f,.32f,32,LegionUi.Muted);ui.Button(panel,"返回",.08f,.20f,.84f,.09f,()=>ClosePanel(panel));
        }
        private void ClosePanel(RectTransform panel){GameBootstrap.Instance.UI.Unregister(panel.GetComponent<UiPanel>());panel.gameObject.SetActive(false);Destroy(panel.gameObject);}
    }
}
