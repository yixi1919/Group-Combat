using UnityEngine;

namespace Legion
{
    public enum UnitKind { Shield, Rifle, ArmorBreaker, Grenadier, Medic, Engineer, Crawler, IronShell, Stinger, Bomber, Drone, Hive, Warlord }
    public enum DamageKind { None, Kinetic, Piercing, Explosive }

    public class UnitDefinitionSO : ScriptableObject
    {
        public string id, displayName, prefabKey, spriteKey;
        [TextArea] public string description;
        public UnitKind kind;
        public DamageKind damageType;
        public bool heavy, mechanical;
        public float hp, attack, interval, range, speed, armor, healing;
        public int population, aoeLimit = 1;
        public bool IsEnemy => kind >= UnitKind.Crawler;
        public bool IsBoss => kind >= UnitKind.Hive;
    }
}
