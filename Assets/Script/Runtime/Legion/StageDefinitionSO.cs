using UnityEngine;
namespace Legion
{
    public sealed class StageDefinitionSO : ScriptableObject
    {
        public string id, displayName, mechanic;
        public int index, coins, fragments;
        public float multiplier;
        public float enemyHealthScale=1,enemyDamageScale=1,bossHealthScale=1,budgetScale=1;
        public float enemyDamageTakenMultiplier=1;
        [Min(.01f)] public float enemyStrength=1;
    }
}
