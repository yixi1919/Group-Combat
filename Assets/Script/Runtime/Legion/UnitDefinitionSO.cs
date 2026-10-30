using UnityEngine;

namespace Legion
{
    public enum UnitKind { Shield, Rifle, ArmorBreaker, Grenadier, Medic, Engineer, Crawler, IronShell, Stinger, Bomber, Drone, Hive, Warlord, SiegeBeast, Blade, SoftLarva, ShellWorker, Lantern, SporeMushroom }
    public enum DamageKind { None, Kinetic, Piercing, Explosive }

    public class UnitDefinitionSO : ScriptableObject
    {
        public string id, displayName, prefabKey, spriteKey;
        public string PortraitKey=>IsBoss?"Art/Boss82/"+id:"Art/Slice01/"+System.IO.Path.GetFileName(spriteKey);
        [TextArea] public string description;
        public UnitKind kind;
        public DamageKind damageType;
        public bool heavy, mechanical;
        public float hp, attack, interval, range, speed, armor, healing;
        public int population, aoeLimit = 1;
        [Min(0.1f)] public float visualScale=1;
        public int RosterIndex => kind==UnitKind.Blade?6:(int)kind;
        public bool IsRanged => range>2 || kind==UnitKind.SiegeBeast;
        public bool IsEnemy => kind >= UnitKind.Crawler && kind != UnitKind.Blade;
        public bool IsBoss => kind==UnitKind.Hive || kind==UnitKind.Warlord;
    }
}
