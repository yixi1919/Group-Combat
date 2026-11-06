using System;
using System.Collections.Generic;
namespace Legion
{
    public enum CardRarity { Common, Rare, Legendary }
    public enum DraftSource { Level, Elite, Milestone, InitialRecruit }
    public sealed class CardOffer
    {
        public readonly CardDefinitionSO definition;public readonly string id;public readonly int instanceId;public readonly CardRarity rarity;
        public CardOffer(CardDefinitionSO definition,string id,int instanceId,CardRarity? rarity=null)
        {this.definition=definition;this.id=id;this.instanceId=instanceId;this.rarity=rarity??(definition!=null&&(definition.category==CardCategory.Legendary||definition.FixedEnhancement)?CardRarity.Legendary:CardRarity.Common);}
        public string RarityName=>rarity==CardRarity.Common?"普通":rarity==CardRarity.Rare?"稀有":"传奇";
        public string VariantId=>id+"_"+rarity;
        public int Quantity=>definition!=null&&(definition.category==CardCategory.Recruit||definition.category==CardCategory.Command)&&rarity==CardRarity.Rare?2:1;
        public float EffectMultiplier=>definition!=null&&definition.category==CardCategory.Upgrade&&!definition.FixedEnhancement&&id!="C43"&&id!="C44"?(int)rarity+1:1;
        public int PopulationIncrease=>(int)rarity+1;
        public string Name=>definition!=null?definition.displayName:id=="F01"?"战地治疗":id=="F03"?"净化协议":id=="X01"?"传奇后勤 · 生命":id=="X02"?"传奇后勤 · 火力":id=="X03"?"传奇后勤 · 编制":"后勤补给";
        public string Description=>definition!=null?definition.description:id=="F01"?"全军回复10%最大生命；满血时改为30金币。":id=="F03"?"清除全军负面状态；无负面时改为30金币。":id=="X01"?"全军最大生命+20%，补足新增生命差。":id=="X02"?"全军攻击+15%。":id=="X03"?"人口上限+3（至多60），全军回复20%最大生命。":"结算时额外获得30金币。";
    }
    public sealed class CardService
    {
        private readonly CombatWorld world;private readonly LegionConfigRepository config;private readonly DeterministicRandom random;
        private readonly List<CardDefinitionSO> candidates=new List<CardDefinitionSO>(40);private readonly HashSet<string> used=new HashSet<string>(),adTransactions=new HashSet<string>();private int sequence;
        public readonly bool[] Sold=new bool[3];public int Revision {get;private set;}
        public bool ShopGoodsTaken {get;private set;}
        public bool IsShop=>Source==DraftSource.Level;
        public int Price(CardOffer offer)=>IsShop?world.ShopSettings.Price(offer,world.GameTime):0;
        public bool CanPurchase(int slot)=>slot>=0&&slot<3&&Offers[slot]!=null&&!Sold[slot]&&CanApply(Offers[slot])&&world.BattleCoins>=Price(Offers[slot]);
        public readonly CardOffer[] Offers=new CardOffer[3];public readonly CardDefinitionSO[] Commands=new CardDefinitionSO[8];
        public int CommandCapacity=>world.Profile.commandSlots;
        public int EmptyCommandSlots{get{int n=0;for(int i=0;i<CommandCapacity;i++)if(Commands[i]==null)n++;return n;}}
        public CardDefinitionSO PendingCommand=>null;
        public CardOffer PendingRecruit {get;private set;}
        private int initialRecruitCompleted,initialRollIndex=-1;private bool initialGrenadier;
        public bool CanRecruitUnit(int index)
        {
            if(index<0||index>=ProgressionRules.UnitCount||index==6&&world.Stage.index<8)return false;
            var unit=config.Unit("U0"+(index+1));return world.Population+unit.population<=world.Build.PopulationCap&&world.AllyCount<60&&world.FreeEntitySlots>0;
        }
        public DraftSource Source {get;private set;}
        public bool IsInitialRecruit=>Source==DraftSource.InitialRecruit;
        public bool HasInitialRecruitChoice{get{foreach(var c in config.Data.cards)if(c.category==CardCategory.Recruit&&CanApply(new CardOffer(c,c.id,0,CardRarity.Common)))return true;return false;}}
        public bool IsLegendary=>Source==DraftSource.Milestone;
        public bool IsElite=>Source==DraftSource.Elite;
        public int FreeRolls {get;private set;}=1;public int AdRolls {get;private set;}
        public int PaidRolls {get;private set;} public bool AllTaken {get;private set;}
        public int RollPrice=>(int)Math.Min(int.MaxValue,100L+200L*PaidRolls);
        public bool CanRoll=>world.IsShopping&&PendingRecruit==null&&world.BattleCoins>=RollPrice;
        public bool CanAdRoll=>world.IsShopping&&PendingRecruit==null&&AdRolls<3;
        public bool CanTakeAll=>world.IsShopping&&PendingRecruit==null&&!AllTaken&&(!Sold[0]||!Sold[1]||!Sold[2]);
        public CardService(CombatWorld world,LegionConfigRepository config,DeterministicRandom random){this.world=world;this.config=config;this.random=random;}
        public static CardRarity RarityForRoll(int roll)=>roll<75?CardRarity.Common:roll<95?CardRarity.Rare:CardRarity.Legendary;
        public bool CanApply(CardDefinitionSO card)=>card!=null&&CanApply(new CardOffer(card,card.id,0));
        public bool CanApply(CardOffer offer)
        {
            var card=offer.definition;if(card==null)return true;
            if(world.Stage.index<8&&(card.id=="C36"||card.id=="C37"||card.requiredUnit=="U07"))return false;
            if(card.id=="C37"&&world.Profile.levels[6]<33)return false;
            if(card.id=="C07"||!card.SupportsRarity(offer.rarity))return false;
            if(card.category==CardCategory.Command&&world.Profile.CommandLevel(card.id)==0)return false;
            if(card.category==CardCategory.Recruit){var unit=config.Unit(card.requiredUnit);return world.Population+unit.population*offer.Quantity<=world.Build.PopulationCap&&world.AllyCount+offer.Quantity<=60&&world.FreeEntitySlots>=offer.Quantity;}
            if((card.category==CardCategory.Upgrade||card.category==CardCategory.Legendary)&&world.Build.Stack(card.id)>=card.maxStacks)return false;
            if(!string.IsNullOrEmpty(card.requiredUnit)&&world.Count(config.Unit(card.requiredUnit).kind)<card.requiredCount)return false;
            switch(card.id)
            {
                case "C40":for(int i=0;i<ProgressionRules.UnitCount;i++)if(CanRecruitUnit(i))return true;return false;
                case "C15":return world.Build.PopulationCap+offer.PopulationIncrease<=60;
                case "C17":return world.Count(UnitKind.Medic)>0&&world.Count(UnitKind.Engineer)>0;
                case "C19":case "C20":return world.HasBiologicalAlly;
                case "C21":return world.HasMechanicalAlly;
                case "C35":return world.Count(UnitKind.ArmorBreaker)>0;
                case "C32":return world.Population<world.Build.PopulationCap&&world.AllyCount<60;
                case "C26":return world.FindFusionPair(out _,out _);
                case "L02":return world.Count(UnitKind.Rifle)+world.Count(UnitKind.ArmorBreaker)>0;
                case "L03":return world.Count(UnitKind.Medic)+world.Count(UnitKind.Engineer)>0;
            }
            return true;
        }
        public void Draw(bool legendary)=>Draw(legendary?DraftSource.Milestone:DraftSource.Level);
        public void Draw(DraftSource source,bool refresh=false)
        {
            if(source==DraftSource.Level&&!refresh)ShopGoodsTaken=false;
            Source=source;used.Clear();Array.Clear(Sold,0,Sold.Length);Revision++;
            bool earlyInitial=source==DraftSource.InitialRecruit&&world.Profile.initialUnitBonus>0&&initialRecruitCompleted<2;
            if(earlyInitial&&initialRollIndex!=initialRecruitCompleted){initialRollIndex=initialRecruitCompleted;initialGrenadier=random.Range(100)<(initialRecruitCompleted==0?70:50);}
            for(int slot=0;slot<3;slot++)
            {
                if(slot==0&&earlyInitial&&initialGrenadier)
                {
                    var grenadier=config.Card("C04");var guaranteed=new CardOffer(grenadier,grenadier.id,++sequence,CardRarity.Common);
                    if(CanApply(guaranteed)){Offers[slot]=guaranteed;used.Add(grenadier.id);continue;}
                }
                var rarity=source==DraftSource.InitialRecruit?CardRarity.Common:source==DraftSource.Elite?CardRarity.Rare:source==DraftSource.Milestone?CardRarity.Legendary:RarityForRoll(random.Range(100));
                candidates.Clear();foreach(var c in config.Data.cards)if((!earlyInitial||c.id!="C04")&&(!IsInitialRecruit||c.category==CardCategory.Recruit)&&!used.Contains(c.id)&&CanApply(new CardOffer(c,c.id,0,rarity)))candidates.Add(c);
                if(candidates.Count==0&&IsInitialRecruit)foreach(var c in config.Data.cards)if((!earlyInitial||c.id!="C04")&&c.category==CardCategory.Recruit&&CanApply(new CardOffer(c,c.id,0,rarity)))candidates.Add(c);
                if(candidates.Count==0){Offers[slot]=new CardOffer(null,(IsLegendary?"X0":"F0")+(slot+1),++sequence,rarity);continue;}
                bool recruit=false;if(source==DraftSource.Level&&slot==0&&world.Population<world.Build.PopulationCap*.75f)foreach(var c in candidates)if(c.category==CardCategory.Recruit){recruit=true;break;}
                int sum=0;foreach(var c in candidates)sum+=Weight(c,recruit);int roll=random.Range(sum),index=0;
                for(;index<candidates.Count-1;index++){roll-=Weight(candidates[index],recruit);if(roll<0)break;}
                var selected=candidates[index];used.Add(selected.id);Offers[slot]=new CardOffer(selected,selected.id,++sequence,rarity);
            }
            world.TraceEvent("offer",Source+":"+Offers[0].VariantId+","+Offers[1].VariantId+","+Offers[2].VariantId+";rng="+random.State);
        }
        private static int Weight(CardDefinitionSO card,bool recruitOnly)=>recruitOnly?(card.category==CardCategory.Recruit?card.weight:0):card.id=="C26"?card.weight:card.category==CardCategory.Command?Math.Max(1,card.weight/3):card.weight;
        public bool Roll()
        {
            if(IsShop){if(!CanRoll||!world.SpendBattleCoins(RollPrice))return false;PaidRolls++;Draw(Source,true);return true;}
            if(!world.IsChoosing||PendingRecruit!=null||IsLegendary||IsInitialRecruit||FreeRolls<=0)return false;
            FreeRolls--;Draw(Source);return true;
        }
        public bool AdRoll(string transaction)=>AdRoll(transaction,Revision);
        public bool AdRoll(string transaction,int expectedRevision)
        {
            if(!CanAdRoll||expectedRevision!=Revision||string.IsNullOrEmpty(transaction)||!adTransactions.Add(transaction))return false;
            AdRolls++;Draw(Source,true);return true;
        }
        public bool TakeAll(string transaction,int expectedRevision)
        {
            if(!CanTakeAll||expectedRevision!=Revision||string.IsNullOrEmpty(transaction)||!adTransactions.Add(transaction))return false;
            AllTaken=true;
            // Capacity first; the optional unit picker is deferred until the other goods are granted.
            for(int pass=0;pass<3;pass++)for(int slot=0;slot<3;slot++)
            {
                var o=Offers[slot];if(o==null||Sold[slot])continue;
                int priority=o.id=="C15"||o.id=="X03"?0:o.id=="C40"?2:1;
                if(priority!=pass||!CanApply(o))continue;
                if(o.definition!=null&&o.definition.category==CardCategory.Command&&EmptyCommandSlots<o.Quantity)continue;
                Sold[slot]=true;ShopGoodsTaken=true;Revision++;Grant(o);
            }
            return true;
        }
        private void Grant(CardOffer offer)
        {
            if(offer.id=="C40"){PendingRecruit=offer;return;}
            world.TraceEvent("card_pick",offer.VariantId);
            if(offer.definition!=null&&offer.definition.category==CardCategory.Command)
            {
                int remaining=offer.Quantity;for(int i=0;i<CommandCapacity&&remaining>0;i++)if(Commands[i]==null){Commands[i]=offer.definition;remaining--;}
            }
            else world.ApplyCard(offer);
        }
        public bool Choose(int slot)=>Choose(slot,slot>=0&&slot<Offers.Length&&Offers[slot]!=null?Offers[slot].instanceId:-1);
        public bool Choose(int slot,int expectedInstanceId)
        {
            if(!world.IsChoosing||PendingRecruit!=null||slot<0||slot>=3)return false;var offer=Offers[slot];if(offer==null||offer.instanceId!=expectedInstanceId||Sold[slot])return false;
            if(!CanApply(offer)){if(!IsShop)Draw(Source);return false;}
            if(IsShop&&!world.SpendBattleCoins(Price(offer)))return false;
            if(IsShop)ShopGoodsTaken=true;
            Sold[slot]=true;Revision++;
            Grant(offer);if(PendingRecruit!=null)return true;
            if(IsInitialRecruit)initialRecruitCompleted++;
            if(!IsShop)world.CompleteChoice();return true;
        }
        public bool ResolveReplacement(int slot)=>false;
        public bool ChooseRecruitUnit(int index,int expectedInstanceId)
        {
            var offer=PendingRecruit;if(!world.IsChoosing||offer==null||offer.instanceId!=expectedInstanceId||!CanRecruitUnit(index))return false;
            if(world.Spawn(config.Unit("U0"+(index+1)),world.SafePosition(world.Anchor+UnityEngine.Vector2.down))==null)return false;
            PendingRecruit=null;world.Build.Add(offer);world.TraceEvent("card_pick",offer.VariantId+";unit=U0"+(index+1));if(!IsShop)world.CompleteChoice();return true;
        }
        public void ConsumeCommand(int slot){Commands[slot]=null;}
    }
}

