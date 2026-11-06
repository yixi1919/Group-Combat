using System;
using TMPro;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController:MonoBehaviour
    {
        public TMP_FontAsset font;
        private LegionUi ui;private RectTransform body;private TMP_Text notice,staminaCountdown,staminaValue,coinValue,diamondValue,ticketValue,dailyResetText;private RectTransform staminaFill;private int tab=1,chapter,renderedTab=-1;private float nextRefresh;
        private LegionMetaService Meta=>GameBootstrap.Instance.LegionMeta;
        private LegionGameConfig Data=>GameBootstrap.Instance.LegionConfig.Data;
        private readonly UnityEngine.UI.Button[] navigation=new UnityEngine.UI.Button[4];
        private void Start()
        {
            if(GameBootstrap.Instance==null){UnityEngine.SceneManagement.SceneManager.LoadScene("Bootstrap");return;}
            ui=new LegionUi(transform,font);BuildShell();
            Meta.Changed+=Draw;Meta.RefreshDay(DateTime.UtcNow);Draw();notice.text=Meta.RecoveryNotice;
            GameBootstrap.Instance.Audio.PlayMusicClip(GameBootstrap.Instance.Assets.Load<AudioClip>("Legion/Audio/Ambience"));
        }
        private void Update(){if(ui==null||Time.unscaledTime<nextRefresh)return;nextRefresh=Time.unscaledTime+1;string old=Meta.Profile.dayStamp;Meta.RefreshDay(DateTime.UtcNow);RefreshWallet();if(old!=Meta.Profile.dayStamp)Draw();}
        private void OnDestroy(){if(GameBootstrap.Instance!=null&&Meta!=null)Meta.Changed-=Draw;}
        private void RefreshWallet()
        {
            var p=Meta.Profile;
            if(staminaCountdown!=null)staminaCountdown.text=p.stamina<100?"下一点 "+TimeSpan.FromSeconds(ProgressionRules.RegenRemaining(p)).ToString(@"mm\:ss"):"体力已满";
            if(staminaValue!=null)staminaValue.text=p.stamina+" / 100";
            if(staminaFill!=null)staminaFill.anchorMax=new Vector2(Mathf.Clamp01(p.stamina/100f),1);
            if(shopCountdown!=null)shopCountdown.text=TimeSpan.FromTicks(Math.Max(0,(p.shopHour+1)*TimeSpan.TicksPerHour-DateTime.UtcNow.Ticks)).ToString(@"mm\:ss");
            if(coinValue!=null)coinValue.text=p.coins.ToString();
            if(diamondValue!=null)diamondValue.text=p.diamonds.ToString();
            if(ticketValue!=null)ticketValue.text=p.adTickets.ToString();
            if(dailyResetText!=null)dailyResetText.text=(DateTime.UtcNow.Date.AddDays(1)-DateTime.UtcNow).ToString(@"hh\:mm\:ss")+" 后重置";
        }
        public void EnterStage(int index,uint seed=0){Enter(index,false,seed);}
        private void Enter(int index,bool challenge,uint seed=0)
        {
            if(!Meta.TryBeginRun(index,challenge,seed)){notice.text=Meta.LastMessage;return;}
            if(!GameBootstrap.Instance.Levels.Enter("chapter-"+(index/8+1),Data.stages[index].id)){Meta.CancelAdmission();notice.text="战场未能载入，体力已返还";}
        }
        private void Act(Func<bool> action){Meta.ClearMessage();bool result=action();LegionSfx.Play(result?Sfx.Upgrade:Sfx.Denied,.4f);notice.text=string.IsNullOrEmpty(Meta.LastMessage)?(result?"已完成":"条件尚未满足"):Meta.LastMessage;}
        private void Draw()
        {
            if(ui==null)return;
            ui.ResetCapture();
            staminaCountdown=staminaValue=dailyResetText=shopCountdown=null;staminaFill=null;
            var oldScroll=body.GetComponentInChildren<UnityEngine.UI.ScrollRect>();if(oldScroll!=null){if(renderedTab==0)taskScrollPosition=oldScroll.verticalNormalizedPosition;else if(renderedTab==3)supplyScrollPosition=oldScroll.verticalNormalizedPosition;}
            if(ui.SceneBound)ui.BeginPage(new[]{"Tasks","Expedition","Research","Supply"}[tab],body);else for(int i=body.childCount-1;i>=0;i--){var child=body.GetChild(i).gameObject;child.SetActive(false);if(Application.isPlaying)Destroy(child);else DestroyImmediate(child);}
            ui.Theme=tab;ConfigureExpeditionShell();LegionUiSkin.Apply(ui.Root.Find("Background").GetComponent<UnityEngine.UI.Image>(),LegionUiSkin.BackgroundName(tab));
            RefreshWallet();for(int i=0;i<navigation.Length;i++)ui.SelectNavigation(navigation[i],i==tab);
            if(tab==0)DrawTasks();else if(tab==1)DrawExpedition();else if(tab==2)DrawResearch();else DrawSupply();renderedTab=tab;ui.Flush();
        }
        private void RewardAct(Func<bool> action){Meta.ClearReward();Act(action);if(Meta.LastReward!=null&&Meta.LastReward.entries.Count>0)LegionRewardPanel.Show(ui,Meta.LastReward);}
        private void ConfirmStage(int index)
        {
            RectTransform panel;var overlay=ui.Popup("LegionStageConfirm",out panel);ui.Text(panel,Data.stages[index].displayName,.08f,.73f,.84f,.10f,48);ui.Text(panel,"建议主力 Lv."+CampaignProgression.RecommendedLevel(index)+" / 防具Lv."+CampaignProgression.RecommendedArmor(index)+"\n10体力 · 胜利 "+Data.stages[index].coins+"金币、碎片、盲盒"+(Meta.Profile.IsStageCleared(index)?"\n重刷额外 "+CampaignProgression.ReplayDiamonds(index)+"钻石":"\n首通宝箱另领金币与30钻石"),.08f,.47f,.84f,.20f,32);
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
            ui.Button(panel,p.challengeDay==p.dayStamp?"今日次数已用完":"开始挑战",.08f,.32f,.84f,.08f,()=>Enter(2,true),p.challengeDay!=p.dayStamp&&p.IsStageCleared(1));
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

