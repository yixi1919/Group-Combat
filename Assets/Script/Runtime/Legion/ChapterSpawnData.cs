using System;
using UnityEngine;
namespace Legion
{
    [Serializable] public sealed class StageSpawnData
    {
        public string sheetName;
        public WaveDefinitionSO[] windows;
        public WaveDefinitionSO At(float time)
        {foreach(var w in windows)if(time>=w.start&&time<w.end)return w;return windows[windows.Length-1];}
    }
    public sealed class ChapterSpawnData:ScriptableObject
    {
        public int chapter;
        public string sourceHash;
        public StageSpawnData[] stages;
        public static ChapterSpawnData Load(int stage)
        {
            int chapter=LegionBiome.ChapterForStage(stage)+1;
            var data=Resources.Load<ChapterSpawnData>("SpawnChapters/Chapter"+chapter.ToString("00"));
            if(data==null||data.chapter!=chapter||data.stages==null||data.stages.Length!=8)
                throw new InvalidOperationException("章节刷怪Excel未正确导入：Chapter"+chapter.ToString("00"));
            return data;
        }
    }
}
