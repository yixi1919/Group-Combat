using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public static class LegionUiAssets
    {
        public const string Root="Art/Ui39/Icons/";
        private static readonly Dictionary<string,Sprite> Cache=new Dictionary<string,Sprite>();
        public static readonly string[] Names={"SupplyChest","Coins","Diamonds","Research","Tasks","Expedition","Enhancement","Command","Unit","Attack","Defense","Population","Slots","Codex","Stamina","Heal","Target","Blast","Frost","Fusion","Flag","Repair","Skull","Chain","Rage","Scope","Pulse","Core","Settings","Trophy","AdTicket","Fragment","ChestClosed","ChestReady","ChestOpen","Sweep","Syringe","Share","Video","Clock","Star","Lock","Check"};
        public static void ClearCache()=>Cache.Clear();
        public static Sprite Load(string name)
        {if(Cache.TryGetValue(name,out var sprite)&&sprite!=null)return sprite;sprite=Resources.Load<Sprite>(Root+name);if(sprite!=null)Cache[name]=sprite;return sprite;}
        public static void Style(Image image)
        {image.preserveAspect=true;image.raycastTarget=false;var edge=image.GetComponent<Outline>();if(edge==null)edge=UiSceneComponent.Get<Outline>(image.gameObject);edge.effectColor=Color.black;edge.effectDistance=new Vector2(2,-2);edge.useGraphicAlpha=true;}
        public static string NameFor(LegionUiIcon.Kind kind)
        {switch(kind){case LegionUiIcon.Kind.Task:return "Tasks";case LegionUiIcon.Kind.Supply:return "SupplyChest";case LegionUiIcon.Kind.Diamond:return "Diamonds";default:return kind.ToString();}}
        public static Sprite Icon(LegionUiIcon.Kind kind)=>Load(NameFor(kind));
        public static string RewardName(RewardKind kind)
        {switch(kind){case RewardKind.Coins:return "Coins";case RewardKind.Diamonds:return "Diamonds";case RewardKind.AdTicket:return "AdTicket";case RewardKind.BlindBox:return "SupplyChest";default:return "Fragment";}}
    }
}
