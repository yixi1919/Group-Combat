using System;
using System.Collections.Generic;
using UnityEngine;

namespace Legion
{
    public sealed class LegionGameConfig : ScriptableObject
    {
        public int schemaVersion = 1;
        public string balanceVersion, contentHash, sourceHash;
        public UnitDefinitionSO[] units;
        public CardDefinitionSO[] cards;
        public WaveDefinitionSO[] waves;
        public StageDefinitionSO[] stages;
        public int[] levelCosts, starFragments, starCoins;
        public float[] starMultipliers;
        public CsvTableAsset[] sourceTables;
    }

    public sealed class LegionConfigRepository
    {
        public LegionGameConfig Data { get; }
        private readonly Dictionary<string, UnitDefinitionSO> units = new Dictionary<string, UnitDefinitionSO>();
        private readonly Dictionary<string, CardDefinitionSO> cards = new Dictionary<string, CardDefinitionSO>();
        public LegionConfigRepository(LegionGameConfig data)
        {
            Data = data != null ? data : throw new ArgumentNullException(nameof(data));
            Validate(data);
            foreach (var u in data.units) units.Add(u.id, u);
            foreach (var c in data.cards) cards.Add(c.id, c);
        }
        public UnitDefinitionSO Unit(string id) => units[id];
        public CardDefinitionSO Card(string id) => cards.TryGetValue(id, out var value) ? value : null;
        public static void Validate(LegionGameConfig data)
        {
            if (data.units == null || data.units.Length < 13 || data.cards == null || data.cards.Length < 44 || data.stages == null || data.stages.Length != ProgressionRules.StageCount || data.waves == null || data.waves.Length != 20)
                throw new InvalidOperationException("Legion config must contain at least 13 entities and 44 cards, with 80 stages and 20 waves.");
            var ids = new HashSet<string>();
            foreach (var u in data.units)
                if (u == null || !ids.Add(u.id) || u.hp <= 0 || u.interval <= 0 || u.range < 0 || u.speed <= 0 || (!u.IsEnemy && u.population <= 0) || string.IsNullOrEmpty(u.prefabKey))
                    throw new InvalidOperationException("Invalid/duplicate unit configuration.");
            foreach (var c in data.cards)
                if (c == null || !ids.Add(c.id) || c.weight <= 0 || c.maxStacks <= 0 || (!string.IsNullOrEmpty(c.requiredUnit) && !ids.Contains(c.requiredUnit)))
                    throw new InvalidOperationException("Invalid card or reference.");
            foreach (var w in data.waves)
            {
                float sum = 0;
                if (w == null || w.ratios == null || w.ratios.Length < 1 || (w.enemyIds!=null&&w.enemyIds.Length>0?w.enemyIds.Length!=w.ratios.Length:w.ratios.Length!=5) || w.end <= w.start || w.budget < 0) throw new InvalidOperationException("Invalid wave.");
                if(w.enemyIds!=null)foreach(var id in w.enemyIds){var enemy=Array.Find(data.units,x=>x.id==id);if(enemy==null||!enemy.IsEnemy||enemy.IsBoss)throw new InvalidOperationException("Invalid wave enemy: "+id);}
                foreach (var ratio in w.ratios) { if (ratio < 0) throw new InvalidOperationException("Negative ratio."); sum += ratio; }
                if (Mathf.Abs(sum - 1) > 0.0001f) throw new InvalidOperationException("Wave ratios must sum to one.");
            }
            foreach (var s in data.stages) if (s == null || !ids.Add(s.id) || s.multiplier <= 0 || s.coins < 0 || s.fragments < 0) throw new InvalidOperationException("Invalid stage.");
        }
    }
}

