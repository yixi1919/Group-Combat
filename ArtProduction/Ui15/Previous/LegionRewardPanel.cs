using UnityEngine;
namespace Legion
{
    public static class LegionRewardPanel
    {
        public static RectTransform Show(LegionUi ui,RewardBundle reward)
        {
            int rows=Mathf.Max(1,Mathf.CeilToInt(reward.entries.Count/3f));float cardHeight=Mathf.Clamp(330+rows*180,600,1250);
            RectTransform card;var panel=ui.Popup("LegionRewards",out card,.9f,cardHeight/1920f);
            ui.Text(card,reward.title,.07f,1-140/cardHeight,.86f,110/cardHeight,42);
            float viewport=cardHeight-300,height=Mathf.Max(viewport,rows*180);
            var content=ui.Scroll(card,.07f,150/cardHeight,.86f,viewport/cardHeight,height);
            for(int i=0;i<reward.entries.Count;i++)
            {
                var entry=reward.entries[i];float h=160/height;var box=ui.Box(content,"Reward"+i,i%3*.34f,1-(i/3+1)*180/height,.32f,h,LegionUi.Panel);
                ui.Decoration(box,entry.kind==RewardKind.Diamonds?"Diamonds":entry.kind==RewardKind.Coins?"Coins":"Enhancement",.20f,.42f,.60f,.53f);
                ui.Text(box,entry.name+"\n×"+entry.amount,.06f,.02f,.88f,.42f,25,entry.kind==RewardKind.Diamonds?new Color(.65f,.78f,.86f):LegionUi.Accent,TMPro.TextAlignmentOptions.Center);
            }
            ui.Button(card,"收下",.07f,30/cardHeight,.86f,100/cardHeight,()=>{GameBootstrap.Instance.UI.Unregister(panel.GetComponent<UiPanel>());panel.gameObject.SetActive(false);Object.Destroy(panel.gameObject);});Canvas.ForceUpdateCanvases();return panel;
        }
    }
}
