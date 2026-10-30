using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private Image TaskArt(Transform parent,string name,float x,float y,float w,float h,bool outline=true)
        {
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,name,x,y,w,h).gameObject);var sprites=Resources.LoadAll<Sprite>("Art/Ui44/"+name);image.sprite=sprites.Length>0?sprites[0]:null;image.preserveAspect=true;image.raycastTarget=false;if(outline)LegionUiAssets.Style(image);return image;
        }
        private TMP_Text TaskInk(Transform parent,string value,float x,float y,float w,float h,int size)
        {var text=ui.Text(parent,value,x,y,w,h,size);text.color=Color.black;text.fontSharedMaterial=ui.Font.material;return text;}
        private void TaskRibbon(Transform parent,string title,float x,float y,float w,float h,int size)
        {TaskArt(parent,"TaskRibbon",x,y+h*.20f,w,h*.60f,false).preserveAspect=false;ui.Text(parent,title,x+.025f,y,w-.04f,h,size);}
        private float taskScrollPosition=1;
        private void DrawTasks()
        {
            var content=ui.Scroll(body,0,0,1,1,Mathf.Max(2200,body.rect.height*1.22f));
            var scroll=content.parent.GetComponent<ScrollRect>();scroll.scrollSensitivity=35;
            TaskRibbon(content,"每日任务",0,.917f,.55f,.090f,112);
            var reset=ui.Box(content,"DailyReset",.65f,.936f,.35f,.053f,LegionUi.Panel);Picture(reset,"Clock",-.04f,-.13f,.22f,1.26f);dailyResetText=ui.Text(reset,"",.20f,.03f,.78f,.94f,33,Color.white,TextAlignmentOptions.Center);dailyResetText.enableWordWrapping=false;dailyResetText.fontSizeMin=20;RefreshWallet();
            var challenge=ui.Box(content,"DailyChallenge",0,.750f,1,.160f,LegionUi.Panel);UiSceneComponent.Get<RectMask2D>(challenge.gameObject);TaskArt(challenge,"TaskChallenge",.004f,.02f,.992f,.96f,false).preserveAspect=false;
            ui.Text(challenge,"每日限时挑战",.40f,.55f,.39f,.40f,64);
            var rank=PaintedButton(challenge,"排行榜",.80f,.67f,.18f,.27f,ShowLeaderboard,true,"ButtonBlue",30);rank.name="LeaderboardEntry";var trophy=(RectTransform)rank.transform.Find("Art-Trophy");trophy.anchorMin=new Vector2(.025f,.08f);trophy.anchorMax=new Vector2(.265f,.92f);foreach(var label in rank.GetComponentsInChildren<TMP_Text>()){label.rectTransform.anchorMin=new Vector2(.28f,.04f);label.rectTransform.anchorMax=new Vector2(.98f,.96f);}
            var rewards=ui.Box(challenge,"ChallengeRewards",.40f,.12f,.35f,.33f,new Color(.49f,.29f,.12f));Picture(rewards,"Coins",.015f,.06f,.20f,.88f);ui.Text(rewards,Data.stages[2].coins.ToString(),.22f,.05f,.26f,.90f,44,LegionUi.Amber,TextAlignmentOptions.Center);Picture(rewards,"Diamonds",.51f,.06f,.18f,.88f);ui.Text(rewards,"50",.71f,.05f,.27f,.90f,44,Color.white,TextAlignmentOptions.Center);
            PaintedButton(challenge,"挑战",.78f,.10f,.20f,.43f,ShowChallenge,true,"ButtonGold",53);
            TaskRibbon(content,"今日目标",0,.687f,.45f,.055f,68);
            var p=Meta.Profile;string[] titles={"分享游戏","完成作战","通关关卡","完成升级","观看广告"};string[] icons={"Share","Unit","Expedition","Enhancement","Video"};
            for(int i=0;i<5;i++)
            {
                int n=i;var row=ui.Box(content,"DailyTask"+i,0,.610f-i*.076f,1,.070f,LegionUi.Paper);row.GetComponent<Image>().color=new Color(.93f,.84f,.76f);
                var tile=ui.Box(row,"TaskIcon",.018f,.10f,.14f,.80f,new Color(.47f,.33f,.24f));
                if(i==1)ui.Portrait(tile,"Art/FieldScifi02/U01_ShieldGuard",-.05f,-.20f,1.10f,1.40f);else Picture(tile,icons[i],.08f,.08f,.84f,.84f);
                TaskInk(row,titles[i],.19f,.48f,.27f,.49f,44);
                Picture(row,"Coins",.19f,.06f,.055f,.36f);TaskInk(row,ProgressionRules.TaskCoins[i].ToString(),.25f,.04f,.08f,.40f,36);
                Picture(row,"Star",.34f,.06f,.055f,.36f);TaskInk(row,"+20",.40f,.04f,.075f,.40f,36);
                var progress=ui.Box(row,"TaskTrack",.48f,.31f,.27f,.38f,LegionUi.Ink);progress.GetComponent<Image>().color=new Color(.34f,.34f,.34f);
                float value=Mathf.Clamp01(p.dailyProgress[i]/(float)ProgressionRules.TaskTargets[i]);ui.Fill(progress,"Fill",0,0,1,1,value,value>=1?new Color(.43f,.82f,.15f):new Color(.15f,.66f,.86f));ui.Text(progress,p.dailyProgress[i]+"/"+ProgressionRules.TaskTargets[i],.02f,-.03f,.96f,1.06f,37,Color.white,TextAlignmentOptions.Center);
                bool done=p.dailyProgress[i]>=ProgressionRules.TaskTargets[i],claimed=p.dailyClaimed[i],enabled=!claimed&&(i!=4||done||GameBootstrap.Instance.Platform.RewardedAdsAvailable);
                var action=PaintedButton(row,claimed?"已领取":done?"领取":i==4?"观看":"前往",.78f,.11f,.20f,.78f,()=>TaskAction(n),enabled,done||i==4?"ButtonGreen":"ButtonGold",42);action.name="TaskAction"+i;
            }
            ActivityStrip(content,false,.154f);ActivityStrip(content,true,.004f);
            Canvas.ForceUpdateCanvases();scroll.verticalNormalizedPosition=taskScrollPosition;
        }
        private void ActivityStrip(Transform content,bool weekly,float y)
        {
            var p=Meta.Profile;int activity=weekly?p.weeklyActivity:p.dailyActivity,mask=weekly?p.weeklyChestMask:p.dailyChestMask;var thresholds=weekly?ProgressionRules.WeeklyThresholds:ProgressionRules.DailyThresholds;
            var row=ui.Box(content,weekly?"WeeklyActivity":"DailyActivity",0,y,1,.140f,new Color(.40f,.28f,.21f));
            var activityTitle=ui.Text(row,weekly?"每周活跃":"每日活跃",.025f,.64f,.32f,.36f,56);var activityValue=ui.Text(row,activity.ToString(),.32f,.55f,.25f,.45f,80,LegionUi.Amber);
            var track=ui.Box(row,"ActivityTrack",.045f,.23f,.815f,.08f,LegionUi.Ink);track.GetComponent<Image>().color=new Color(.25f,.25f,.25f);
            float end=.045f;if(activity<=thresholds[0])end=Mathf.Lerp(.045f,.14f,Mathf.Clamp01(activity/(float)thresholds[0]));else{end=.86f;for(int i=1;i<4;i++)if(activity<thresholds[i]){end=.14f+(i-1)*.24f+.24f*(activity-thresholds[i-1])/(thresholds[i]-thresholds[i-1]);break;}}
            ui.Fill(track,"Fill",0,0,1,1,Mathf.Clamp01((end-.045f)/.815f),LegionUi.Amber);
            for(int i=0;i<4;i++)
            {
                int n=i;bool claimed=(mask&(1<<i))!=0,ready=activity>=thresholds[i]&&!claimed;
                var r=ui.Box(row,"Milestone"+i,.035f+i*.24f,.005f,.21f,.69f,Color.clear);var b=UiSceneComponent.Get<Button>(r.gameObject);b.targetGraphic=r.GetComponent<Image>();b.interactable=ready;var colors=b.colors;colors.disabledColor=Color.white;b.colors=colors;b.onClick.AddListener(()=>RewardAct(()=>Meta.ClaimActivityChest(weekly,n)));
                if(ready){var halo=TaskArt(r,"ChestGlow",-.14f,.15f,1.28f,1.03f,false);UiSceneComponent.Get<LegionChestGlow>(halo.gameObject).Configure(halo);}
                TaskArt(r,"ActivityChest",.15f,.37f,.70f,.60f);
                if(claimed)Picture(r,"Check",.50f,.32f,.42f,.45f);else if(!ready)Picture(r,"Lock",.38f,.35f,.30f,.41f);
                var dot=ui.Box(r,"ActivityDot",.40f,.25f,.20f,.18f,Color.white);LegionUiSkin.Apply(dot.GetComponent<Image>(),"SliderHandle",activity>=thresholds[i]?LegionUi.Amber:new Color(.36f,.38f,.42f));dot.GetComponent<Image>().type=Image.Type.Simple;dot.GetComponent<Image>().preserveAspect=true;dot.GetComponent<Image>().raycastTarget=false;
                ui.Text(r,thresholds[i].ToString(),0,-.075f,1,.36f,39,Color.white,TextAlignmentOptions.Center);
            }
            activityTitle.transform.SetAsLastSibling();activityValue.transform.SetAsLastSibling();
        }
    }
}
