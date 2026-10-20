using System;
using System.Collections.Generic;
namespace Legion
{
    public sealed class CardOffer
    {
        public readonly CardDefinitionSO definition;
        public readonly string id;
        public readonly int instanceId;
        public CardOffer(CardDefinitionSO definition,string id,int instanceId){this.definition=definition;this.id=id;this.instanceId=instanceId;}
        public string Name=>definition!=null?definition.displayName:id=="F01"?"战地治疗":id=="F03"?"净化协议":id=="X01"?"传奇后勤 · 生命":id=="X02"?"传奇后勤 · 火力":id=="X03"?"传奇后勤 · 编制":"后勤补给";
        public string Description=>definition!=null?definition.description:id=="F01"?"全军回复 10% 最大生命；满血时改为 30 金币。":id=="F03"?"清除全军负面状态；无负面时改为 30 金币。":id=="X01"?"全军最大生命 +20%，补足新增生命差。":id=="X02"?"全军攻击 +15%。":id=="X03"?"人口上限 +3（至多30），全军回复 20% 最大生命。":"结算时额外获得 30 金币。";
    }
    public sealed class CardService
    {
        private readonly CombatWorld world;
        private readonly LegionConfigRepository config;
        private readonly DeterministicRandom random;
        private readonly List<CardDefinitionSO> candidates=new List<CardDefinitionSO>(32);
        private readonly HashSet<string> adTransactions=new HashSet<string>();
        private int sequence;
        public readonly CardOffer[] Offers=new CardOffer[3];
        public readonly CardDefinitionSO[] Commands=new CardDefinitionSO[8];
        public int CommandCapacity=>world.Profile.commandSlots;
        public CardDefinitionSO PendingCommand {get;private set;}
        public bool IsLegendary {get;private set;}
        public int FreeRolls {get;private set;}=1;
        public int AdRolls {get;private set;}
        public CardService(CombatWorld world,LegionConfigRepository config,DeterministicRandom random){this.world=world;this.config=config;this.random=random;}
        public bool CanApply(CardDefinitionSO card)
        {
            if(card==null||card.id=="C07"||card.displayName.Contains("战术活力"))return false;
            if(card.category==CardCategory.Command&&world.Profile.CommandLevel(card.id)==0)return false;
            if(card.category==CardCategory.Recruit)
            {
                var unit=config.Unit(card.requiredUnit);
                return world.Population+unit.population<=world.Build.PopulationCap && world.AllyCount<60;
            }
            if(card.category==CardCategory.Upgrade||card.category==CardCategory.Legendary)
                if(world.Build.Stack(card.id)>=card.maxStacks)return false;
            if(!string.IsNullOrEmpty(card.requiredUnit)&&world.Count(config.Unit(card.requiredUnit).kind)<card.requiredCount)return false;
            switch(card.id)
            {
                case "C15":return world.Build.PopulationCap<60;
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
        public void Draw(bool legendary)
        {
            IsLegendary=legendary;PendingCommand=null;candidates.Clear();
            foreach(var c in config.Data.cards)if((c.category==CardCategory.Legendary)==legendary&&CanApply(c))candidates.Add(c);
            world.TraceEvent("candidates",string.Join(",",candidates.ConvertAll(c=>c.id+":"+c.weight))+";sequence="+sequence);
            int fallback=0;
            for(int slot=0;slot<3;slot++)
            {
                if(candidates.Count==0){Offers[slot]=new CardOffer(null,(legendary?"X0":"F0")+(++fallback),++sequence);continue;}
                bool recruit=false;if(!legendary&&(slot==0||slot==1&&world.Population<world.Build.PopulationCap*.75f))foreach(var c in candidates)if(c.category==CardCategory.Recruit){recruit=true;break;}
                if(!legendary&&slot==0&&!recruit&&world.Population>=world.Build.PopulationCap)
                {int expansion=candidates.FindIndex(c=>c.id=="C15");if(expansion>=0){var c=candidates[expansion];candidates.RemoveAt(expansion);Offers[slot]=new CardOffer(c,c.id,++sequence);continue;}}
                int sum=0;foreach(var c in candidates)sum+=Weight(c,recruit);
                int roll=random.Range(sum),index=0;
                for(;index<candidates.Count-1;index++){roll-=Weight(candidates[index],recruit);if(roll<0)break;}
                var selected=candidates[index];candidates.RemoveAt(index);Offers[slot]=new CardOffer(selected,selected.id,++sequence);
            }
            world.TraceEvent("offer",Offers[0].id+","+Offers[1].id+","+Offers[2].id+"; rng="+random.State);
        }
        private static int Weight(CardDefinitionSO card,bool recruitOnly)=>recruitOnly?(card.category==CardCategory.Recruit?card.weight:0):card.id=="C26"?card.weight:card.category==CardCategory.Command?Math.Max(1,card.weight/3):card.weight;
        public bool Roll()
        {if(!world.IsChoosing||IsLegendary||PendingCommand!=null||FreeRolls<=0)return false;FreeRolls--;Draw(false);return true;}
        public bool AdRoll(string transaction)
        {
            if(!world.IsChoosing||IsLegendary||PendingCommand!=null||AdRolls>=2||FreeRolls>0||string.IsNullOrEmpty(transaction)||!adTransactions.Add(transaction))return false;
            AdRolls++;Draw(false);return true;
        }
        public bool Choose(int slot)
        {
            if(!world.IsChoosing||PendingCommand!=null||slot<0||slot>=3)return false;
            var offer=Offers[slot];if(offer==null)return false;
            if(offer.definition!=null&&!CanApply(offer.definition)){Draw(IsLegendary);return false;}
            world.TraceEvent("card_pick",offer.id);
            if(offer.definition!=null&&offer.definition.category==CardCategory.Command)
            {
                for(int i=0;i<CommandCapacity;i++)if(Commands[i]==null){Commands[i]=offer.definition;world.CompleteChoice();return true;}
                PendingCommand=offer.definition;return true;
            }
            world.ApplyCard(offer);world.CompleteChoice();return true;
        }
        public bool ResolveReplacement(int slot)
        {if(PendingCommand==null||!world.IsChoosing)return false;if(slot>=0&&slot<CommandCapacity)Commands[slot]=PendingCommand;PendingCommand=null;world.CompleteChoice();return true;}
        public void ConsumeCommand(int slot){Commands[slot]=null;}
    }
}
