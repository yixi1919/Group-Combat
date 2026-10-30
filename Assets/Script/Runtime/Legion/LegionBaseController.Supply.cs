using System;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private bool adBusy;
        private void DailyAdChain(int index)
        {
            var p=Meta.Profile;if((p.dailySupplyMask&(1<<index))!=0)return;string day=p.dayStamp;
            RequestAd("daily-supply-"+index,index!=3&&index!=5,(tx,v)=>
            {
                Meta.ClearReward();if(!Meta.DailySupplyStep(index,tx,v,day)){notice.text="领取条件已变化，请重试";return;}
                if((Meta.Profile.dailySupplyMask&(1<<index))!=0){if(Meta.LastReward!=null)LegionRewardPanel.Show(ui,Meta.LastReward);}else DailyAdChain(index);
            });
        }
        private void RequestAd(string purpose,bool allowVoucher,Action<string,bool> completed)
        {
            if(adBusy)return;
            if(allowVoucher&&Meta.Profile.adTickets>0){completed("voucher-"+Guid.NewGuid().ToString("N"),true);return;}
            if(!GameBootstrap.Instance.Platform.RewardedAdsAvailable){notice.text="广告服务尚未接入，未消耗次数或资源";return;}
            adBusy=true;bool handled=false;GameBootstrap.Instance.Platform.ShowRewarded(purpose,(success,transaction)=>
            {
                if(handled)return;handled=true;adBusy=false;
                if(this==null)return;if(success&&!string.IsNullOrEmpty(transaction))completed(transaction,false);else notice.text="广告未完成，已完成的连续观看进度保留";
            });
        }
    }
}
