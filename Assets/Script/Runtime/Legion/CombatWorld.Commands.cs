using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        private readonly int[] fusionGroup=new int[4],fusionCandidates=new int[7];
        public bool FindFusionPair(out UnitRuntime a,out UnitRuntime b)
        {
            int count=FindFusionGroup(Vector2.zero,float.PositiveInfinity);a=count>0?Entities[fusionGroup[0]]:null;b=count>0?Entities[fusionGroup[1]]:null;return count>0;
        }
        private int FindFusionGroup(Vector2 point,float radius)
        {
            UnitRuntime best=null;float bestDistance=float.PositiveInfinity;
            foreach(var candidate in Entities)
            {
                if(!candidate.Alive||candidate.IsEnemy||candidate.isDecoy||candidate.fusion>=3)continue;
                float distance=(candidate.position-point).sqrMagnitude;if(distance>radius*radius)continue;
                int matches=0;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy&&u.fusion==candidate.fusion&&u.definition.kind==candidate.definition.kind&&(u.position-point).sqrMagnitude<=radius*radius)matches++;
                if(matches<3)continue;
                if(best==null||distance<bestDistance||distance==bestDistance&&candidate.entityId<best.entityId){best=candidate;bestDistance=distance;}
            }
            if(best==null)return 0;
            int count=0;
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy&&u.fusion==best.fusion&&u.definition.kind==best.definition.kind&&(u.position-point).sqrMagnitude<=radius*radius)
            {
                int index=count;float distance=(u.position-point).sqrMagnitude;
                for(int i=0;i<count;i++){var selected=Entities[fusionGroup[i]];float other=(selected.position-point).sqrMagnitude;if(distance<other||distance==other&&u.entityId<selected.entityId){index=i;break;}}
                if(index>=3)continue;for(int i=Mathf.Min(count,2);i>index;i--)fusionGroup[i]=fusionGroup[i-1];fusionGroup[index]=u.slot;count=Mathf.Min(3,count+1);
            }
            return count;
        }
        public UnitRuntime FusionPreview(Vector2 point,out int count)
        {count=FindFusionGroup(point,CommandGeometry("C26",point).radius);return count==0?null:Entities[fusionGroup[0]];}
        public void ApplyCard(CardOffer offer)
        {
            var card=offer.definition;
            if(card!=null)
            {
                if(card.category==CardCategory.Recruit){if(!Cards.CanApply(offer))return;for(int i=0;i<offer.Quantity;i++)Spawn(Config.Unit(card.requiredUnit),SafePosition(Anchor+new Vector2((AllyCount%3)-1,-1.5f)));return;}
                if(card.FixedEnhancement&&Build.Stack(card.id)>0)return;
                Build.Add(offer);
            }
            else switch(offer.id)
            {
                case "X01":Build.extraHealth+=0.2f;break;
                case "X02":Build.extraAttack+=0.15f;break;
                case "X03":Build.extraPopulation+=3;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)Heal(null,u,u.maxHp*0.2f);break;
                case "F01":bool healed=false;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy){healed|=u.hp<u.maxHp;Heal(null,u,u.maxHp*0.1f);}if(!healed)bonusCoins+=30;break;
                case "F03":bool cleansed=false;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy){cleansed|=u.frozenUntil>GameTime||u.slowUntil>GameTime||u.armorBreakUntil>GameTime;u.frozenUntil=u.slowUntil=u.armorBreakUntil=0;}if(!cleansed)bonusCoins+=30;break;
                default:bonusCoins+=30;break;
            }
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy)StatResolver.Resolve(u,Build,Profile,Stage.multiplier,GameTime);
        }
        public bool IsGlobalCommand(string id)=>id=="C25"||id=="C30"||id=="C32"||id=="C35"||id=="C38"||id=="C41";
        public SkillGeometry CommandGeometry(string id,Vector2 point)
        {
            if(id=="C25")return Circle(SafePosition(point),.4f);
            if(IsGlobalCommand(id)){float radius=3;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)radius=Mathf.Max(radius,Vector2.Distance(u.position,Anchor)+.5f);return Circle(Anchor,radius);}
            return Circle(SafePosition(point),(id=="C26"?1.5f:3f)*(1+.05f*Mathf.Max(0,Profile.CommandLevel(id)-1)));
        }
        public int CommandTargetCount(string id,Vector2 point)
        {
            if(id=="C25"||id=="C27"||id=="C30"||id=="C38"||id=="C41")return AllyCount;
            if(id=="C35")return Count(UnitKind.ArmorBreaker);
            if(id=="C32")return Population<Build.PopulationCap&&AllyCount<60?1:0;
            if(id=="C26")return FindFusionGroup(point,CommandGeometry(id,point).radius);
            bool enemy=id=="C22"||id=="C23"||id=="C28";int count=0;var shape=CommandGeometry(id,point);
            foreach(var u in Entities)if(u.Alive&&!u.isDecoy&&u.IsEnemy==enemy&&shape.Contains(u.position))
            {
                if((id=="C19"||id=="C20")&&u.Mechanical)continue;if(id=="C21"&&!u.Mechanical)continue;count++;
            }
            return count;
        }
        public bool CastCommand(int slot,Vector2 point)
        {
            if(Outcome!=BattleOutcome.Running||IsChoosing||slot<0||slot>=Cards.CommandCapacity)return false;
            var card=Cards.Commands[slot];if(card==null||CommandTargetCount(card.id,point)==0)return false;
            string id=card.id;point=SafePosition(point);var shape=CommandGeometry(id,point);
            if(id=="C26")
            {
                int total=FindFusionGroup(point,shape.radius);if(total==0)return false;var a=Entities[fusionGroup[0]];float fraction=a.hp/a.maxHp;int oldPopulation=a.population;
                for(int i=1;i<total;i++){var b=Entities[fusionGroup[i]];fraction=Mathf.Min(fraction,b.hp/b.maxHp);oldPopulation+=b.population;AllyCount--;counts[(int)b.definition.kind]--;Died?.Invoke(b);b.active=false;}
                a.fusion++;a.population=1;Population-=oldPopulation-1;
                StatResolver.Resolve(a,Build,Profile,Stage.multiplier,GameTime,true);a.hp=a.maxHp*fraction;TraceEvent("fusion",a.definition.id+";tier="+a.fusion);
            }
            else if(id=="C32")
            {
                int minimum=int.MaxValue;for(int i=0;i<ProgressionRules.UnitCount;i++)if(Count(Config.Unit("U0"+(i+1)).kind)>0)minimum=Mathf.Min(minimum,Count(Config.Unit("U0"+(i+1)).kind));int matches=0;for(int i=0;i<ProgressionRules.UnitCount;i++)if(Count(Config.Unit("U0"+(i+1)).kind)>0&&Count(Config.Unit("U0"+(i+1)).kind)==minimum)fusionCandidates[matches++]=i;
                if(matches==0)return false;int kind=fusionCandidates[dropRandom.Range(matches)];if(Spawn(Config.Unit("U0"+(kind+1)),SafePosition(Anchor+Vector2.down))==null)return false;
            }
            else if(id=="C35")
            {
                foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy&&u.definition.kind==UnitKind.ArmorBreaker)
                {u.focusUntil=GameTime+CommandDuration(id,8);u.nextAcquire=GameTime;StatResolver.Resolve(u,Build,Profile,Stage.multiplier,GameTime);}
            }
            else if(id=="C30"){foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)u.stationedUntil=GameTime+10;}
            else if(id=="C41"){foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)u.ironFistUntil=GameTime+CommandDuration(id,12);}
            else if(id=="C25")BeginRally(point);
            else if(id=="C38"){healingRayUntil=GameTime+Build.Duration(id,30);healingRayNextVisual=GameTime;}
            else if(id=="C27")
            {
                UnitRuntime decoy=null;foreach(var u in Entities)if(!u.active){decoy=u;break;}if(decoy==null)return false;
                decoy.Reset(Config.Unit("U01"),++nextEntityId,point,GameTime);decoy.isDecoy=true;decoy.hp=decoy.maxHp=10000*CommandPower(id);decoy.expiry=GameTime+CommandDuration(id,4);Spawned?.Invoke(decoy);
                foreach(var u in Entities)if(u.Alive&&u.IsEnemy&&!u.IsBoss){if(u.targetSlot>=0)Intervened=true;u.targetSlot=decoy.slot;u.targetGeneration=decoy.generation;}
            }
            else foreach(var u in Entities)if(u.Alive&&!u.isDecoy&&shape.Contains(u.position))
            {
                bool enemies=id=="C22"||id=="C23"||id=="C28";if(u.IsEnemy!=enemies)continue;
                switch(id)
                {
                    case "C19":if(!u.Mechanical){u.hp=Mathf.Max(1,u.hp*(1+Build.Value(id,-.1f,1)));u.stimulantUntil=GameTime+CommandDuration(id,6);}break;
                    case "C20":if(!u.Mechanical)Heal(null,u,u.maxHp*Build.Value(id,.15f)*CommandPower(id));break;
                    case "C21":if(u.Mechanical)Heal(null,u,u.maxHp*Build.Value(id,.15f)*CommandPower(id));break;
                    case "C22":if(u.IsBoss)u.slowUntil=GameTime+1;else{u.frozenUntil=GameTime+CommandDuration(id,3);if(u.isArmed)Intervened=true;}break;
                    case "C23":u.armorBreakUntil=GameTime+CommandDuration(id,6);break;
                    case "C24":u.smokeUntil=GameTime+CommandDuration(id,5);break;
                    case "C28":QueueDamage(u,null,Build.Value(id,180)*CommandPower(id),DamageKind.Explosive);break;
                }
            }
            Cards.ConsumeCommand(slot);TraceEvent("command",id+";point="+point);return true;
        }
        private void HealingRayTick(float dt)
        {
            // Absolute healing follows the base rifleman's HP, rather than each recipient's HP.
            float active=Mathf.Clamp(healingRayUntil-(GameTime-dt),0,dt);if(active<=0)return;
            float duration=Build.Duration("C38",30);if(duration<=0)return;
            float amount=Config.Unit("U02").hp*Build.Value("C38",1.5f)*CommandPower("C38")/duration*active;
            UnitRuntime origin=null;foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy){origin=u;break;}
            bool visual=GameTime>=healingRayNextVisual;if(visual)healingRayNextVisual=GameTime+.5f;
            foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)
            {float before=u.hp;Heal(null,u,amount);if(visual&&u.hp>before)Healed?.Invoke(origin,u);}
        }
        private float CommandPower(string id)=>1+.05f*Mathf.Max(0,Profile.CommandLevel(id)-1);
        private float CommandDuration(string id,float fallback)=>Build.Duration(id,fallback)*CommandPower(id);
    }
}
