namespace Legion
{
    public static class EnemyRatings82
    {
        public static string Health(UnitDefinitionSO d)=>d.IsBoss?"极高":d.hp<=10?"极低":d.hp<=60?"低":d.hp<=120?"中等":d.hp<=250?"高":"极高";
        public static string Armor(UnitDefinitionSO d)=>d.armor<=0?"无甲":d.armor<=10?"低":d.armor<=25?"中等":d.armor<=40?"高":"极高";
        public static string Attack(UnitDefinitionSO d)=>d.kind==UnitKind.Lantern?"极高":d.kind==UnitKind.SporeMushroom?"高":d.attack<=5?"低":d.attack<=12?"中等":d.attack<=25?"高":"极高";
        public static string Speed(UnitDefinitionSO d)=>d.speed<=1.3f?"慢":d.speed<=2.5f?"中等":d.speed<=3.5f?"快":"极快";
    }
}
