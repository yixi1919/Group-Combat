namespace Legion
{
    public class EnemyDefinitionSO : UnitDefinitionSO
    {
        [UnityEngine.Min(1)] public int spawnCount=1;
        public int threat;
        public float experience;
        public float teachingWarning=1, teachingDuration=4.5f, teachingProjectileSpeed=2.4f,teachingProjectileLife=6;
        public float teachingRadiusX=1.4f,teachingRadiusY=.9f;
    }
}
