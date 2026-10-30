using UnityEngine;
namespace Legion
{
    public enum BattleOutcome { Running, Victory, Defeat }
    public static class CombatMath
    {
        public static float Damage(float attack, DamageKind kind, bool heavy, float armor, float penetration = 0, float reduction = 0, float vulnerability = 0, float heavyBonus = 0)
        {
            if (kind == DamageKind.None || attack <= 0) return 0;
            float tag = kind == DamageKind.Kinetic ? (heavy ? 0.75f : 1f) : kind == DamageKind.Piercing ? (heavy ? 1.5f + heavyBonus : 0.85f) : (heavy ? 0.8f : 1.35f);
            return Mathf.Max(1, attack * tag * 100f / (100f + Mathf.Max(0, armor - penetration)) * (1 - Mathf.Clamp01(reduction)) * (1 + vulnerability));
        }
        public static float GrenadeDamage(float attack,bool heavy,float armor,float reduction=0)
        {return attack<=0?0:Mathf.Max(1,attack*(heavy?.33f:1)*100f/(100f+Mathf.Max(0,armor))*(1-Mathf.Clamp01(reduction)));}
        public static float AttackGrowth(int level, int star, float tech, float runBonus) => (1 + 0.025f * (Mathf.Clamp(level,1,30)-1)) * (1 + 0.08f*(Mathf.Clamp(star,1,5)-1)) * (1+tech) * (1+runBonus);
        public static float HealthGrowth(int level, int star, float runBonus) => (1 + 0.04f * (Mathf.Clamp(level,1,30)-1)) * (1 + 0.08f*(Mathf.Clamp(star,1,5)-1)) * (1+runBonus);
        public static float Interval(float basis, float speedBonus) => basis / (1 + Mathf.Clamp(speedBonus,0,1));
        public static float Speed(float basis, float multiplier) => basis * Mathf.Clamp(multiplier,0.5f,1.6f);
        public static int ExperienceNeeded(int level) => 15 + 13*(Mathf.Max(1,level)-1);
        public static float EnemyCountMultiplier(float seconds) => seconds<180?.5f:seconds<420?1:2;
        public static int ProgressStarMask(float seconds,bool victory)=>victory?7:seconds>=400?3:seconds>=200?1:0;
        public static BattleOutcome Outcome(int aliveAllies, bool finalBossDead, float gameTime)
        {
            if (aliveAllies == 0) return BattleOutcome.Defeat;
            if (finalBossDead && gameTime <= 600.0001f) return BattleOutcome.Victory;
            return gameTime >= 600 ? BattleOutcome.Defeat : BattleOutcome.Running;
        }
        public static float FailureRewardFactor(float seconds) => Mathf.Clamp(seconds/600f,0,0.5f);
    }
}
