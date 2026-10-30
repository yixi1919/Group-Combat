using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
namespace Legion
{
    [ExecuteAlways]
    public sealed class Ui54AdmissionSummary:MonoBehaviour
    {
        public TMP_Text source,cost,current;
        public void Refresh(){if(source==null)return;source.enabled=false;var match=Regex.Match(source.text,@"消耗(\d+)体力");cost.text="消耗体力 "+(match.Success?match.Groups[1].Value:"10");var profile=GameBootstrap.Instance?.LegionMeta?.Profile;current.text="当前体力 "+(profile!=null?profile.stamina:100)+"/100";}
        void LateUpdate()=>Refresh();
    }
}
