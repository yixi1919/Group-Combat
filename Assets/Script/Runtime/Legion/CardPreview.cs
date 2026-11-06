using UnityEngine;
namespace Legion
{
    public static class CardPreview
    {
        public static string Describe(CombatWorld world,CardOffer offer)
        {
            var card=offer.definition;if(card==null)return offer.Description;
            if(card.id=="C40")return "任选一种已开放兵种，加入1名单位。\n选择本卡后打开兵种列表，确认兵种后加入。\n占用1人口 · 本局限选一次";
            if(card.category==CardCategory.Legendary)return card.description+"\n独特传奇 · 本局限选一次";
            if(card.category==CardCategory.Recruit)
            {var d=world.Config.Unit(card.requiredUnit);return "新增"+offer.Quantity+"名"+d.displayName+(d.kind==UnitKind.Engineer?"\n可修理机械单位，也有一定作战能力；优先维修，空闲时攻击。":d.kind==UnitKind.Grenadier?"\n就近攻击；重甲伤害倍率仅33%，不擅长打重甲。":"")+"\n人口 "+world.Population+" -> "+(world.Population+d.population*offer.Quantity)+" / "+world.Build.PopulationCap;}
            if(card.category==CardCategory.Command)
            {
                int level=world.Profile.CommandLevel(card.id);float power=1+.05f*Mathf.Max(0,level-1);string extra="局外Lv."+level+" · "+(world.IsGlobalCommand(card.id)?"全军生效":"范围 "+world.CommandGeometry(card.id,Vector2.zero).radius.ToString("0.#")+"米");
                if(card.id=="C38")return "获得"+offer.Quantity+"张指令 · 局外Lv."+level+"\n全军持续治疗"+world.Build.Duration(card.id,30).ToString("0.#")+"秒，每名恢复约"+(world.Build.Value(card.id,1.5f)*power).ToString("0.#")+"管基础步枪兵生命。\n重复施放刷新时间，不叠加速率。";
                if(card.id=="C20"||card.id=="C21")extra+=" · 恢复 "+(world.Build.Value(card.id,0)*power*100).ToString("0")+"%";
                if(card.id=="C28")extra+=" · 伤害 "+(world.Build.Value(card.id,180)*power).ToString("0");
                if(card.id=="C19")extra+=" · 当前攻速+"+(world.Build.Value(card.id,.4f)*power*100).ToString("0")+"% / "+(world.Build.Duration(card.id,6)*power).ToString("0.#")+"秒";
                if(card.id=="C22")extra+=" · 当前冻结 "+(world.Build.Duration(card.id,3)*power).ToString("0.#")+"秒（Boss为1秒）";
                if(card.id=="C23")extra+=" · 当前破甲 "+(world.Build.Value(card.id,20)*power).ToString("0.#");
                if(card.id=="C24")extra+=" · 当前远程减伤 "+(world.Build.Value(card.id,.4f)*power*100).ToString("0")+"%";
                if(card.id=="C25")extra+=" · 点击目的地，全军以2倍移速集结；手动移动可中断";
                if(card.id=="C27")extra+=" · 当前诱饵 "+(world.Build.Duration(card.id,4)*power).ToString("0.#")+"秒";
                if(card.id=="C30")extra+=" · 当前减伤 "+(Mathf.Min(.85f,world.Build.Value(card.id,.7f)*power)*100).ToString("0")+"% / 10秒 · 移速30%";
                if(card.id=="C35")extra+=" · 射程+"+(world.Build.Value(card.id,.5f)*power*100).ToString("0")+"% / "+(world.Build.Duration(card.id,8)*power).ToString("0.#")+"秒";
                return "获得"+offer.Quantity+"张指令 · 每张效果相同\n"+card.description+"\n"+extra;
            }
            if(card.id=="C44")return card.description+"\n已叠加 "+world.Build.Stack("C44")+" / 5 层 · 当前拾取范围 "+world.PickupRadius.ToString("0.00")+"米\n固定价格23战币";
            if(card.id=="C43")return card.description+"\n已叠加 "+world.Build.Stack("C43")+" / "+card.maxStacks+" 层 · 当前射程倍率 "+(1+world.Build.Stack("C43")*.1f).ToString("0.0")+"倍";
            if(card.FixedEnhancement)return card.description+"\n固定效果 · 每局限选1次";
            string stat="";int count=0;float before=0,after=0,value=world.Build.OfferValue(offer,0),total=world.Build.Stack(card.id)*world.Build.Value(card.id,0);
            foreach(var u in world.Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)
            {
                if(!string.IsNullOrEmpty(card.requiredUnit)&&u.definition.id!=card.requiredUnit)continue;
                if(card.id=="C13"&&u.definition.kind!=UnitKind.Medic||card.id=="C14"&&u.definition.kind!=UnitKind.Engineer)continue;
                if(card.id=="C17"&&u.definition.kind!=UnitKind.Medic&&u.definition.kind!=UnitKind.Engineer)continue;
                count++;if(count>1)continue;
                switch(card.id)
                {
                    case "C43":stat="步枪兵射程/米";before=u.range;after=before+u.definition.range*value;break;
                    case "C16":stat="附近步枪火力/%";before=total*100;after=before+value*100;break;
                    case "C17":stat="治疗距离/米";before=u.range;after=before+value;break;
                    case "C18":stat="招募护盾/%";before=total*100;after=before+value*100;break;
                    case "C29":stat="爆炸减伤/%";before=Mathf.Min(.8f,total)*100;after=Mathf.Min(.8f,(total+value))*100;break;
                    case "C31":stat="殉爆伤害";before=total;after=before+value;break;
                    case "C08":stat="最大生命";before=u.maxHp;after=before*(1+total+world.Build.extraHealth+value)/(1+total+world.Build.extraHealth);break;
                    case "C09":stat="甲值";before=u.armor;after=before+value;break;
                    case "C10":stat="攻击间隔/秒";before=u.interval;after=CombatMath.Interval(u.definition.interval,(total+value));break;
                    case "C11":stat="对重甲倍率";before=1.5f+total;after=before+value;break;
                    case "C12":stat="爆破半径/米";before=u.aoeRadius;after=(Mathf.Min(StatResolver.GrenadeRadiusCap,StatResolver.GrenadeBaseRadius+(total+value))+(world.Build.Stack("L04")>0?world.Build.Value("L04",.2f,1):0))*1.3f*(1+world.Build.Stack("C39")*world.Build.Value("C39",.4f));break;
                    case "C39":stat="爆破半径/米";before=u.aoeRadius;after=before*(1+total+value)/(1+total);break;
                    case "C13":case "C14":stat="单体恢复/秒";before=u.healing;after=before+u.definition.healing*value*ProgressionRules.TierAttack(u.fusion);break;
                }
            }
            if(card.id=="C15")return "人口上限 +"+offer.PopulationIncrease+"\n人口上限 "+world.Build.PopulationCap+" -> "+(world.Build.PopulationCap+offer.PopulationIncrease)+"\n研究提供的初始人口上限 "+world.Build.InitialPopulationCap;
            return card.description+"\n本次强化 ×"+offer.EffectMultiplier.ToString("0")+" · 研究效力 "+world.Profile.EnhancementPower(card.id).ToString("0.00")+(stat.Length>0?"\n"+count+"名受益 · "+stat+" "+before.ToString("0.#")+" -> "+after.ToString("0.#"):"");
        }
    }
}
