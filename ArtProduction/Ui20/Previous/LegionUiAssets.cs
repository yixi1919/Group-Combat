using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public static class LegionUiAssets
    {
        public const string Root="Art/Ui15/";
        private static readonly Dictionary<string,Sprite> Cache=new Dictionary<string,Sprite>();
        public static readonly string[] Names={"SupplyChest","Coins","Diamonds","Research","Tasks","Expedition","Enhancement","Command","Unit","Attack","Defense","Population","Slots","Codex","Stamina","Heal","Target","Blast","Frost","Fusion","Flag","Repair","Skull","Chain","Rage","Scope","Pulse","Core","Settings","Trophy","AdTicket","Fragment","ChestClosed","ChestReady","ChestOpen","Sweep","Syringe"};
        public static Sprite Load(string name)
        {if(Cache.TryGetValue(name,out var sprite)&&sprite!=null)return sprite;sprite=Resources.Load<Sprite>(Root+name);if(sprite!=null)Cache[name]=sprite;return sprite;}
        public static string NameFor(LegionUiIcon.Kind kind)
        {switch(kind){case LegionUiIcon.Kind.Task:return "Tasks";case LegionUiIcon.Kind.Supply:return "SupplyChest";case LegionUiIcon.Kind.Diamond:return "Diamonds";default:return kind.ToString();}}
        public static Sprite Icon(LegionUiIcon.Kind kind)=>Load(NameFor(kind));
        public static string RewardName(RewardKind kind)
        {switch(kind){case RewardKind.Coins:return "Coins";case RewardKind.Diamonds:return "Diamonds";case RewardKind.AdTicket:return "AdTicket";case RewardKind.BlindBox:return "SupplyChest";default:return "Fragment";}}
    }
}
