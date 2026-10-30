using UnityEngine;
namespace Legion
{
    public sealed class WaveDefinitionSO : ScriptableObject
    {
        public string id;
        public float start, end, budget;
        public float[] ratios;
        // Legacy assets omit IDs and use E01..E05 in that order.
        public string[] enemyIds;
    }
}
