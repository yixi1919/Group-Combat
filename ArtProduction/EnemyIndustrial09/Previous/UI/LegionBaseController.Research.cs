using TMPro;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private void ShowUnits()
        {
            var panel=ui.Modal("LegionUnitResearch");ui.Text(panel,"单位研究",.06f,.89f,.88f,.07f,48);
            ui.Text(panel,"升级提高属性，升星消耗该兵种碎片。",.06f,.80f,.88f,.06f,27,LegionUi.Muted);
            RebuildUnits(panel);
            var p=Meta.Profile;ui.Button(panel,p.RelicUnlocked?(p.relicEquipped?"卸下轻量化核心":"装备核心 +8%移速 / -5%生命"):"遗物 · 通关第一章第8关解锁",.06f,.13f,.88f,.065f,()=>{Meta.ToggleRelic();ClosePanel(panel);ShowUnits();},p.RelicUnlocked,25);
            ui.Button(panel,"返回",.06f,.04f,.88f,.07f,()=>ClosePanel(panel));
        }
        private void RebuildUnits(RectTransform panel)
        {
            float position=1;var old=panel.Find("Scroll");if(old!=null){position=old.GetComponent<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition;old.gameObject.SetActive(false);Destroy(old.gameObject);}
            var p=Meta.Profile;int total=p.IsStageUnlocked(8)?7:6;
            var content=ui.Scroll(panel,.06f,.23f,.88f,.54f,total*240);
            for(int i=0;i<total;i++)
            {
                int n=i,lv=p.levels[i],star=p.stars[i];var d=GameBootstrap.Instance.LegionConfig.Unit("U0"+(i+1));
                var row=ui.Box(content,d.id,0,1-(i+1)/(float)total,1,.94f/total,LegionUi.Panel);
                ui.Portrait(row,d.PortraitKey,.02f,.15f,.18f,.70f);
                ui.Text(row,d.displayName+" Lv."+lv+" "+star+"星\n生命 "+(d.hp*CombatMath.HealthGrowth(lv,star,0)).ToString("0")+" 火力 "+(d.attack*CombatMath.AttackGrowth(lv,star,p.technology*.01f,0)*StatResolver.BladeGrowth(d.kind,lv)).ToString("0.#")+"\n碎片 "+(p.fragmentTenths[i]/10f).ToString("0.#"),.22f,.08f,.46f,.84f,25);
                int price=lv<ProgressionRules.UnitMaxLevel(i)?Data.levelCosts[lv-1]:0;
                ui.Button(row,lv<ProgressionRules.UnitMaxLevel(i)?"升级\n"+price+"金":"已满级",.70f,.53f,.28f,.41f,()=>{Meta.UpgradeUnit(n);RebuildUnits(panel);},lv<ProgressionRules.UnitMaxLevel(i)&&p.coins>=price,24);
                ui.Button(row,star<5?"升星 "+Data.starFragments[star]+"片\n"+Data.starCoins[star]+"金":"五星",.70f,.06f,.28f,.41f,()=>{Meta.UpgradeStar(n);RebuildUnits(panel);},star<5&&p.coins>=Data.starCoins[star]&&p.fragmentTenths[i]>=Data.starFragments[star]*10,24);
            }
            Canvas.ForceUpdateCanvases();content.parent.GetComponent<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition=position;
        }
        private void DrawResearch()
        {
            var p=Meta.Profile;int factor=p.commandSlots-2;ui.Text(body,"研发",0,.93f,1,.07f,44);
            ui.Button(body,"单位研究",0,.82f,1,.085f,ShowUnits);
            ui.Button(body,"强化研究",0,.71f,1,.085f,ShowEnhancements);
            ui.Button(body,"指令研究",0,.60f,1,.085f,ShowCommands);
            ui.Button(body,"武器升级 · Lv."+p.technology+" · 全军攻击 +"+p.technology+"%\n"+(p.technology>=10?"已满级":"下一级 "+Meta.TechnologyCost+"金币"),0,.49f,1,.085f,()=>Act(Meta.UpgradeTechnology),p.technology<10&&p.coins>=Meta.TechnologyCost,27);
            ui.Button(body,"防具升级 · Lv."+p.armorTechnology+" · 全军甲值 +"+(p.armorTechnology*2)+"\n"+(p.armorTechnology>=100?"已满级":"下一级 "+Meta.ArmorCost+"金币"),0,.38f,1,.085f,()=>Act(Meta.UpgradeArmor),p.armorTechnology<100&&p.coins>=Meta.ArmorCost,27);
            ui.Button(body,"扩增初始单位 · "+p.initialUnitBonus+" / 5\n"+(p.initialUnitBonus>=5?"已完成":"开局增援 +1次 · "+Meta.InitialUnitCost+"金币"),0,.27f,1,.085f,()=>Act(Meta.UpgradeInitialUnits),p.initialUnitBonus<5&&p.coins>=Meta.InitialUnitCost,27);
            ui.Button(body,"扩增指令卡槽 · "+p.commandSlots+" / 8\n"+(p.commandSlots>=8?"全部开放":(300*factor)+"金币 + "+(20*factor)+"钻石 · 需通关第"+factor+"关"),0,.16f,1,.085f,()=>Act(Meta.UpgradeCommandSlots),p.commandSlots<8,27);
            ui.Button(body,"图鉴",0,.05f,1,.085f,ShowCodex);
        }
        private void ShowCommands()
        {
            var panel=ui.Modal("LegionCommandLibrary");ui.Text(panel,"指令研究",.06f,.88f,.88f,.07f,48);
            ui.Text(panel,"可成长指令最高5级，满级效果为初始的1.2倍。\n集结旗、快速招募效果固定，仅需解锁。",.06f,.77f,.88f,.09f,27,LegionUi.Muted);
            ui.Button(panel,"强化研究",.06f,.69f,.88f,.065f,ShowEnhancements);RebuildCommands(panel);ui.Button(panel,"完成",.06f,.045f,.88f,.07f,()=>ClosePanel(panel));Canvas.ForceUpdateCanvases();
        }
        private void RebuildCommands(RectTransform panel)
        {
            var old=panel.Find("Scroll");if(old!=null){old.gameObject.SetActive(false);Destroy(old.gameObject);}var content=ui.Scroll(panel,.06f,.15f,.88f,.50f,ProgressionRules.CommandCount*220);var p=Meta.Profile;
            for(int i=0;i<ProgressionRules.CommandCount;i++)
            {
                int n=i,lv=p.commandLevels[i],maxLevel=ProgressionRules.CommandMaxLevel(i),pieces=lv==0?10:10+lv*5,coins=lv==0?0:lv*150;var d=GameBootstrap.Instance.LegionConfig.Card(ProgressionRules.CommandId(i));var row=ui.Box(content,d.id,0,1-(i+1)/(float)ProgressionRules.CommandCount,1,.94f/ProgressionRules.CommandCount,LegionUi.Panel);
                ui.Text(row,d.displayName+" "+(lv==0?"未解锁":"Lv."+lv)+"  碎片 "+p.commandFragments[i]+"\n"+d.description,.025f,.08f,.68f,.84f,26);
                ui.Button(row,lv==0?"解锁\n10片":lv>=maxLevel?(i==6?"固定2倍移速":i==11?"固定招募1名":"已满级"):"升级\n"+pieces+"片+"+coins+"金",.73f,.12f,.245f,.76f,()=>{Meta.UpgradeCommand(n);RebuildCommands(panel);},lv<maxLevel&&p.commandFragments[i]>=pieces&&p.coins>=coins);
            }
        }
        private void ShowEnhancements()
        {
            var panel=ui.Modal("LegionEnhancements");ui.Text(panel,"强化研究",.06f,.89f,.88f,.07f,48);ui.Text(panel,"资源充足即可连续升级，升级后价格递增。\n扩编研究每10级增加1点初始人口上限。",.06f,.78f,.88f,.09f,27,LegionUi.Muted);
            RebuildEnhancements(panel);ui.Button(panel,"返回",.06f,.045f,.88f,.07f,()=>ClosePanel(panel));
        }
        private void RebuildEnhancements(RectTransform panel)
        {
            float position=1;var old=panel.Find("Scroll");if(old!=null){var scroll=old.GetComponent<UnityEngine.UI.ScrollRect>();position=scroll.verticalNormalizedPosition;old.gameObject.SetActive(false);Destroy(old.gameObject);}
            int total=0;foreach(var c in Data.cards)if(c.category==CardCategory.Upgrade&&(c.id!="C37"||Meta.Profile.IsStageUnlocked(8)))total++;
            var content=ui.Scroll(panel,.06f,.16f,.88f,.58f,total*220);int rowIndex=0;foreach(var card in Data.cards)if(card.category==CardCategory.Upgrade&&(card.id!="C37"||Meta.Profile.IsStageUnlocked(8)))
            {
                string id=card.id;int index=RunBuild.Index(id),lv=Meta.Profile.EnhancementLevel(id),price=Meta.EnhancementCost(id),pieces=Meta.EnhancementPieces(id);var row=ui.Box(content,id,0,1-(++rowIndex)/(float)total,1,.94f/total,LegionUi.Panel);
                if(card.FixedEnhancement){ui.Text(row,card.displayName+" · 固定能力\n"+card.description,.025f,.08f,.69f,.84f,25);ui.Button(row,id=="C33"?"固定10%":"固定能力",.74f,.1f,.24f,.8f,()=>{},false,24);continue;}
                string effect=id=="C15"?"初始人口上限 +"+((lv-1)/10):"效力 "+Meta.Profile.EnhancementPower(id).ToString("0.00");
                ui.Text(row,card.displayName+" Lv."+lv+" · "+effect+"\n碎片 "+Meta.Profile.enhancementFragments[index]+" · "+card.description,.025f,.08f,.69f,.84f,25);
                ui.Button(row,lv>=100?"已完成":pieces+"片\n"+price+"金",.74f,.1f,.24f,.8f,()=>{Meta.UpgradeEnhancement(id);RebuildEnhancements(panel);},lv<100&&Meta.Profile.coins>=price&&Meta.Profile.enhancementFragments[index]>=pieces,24);
            }
            Canvas.ForceUpdateCanvases();content.parent.GetComponent<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition=position;
        }
        private void ShowCodex()
        {
            var panel=ui.Modal("LegionCodexList");ui.Text(panel,"敌军图鉴",.08f,.83f,.84f,.09f,48);ui.Text(panel,"首次击破自动获得20金币",.08f,.75f,.84f,.06f,28,LegionUi.Muted);
            var enemies=System.Array.FindAll(Data.units,x=>x.IsEnemy);for(int i=0;i<enemies.Length;i++){var d=enemies[i];ui.Button(panel,Meta.Profile.discovered.Contains(d.id)?d.displayName:"未发现",.08f+i%2*.43f,.62f-i/2*.12f,.40f,.095f,()=>ShowEnemy(d),Meta.Profile.discovered.Contains(d.id));}ui.Button(panel,"返回",.08f,.10f,.84f,.08f,()=>ClosePanel(panel));
        }
        private void ShowEnemy(UnitDefinitionSO d)
        {
            var panel=ui.Modal("LegionCodex");var enemies=System.Array.FindAll(Data.units,x=>x.IsEnemy);int index=System.Array.IndexOf(enemies,d);
            var title=ui.Text(panel,"",.08f,.82f,.84f,.08f,52);
            var portrait=ui.Box(panel,"EnemyPortrait",.31f,.57f,.38f,.22f).gameObject.AddComponent<UnityEngine.UI.Image>();portrait.preserveAspect=true;portrait.raycastTarget=false;
            var details=ui.Text(panel,"",.08f,.24f,.84f,.29f,32,LegionUi.Muted);
            var page=ui.Text(panel,"",.35f,.515f,.30f,.045f,26,LegionUi.Accent,TextAlignmentOptions.Center);
            System.Action refresh=()=>{
                var enemy=enemies[index];bool known=Meta.Profile.discovered.Contains(enemy.id);
                title.text=known?enemy.displayName:"未发现";page.text=(index+1)+" / "+enemies.Length;
                portrait.sprite=known?GameBootstrap.Instance.Assets.Load<Sprite>(enemy.spriteKey):null;portrait.enabled=known;
                details.text=known?(enemy.heavy?"重甲":"轻甲")+" / "+(enemy.mechanical?"机械":"生物")+"\n生命 "+enemy.hp+"  甲值 "+enemy.armor+"\n"+enemy.description:"击破此敌军后解锁详细资料。";
            };
            ui.Button(panel,"<",.06f,.63f,.16f,.10f,()=>{index=(index+enemies.Length-1)%enemies.Length;refresh();},true,50).name="CodexPrevious";
            ui.Button(panel,">",.78f,.63f,.16f,.10f,()=>{index=(index+1)%enemies.Length;refresh();},true,50).name="CodexNext";
            ui.Button(panel,"返回",.08f,.09f,.84f,.08f,()=>ClosePanel(panel));refresh();
        }
    }
}
