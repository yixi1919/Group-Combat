using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private void BuildShell()
        {
            ui.Theme=tab;ui.Box(ui.Root,"Background",0,0,1,1,LegionUi.Ink);
            coinValue=WalletCounter("Coins",0);diamondValue=WalletCounter("Diamonds",1);ticketValue=WalletCounter("AdTicket",2);
            body=ui.Box(ui.Root,"Content",.03f,.145f,.94f,.775f);
            notice=ui.Text(ui.Root,"",.03f,.002f,.94f,.017f,26,LegionUi.Amber,TextAlignmentOptions.Center);
            string[] labels={"任务","出征","研发","补给"};var icons=new[]{LegionUiIcon.Kind.Task,LegionUiIcon.Kind.Expedition,LegionUiIcon.Kind.Research,LegionUiIcon.Kind.Supply};
            for(int i=0;i<4;i++){int n=i;navigation[i]=ui.Navigation(labels[i],icons[i],i,()=>{tab=n;Draw();});}
            Canvas.ForceUpdateCanvases();
        }
        private TMP_Text WalletCounter(string icon,int index)
        {
            var r=ui.Box(ui.Root,"Wallet"+icon,.035f+index*.32f,.945f,.29f,.043f,LegionUi.Ink);
            Picture(r,icon,.025f,.04f,.23f,.92f);
            return ui.Text(r,"0",.28f,.02f,.68f,.96f,41,Color.white,TextAlignmentOptions.Center);
        }
        private Image Picture(Transform parent,string icon,float x,float y,float w,float h)
        {
            var r=ui.Box(parent,"Art-"+icon,x,y,w,h);var image=UiSceneComponent.Get<Image>(r.gameObject);image.sprite=LegionUiAssets.Load(icon);LegionUiAssets.Style(image);return image;
        }
        private Button PaintedButton(Transform parent,string name,float x,float y,float w,float h,UnityAction action,bool enabled=true,string skin="ButtonGold",int size=32)
        {
            var button=ui.Button(parent,name,x,y,w,h,action,enabled,size);LegionUiSkin.Apply(button.image,enabled?skin:"ButtonDisabled",skin=="ButtonBlue"&&enabled?LegionUiSkin.PanelColor(ui.Theme):Color.white);return button;
        }
        private void SquadArt(Transform parent,float x,float y,float w,float h)
        {
            var frame=ui.Box(parent,"SquadArt",x,y,w,h);UiSceneComponent.Get<RectMask2D>(frame.gameObject);
            ui.Portrait(frame,"Art/FieldScifi02/U02_Rifleman",-.11f,-.18f,.53f,1.5f);
            ui.Portrait(frame,"Art/FieldScifi02/U01_ShieldGuard",.19f,-.18f,.55f,1.5f);
            ui.Portrait(frame,"Art/FieldScifi02/U05_Medic",.56f,-.18f,.52f,1.5f);
        }
        private void TaskAction(int index)
        {
            var p=Meta.Profile;
            if(p.dailyProgress[index]>=ProgressionRules.TaskTargets[index]){RewardAct(()=>Meta.SubmitTask(index));return;}
            if(index==0){Act(Meta.ShareGame);return;}
            if(index==4){RequestAd("daily-task",false,(tx,v)=>Act(()=>Meta.ClaimAd(tx,20,0)));return;}
            tab=index==3?2:1;Draw();
        }
        private Image Art45(Transform parent,string name,float x,float y,float w,float h)
        {var image=UiSceneComponent.Get<Image>(ui.Box(parent,name,x,y,w,h).gameObject);var sprites=Resources.LoadAll<Sprite>("Art/Ui45/"+name);image.sprite=sprites.Length>0?sprites[0]:null;image.preserveAspect=true;image.raycastTarget=false;return image;}
    }
}
