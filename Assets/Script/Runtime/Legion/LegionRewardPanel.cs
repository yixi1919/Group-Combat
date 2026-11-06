using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public static class LegionRewardPanel
    {
        public static RectTransform Show(LegionUi ui,RewardBundle reward)
        {
            LegionSfx.Play(Sfx.Reward,.5f);
            int rows=Mathf.Max(1,Mathf.CeilToInt(reward.entries.Count/3f));float cardHeight=Mathf.Clamp(330+rows*180,600,1250);
            RectTransform card;var panel=ui.Popup("LegionRewards",out card,.9f,cardHeight/1920f);
            ui.Text(card,reward.title,.07f,1-140/cardHeight,.86f,110/cardHeight,42);
            float viewport=cardHeight-300,height=Mathf.Max(viewport,rows*180);
            var content=ui.Scroll(card,.07f,150/cardHeight,.86f,viewport/cardHeight,height);
            for(int i=0;i<reward.entries.Count;i++)
            {
                var entry=reward.entries[i];float h=160/height;var box=ui.Box(content,"Reward"+i,i%3*.34f,1-(i/3+1)*180/height,.32f,h,LegionUi.Panel);
                ui.RewardArt(box,entry.kind,entry.index,.28f,.52f,.44f,.41f);
                ui.Text(box,entry.name+"\n×"+entry.amount,.06f,.05f,.88f,.48f,25,entry.kind==RewardKind.Diamonds?new Color(.65f,.78f,.86f):LegionUi.Accent,TMPro.TextAlignmentOptions.Center);
            }
            ui.Button(card,"收下",.07f,30/cardHeight,.86f,100/cardHeight,()=>{GameBootstrap.Instance.UI.Unregister(panel.GetComponent<UiPanel>());panel.gameObject.SetActive(false);Object.Destroy(panel.gameObject);});ui.Flush();Canvas.ForceUpdateCanvases();
            var scrolling=content.parent.GetComponent<ScrollRect>();
            scrolling.vertical=true;scrolling.scrollSensitivity=45;
            content.anchorMin=new Vector2(0,1);content.anchorMax=new Vector2(1,1);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,height);content.anchoredPosition=Vector2.zero;
            var hit=scrolling.viewport.GetComponent<Image>();if(hit==null)hit=scrolling.viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;hit.raycastTarget=true;
            var track=new GameObject("RewardScrollbar",typeof(RectTransform),typeof(Image),typeof(Scrollbar));var rect=track.GetComponent<RectTransform>();rect.SetParent(scrolling.viewport,false);rect.anchorMin=new Vector2(1,0);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(1,.5f);rect.sizeDelta=new Vector2(16,0);rect.anchoredPosition=Vector2.zero;track.GetComponent<Image>().color=new Color(.15f,.12f,.07f,.35f);
            var handle=new GameObject("Handle",typeof(RectTransform),typeof(Image));var handleRect=handle.GetComponent<RectTransform>();handleRect.SetParent(rect,false);handleRect.anchorMin=Vector2.zero;handleRect.anchorMax=Vector2.one;handleRect.offsetMin=handleRect.offsetMax=Vector2.zero;handle.GetComponent<Image>().color=new Color(1,.72f,.12f,1);
            var bar=track.GetComponent<Scrollbar>();bar.handleRect=handleRect;bar.targetGraphic=handle.GetComponent<Image>();bar.direction=Scrollbar.Direction.BottomToTop;scrolling.verticalScrollbar=bar;scrolling.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
            content.offsetMax=new Vector2(-24,content.offsetMax.y);scrolling.verticalNormalizedPosition=1;return panel;
        }
    }
}

