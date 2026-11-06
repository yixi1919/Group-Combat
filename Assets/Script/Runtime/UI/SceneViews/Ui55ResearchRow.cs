using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui55ResearchRow:MonoBehaviour
    {
        public enum RowKind{Unit,Enhancement,Command}
        public RowKind kind;
        public string itemId;
        public TMP_Text itemName,level,description,effect,health,attack,fragments,primaryTitle,primaryCoins,primaryPieces,secondaryTitle,secondaryCoins,secondaryPieces,status,cap;
        public Image portrait,fragmentIcon,fill,primaryCoinIcon,primaryPieceIcon,secondaryCoinIcon,secondaryPieceIcon;
        public Image[] stars;
        public Button primary,secondary,detailsButton;
        public RectTransform fragmentGroup;
        public Ui55Details detailsPanel;
        string fullDescription;
        static LegionProfile preview;
        void OnEnable(){if(detailsButton!=null){detailsButton.onClick.RemoveAllListeners();detailsButton.onClick.AddListener(()=>detailsPanel.Show(itemName.text,fullDescription,portrait.sprite));}}
        void LateUpdate()=>Refresh();
        static LegionProfile Preview(){if(preview!=null)return preview;preview=new LegionProfile{coins=48250,diamonds=3260};ProgressionRules.EnsureFields(preview);return preview;}
        public void Refresh()
        {
            if(itemName==null)return;var boot=GameBootstrap.Instance;var config=boot?.LegionConfig?.Data??Resources.Load<LegionGameConfig>("Legion/GameConfig");if(config==null)return;var p=boot?.LegionMeta?.Profile??Preview();
            string id=gameObject.name.Length==3&&(gameObject.name[0]=='U'||gameObject.name[0]=='C')?gameObject.name:itemId;status.text="";
            if(kind==RowKind.Unit)Unit(config,p,id);else Card(config,p,boot?.LegionMeta,id);
        }
        void Unit(LegionGameConfig config,LegionProfile p,string id)
        {
            var unit=config.units.FirstOrDefault(u=>u.id==id);if(unit==null)return;int i=unit.RosterIndex,lv=p.levels[i],star=p.stars[i];itemName.text=unit.displayName;level.text="Lv."+lv;portrait.sprite=Ui55Skin.Art(id);
            float hp=unit.hp*CombatMath.HealthGrowth(lv,star,0),power=unit.attack*CombatMath.AttackGrowth(lv,star,p.technology*.01f,0)*StatResolver.BladeGrowth(unit.kind,lv);health.text=hp.ToString("0");attack.text=power.ToString("0.#");for(int j=0;j<stars.Length;j++)stars[j].color=j<star?Color.white:new Color(.34f,.34f,.42f);
            int price=lv<ProgressionRules.UnitMaxLevel(i)?config.levelCosts[lv-1]:0,required=star<5?config.starFragments[star]:0,starCoins=star<5?config.starCoins[star]:0;float owned=p.fragmentTenths[i]/10f;
            Progress(owned,required,Shard(i));primaryTitle.text=price>0?"升级":"已满级";primaryCoins.text=price>0?price.ToString():"";primaryCoinIcon.gameObject.SetActive(price>0);primaryPieces.text="";primaryPieceIcon.gameObject.SetActive(false);
            secondaryTitle.text=star<5?"升星":"五星";secondaryPieces.text=star<5?owned.ToString("0.#")+"/"+required:"";secondaryCoins.text=star<5?starCoins.ToString():"";secondaryPieceIcon.sprite=Ui55Skin.Art(Shard(i));secondaryPieceIcon.gameObject.SetActive(star<5);secondaryCoinIcon.gameObject.SetActive(star<5);secondaryPieces.color=owned>=required?Color.white:new Color(1,.37f,.40f);
            Style(primary,false);Style(secondary,true);fullDescription=unit.description+"\n\n等级 "+lv+" · "+star+"星\n生命 "+health.text+" · 火力 "+attack.text+"\n升级金币 "+price+"\n升星碎片 "+owned.ToString("0.#")+"/"+required+" · 金币 "+starCoins;
            if(unit.healing>0)fullDescription+="\n基础治疗 "+(unit.healing*CombatMath.AttackGrowth(lv,star,0,0)).ToString("0.#")+"/秒（局内卡牌另计）";
        }
        void Card(LegionGameConfig config,LegionProfile p,LegionMetaService meta,string id)
        {
            var card=config.cards.FirstOrDefault(c=>c.id==id);if(card==null)return;itemName.text=card.displayName;portrait.sprite=Ui55Skin.Art(id);int lv,owned,required,coins,max;bool fixedEffect;
            if(kind==RowKind.Enhancement)
            {lv=p.EnhancementLevel(id);int index=RunBuild.Index(id);owned=index>=0&&index<p.enhancementFragments.Length?p.enhancementFragments[index]:0;required=meta!=null?meta.EnhancementPieces(id):1+lv/20;coins=meta!=null?meta.EnhancementCost(id):150+15*lv;max=100;fixedEffect=card.FixedEnhancement||id=="C43"||id=="C44";effect.text=fixedEffect?"固定能力":EnhancementPreview(card,lv);}
            else
            {int i=ProgressionRules.CommandIndex(id);lv=p.commandLevels[i];owned=p.commandFragments[i];required=lv==0?10:10+lv*5;coins=lv==0?0:lv*150;max=ProgressionRules.CommandMaxLevel(i);fixedEffect=max==1;effect.text=fixedEffect?"仅需解锁 · 固定效果":lv==0?"解锁后可继续研究":"研究增幅 ×"+(1+.05f*Mathf.Max(0,lv-1)).ToString("0.00")+" → <color=#278F24>×"+(1+.05f*Mathf.Min(4,lv)).ToString("0.00")+"</color>";}
            level.text=fixedEffect?"固定":lv==0?"未解锁":"Lv."+lv;cap.text=kind==RowKind.Command?(fixedEffect?"固定效果":"上限 5"):fixedEffect?"固定效果":"";description.text=id=="C44"?"经验拾取范围每层+20%，最多5层。":id=="C42"?"未购买商品直接继续，战币提高30%。":Short(card.description);description.enableWordWrapping=true;
            bool completed=kind==RowKind.Enhancement?fixedEffect||lv>=max:lv>=max;primaryTitle.text=completed?(fixedEffect?"已解锁":"已满级"):lv==0?"解锁":"升级";primaryCoins.text=completed?"":coins>0?coins.ToString():"首次解锁";primaryCoinIcon.gameObject.SetActive(coins>0&&!completed);primaryPieces.text=completed?"":required+"片";primaryPieceIcon.gameObject.SetActive(!completed);primaryPieceIcon.sprite=Ui55Skin.Art(kind==RowKind.Command?"CommandPuzzle":"Puzzle");
            Progress(owned,required,kind==RowKind.Command?"ShardGold":"ShardYellow");fragmentGroup.gameObject.SetActive(!completed||!fixedEffect);if(completed&&fixedEffect)effect.text=kind==RowKind.Enhancement?"固定能力 · 无需升级":"固定效果 · 已解锁";
            if(!completed&&!primary.interactable)status.text=owned<required?"碎片不足":p.coins<coins?"金币不足":"";
            primaryCoins.color=coins>p.coins?new Color(1,.32f,.35f):Color.white;Style(primary,lv==0);fullDescription=card.description+"\n\n"+level.text+"\n"+effect.text.Replace("<color=#278F24>","").Replace("</color>","")+"\n碎片 "+owned+"/"+required+(coins>0?" · 金币 "+coins:"");
        }
        void Progress(float owned,int needed,string art)
        {fragmentIcon.sprite=Ui55Skin.Art(art);fragments.text=needed>0?owned.ToString("0.#")+"/"+needed:"已满星";fill.fillAmount=needed<=0?1:Mathf.Clamp01(owned/needed);fill.sprite=Ui55Skin.Art(owned>=needed?"ProgressGreen":"ProgressGold");fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;fill.fillOrigin=0;}
        static void Style(Button button,bool green){if(button==null)return;var skin=button.GetComponent<Ui55Skin>();if(skin==null)return;skin.normal=Ui55Skin.Art(green?"ButtonGreen":"ButtonGold");skin.Apply(button.image,button.interactable?"ButtonGold":"ButtonDisabled");}
        static string Shard(int index){string[] names={"ShardRed","ShardBlue","ShardPurple","ShardOrange","ShardGreen","ShardYellow","ShardGold"};return names[Mathf.Clamp(index,0,6)];}
        static string Short(string text){var first=(text??"").Split(new[]{'。','；','\n'})[0];return first.Length>38?first.Substring(0,37)+"…":first;}
        static string EnhancementPreview(CardDefinitionSO card,int lv)
        {
            if(card.id=="C15")return "初始人口 +"+((lv-1)/10)+" → <color=#278F24>+"+(lv/10)+"</color>";
            string[] ids={"C08","C09","C10","C11","C12","C13","C14","C16","C17","C18","C29","C31","C39"};string[] names={"单张生命","盾卫甲值","步枪攻速","对重甲伤害","爆破半径","治疗量","维修量","邻近火力","治疗距离","新兵护盾","爆伤减免","自爆伤害","爆炸半径"};int i=Array.IndexOf(ids,card.id);if(i<0||card.effects==null||card.effects.Length==0)return "效力 "+(.5f+(lv-1)/99f).ToString("0.00");
            float value=card.effects[0].value,a=value*(.5f+(lv-1)/99f),b=value*(.5f+Mathf.Min(99,lv)/99f);bool meters=card.id=="C12"||card.id=="C17",number=card.id=="C09"||card.id=="C31";string left=meters?a.ToString("0.###")+"米":number?a.ToString("0.##"):(a*100).ToString("0.##")+"%",right=meters?b.ToString("0.###")+"米":number?b.ToString("0.##"):(b*100).ToString("0.##")+"%";
            return names[i]+" +"+left+" → <color=#278F24>+"+right+"</color>";
        }
    }
}
