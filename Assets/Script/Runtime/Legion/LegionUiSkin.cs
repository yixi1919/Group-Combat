using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public static class LegionUiSkin
    {
        public const string Root="Art/Ui39/Skins/";
        public static readonly string[] Names={"Background","Panel","Inset","ButtonBlue","ButtonGold","ButtonGreen","ButtonDisabled","TabIdle","TabSelected","CardCommon","CardRare","CardLegendary","HudBar","ProgressTrack","ProgressFill","SliderHandle","Divider","BackgroundTasks","BackgroundExpedition","BackgroundSupply"};
        private static readonly Color[] panels={new Color(.51f,.38f,.29f),new Color(.29f,.35f,.25f),new Color(.48f,.42f,.54f),new Color(.26f,.40f,.35f)};
        private static readonly Color[] insets={new Color(.89f,.75f,.56f),new Color(.66f,.72f,.56f),new Color(.67f,.60f,.73f),new Color(.82f,.89f,.71f)};
        public static Color PanelColor(int theme)=>panels[Mathf.Clamp(theme,0,3)];
        public static Color InsetColor(int theme)=>insets[Mathf.Clamp(theme,0,3)];
        public static string BackgroundName(int theme)=>theme==0?"BackgroundTasks":theme==1?"BackgroundExpedition":theme==3?"BackgroundSupply":"Background";
        private static readonly Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
        private static readonly Dictionary<TMP_FontAsset,Material> textMaterials=new Dictionary<TMP_FontAsset,Material>();
        public static void ClearSpriteCache()=>sprites.Clear();
        public static Sprite Load(string name)
        {
            if(sprites.TryGetValue(name,out var sprite)&&sprite!=null)return sprite;
            var all=Resources.LoadAll<Sprite>(Root+name);if(all.Length==0){Debug.LogError("Missing UI39 skin: "+name);return null;}sprite=all[0];sprites[name]=sprite;return sprite;
        }
        public static void Apply(Image image,string name,Color? tint=null)
        {var shop=image.GetComponent<Ui61ShopSkin>();if(shop!=null){shop.Apply(image,name);return;}var research=image.GetComponent<Ui55Skin>();if(research!=null){research.Apply(image,name);return;}var custom=image.GetComponent<Ui54Skin>();if(custom!=null){custom.Apply(image,name);return;}image.sprite=Load(name);image.type=name.StartsWith("Background")?Image.Type.Simple:Image.Type.Sliced;image.pixelsPerUnitMultiplier=5;image.color=name=="ButtonDisabled"?new Color(.37f,.39f,.42f):(tint??Color.white);
            if(!name.StartsWith("Background")&&name!="ProgressFill"&&name!="Divider"){var edge=UiSceneComponent.Get<UnityEngine.UI.Outline>(image.gameObject);edge.effectColor=Color.black;edge.effectDistance=new Vector2(2.5f,-2.5f);edge.useGraphicAlpha=true;}}
        public static void Outline(TMP_Text text)
        {
            if(text.font==null)return;
            if(!textMaterials.TryGetValue(text.font,out var material)||material==null)
            {material=new Material(text.font.material){name="UI39 shared black text outline",hideFlags=HideFlags.HideAndDontSave};material.SetFloat(ShaderUtilities.ID_FaceDilate,.12f);material.SetFloat(ShaderUtilities.ID_OutlineWidth,.24f);material.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);material.EnableKeyword("OUTLINE_ON");textMaterials[text.font]=material;}
            text.fontSharedMaterial=material;
        }
        public static bool IsDarkOverlay(Color color)=>color.r<.01f&&color.g<.01f&&color.b<.01f;
        public static void Box(Image image,string name,float w,float h,Color color,int theme=2)
        {
            if(name=="Content"){image.color=Color.clear;return;}
            if(IsDarkOverlay(color)){image.color=color;return;}
            string skin=name=="Background"||name.StartsWith("Legion")&&w>=.95f&&h>=.95f?BackgroundName(theme):name=="Handle"?"SliderHandle":name.Contains("Track")?"ProgressTrack":name=="Fill"||name=="Experience"||name=="BossHealth"||name=="StaminaFill"?"ProgressFill":h>0&&h<.015f?"Divider":color==LegionUi.Ink||name=="CommandDeck"||name=="Telemetry"?"HudBar":color==LegionUi.Paper?"Inset":"Panel";
            Color tint=Color.white;
            if(skin=="Inset")tint=InsetColor(theme);
            if(skin=="Panel")tint=color==LegionUi.Panel?PanelColor(theme):color;
            if(skin=="ProgressFill")tint=color;
            tint.a=color.a;Apply(image,skin,tint);
        }
        public static string RarityFrame(Color color)=>color.r>.75f&&color.g>.55f&&color.b<.65f?"CardLegendary":color.r>.55f&&color.b>.75f?"CardRare":"CardCommon";
    }
}


