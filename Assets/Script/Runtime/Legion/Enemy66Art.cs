using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public static class Enemy66Art
    {
        static readonly Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
        public static Sprite Creature(string id)=>Get(id,"creatures");
        public static Sprite Effect(string key)=>Get(key,"effects");
        static Sprite Get(string key,string sheet)
        {
            if(sprites.TryGetValue(key,out var value)&&value!=null)return value;
            foreach(var s in Resources.LoadAll<Sprite>("Art/Enemies66/"+sheet))sprites[s.name]=s;
            return sprites.TryGetValue(key,out value)?value:null;
        }
    }
}
