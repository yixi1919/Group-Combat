using UnityEngine;
namespace Legion
{
    public sealed class WaveDefinitionSO : ScriptableObject
    {
        public string id;
        public float start, end, budget;
        public float[] ratios;
    }
}
