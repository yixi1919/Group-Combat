using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
namespace Legion
{
    // A missing glyph promotes the entire label to one complete font, rather than mixing fallback faces.
    public static class UniformTextFont
    {
        static bool updating;
        static readonly Regex Tags=new Regex("<[^>]*>");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Initialize()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
            foreach(var text in Resources.FindObjectsOfTypeAll<TMP_Text>())OnTextChanged(text);
        }
        static bool Covers(TMP_FontAsset font,string text)
        {
            if(font==null)return false;
            foreach(char c in text)if(!char.IsWhiteSpace(c)&&!char.IsControl(c)&&!font.HasCharacter(c,false,true))return false;
            return true;
        }
        static void Collect(TMP_FontAsset font,List<TMP_FontAsset> fonts)
        {
            if(font==null||fonts.Contains(font))return;fonts.Add(font);
            if(font.fallbackFontAssetTable!=null)foreach(var child in font.fallbackFontAssetTable)Collect(child,fonts);
        }
        static void OnTextChanged(Object obj)
        {
            var text=obj as TMP_Text;if(updating||text==null||text.font==null)return;
            string visible=Tags.Replace(text.text??"","");if(Covers(text.font,visible))return;
            updating=true;
            try
            {
                var fonts=new List<TMP_FontAsset>();Collect(text.font,fonts);Collect(TMP_Settings.defaultFontAsset,fonts);
                foreach(var font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())Collect(font,fonts);
                foreach(var font in fonts)if(Covers(font,visible))
                {
                    float outline=text.outlineWidth;Color color=text.outlineColor;
                    text.font=font;text.fontSharedMaterial=font.material;text.outlineWidth=outline;text.outlineColor=color;
                    text.SetAllDirty();break;
                }
            }
            finally{updating=false;}
        }
    }
}
