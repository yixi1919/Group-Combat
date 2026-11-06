using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [DisallowMultipleComponent]
    public sealed class UiSceneCanvas:MonoBehaviour
    {
        [Serializable] public sealed class View{public string id;public RectTransform root;}
        public RectTransform safeArea;
        public List<View> pages=new List<View>();
        public List<View> dialogs=new List<View>();
        [Tooltip("Shown in the editor. Runtime navigation selects the active page.")]public string editorPage="Research";
        public static bool Authoring;
        private readonly Dictionary<string,int> cursors=new Dictionary<string,int>();
        private readonly HashSet<UiSceneNode> touched=new HashSet<UiSceneNode>();
        private View currentPage;
        private bool flushing;
        private bool initialized;
        public void InitializeBinding(){if(initialized)return;initialized=true;foreach(var view in pages.Concat(dialogs))view.root.gameObject.SetActive(false);foreach(var n in GetComponentsInChildren<UiSceneNode>(true))n.Prepare();}
        private void Awake(){if(Application.isPlaying){var canvas=GetComponent<Canvas>();if(canvas!=null)canvas.renderMode=RenderMode.ScreenSpaceOverlay;InitializeBinding();}}
        private void OnEnable(){Canvas.willRenderCanvases+=Flush;}
        private void OnDisable(){Canvas.willRenderCanvases-=Flush;}
        public static string Key(string kind,string member,string name)
        {
            if(kind=="Text"||kind=="Button"||kind=="Icon"||kind=="Portrait")return kind+"/"+member;
            return kind+"/"+member+"/"+Regex.Replace(name??"",@"\d+", "#");
        }
        public void ResetTree(Transform root)
        {
            foreach(var n in root.GetComponentsInChildren<UiSceneNode>(true)){n.Prepare();n.used=n.transform==root;if(!n.used)n.gameObject.SetActive(false);touched.Add(n);}
            cursors.Clear();
        }
        public void BeginShell(){cursors.Clear();foreach(var n in safeArea.GetComponentsInChildren<UiSceneNode>(true))if(!UnderLibrary(n.transform)){n.Prepare();if(n.transform==safeArea)n.used=true;touched.Add(n);}}
        private bool UnderLibrary(Transform target)=>pages.Concat(dialogs).Any(v=>target==v.root||target.IsChildOf(v.root));
        public void BeginPage(string id,RectTransform host)
        {
            Flush();
            if(currentPage!=null)while(host.childCount>0)host.GetChild(0).SetParent(currentPage.root,false);
            currentPage=pages.FirstOrDefault(v=>v.id==id)??throw new InvalidOperationException("UI scene page missing: "+id);
            var source=currentPage.root;host.anchorMin=source.anchorMin;host.anchorMax=source.anchorMax;host.offsetMin=source.offsetMin;host.offsetMax=source.offsetMax;
            while(source.childCount>0)source.GetChild(0).SetParent(host,false);
            ResetTree(host);
        }
        private Transform Logical(Transform parent)
        {
            if(currentPage!=null&&parent==safeArea.Find("Content"))return currentPage.root;
            return parent;
        }
        public RectTransform Bind(Transform parent,string key,string name)
        {
            var logical=Logical(parent);string cursor=logical.GetInstanceID()+"/"+key;int slot=cursors.TryGetValue(cursor,out int value)?value:0;cursors[cursor]=slot+1;
            var nodes=GetComponentsInChildren<UiSceneNode>(true);var node=nodes.FirstOrDefault(n=>n.logicalParent==logical&&n.key==key&&n.slot==slot);
            if(node==null)
            {
                // Chest states share one authored image slot; only their sprite changes.
                if(key.StartsWith("Box/Picture/Art-Chest"))
                    node=nodes.FirstOrDefault(n=>n.logicalParent==logical&&n.slot==slot&&n.key.StartsWith("Box/Picture/Art-Chest"));
                if(node!=null){node.name=name;node.BeginBind();node.gameObject.SetActive(node.visibleWhenBound);touched.Add(node);return (RectTransform)node.transform;}
                var prototype=nodes.FirstOrDefault(n=>n.logicalParent==logical&&n.key==key);
                if(prototype==null)throw new InvalidOperationException("Serialized UI binding missing: "+name+" ["+key+"] under "+parent.name);
                var copy=Instantiate(prototype.gameObject,prototype.transform.parent,false);node=copy.GetComponent<UiSceneNode>();node.slot=slot;node.name=name;
                foreach(var child in copy.GetComponentsInChildren<UiSceneNode>(true))child.Prepare();
            }
            node.name=name;node.BeginBind();node.gameObject.SetActive(node.visibleWhenBound);touched.Add(node);return (RectTransform)node.transform;
        }
        public RectTransform OpenDialog(string id)
        {
            var view=dialogs.FirstOrDefault(v=>v.id==id)??throw new InvalidOperationException("UI scene dialog missing: "+id);
            var root=Instantiate(view.root,safeArea,false);root.name=view.root.name;ResetTree(root);root.gameObject.SetActive(true);return root;
        }
        public void KeepChildren(Transform root)
        {foreach(var node in root.GetComponentsInChildren<UiSceneNode>(true)){node.Prepare();node.used=true;node.gameObject.SetActive(true);touched.Add(node);}}
        public void ResetRegion(Transform root,string childName)
        {
            var child=root.Find(childName);if(child==null)return;
            var ids=new HashSet<int>();foreach(var node in child.GetComponentsInChildren<UiSceneNode>(true)){ids.Add(node.GetInstanceID());ids.Add(node.transform.GetInstanceID());node.Prepare();node.used=node.transform==child;if(!node.used)node.gameObject.SetActive(false);touched.Add(node);}
            string region=root.GetInstanceID()+"/"+Key("Box","Scroll",childName);
            foreach(var key in cursors.Keys.Where(k=>k==region||ids.Any(id=>k.StartsWith(id+"/"))).ToArray())cursors.Remove(key);
        }
        public void Flush()
        {
            if(flushing||Authoring)return;flushing=true;
            foreach(var node in touched.ToArray())if(node!=null){if(node.used)node.Restore();else node.gameObject.SetActive(false);}touched.Clear();
            GetComponent<UiPhoneLayout>()?.Apply();
            foreach(var deck in GetComponentsInChildren<Ui54CommandDeck>())deck.Arrange();
            foreach(var reward in GetComponentsInChildren<Ui54RewardLayout>())reward.Arrange();
            foreach(var row in GetComponentsInChildren<Ui54ResearchRow>())if(row.isActiveAndEnabled)row.Refresh();
            foreach(var row in GetComponentsInChildren<Ui55ResearchRow>())row.Refresh();
            foreach(var relic in GetComponentsInChildren<Ui55Relic>())relic.Refresh();
            foreach(var codex in GetComponentsInChildren<Ui56Codex>())codex.Refresh();
            foreach(var shop in GetComponentsInChildren<Ui59ShopTheme>())shop.Refresh();
            foreach(var shop in GetComponentsInChildren<Ui61Shop>())shop.Refresh();
            foreach(var data in GetComponentsInChildren<Ui54DialogData>())data.Refresh();
            foreach(var result in GetComponentsInChildren<Ui54ResultPresentation>())result.Refresh();
            foreach(var admission in GetComponentsInChildren<Ui54AdmissionSummary>())admission.Refresh();
            foreach(var list in GetComponentsInChildren<UiSceneListLayout>())if(list.isActiveAndEnabled)list.Arrange();foreach(var adaptive in GetComponentsInChildren<Ui55ResearchLayout>())adaptive.Arrange();foreach(var stageList in GetComponentsInChildren<UnityEngine.RectTransform>())if(stageList.name=="StageList"){var canvas=stageList.GetComponentInParent<Canvas>();if(canvas!=null&&canvas.pixelRect.height>canvas.pixelRect.width){var scrolling=stageList.GetComponent<UiExpeditionScroll93>();if(scrolling==null)scrolling=stageList.gameObject.AddComponent<UiExpeditionScroll93>();scrolling.Arrange();}}
            UiBlueTheme85.Apply(transform);UiMobileLayout94.Apply(this);UniformTextFont.Validate(transform);flushing=false;
        }
    }
}
