using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui54ResultPresentation:MonoBehaviour
    {
        [Serializable]public sealed class StatRow{public RectTransform root;public TMP_Text name,alive,damage,healing;public Image portrait;}
        public TMP_Text summarySource,starsSource,statsSource,timeValue,aliveValue;
        public TMP_Text outcomeTitle;
        public Image outcomeBanner;
        public TMP_Text[] rewardValues;
        public Image[] stars;
        public StatRow[] rows;
        public RectTransform statsContent;
        static string Value(string text,string pattern,string fallback="0"){var match=Regex.Match(text??"",pattern);return match.Success?match.Groups[1].Value:fallback;}
        public void Refresh()
        {
            if(summarySource==null)return;summarySource.enabled=false;starsSource.enabled=false;statsSource.enabled=false;
            if(outcomeTitle!=null){bool complete=outcomeTitle.text=="全章通关";bool victory=complete||outcomeTitle.text.Contains("成功")||outcomeTitle.text=="胜利";if(victory&&!complete)outcomeTitle.text="胜利";outcomeTitle.color=victory?new Color(.10f,.12f,.17f):new Color(.78f,.06f,.08f);if(outcomeBanner!=null)outcomeBanner.sprite=Ui54Skin.Art(victory?"VictoryBanner":"PauseBanner");}
            timeValue.text=Value(summarySource.text,@"存活\s+(\d+:\d+)","00:00");aliveValue.text="生还 "+Value(summarySource.text,@"生还\s+(\d+)");
            string[] names={"金币","钻石","随机碎片","胜利盲盒"};int visibleRewards=0;
            for(int i=0;i<rewardValues.Length;i++)
            {
                int amount=int.Parse(Value(summarySource.text,names[i]+@"\s*\+(\d+)"));
                rewardValues[i].text=amount.ToString();var well=(RectTransform)rewardValues[i].transform.parent;
                well.gameObject.SetActive(amount>0);if(amount<=0)continue;
                well.anchorMin=new Vector2(.08f+visibleRewards*.215f,.40f);well.anchorMax=new Vector2(.275f+visibleRewards*.215f,.51f);well.offsetMin=well.offsetMax=Vector2.zero;visibleRewards++;
            }
            foreach(var label in GetComponentsInChildren<TMP_Text>(true))if(label.name.StartsWith("UI54Goal"))label.gameObject.SetActive(false);
            var states=starsSource.text.Split('/');for(int i=0;i<stars.Length;i++)
            {
                bool earned=i<states.Length&&!states[i].Contains("未达成");stars[i].color=earned?Color.white:new Color(.35f,.36f,.40f);
                if(Application.isPlaying){var glow=stars[i].GetComponent<UiResultStarGlow>();if(glow==null)glow=stars[i].gameObject.AddComponent<UiResultStarGlow>();glow.earned=earned;glow.phase=i*.6f;}
            }
            var lines=statsSource.text.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries);int count=Math.Min(rows.Length,lines.Length);
            float rowHeight=statsContent!=null?Mathf.Max(52,((RectTransform)statsContent.parent).rect.height/Mathf.Max(1,count)):0;
            if(statsContent!=null)statsContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,Mathf.Max(((RectTransform)statsContent.parent).rect.height,count*rowHeight));
            for(int i=0;i<rows.Length;i++)
            {
                var row=rows[i];row.root.gameObject.SetActive(i<count);if(i>=count)continue;
                var match=Regex.Match(lines[i],@"^(.*?) x(\d+)\s+伤害 (\d+)\s+治疗 (\d+)");row.name.text=match.Success?match.Groups[1].Value:lines[i];row.alive.text=match.Success?match.Groups[2].Value:"";row.damage.text=match.Success?match.Groups[3].Value:"";row.healing.text=match.Success?match.Groups[4].Value:"";
                if(statsContent==null){row.root.anchorMin=new Vector2(0,1-(i+1)/(float)count);row.root.anchorMax=new Vector2(1,1-i/(float)count);row.root.offsetMin=row.root.offsetMax=Vector2.zero;}
                else{row.root.anchorMin=new Vector2(0,1);row.root.anchorMax=Vector2.one;row.root.pivot=new Vector2(.5f,1);row.root.sizeDelta=new Vector2(0,rowHeight);row.root.anchoredPosition=new Vector2(0,-i*rowHeight);}
                var boot=GameBootstrap.Instance;if(boot!=null&&boot.LegionConfig!=null&&boot.Assets!=null)foreach(var unit in boot.LegionConfig.Data.units)if(unit.displayName==row.name.text){row.portrait.sprite=boot.Assets.Load<Sprite>(unit.PortraitKey);break;}
            }
        }
        void LateUpdate()=>Refresh();
    }
    public sealed class UiResultStarGlow:MonoBehaviour
    {
        public bool earned;public float phase;
        Outline glow;Vector3 originalScale;
        void Awake(){originalScale=transform.localScale;glow=gameObject.AddComponent<Outline>();glow.useGraphicAlpha=true;}
        void Update()
        {
            float pulse=.5f+.5f*Mathf.Sin(Time.unscaledTime*3+phase);
            glow.enabled=earned;glow.effectColor=new Color(1,.65f,.04f,.25f+pulse*.45f);glow.effectDistance=Vector2.one*(2+3*pulse);
            transform.localScale=originalScale;
        }
        void OnDisable(){transform.localScale=originalScale;if(glow!=null)glow.enabled=false;}
    }

}
