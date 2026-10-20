using UnityEngine;
namespace Legion
{
    public static class CardPreview
    {
        public static string Describe(CombatWorld world,CardOffer offer)
        {
            var card=offer.definition;if(card==null)return offer.Description;
            if(card.category==CardCategory.Recruit)
            {var d=world.Config.Unit(card.requiredUnit);return card.description+"\n人口 "+world.Population+" -> "+(world.Population+d.population)+" / "+world.Build.PopulationCap;}
            if(card.category==CardCategory.Command)
            {
                int level=world.Profile.CommandLevel(card.id);float power=1+.05f*Mathf.Max(0,level-1);string extra="局外Lv."+level+" · "+(world.IsGlobalCommand(card.id)?"全军生效":"范围 "+world.CommandGeometry(card.id,Vector2.zero).radius.ToString("0.#")+"米");
                if(card.id=="C20"||card.id=="C21")extra+=" · 恢复 "+(world.Build.Value(card.id,0)*power*100).ToString("0")+"%";
                if(card.id=="C28")extra+=" · 伤害 "+(world.Build.Value(card.id,180)*power).ToString("0");
                if(card.id=="C19")extra+=" · 当前攻速+"+(world.Build.Value(card.id,.4f)*power*100).ToString("0")+"% / "+(world.Build.Duration(card.id,6)*power).ToString("0.#")+"秒";
                if(card.id=="C22")extra+=" · 当前冻结 "+(world.Build.Duration(card.id,3)*power).ToString("0.#")+"秒（Boss为1秒）";
                if(card.id=="C23")extra+=" · 当前破甲 "+(world.Build.Value(card.id,20)*power).ToString("0.#");
                if(card.id=="C24")extra+=" · 当前远程减伤 "+(world.Build.Value(card.id,.4f)*power*100).ToString("0")+"%";
                if(card.id=="C25")extra+=" · 当前移速+"+(world.Build.Value(card.id,.3f)*power*100).ToString("0")+"% / "+(world.Build.Duration(card.id,5)*power).ToString("0.#")+"秒";
                if(card.id=="C27")extra+=" · 当前诱饵 "+(world.Build.Duration(card.id,4)*power).ToString("0.#")+"秒";
                if(card.id=="C30")extra+=" · 当前减伤 "+(Mathf.Min(.85f,world.Build.Value(card.id,.7f)*power)*100).ToString("0")+"% / 10秒 · 移速30%";
                if(card.id=="C35")extra+=" · 射程+"+(world.Build.Value(card.id,.5f)*power*100).ToString("0")+"% / "+(world.Build.Duration(card.id,8)*power).ToString("0.#")+"秒";
                return card.description+"\n"+extra;
            }
            if(card.FixedEnhancement)return card.description+"\n固定效果 · 每局限选1次";
            string stat="";int count=0;float before=0,after=0,value=world.Build.Value(card.id,0);
            foreach(var u in world.Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)
            {
                if(!string.IsNullOrEmpty(card.requiredUnit)&&u.definition.id!=card.requiredUnit)continue;
                if(card.id=="C13"&&u.definition.kind!=UnitKind.Medic||card.id=="C14"&&u.definition.kind!=UnitKind.Engineer)continue;
                count++;if(count>1)continue;
                switch(card.id)
                {
                    case "C29":stat="爆炸减伤/%";before=Mathf.Min(.8f,world.Build.Stack(card.id)*value)*100;after=Mathf.Min(.8f,(world.Build.Stack(card.id)+1)*value)*100;break;
                    case "C31":stat="殉爆伤害";before=world.Build.Stack(card.id)*value;after=before+value;break;
                    case "C08":stat="最大生命";before=u.maxHp;after=before*(1+world.Build.Stack(card.id)*value+world.Build.extraHealth+value)/(1+world.Build.Stack(card.id)*value+world.Build.extraHealth);break;
                    case "C09":stat="甲值";before=u.armor;after=before+value;break;
                    case "C10":stat="攻击间隔/秒";before=u.interval;after=CombatMath.Interval(u.definition.interval,(world.Build.Stack(card.id)+1)*value);break;
                    case "C11":stat="对重甲倍率";before=1.5f+world.Build.Stack(card.id)*value;after=before+value;break;
                    case "C12":stat="爆破半径/米";before=u.aoeRadius;after=Mathf.Min(2.1f,1.6f+(world.Build.Stack(card.id)+1)*value)+(world.Build.Stack("L04")>0?world.Build.Value("L04",.4f,1):0);break;
                    case "C13":case "C14":stat="单体恢复/秒";before=u.healing;after=u.definition.healing*(1+(world.Build.Stack(card.id)+1)*value)*ProgressionRules.TierAttack(u.fusion);break;
                }
            }
            if(card.id=="C15")return card.description+"\n人口上限 "+world.Build.PopulationCap+" -> "+Mathf.Min(60,world.Build.PopulationCap+Mathf.Max(1,Mathf.FloorToInt(value)));
            return card.description+"\n局外效力 "+world.Profile.EnhancementPower(card.id).ToString("0.00")+(stat.Length>0?"\n"+count+"名受益 · "+stat+" "+before.ToString("0.#")+" -> "+after.ToString("0.#"):"");
        }
    }
}
