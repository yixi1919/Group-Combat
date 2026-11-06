using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public static class LegionCardArt
    {
        public static void Decoration(this LegionUi ui,Transform parent,string name,float x,float y,float w,float h)
        {var sprite=LegionUiAssets.Load(name);if(sprite==null)return;var image=UiSceneComponent.Get<Image>(ui.Box(parent,"Art-"+name,x,y,w,h).gameObject);image.sprite=sprite;LegionUiAssets.Style(image);}
        public static void RewardArt(this LegionUi ui,Transform parent,RewardKind kind,int index,float x,float y,float w,float h)
        {
            Sprite sprite;
            if(kind==RewardKind.UnitFragment)sprite=GameBootstrap.Instance.Assets.Load<Sprite>(GameBootstrap.Instance.LegionConfig.Unit("U0"+(index+1)).PortraitKey);
            else if(kind==RewardKind.CommandFragment||kind==RewardKind.EnhancementFragment)sprite=LegionUiAssets.Icon(Symbol(kind==RewardKind.CommandFragment?ProgressionRules.CommandId(index):index==46?"C43":"C"+(index+1).ToString("00")));
            else sprite=LegionUiAssets.Load(LegionUiAssets.RewardName(kind));
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,"RewardArt",x,y,w,h).gameObject);image.sprite=image.GetComponent<Ui54Art>()!=null?(Ui54Art.Reward(kind,index)??sprite):sprite;image.preserveAspect=true;image.raycastTarget=false;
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
                case "C42":return LegionUiIcon.Kind.Coins;
                default:return LegionUiIcon.Kind.Unit;
            }
        }
        public static Color ColorFor(string id)
        {int n=0;foreach(char c in id??"")n=n*31+c;return Color.HSVToRGB((n&255)/255f,.80f,1f);}
        public static void CardArt(this LegionUi ui,Transform parent,CardDefinitionSO card,float x,float y,float w,float h)
        {
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,"CardArt",x,y,w,h).gameObject);image.raycastTarget=false;image.preserveAspect=true;
            image.sprite=card==null?null:card.category==CardCategory.Recruit?GameBootstrap.Instance.Assets.Load<Sprite>(GameBootstrap.Instance.LegionConfig.Unit(card.requiredUnit).PortraitKey):LegionUiAssets.Icon(Symbol(card.id));
            if(card!=null&&card.category!=CardCategory.Recruit&&image.GetComponent<Ui54Art>()!=null)image.sprite=Ui54Art.Symbol(Symbol(card.id))??image.sprite;
            if(parent.GetComponent<Ui61ShopRow>()!=null&&card!=null)image.sprite=Ui61Shop.Art(card.category==CardCategory.Recruit?card.requiredUnit:card.id);
            if(card!=null&&card.id=="C43")image.sprite=Resources.Load<Sprite>("Art/Cards83/C43");
            if(card!=null&&card.id=="C44")image.sprite=Resources.Load<Sprite>("Art/Cards90/C44");
            image.enabled=card!=null;
        }
    }
}
