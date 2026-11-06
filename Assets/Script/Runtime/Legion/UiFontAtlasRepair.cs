using TMPro;
using UnityEngine;
namespace Legion
{
    // Serialized text styles must use the atlas belonging to their selected font.
    public sealed class UiFontAtlasRepair:MonoBehaviour
    {
        readonly System.Collections.Generic.Dictionary<long,Material> repaired=new System.Collections.Generic.Dictionary<long,Material>();
        void OnDestroy(){foreach(var material in repaired.Values)if(material!=null)Destroy(material);}
        void OnEnable(){Canvas.willRenderCanvases+=Repair;}
        void OnDisable(){Canvas.willRenderCanvases-=Repair;}
        void Repair()
        {
            foreach(var text in GetComponentsInChildren<TMP_Text>(true))
            {
                var font=text.font;var material=text.fontSharedMaterial;
                if(font==null||material==null||font.atlasTexture==null||material.mainTexture==font.atlasTexture)continue;
                // Preserve the authored SDF appearance while rebinding atlas dimensions and metrics.
                long key=((long)font.GetInstanceID()<<32)^(uint)material.GetInstanceID();
                Material fixedMaterial;if(!repaired.TryGetValue(key,out fixedMaterial))
                {
                fixedMaterial=new Material(font.material){name=material.name+" (Atlas repaired)"};
                foreach(var property in new[]{ShaderUtilities.ID_OutlineWidth,ShaderUtilities.ID_FaceDilate})if(material.HasProperty(property))fixedMaterial.SetFloat(property,material.GetFloat(property));
                foreach(var property in new[]{ShaderUtilities.ID_OutlineColor,ShaderUtilities.ID_FaceColor})if(material.HasProperty(property))fixedMaterial.SetColor(property,material.GetColor(property));
                repaired.Add(key,fixedMaterial);
                }
                text.fontSharedMaterial=fixedMaterial;text.UpdateMeshPadding();text.SetAllDirty();
            }
        }
    }
}
