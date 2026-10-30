using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui54ResearchRow:MonoBehaviour
    {
        public TMP_Text source,title,details,fragments;
        public Image[] unitStars;
        public void Refresh()
        {
            if(source==null)return;source.enabled=false;
            var lines=source.text.Split('\n');string heading=lines.Length>0?lines[0]:"",body="",pieces="";
            int split=heading.IndexOf("  碎片 ",System.StringComparison.Ordinal);if(split>=0){pieces=heading.Substring(split).Trim();heading=heading.Substring(0,split);}
            if(unitStars!=null&&unitStars.Length>0){var match=System.Text.RegularExpressions.Regex.Match(heading,@" (\d+)星");int count=match.Success?int.Parse(match.Groups[1].Value):0;heading=System.Text.RegularExpressions.Regex.Replace(heading,@" \d+星","");for(int i=0;i<unitStars.Length;i++)unitStars[i].color=i<count?Color.white:new Color(.35f,.36f,.40f);}
            title.text=heading;
            for(int i=1;i<lines.Length;i++)
            {
                string line=lines[i];if(line.StartsWith("碎片")){int separator=line.IndexOf(" · ",System.StringComparison.Ordinal);pieces=separator<0?line:line.Substring(0,separator);if(separator>=0)body+=(body.Length>0?"\n":"")+line.Substring(separator+3);}
                else body+=(body.Length>0?"\n":"")+line;
            }
            details.text=body;fragments.text=pieces;
        }
        void LateUpdate()=>Refresh();
    }
}
