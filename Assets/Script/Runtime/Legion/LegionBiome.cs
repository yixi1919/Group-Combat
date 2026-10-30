using UnityEngine;
namespace Legion
{
    public static class LegionBiome
    {
        public const int Count=10;
        public static readonly string[] Ids={"01_Wasteland","02_RustFrontier","03_RuinedCity","04_ToxicMarsh","05_SteelBase","06_DeepMine","07_Frozen","08_Molten","09_Hive","10_LastFront"};
        public static int ChapterForStage(int stage)=>Mathf.Clamp(stage/8,0,Count-1);
        public static string GroundKey(int stage)=>"Art/Biomes14/"+Ids[ChapterForStage(stage)]+"/Ground";
        public static string ObstacleKey(int stage)=>"Art/Biomes14/"+Ids[ChapterForStage(stage)]+"/Obstacle";
        // Mirror adjacent tiles so their shared edge samples the same source pixels.
        public static Vector3 TileScale(Vector2Int key,Vector2 size)=>new Vector3((key.x&1)==0?size.x:-size.x,(key.y&1)==0?size.y:-size.y,1);
    }
}
