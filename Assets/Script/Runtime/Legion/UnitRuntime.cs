using UnityEngine;
namespace Legion
{
    /// <summary>Mutable entity state. Definition assets remain immutable throughout a run.</summary>
    public sealed class UnitRuntime
    {
        public readonly int slot;
        public int entityId, generation, targetSlot = -1, targetGeneration, fusion = 1, population;
        public UnitDefinitionSO definition;
        public bool active, summoned, isDecoy, windingUp, isArmed,isElite;
        public int summonerId, formationSeat=-1;
        public float meleeHoldUntil,lastMeleeAttack=-100;public int furyStacks;
        public float targetLockedUntil,stationedUntil,knockedUntil,focusUntil,ironFistUntil;
        public Vector2 knockVelocity;
        public bool deathExplosionTriggered;
        public Vector2 position, previousPosition, direction = Vector2.down, chargeOrigin, chargeDirection;
        public float hp, maxHp, attack, interval, range, speed, armor, healing, aoeRadius, shield;
        public float nextAttack, nextAcquire, windupEnds, frozenUntil, slowUntil, stimulantUntil, smokeUntil, armorBreakUntil, shieldUntil, expiry;
        public float nextSkill, nextSecondary, nextSummon, recoveringUntil, poisonLastHit = -100, lastWarningHit = -100, chargeTravel, lastDamageTime, stuckTime;
        public int chargeCastId, aoeLimit, lastAreaGroup;
        public int windupTargetSlot=-1,windupTargetGeneration;
        public float hiveContactUntil,warlordContactUntil,retreatUntil,nextRetreat;
        public float damageDone, healingDone;
        public string lastDamageSource;
        public bool teachingCasting;
        public float teachingEnds,sporeLastHit=-100;
        public int barrageShotsRemaining;public float nextBarrage,barrageNextShot,barrageAngle;
        public Vector2 teachingAim;
        public UnitRuntime(int slot) { this.slot = slot; }
        public bool Alive => active && hp > 0;
        public bool IsEnemy => definition != null && definition.IsEnemy;
        public bool IsBoss => definition != null && definition.IsBoss;
        public float VisualScale=>(fusion==3?1.35f:fusion==2?1.18f:1)*(isElite?1.6f:1)*(definition!=null?Mathf.Max(.1f,definition.visualScale):1);
        public float FootRadius=>(IsBoss?.30f:.13f)*VisualScale*(definition!=null&&definition.kind==UnitKind.SoftLarva?2:1);
        public bool Mechanical => definition != null && definition.mechanical;
        public void Reset(UnitDefinitionSO source, int id, Vector2 point, float now)
        {
            meleeHoldUntil=0;lastMeleeAttack=-100;furyStacks=0;
            barrageShotsRemaining=0;nextBarrage=now+5;barrageNextShot=barrageAngle=0;
            teachingCasting=false;teachingEnds=0;teachingAim=Vector2.zero;sporeLastHit=-100;
            targetLockedUntil=stationedUntil=knockedUntil=focusUntil=ironFistUntil=0;knockVelocity=Vector2.zero;deathExplosionTriggered=false;
            generation++; entityId = id; definition = source; active = true; hp = 0; maxHp = 0;
            position = previousPosition = point; targetSlot = -1; targetGeneration = 0; fusion = 1; population = source.population;
            direction = Vector2.down; summoned = isDecoy = windingUp = isArmed = isElite = false; summonerId = 0; formationSeat=-1;
            nextAttack = now + 0.15f; nextAcquire = now + (slot % 4)*0.05f;
            windupEnds = frozenUntil = slowUntil = stimulantUntil = smokeUntil = armorBreakUntil = shieldUntil = expiry = shield = 0;
            nextSkill = now + (source.kind == UnitKind.Hive ? 8 : 10); nextSecondary = now+12; nextSummon=now+20; recoveringUntil=now+(source.IsBoss?2:0);
            if(source.kind==UnitKind.Lantern)nextSkill=now+3;
            if(source.kind==UnitKind.SporeMushroom)nextSkill=now+4;
            chargeCastId = lastAreaGroup = 0; chargeTravel=stuckTime=damageDone=healingDone=0;
            windupTargetSlot=-1;windupTargetGeneration=0;
            hiveContactUntil=warlordContactUntil=retreatUntil=nextRetreat=0;
            poisonLastHit=lastWarningHit=-100; lastDamageTime=0; lastDamageSource="";
        }
    }
}
