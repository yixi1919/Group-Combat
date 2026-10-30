using System;
namespace Legion
{
    public enum RewardedAdState { Idle, Loading, Ready, Showing, Completed, Closed, Failed, Rewarded }
    public interface IPlatformService
    {
        bool RewardedAdsAvailable {get;}
        // Complete exactly once after the ad closes; success requires a verified reward and a globally unique transaction.
        void ShowRewarded(string placement,Action<bool,string> completed);
    }
    /// <summary>No SDK and no fabricated rewards. Inject an audited provider when a channel is selected.</summary>
    public sealed class OfflinePlatformService:IPlatformService
    {
        public bool RewardedAdsAvailable=>false;
        public void ShowRewarded(string placement,Action<bool,string> completed)=>completed(false,"");
    }
}
