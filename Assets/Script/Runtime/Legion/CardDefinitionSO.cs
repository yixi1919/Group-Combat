using System;
using UnityEngine;

namespace Legion
{
    public enum CardCategory { Recruit, Upgrade, Command, Legendary }
    public enum EffectOperation { Add, Multiply, Instant, Spawn, Status }
    [Serializable]
    public sealed class CardEffectDefinition
    {
        public string effectId, targetTag, multiplierGroup, undoRule,visibleText;
        public EffectOperation operation;
        public float value, duration;
        public int maxStacks;
    }
    public sealed class CardDefinitionSO : ScriptableObject
    {
        public string id, displayName, requiredUnit;
        [TextArea] public string description;
        public CardCategory category;
        public bool rare;
        public int weight, maxStacks, requiredCount;
        public CardEffectDefinition[] effects;
        public bool FixedEnhancement=>id=="C33"||id=="C34";
    }
}
