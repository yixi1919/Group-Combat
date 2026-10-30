using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private Image ResearchArt(Transform parent,string name,float x,float y,float w,float h)
        {
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,name,x,y,w,h).gameObject);var sprites=Resources.LoadAll<Sprite>("Art/Ui50/"+name);
            image.sprite=sprites.Length>0?sprites[0]:null;image.preserveAspect=true;image.raycastTarget=false;return image;
        }
        private void ResearchSurface(Transform parent)
        {var image=SupplyArt(parent,"DisplayWell",.004f,.025f,.992f,.95f,new Color(.72f,.64f,.82f),true);image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=5;}
        private void DrawResearch()
        {
            var p=Meta.Profile;
            ui.Text(body,"研发",.015f,.895f,.40f,.115f,128);
            var rule=ui.Box(body,"ResearchHeadingRule",.31f,.944f,.52f,.003f,new Color(.35f,.30f,.39f));var ruleImage=rule.GetComponent<Image>();ruleImage.sprite=null;ruleImage.type=Image.Type.Simple;ruleImage.color=new Color(.35f,.30f,.39f);ruleImage.raycastTarget=false;
            var hero=PaintedButton(body,"",0,.674f,1,.224f,ShowUnits,true,"ButtonBlue");hero.name="UnitResearchEntry";
            Art45(hero.transform,"ResearchHero",.005f,.025f,.99f,.95f).preserveAspect=false;
            ui.Text(hero.transform,"单位研究",.035f,.55f,.51f,.43f,120);ui.Text(hero.transform,"升级 · 升星",.045f,.37f,.43f,.16f,52);
            PaintedButton(hero.transform,"进入  ›",.04f,.075f,.33f,.26f,ShowUnits,true,"ButtonGold",68).name="UnitResearchButton";
            ResearchEntry("强化研究","Enhancement",0,ShowEnhancements);ResearchEntry("指令研究","Command",.515f,ShowCommands);
            ResearchUpgrade("武器升级","Lv."+p.technology+" · 全军攻击 <color=#FFD633>+"+p.technology+"%</color>",p.technology>=10?"已满级":Meta.TechnologyCost.ToString(),"WeaponUpgrade",.435f,()=>Act(Meta.UpgradeTechnology),p.technology<10&&p.coins>=Meta.TechnologyCost);
            ResearchUpgrade("防具升级","Lv."+p.armorTechnology+" · 全军防御 <color=#FFD633>+"+(p.armorTechnology*2)+"</color>",p.armorTechnology>=100?"已满级":Meta.ArmorCost.ToString(),"Defense",.334f,()=>Act(Meta.UpgradeArmor),p.armorTechnology<100&&p.coins>=Meta.ArmorCost);
            ResearchUpgrade("扩增初始单位",p.initialUnitBonus+"/5 · 开局增援",p.initialUnitBonus>=5?"已完成":Meta.InitialUnitCost.ToString(),"Reinforcements",.233f,()=>Act(Meta.UpgradeInitialUnits),p.initialUnitBonus<5&&p.coins>=Meta.InitialUnitCost);
            int factor=p.commandSlots-2;
            ResearchUpgrade("扩增指令卡槽",p.commandSlots+"/8",p.commandSlots>=8?"已完成":(300*factor)+"金 "+(20*factor)+"钻","CommandSlots",.132f,()=>Act(Meta.UpgradeCommandSlots),p.commandSlots<8);
            var codex=PaintedButton(body,"",0,.004f,1,.115f,ShowCodex,true,"ButtonBlue");codex.name="CodexEntry";ResearchSurface(codex.transform);
            var book=ui.Box(codex.transform,"CodexBookFrame",.50f,.03f,.43f,.94f);UiSceneComponent.Get<RectMask2D>(book.gameObject);ResearchArt(book,"CodexBook",-.02f,-.16f,1.04f,1.35f);
            ui.Text(codex.transform,"图鉴",.04f,.34f,.44f,.62f,100);ui.Text(codex.transform,"查看已解锁的敌人与单位",.04f,.08f,.55f,.26f,36);ui.Text(codex.transform,"›",.94f,.16f,.05f,.68f,60);
            ApplyResearchTypography();
        }
        private void ResearchEntry(string title,string icon,float x,UnityAction action)
        {
            var button=PaintedButton(body,"",x,.538f,.485f,.125f,action,true,icon=="Command"?"ButtonGold":"ButtonGreen");button.name=title;
            ui.Text(button.transform,title,.05f,.48f,.90f,.48f,76);Picture(button.transform,icon,.55f,.03f,.38f,.84f);ui.Text(button.transform,"›",.92f,.20f,.06f,.40f,50);
        }
        private void ResearchUpgrade(string title,string value,string cost,string icon,float y,UnityAction action,bool enabled)
        {
            var row=ui.Box(body,title,0,y,1,.085f,LegionUi.Panel);ResearchSurface(row);
            if(icon=="Defense")Picture(row,icon,.035f,.04f,.20f,.92f);else ResearchArt(row,icon,.025f,.04f,.22f,.92f);
            bool dual=cost.Contains("钻");
            ui.Text(row,title,.27f,.43f,dual?.36f:.42f,.55f,dual?47:56);ui.Text(row,value,.27f,.025f,dual?.35f:.42f,.38f,38);
            var button=PaintedButton(row,dual?"":cost,dual?.64f:.70f,.14f,dual?.345f:.285f,.72f,action,enabled,"ButtonGold",50);
            if(dual)
            {
                int factor=Meta.Profile.commandSlots-2;Picture(button.transform,"Coins",.025f,.19f,.18f,.62f);ui.Text(button.transform,(300*factor).ToString(),.20f,.07f,.33f,.86f,44,Color.white,TextAlignmentOptions.Center);
                Picture(button.transform,"Diamonds",.54f,.19f,.18f,.62f);ui.Text(button.transform,(20*factor).ToString(),.73f,.07f,.25f,.86f,44,Color.white,TextAlignmentOptions.Center);
            }
            else if(!cost.Contains("已"))
            {
                Picture(button.transform,"Coins",.04f,.19f,.23f,.62f);
                foreach(var text in button.GetComponentsInChildren<TMP_Text>()){text.rectTransform.anchorMin=new Vector2(.29f,.04f);text.rectTransform.anchorMax=new Vector2(.97f,.96f);}
            }
        }
    }
}
