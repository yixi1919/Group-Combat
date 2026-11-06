using UnityEngine;
namespace Legion
{
    public sealed class RunBuild
    {
        private readonly int[] stacks=new int[64];
        private readonly float[] potency=new float[64];private int populationGranted;
        private readonly CardDefinitionSO[] definitions=new CardDefinitionSO[64];
        private LegionProfile profile;
        public void Bind(CardDefinitionSO[] cards,LegionProfile growth=null){profile=growth;foreach(var card in cards)definitions[Index(card.id)]=card;}
        public float BaseValue(string id,float fallback,int effect=0)
        {
            int i=Index(id);var d=i>=0?definitions[i]:null;if(d==null||d.effects==null||d.effects.Length<=effect)return fallback;
            return d.effects[effect].value*(d.category==CardCategory.Upgrade&&!d.FixedEnhancement&&id!="C15"&&id!="C43"&&id!="C44"&&profile!=null?profile.EnhancementPower(id):1);
        }
        public float Value(string id,float fallback,int effect=0)
        {
            int i=Index(id);var d=i>=0?definitions[i]:null;float value=BaseValue(id,fallback,effect);
            return value*(d!=null&&d.category==CardCategory.Upgrade&&!d.FixedEnhancement&&value>=0&&i>=0&&stacks[i]>0?potency[i]/stacks[i]:1);
        }
        public float OfferValue(CardOffer offer,float fallback,int effect=0){float v=BaseValue(offer.id,fallback,effect);return v*(v>=0?offer.EffectMultiplier:1);}
        public float Duration(string id,float fallback){int i=Index(id);var d=i>=0?definitions[i]:null;return d!=null&&d.effects!=null&&d.effects.Length>0?d.effects[0].duration:fallback;}
        public float extraAttack,extraHealth;
        public int extraPopulation;
        public static int Index(string id)
        {
            if(string.IsNullOrEmpty(id)||id.Length!=3)return -1;
            int number=(id[1]-'0')*10+id[2]-'0';
            return id[0]=='C'&&number>=1&&number<=40?number-1:id[0]=='C'&&number>=41&&number<=44?number+3:id[0]=='L'&&number>=1&&number<=4?39+number:-1;
        }
        public int Stack(string id){int i=Index(id);return i<0?0:stacks[i];}
        public void Add(string id){Add(id,1,1);}
        public void Add(CardOffer offer){Add(offer.id,offer.EffectMultiplier,offer.PopulationIncrease);}
        private void Add(string id,float power,int population)
        {int i=Index(id);if(i>=0){stacks[i]++;potency[i]+=power;if(id=="C15")populationGranted+=population;}}
        public int InitialPopulationCap=>12+(profile!=null?(profile.EnhancementLevel("C15")-1)/10:0);
        public int PopulationCap=>Mathf.Min(60,InitialPopulationCap+populationGranted+extraPopulation);
    }
    public static class StatResolver
    {
        public const float GrenadeBaseRadius=.56f,GrenadeRadiusCap=.81f;
        public static float BladeGrowth(UnitKind kind,int level)=>kind==UnitKind.Blade?1+Mathf.Max(0,level-32)*.08f:1;
        public static void Resolve(UnitRuntime u,RunBuild build,LegionProfile profile,float stageMultiplier,float now,bool fresh=false)
        {
            var d=u.definition;float oldMax=u.maxHp,fusion=ProgressionRules.TierAttack(u.fusion),healthFusion=ProgressionRules.TierHealth(u.fusion);
            if(d.IsEnemy)
            {
                u.maxHp=d.hp*stageMultiplier;u.attack=d.attack*Mathf.Sqrt(stageMultiplier);u.armor=d.armor;u.speed=d.speed;u.interval=d.interval;u.range=d.range;u.healing=0;u.aoeLimit=1;u.aoeRadius=0;
            }
            else
            {
                int index=d.RosterIndex;
                float healthBonus=build.Stack("C08")*build.Value("C08",.15f)+build.extraHealth;
                float attackBonus=build.extraAttack;
                u.maxHp=d.hp*CombatMath.HealthGrowth(profile.levels[index],profile.stars[index],healthBonus)*healthFusion*(profile.relicEquipped?0.95f:1);
                u.attack=d.attack*BladeGrowth(d.kind,profile.levels[index])*CombatMath.AttackGrowth(profile.levels[index],profile.stars[index],profile.technology*0.01f,attackBonus)*fusion;
                u.armor=d.armor+profile.armorTechnology*2+(d.kind==UnitKind.Shield?build.Stack("C09")*build.Value("C09",10):0);
                float speedMultiplier=1+(d.kind==UnitKind.Shield?build.Stack("C09")*build.Value("C09",-.03f,1):0)+(build.Stack("L01")>0?build.Value("L01",-.08f,1):0)+(profile.relicEquipped?0.08f:0);
                u.speed=CombatMath.Speed(d.speed,speedMultiplier);
                float attackSpeed=(d.kind==UnitKind.Rifle?build.Stack("C10")*build.Value("C10",.15f):0)+(u.stimulantUntil>now?build.Value("C19",.4f)*(1+.05f*Mathf.Max(0,profile.CommandLevel("C19")-1)):0);
                u.interval=CombatMath.Interval(d.interval,attackSpeed);
                u.range=d.range;
                if(d.kind==UnitKind.Rifle)u.range*=1+build.Stack("C43")*build.Value("C43",.1f);
                if(d.kind==UnitKind.ArmorBreaker&&u.focusUntil>now)u.range*=1+build.Value("C35",.5f)*(1+.05f*Mathf.Max(0,profile.CommandLevel("C35")-1));
                u.healing=d.healing*CombatMath.AttackGrowth(profile.levels[index],profile.stars[index],0,0)*(1+(d.kind==UnitKind.Medic?build.Stack("C13")*build.Value("C13",.2f):build.Stack("C14")*build.Value("C14",.2f)))*fusion;
                u.aoeRadius=Mathf.Min(GrenadeRadiusCap,GrenadeBaseRadius+build.Value("C12",.125f)*build.Stack("C12"))+(build.Stack("L04")>0?build.Value("L04",.2f,1):0);
                u.aoeRadius*=1.3f*(1+build.Stack("C39")*build.Value("C39",.4f));
                u.aoeLimit=d.kind==UnitKind.Grenadier?CombatWorld.EntityCapacity:d.aoeLimit;
            }
            if(fresh)u.hp=u.maxHp;
            else if(!d.IsEnemy&&u.maxHp>oldMax)u.hp+=u.maxHp-oldMax;
            if(!d.IsEnemy||fresh)u.hp=Mathf.Min(u.hp,u.maxHp);
        }
    }
}
