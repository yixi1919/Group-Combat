using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Legion
{
    // A stable binding address; the RectTransform and graphic on this object are the authored UI.
    [DisallowMultipleComponent]
    public sealed class UiSceneNode:MonoBehaviour
    {
        [HideInInspector] public string key;
        [HideInInspector] public int slot;
        [HideInInspector] public Transform logicalParent;
        [Tooltip("Allow game state (rarity, affordability, progress, portraits) to update this graphic.")]
        public bool bindGraphic;
        [Tooltip("Keep the layout/font edited in the scene when binding live data.")]
        public bool preserveDesign=true;
        [Tooltip("Disable to keep this control hidden even when data binding requests it.")]
        public bool visibleWhenBound=true;
        [NonSerialized] internal bool used;
        [NonSerialized] internal UiSceneSnapshot snapshot;
        public bool IsBound=>!UiSceneCanvas.Authoring&&GetComponentInParent<UiSceneCanvas>(true)!=null;
        internal void Prepare(){if(snapshot==null)snapshot=new UiSceneSnapshot(this);used=false;}
        internal void BeginBind(){Prepare();if(bindGraphic)snapshot.ResetGraphic(this);used=true;}
        internal void Restore(){if(preserveDesign&&snapshot!=null)snapshot.Restore(this);}
    }

    internal sealed class UiSceneSnapshot
    {
        readonly Vector2 min,max,pivot,position,size;
        readonly Vector3 scale;
        readonly Quaternion rotation;
        readonly TMP_FontAsset font;
        readonly Material fontMaterial;
        readonly float fontMin,fontMax,fontSize,spacing;
        readonly FontStyles fontStyle;
        readonly FontWeight fontWeight;
        readonly TextAlignmentOptions alignment;
        readonly bool autoSize,wrap;
        readonly TextOverflowModes overflow;
        readonly Sprite sprite;
        readonly Material imageMaterial;
        readonly Color imageColor;
        readonly Image.Type imageType;
        readonly bool aspect;
        readonly float multiplier;
        readonly Color edgeColor;
        readonly Vector2 edgeDistance;
        readonly bool hasEdge,edgeAlpha,edgeEnabled;
        public UiSceneSnapshot(UiSceneNode node)
        {
            var r=(RectTransform)node.transform;min=r.anchorMin;max=r.anchorMax;pivot=r.pivot;position=r.anchoredPosition;size=r.sizeDelta;scale=r.localScale;rotation=r.localRotation;
            var t=node.GetComponent<TMP_Text>();if(t!=null){font=t.font;fontMaterial=t.fontSharedMaterial;fontMin=t.fontSizeMin;fontMax=t.fontSizeMax;fontSize=t.fontSize;fontStyle=t.fontStyle;fontWeight=t.fontWeight;alignment=t.alignment;autoSize=t.enableAutoSizing;wrap=t.enableWordWrapping;overflow=t.overflowMode;spacing=t.characterSpacing;}
            var i=node.GetComponent<Image>();if(i!=null){sprite=i.sprite;imageMaterial=i.material;imageColor=i.color;imageType=i.type;aspect=i.preserveAspect;multiplier=i.pixelsPerUnitMultiplier;}
            var e=node.GetComponent<Outline>();if(e!=null){hasEdge=true;edgeColor=e.effectColor;edgeDistance=e.effectDistance;edgeAlpha=e.useGraphicAlpha;edgeEnabled=e.enabled;}
        }
        public void Restore(UiSceneNode node)
        {
            var r=(RectTransform)node.transform;
            // Native layout groups own their children's placement; ScrollRect owns content position.
            bool layout=r.parent!=null&&((r.parent.GetComponent<LayoutGroup>()?.isActiveAndEnabled??false)||(r.parent.GetComponent<UiSceneListLayout>()?.isActiveAndEnabled??false));
            bool scroll=r.parent!=null&&r.parent.GetComponent<ScrollRect>()?.content==r;
            if(!layout){r.anchorMin=min;r.anchorMax=max;r.pivot=pivot;r.sizeDelta=size;if(!scroll)r.anchoredPosition=position;}
            if(node.GetComponent<LegionChestGlow>()==null){r.localScale=scale;r.localRotation=rotation;}
            var t=node.GetComponent<TMP_Text>();if(t!=null){t.font=font;t.fontSharedMaterial=fontMaterial;t.fontSizeMin=fontMin;t.fontSizeMax=fontMax;t.fontSize=fontSize;t.fontStyle=fontStyle;t.fontWeight=fontWeight;t.alignment=alignment;t.enableAutoSizing=autoSize;t.enableWordWrapping=wrap;t.overflowMode=overflow;t.characterSpacing=spacing;}
            if(!node.bindGraphic)ResetGraphic(node);
            var edge=node.GetComponent<Outline>();if(hasEdge&&edge!=null){edge.effectColor=edgeColor;edge.effectDistance=edgeDistance;edge.useGraphicAlpha=edgeAlpha;edge.enabled=edgeEnabled;}
        }
        public void ResetGraphic(UiSceneNode node){var image=node.GetComponent<Image>();if(image!=null){image.sprite=sprite;image.material=imageMaterial;image.color=imageColor;image.type=imageType;image.preserveAspect=aspect;image.pixelsPerUnitMultiplier=multiplier;}}
    }

    public static class UiSceneComponent
    {
        public static T Get<T>(GameObject go) where T:Component
        {
            var found=go.GetComponent<T>();if(found!=null){if(found is Button button&&go.GetComponent<UiSceneNode>()?.IsBound==true)button.onClick.RemoveAllListeners();return found;}
            if(!UiSceneCanvas.Authoring&&go.GetComponentInParent<UiSceneCanvas>(true)!=null)throw new InvalidOperationException("Missing serialized UI component "+typeof(T).Name+" on "+go.name);
            return go.AddComponent<T>();
        }
    }
}
