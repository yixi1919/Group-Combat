using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private static Material expeditionGray;
        private static void Grayscale(Image image)
        {if(expeditionGray==null)expeditionGray=new Material(Resources.Load<Shader>("Art/Ui41/Grayscale")){name="UI41 grayscale",hideFlags=HideFlags.HideAndDontSave};image.material=expeditionGray;}
        private void ConfigureExpeditionShell()
        {
            if(ui.SceneBound)return;
            bool expedition=true;
            body.anchorMin=new Vector2(.03f,expedition?.12f:.145f);body.anchorMax=new Vector2(.97f,expedition?.93f:.92f);
            string[] counters={"Coins","Diamonds","AdTicket"};
            foreach(string counter in counters)
            {
                var wallet=ui.Root.Find("Wallet"+counter);var icon=(RectTransform)wallet.Find("Art-"+counter);
                icon.anchorMin=new Vector2(expedition?-.025f:.025f,expedition?-.13f:.04f);icon.anchorMax=icon.anchorMin+new Vector2(expedition?.35f:.23f,expedition?1.26f:.92f);
                var text=wallet.GetComponentInChildren<TMP_Text>();text.font=ui.Font;text.fontStyle=FontStyles.Bold;LegionUiSkin.Outline(text);text.fontSizeMax=expedition?54:41;text.fontSizeMin=expedition?43:32.8f;
            }
            foreach(var button in navigation)
            {
                var rect=(RectTransform)button.transform;rect.anchorMin=new Vector2(rect.anchorMin.x,expedition?0:.02f);rect.anchorMax=new Vector2(rect.anchorMax.x,.115f);
                foreach(var label in button.GetComponentsInChildren<TMP_Text>()){label.font=ui.Font;label.fontStyle=FontStyles.Bold;LegionUiSkin.Outline(label);label.fontSizeMax=expedition?44:38;label.fontSizeMin=expedition?35:30.4f;}
            }
        }
        private Image ExpeditionArt(Transform parent,string name,float x,float y,float w,float h,Color? tint=null)
        {
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,name,x,y,w,h).gameObject);var sprites=Resources.LoadAll<Sprite>("Art/Ui41/"+name);image.sprite=sprites.Length>0?sprites[0]:null;LegionUiAssets.Style(image);image.color=tint??Color.white;return image;
        }
        private void DrawExpedition()
        {
            var p=Meta.Profile;int frontier=0;for(int i=1;i<ProgressionRules.StageCount;i++)if(p.IsStageUnlocked(i))frontier=i;
            ui.Text(body,"出征",0,.895f,.58f,.105f,128);
            var stamina=ui.Box(body,"StaminaBlock",.66f,.900f,.34f,.090f,LegionUi.Panel);Picture(stamina,"Stamina",.015f,.18f,.22f,.76f);
            staminaValue=ui.Text(stamina,"",.25f,.40f,.56f,.55f,44);staminaCountdown=ui.Text(stamina,"",.25f,.04f,.72f,.37f,30,Color.white);
            PaintedButton(stamina,"+",.82f,.43f,.16f,.49f,ShowRefill,true,"ButtonGreen",44);RefreshWallet();
            var chapterRow=ui.Box(body,"ChapterSelector",0,.825f,1,.065f,LegionUi.Panel);
            var left=PaintedButton(chapterRow,"",.012f,.10f,.10f,.80f,()=>{chapter=(chapter+9)%10;Draw();});ExpeditionArt(left.transform,"ChapterArrow",.23f,.18f,.54f,.64f).rectTransform.localScale=new Vector3(-1,1,1);
            ui.Text(chapterRow,"第"+(chapter+1)+"章 · "+ProgressionRules.ChapterNames[chapter],.13f,.04f,.74f,.92f,53,Color.white,TextAlignmentOptions.Center);
            var right=PaintedButton(chapterRow,"",.888f,.10f,.10f,.80f,()=>{chapter=(chapter+1)%10;Draw();});ExpeditionArt(right.transform,"ChapterArrow",.23f,.18f,.54f,.64f);
            var hero=ui.Box(body,"ChapterPreview",0,.665f,1,.15f,LegionUi.Paper);UiSceneComponent.Get<RectMask2D>(hero.gameObject);
            var terrain=UiSceneComponent.Get<Image>(ui.Box(hero,"Terrain",.006f,.02f,.988f,.96f).gameObject);terrain.sprite=chapter==0?Resources.Load<Sprite>("Art/Ui41/ExpeditionBanner"):Resources.Load<Sprite>(LegionBiome.GroundKey(chapter*8));terrain.raycastTarget=false;
            ui.Portrait(hero,"Art/FieldScifi02/U02_Rifleman",.20f,-.28f,.22f,1.30f);
            ui.Portrait(hero,"Art/FieldScifi02/U01_ShieldGuard",.36f,-.15f,.32f,1.30f);
            ui.Portrait(hero,"Art/FieldScifi02/U05_Medic",.66f,-.28f,.22f,1.30f);
            // Eight equal rows fill the available area on every screen; no scroll container.
            var list=ui.Box(body,"StageList",0,.004f,1,.655f);
            const float gap=.006f,padding=.006f,height=1;
            const float rowHeight=(1-2*padding-7*gap)/8;
            for(int i=0;i<8;i++)
            {
                float y=1-(padding+rowHeight+i*(rowHeight+gap))/height;
                int index=chapter*8+i,stars=p.stageStars[index];bool unlocked=p.IsStageUnlocked(index),cleared=p.IsStageCleared(index),current=index==frontier&&!cleared;
                if(current)ui.Box(list,"CurrentStageHighlight",0,y-.003f/height,1,(rowHeight+.006f)/height,LegionUi.Amber);
                var row=ui.Box(list,"StageRow"+index,.004f,y,.992f,rowHeight/height,unlocked?new Color(.25f,.30f,.20f):new Color(.21f,.23f,.23f));
                if(current){var outline=row.GetComponent<Outline>();outline.effectColor=LegionUi.Amber;outline.effectDistance=new Vector2(5,-5);}
                var enter=PaintedButton(row,"",.005f,.04f,.49f,.92f,()=>ConfirmStage(index),unlocked,"ButtonBlue");enter.name="StageEnter"+index;enter.image.color=Color.clear;
                var badge=ExpeditionArt(enter.transform,"StageBadge",.005f,.04f,.21f,.92f,!unlocked?new Color(.75f,.75f,.75f):cleared?Color.white:new Color(.83f,.64f,.42f));if(!unlocked)Grayscale(badge);
                ui.Text(enter.transform,(i+1).ToString("00"),.01f,.14f,.20f,.72f,51,Color.white,TextAlignmentOptions.Center);
                string title=System.Text.RegularExpressions.Regex.Replace(Data.stages[index].displayName,@"\s*\d+$","");
                var name=ui.Text(enter.transform,title+(cleared?" <size=65%><color=#FFD633>已通关</color></size>":""),.25f,.34f,.75f,.66f,50);name.enableWordWrapping=false;
                int earned=((stars&1)!=0?1:0)+((stars&2)!=0?1:0)+((stars&4)!=0?1:0);
                for(int star=0;star<3;star++){var icon=Picture(enter.transform,"Star",.25f+star*.125f,.055f,.115f,.39f);icon.name="StageStar"+star;if(star>=earned){icon.color=new Color(.48f,.48f,.48f);Grayscale(icon);}}
                StageChestIcon(index,row);
                bool canSweep=cleared&&p.sweepsToday<10&&p.stamina>=ProgressionRules.SweepCost;
                var sweep=PaintedButton(row,"扫荡",.835f,.13f,.152f,.74f,()=>SweepStage(index),canSweep,"ButtonBlue",44);sweep.name="StageSweep"+index;
                if(canSweep)LegionUiSkin.Apply(sweep.image,"ButtonBlue",new Color(.12f,.40f,.47f));
                var broom=sweep.transform.Find("Art-Sweep");if(broom!=null)broom.gameObject.SetActive(false);
                foreach(var text in sweep.GetComponentsInChildren<TMP_Text>()){text.color=Color.white;text.rectTransform.anchorMin=new Vector2(.04f,.055f);text.rectTransform.anchorMax=new Vector2(.96f,.945f);}
            }

        }
        private void StageChestIcon(int index,Transform parent)
        {
            var p=Meta.Profile;bool unlocked=p.IsStageUnlocked(index);int state=p.ChestClaimed(index)?2:p.IsStageCleared(index)?1:0;
            var r=ui.Box(parent,"StageChest"+index,.505f,.06f,.31f,.88f,unlocked?new Color(.52f,.59f,.41f):new Color(.38f,.41f,.42f));var b=UiSceneComponent.Get<Button>(r.gameObject);b.targetGraphic=r.GetComponent<Image>();b.interactable=state==1;b.onClick.AddListener(()=>RewardAct(()=>Meta.ClaimStageChest(index)));var colors=b.colors;colors.disabledColor=Color.white;b.colors=colors;
            Picture(r,state==1?"ChestReady":state==2?"ChestOpen":"ChestClosed",.015f,.04f,.43f,.92f).color=unlocked?Color.white:new Color(.58f,.62f,.69f);
            if(state==1)PaintedButton(r,"领取",.48f,.10f,.50f,.80f,()=>RewardAct(()=>Meta.ClaimStageChest(index)),true,"ButtonGreen",44);
            else ui.Text(r,state==2?"已开启":unlocked?"普通宝箱":"未解锁",.45f,.06f,.54f,.88f,40,Color.white,TextAlignmentOptions.Center).enableWordWrapping=false;
        }
    }
}
