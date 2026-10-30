from pathlib import Path
p=Path('Assets/Script/Runtime/Legion/LegionUi.cs');s=p.read_text(encoding='utf-8-sig').replace('using UnityEngine.Events;','using UnityEngine.Events;\nusing System;\nusing System.Linq;\nusing System.Runtime.CompilerServices;\nusing System.Collections.Generic;')
s=s.replace('public readonly TMP_FontAsset Font;','public readonly TMP_FontAsset Font;\n        public readonly UiSceneCanvas SceneCanvas;\n        public bool SceneBound=>SceneCanvas!=null&&!UiSceneCanvas.Authoring;\n        private readonly Dictionary<string,int> captureSlots=new Dictionary<string,int>();')
s=s.replace('            Font=font;var go=', '''            Font=font;SceneCanvas=parent.GetComponentInChildren<UiSceneCanvas>(true);
            if(SceneCanvas!=null&&!UiSceneCanvas.Authoring){Root=SceneCanvas.safeArea;SceneCanvas.BeginShell();return;}
            if(Application.isPlaying&&!UiSceneCanvas.Authoring)throw new InvalidOperationException("This scene is missing its serialized UI canvas.");
            var go=''')
s=s.replace('Color? color=null)\n        {\n            var go=new GameObject(name,typeof(RectTransform));','Color? color=null,[CallerMemberName]string member="",string kind="Box")\n        {\n            string key=UiSceneCanvas.Key(kind,member,name);\n            if(SceneBound)return SceneCanvas.Bind(parent,key,name);\n            var go=new GameObject(name,typeof(RectTransform));')
s=s.replace('            if(color.HasValue){var image=go.AddComponent<Image>();','''            var node=go.AddComponent<UiSceneNode>();node.key=key;node.logicalParent=parent;string address=parent.GetInstanceID()+"/"+key;node.slot=captureSlots.TryGetValue(address,out int next)?next:0;captureSlots[address]=node.slot+1;
            if(color.HasValue){var image=go.AddComponent<Image>();''')
s=s.replace('TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft)\n        {\n            var r=Box(parent,"Text",x,y,w,h);','TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft,[CallerMemberName]string member="")\n        {\n            var r=Box(parent,"Text",x,y,w,h,null,member,"Text");if(SceneBound){var bound=r.GetComponent<TMP_Text>();bound.text=value;bound.color=color??Color.white;return bound;}')
s=s.replace('bool enabled=true,int size=30)\n        {\n            var r=Box(parent,label,x,y,w,h,Panel);','''bool enabled=true,int size=30,[CallerMemberName]string member="")
        {
            var r=Box(parent,label,x,y,w,h,Panel,member,"Button");
            if(SceneBound){var button=r.GetComponent<Button>();button.onClick.RemoveAllListeners();button.onClick.AddListener(action);button.interactable=enabled;Text(r,label,.045f,.055f,.91f,.89f,size,enabled?TextInk:Muted,TextAlignmentOptions.Center,"ButtonLabel");return button;}
            ''')
# The authoring button label must use the same binding address as the runtime path.
s=s.replace('TextAlignmentOptions.Center);buttonText.fontStyle=FontStyles.Bold;return b;','TextAlignmentOptions.Center,"ButtonLabel");buttonText.fontStyle=FontStyles.Bold;return b;')
s=s.replace('public RectTransform Modal(string id)','public RectTransform Modal(string id,string variant=null)')
s=s.replace('{var r=Box(Root,id,0,0,1,1,new Color(Paper.r,Paper.g,Paper.b,.995f));','{var r=SceneBound?SceneCanvas.OpenDialog(variant??id):Box(Root,id,0,0,1,1,new Color(Paper.r,Paper.g,Paper.b,.995f));')
s=s.replace('public RectTransform Popup(string id,out RectTransform content,float width=.9f,float height=.44f)','public RectTransform Popup(string id,out RectTransform content,float width=.9f,float height=.44f)')
s=s.replace('var overlay=Box(Root,id,0,0,1,1,new Color(0,0,0,.65f));','var overlay=SceneBound?SceneCanvas.OpenDialog(id):Box(Root,id,0,0,1,1,new Color(0,0,0,.65f));')
s=s.replace('Box(parent,"Portrait",x,y,w,h);','Box(parent,"Portrait",x,y,w,h,null,"Portrait","Portrait");')
s=s.replace('Box(parent,"Icon-"+kind,x,y,w,h);','Box(parent,"Icon-"+kind,x,y,w,h,null,"Icon","Icon");')
s=s.replace('var content=Box(r,"Content",0,1,1,0);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,contentHeight);scroll.content=content;return content;','var content=Box(r,"Content",0,1,1,0);if(!SceneBound){content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,contentHeight);}scroll.content=content;return content;')
s=s.replace('s.minValue=min;s.maxValue=max;s.value=value;','s.onValueChanged.RemoveAllListeners();s.minValue=min;s.maxValue=max;s.SetValueWithoutNotify(value);')
s=s.replace('b.onClick.AddListener(action);\n            Icon','b.onClick.RemoveAllListeners();b.onClick.AddListener(action);\n            Icon')
s=s.replace('        private static bool LightSurface', '''        public void BeginPage(string id,RectTransform host){if(SceneBound)SceneCanvas.BeginPage(id,host);}
        public void ResetRegion(Transform root,string name){if(SceneBound)SceneCanvas.ResetRegion(root,name);}
        public void Flush(){if(SceneBound)SceneCanvas.Flush();}
        private static bool LightSurface''')
p.write_text(s,encoding='utf8')
# Reuse baked components. Raw construction remains only in the editor-authoring path.
import re
files=list(Path('Assets/Script/Runtime/Legion').glob('*.cs'))
uiTypes={'Image','Button','TextMeshProUGUI','RectMask2D','ScrollRect','Slider','UiPanel','LegionUiIcon','AspectRatioFitter','LegionCommandPointer','LegionChoiceGuard','LegionSettingsSession','CanvasGroup','Outline','LegionChestGlow'}
for p in files:
 s=p.read_text(encoding='utf-8-sig')
 for typ in uiTypes:
  s=re.sub(r'([A-Za-z_][A-Za-z_0-9]*(?:\.gameObject)?)\.AddComponent<'+typ+r'>\(\)',lambda m:'UiSceneComponent.Get<'+typ+'>('+m.group(1)+')',s)
 p.write_text(s,encoding='utf8')
