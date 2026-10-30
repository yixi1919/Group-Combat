using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public static class LegionCardArt
    {
        public static void Decoration(this LegionUi ui,Transform parent,string name,float x,float y,float w,float h)
        {var sprite=LegionUiAssets.Load(name);if(sprite==null)return;var image=ui.Box(parent,"Art-"+name,x,y,w,h).gameObject.AddComponent<Image>();image.sprite=sprite;LegionUiAssets.Style(image);}
        public static void RewardArt(this LegionUi ui,Transform parent,RewardKind kind,int index,float x,float y,float w,float h)
        {
            if(kind==RewardKind.UnitFragment){ui.Portrait(parent,GameBootstrap.Instance.LegionConfig.Unit("U0"+(index+1)).PortraitKey,x,y,w,h);return;}
            if(kind==RewardKind.CommandFragment||kind==RewardKind.EnhancementFragment){ui.Icon(parent,Symbol(kind==RewardKind.CommandFragment?ProgressionRules.CommandId(index):"C"+(index+1).ToString("00")),x,y,w,h);return;}
            ui.Decoration(parent,LegionUiAssets.RewardName(kind),x,y,w,h);
        }
        public static LegionUiIcon.Kind Symbol(string id)
        {
            switch(id)
            {
                case "C08":case "C09":case "C29":case "L01":return LegionUiIcon.Kind.Defense;
                case "C10":case "L02":return LegionUiIcon.Kind.Attack;
                case "C11":case "C23":case "C35":return LegionUiIcon.Kind.Scope;
                case "C12":case "C28":case "C39":case "L04":return LegionUiIcon.Kind.Blast;
                case "C13":case "C20":return LegionUiIcon.Kind.Heal;
                case "C14":case "C21":return LegionUiIcon.Kind.Repair;
                case "C15":case "C18":case "C32":case "C40":return LegionUiIcon.Kind.Population;
                case "C16":case "C17":case "L03":return LegionUiIcon.Kind.Chain;
                case "C19":return LegionUiIcon.Kind.Syringe;
                case "C41":case "C37":return LegionUiIcon.Kind.Rage;
                case "C22":return LegionUiIcon.Kind.Frost;
                case "C24":return LegionUiIcon.Kind.Pulse;
                case "C25":return LegionUiIcon.Kind.Flag;
                case "C26":return LegionUiIcon.Kind.Fusion;
                case "C27":case "C34":return LegionUiIcon.Kind.Target;
                case "C30":return LegionUiIcon.Kind.Defense;
                case "C31":return LegionUiIcon.Kind.Skull;
                case "C33":return LegionUiIcon.Kind.Core;
                case "C38":return LegionUiIcon.Kind.Pulse;
                default:return LegionUiIcon.Kind.Unit;
            }
        }
        public static Color ColorFor(string id)
        {int n=0;foreach(char c in id??"")n=n*31+c;return Color.HSVToRGB((n&255)/255f,.80f,1f);}
        public static void CardArt(this LegionUi ui,Transform parent,CardDefinitionSO card,float x,float y,float w,float h)
        {
            if(card==null)return;
            if(card.category==CardCategory.Recruit){var d=GameBootstrap.Instance.LegionConfig.Unit(card.requiredUnit);ui.Portrait(parent,d.PortraitKey,x,y,w,h);return;}
            var tile=ui.Box(parent,"CardArt-"+card.id,x,y,w,h,new Color(.08f,.20f,.37f));
            var tint=ColorFor(card.id);ui.Frame(tile,new Color(tint.r,tint.g,tint.b,.65f));
            ui.Icon(tile,Symbol(card.id),.07f,.07f,.86f,.86f,Color.white);
        }
    }
}
