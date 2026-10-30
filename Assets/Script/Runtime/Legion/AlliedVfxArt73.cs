using System;
using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public static class AlliedVfxArt73
    {
        static readonly Dictionary<string,Sprite[]> cache=new Dictionary<string,Sprite[]>();
        public static Sprite[] Frames(string key)
        {
            if(cache.TryGetValue(key,out var frames)&&frames.Length>0&&frames[0]!=null)return frames;
            frames=Resources.LoadAll<Sprite>("Art/Allied73/"+key);Array.Sort(frames,(a,b)=>string.CompareOrdinal(a.name,b.name));cache[key]=frames;return frames;
        }
        public static Sprite Frame(string key,float age,float fps=24)
        {var frames=Frames(key);return frames.Length==0?null:frames[Mathf.Clamp(Mathf.FloorToInt(Mathf.Max(0,age)*fps),0,frames.Length-1)];}
        public static string Prefix(UnitKind kind)
        {
            switch(kind){case UnitKind.Shield:return "U01";case UnitKind.Rifle:return "U02";case UnitKind.ArmorBreaker:return "U03";case UnitKind.Grenadier:return "U04";case UnitKind.Medic:return "U05";case UnitKind.Engineer:return "U06";case UnitKind.Blade:return "U07";default:return "U02";}
        }
        public static string ProjectileKey(UnitKind kind)
        {switch(kind){case UnitKind.Rifle:return "U02_Bullet";case UnitKind.ArmorBreaker:return "U03_Piercer";case UnitKind.Grenadier:return "U04_Grenade";case UnitKind.Engineer:return "U06_Spark";default:return Prefix(kind)+"_Impact";}}
    }
}
