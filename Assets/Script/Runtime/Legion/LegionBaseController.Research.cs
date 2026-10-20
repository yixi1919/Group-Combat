using TMPro;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private void DrawUnits()
        {
            var p=Meta.Profile;
            for(int i=0;i<6;i++)
            {
                int n=i,lv=p.levels[i],star=p.stars[i];var d=Data.units[i];float y=.84f-i*.16f;ui.Portrait(body,d.spriteKey,0,y,.15f,.15f);
                ui.Text(body,d.displayName+" Lv."+lv+" "+star+"星\n生命 "+(d.hp*CombatMath.HealthGrowth(lv,star,0)).ToString("0")+" 火力 "+(d.attack*CombatMath.AttackGrowth(lv,star,p.technology*.01f,0)).ToString("0.#")+"\n碎片 "+(p.fragmentTenths[i]/10f).ToString("0.#"),.18f,y,.48f,.15f,26);
                int price=lv<30?Data.levelCosts[lv-1]:0;ui.Button(body,lv<30?"升级 "+price:"已满级",.69f,y+.08f,.31f,.065f,()=>Act(()=>Meta.UpgradeUnit(n)),lv<30&&p.coins>=price);
                ui.Button(body,star<5?"升星 "+Data.starFragments[star]+"片\n+"+Data.starCoins[star]+"金":"五星",.69f,y+.005f,.31f,.065f,()=>Act(()=>Meta.UpgradeStar(n)),star<5&&p.coins>=Data.starCoins[star]&&p.fragmentTenths[i]>=Data.starFragments[star]*10);
            }
        }
        private void DrawResearch()
        {
            var p=Meta.Profile;int factor=p.commandSlots-2;ui.Text(body,"指挥研发",0,.93f,1,.07f,44);
            ui.Text(body,"战令栏 "+p.commandSlots+" / 8 · "+(p.commandSlots>=8?"全部开放":"下一格需通关第"+factor+"关"),0,.83f,1,.08f,30,LegionUi.Accent);
            ui.Button(body,p.commandSlots>=8?"卡槽已全部开放":"扩建卡槽 · "+(300*factor)+"金币 + "+(20*factor)+"钻石",0,.735f,1,.07f,()=>Act(Meta.UpgradeCommandSlots),p.commandSlots<8);
            ui.Button(body,"战术指令库 · 解锁 / 升级",0,.64f,1,.07f,ShowCommands);
            ui.Button(body,"强化研究 · 60日成长",0,.545f,1,.07f,ShowEnhancements);
            ui.Text(body,"全军攻击 +"+p.technology+"% / 上限10级",0,.45f,1,.06f,30);
            ui.Button(body,"升级科技 · "+Meta.TechnologyCost+"金币",0,.36f,1,.07f,()=>Act(Meta.UpgradeTechnology),p.technology<10&&p.coins>=Meta.TechnologyCost);
            ui.Button(body,p.RelicUnlocked?(p.relicEquipped?"卸下轻量化核心":"装备核心 +8%移速 / -5%生命"):"遗物 · 通关第8关解锁",0,.25f,1,.07f,()=>Meta.ToggleRelic(),p.RelicUnlocked);
            ui.Button(body,"图鉴",0,.12f,1,.07f,ShowCodex);
        }
        private void ShowCommands()
        {
            var panel=ui.Modal("LegionCommandLibrary");ui.Text(panel,"战术指令库",.06f,.88f,.88f,.07f,48);
            ui.Text(panel,"最高5级，满级效果为初始的1.2倍。\n碎片由补给宝箱、商店等随机获得。",.06f,.77f,.88f,.09f,27,LegionUi.Muted);
            ui.Button(panel,"强化研究 · 60日成长",.06f,.69f,.88f,.065f,ShowEnhancements);RebuildCommands(panel);ui.Button(panel,"完成",.06f,.045f,.88f,.07f,()=>ClosePanel(panel));Canvas.ForceUpdateCanvases();
        }
        private void RebuildCommands(RectTransform panel)
        {
            var old=panel.Find("Scroll");if(old!=null){old.gameObject.SetActive(false);Destroy(old.gameObject);}var content=ui.Scroll(panel,.06f,.15f,.88f,.50f,ProgressionRules.CommandCount*220);var p=Meta.Profile;
            for(int i=0;i<ProgressionRules.CommandCount;i++)
            {
                int n=i,lv=p.commandLevels[i],maxLevel=i==11?1:5,pieces=lv==0?10:10+lv*5,coins=lv==0?0:lv*150;var d=GameBootstrap.Instance.LegionConfig.Card(ProgressionRules.CommandId(i));var row=ui.Box(content,d.id,0,1-(i+1)/(float)ProgressionRules.CommandCount,1,.94f/ProgressionRules.CommandCount,LegionUi.Panel);
                ui.Text(row,d.displayName+" "+(lv==0?"未解锁":"Lv."+lv)+"  碎片 "+p.commandFragments[i]+"\n"+d.description,.025f,.08f,.68f,.84f,26);
                ui.Button(row,lv==0?"解锁\n10片":lv>=maxLevel?(i==11?"固定招募1名":"已满级"):"升级\n"+pieces+"片+"+coins+"金",.73f,.12f,.245f,.76f,()=>{Meta.UpgradeCommand(n);RebuildCommands(panel);},lv<maxLevel&&p.commandFragments[i]>=pieces&&p.coins>=coins);
            }
        }
        private void ShowEnhancements()
        {
            var panel=ui.Modal("LegionEnhancements");ui.Text(panel,"强化研究",.06f,.89f,.88f,.07f,48);ui.Text(panel,"每张每日升1级，至少60天满级。\n效果系数由0.5提升至1.5；需金币和对应碎片。",.06f,.78f,.88f,.09f,27,LegionUi.Muted);
            int total=0;foreach(var c in Data.cards)if(c.category==CardCategory.Upgrade)total++;
            var content=ui.Scroll(panel,.06f,.16f,.88f,.58f,total*220);int rowIndex=0;foreach(var card in Data.cards)if(card.category==CardCategory.Upgrade)
            {
                string id=card.id;int index=RunBuild.Index(id),lv=Meta.Profile.EnhancementLevel(id),price=Meta.EnhancementCost(id),pieces=Meta.EnhancementPieces(id);var row=ui.Box(content,id,0,1-(++rowIndex)/(float)total,1,.94f/total,LegionUi.Panel);
                if(card.FixedEnhancement){ui.Text(row,card.displayName+" · 固定能力\n"+card.description,.025f,.08f,.69f,.84f,25);ui.Button(row,id=="C33"?"固定10%":"固定能力",.74f,.1f,.24f,.8f,()=>{},false,24);continue;}
                ui.Text(row,card.displayName+" Lv."+lv+" /61 · 效力 "+Meta.Profile.EnhancementPower(id).ToString("0.00")+"\n碎片 "+Meta.Profile.enhancementFragments[index]+" · "+card.description,.025f,.08f,.69f,.84f,25);
                bool upgraded=Meta.Profile.enhancementUpgradeDays[index]==Meta.Profile.dayStamp;ui.Button(row,lv>=61?"已满级":upgraded?"今日已升":pieces+"片\n"+price+"金",.74f,.1f,.24f,.8f,()=>{Meta.UpgradeEnhancement(id);ClosePanel(panel);ShowEnhancements();},lv<61&&!upgraded&&Meta.Profile.coins>=price&&Meta.Profile.enhancementFragments[index]>=pieces,24);
            }
            ui.Button(panel,"返回",.06f,.045f,.88f,.07f,()=>ClosePanel(panel));
        }
        private void ShowCodex()
        {
            var panel=ui.Modal("LegionCodexList");ui.Text(panel,"敌军图鉴",.08f,.83f,.84f,.09f,48);ui.Text(panel,"首次击破自动获得20金币",.08f,.75f,.84f,.06f,28,LegionUi.Muted);
            for(int i=0;i<7;i++){var d=Data.units[6+i];ui.Button(panel,Meta.Profile.discovered.Contains(d.id)?d.displayName:"未发现",.08f+i%2*.43f,.62f-i/2*.12f,.40f,.095f,()=>ShowEnemy(d),Meta.Profile.discovered.Contains(d.id));}ui.Button(panel,"返回",.08f,.10f,.84f,.08f,()=>ClosePanel(panel));
        }
        private void ShowEnemy(UnitDefinitionSO d)
        {
            var panel=ui.Modal("LegionCodex");int index=System.Array.IndexOf(Data.units,d)-6;
            var title=ui.Text(panel,"",.08f,.82f,.84f,.08f,52);
            var portrait=ui.Box(panel,"EnemyPortrait",.31f,.57f,.38f,.22f).gameObject.AddComponent<UnityEngine.UI.Image>();portrait.preserveAspect=true;portrait.raycastTarget=false;
            var details=ui.Text(panel,"",.08f,.24f,.84f,.29f,32,LegionUi.Muted);
            var page=ui.Text(panel,"",.35f,.515f,.30f,.045f,26,LegionUi.Accent,TextAlignmentOptions.Center);
            System.Action refresh=()=>{
                var enemy=Data.units[6+index];bool known=Meta.Profile.discovered.Contains(enemy.id);
                title.text=known?enemy.displayName:"未发现";page.text=(index+1)+" / 7";
                portrait.sprite=known?GameBootstrap.Instance.Assets.Load<Sprite>(enemy.spriteKey):null;portrait.enabled=known;
                details.text=known?(enemy.heavy?"重甲":"轻甲")+" / "+(enemy.mechanical?"机械":"生物")+"\n生命 "+enemy.hp+"  甲值 "+enemy.armor+"\n"+enemy.description:"击破此敌军后解锁详细资料。";
            };
            ui.Button(panel,"<",.06f,.63f,.16f,.10f,()=>{index=(index+6)%7;refresh();},true,50).name="CodexPrevious";
            ui.Button(panel,">",.78f,.63f,.16f,.10f,()=>{index=(index+1)%7;refresh();},true,50).name="CodexNext";
            ui.Button(panel,"返回",.08f,.09f,.84f,.08f,()=>ClosePanel(panel));refresh();
        }
    }
}
