using System;
using System.Security.Cryptography;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionMetaService
    {
        public bool PendingAdmission {get;private set;}
        public int PendingStage {get;private set;}
        public bool PendingChallenge {get;private set;}
        public string PendingChallengeDay {get;private set;}
        public string LastMessage {get;private set;}="";
        public void ClearMessage(){LastMessage="";}
        public bool TryBeginRun(int index,bool challenge=false,uint seed=0)
        {
            RefreshDay(DateTime.UtcNow);LastMessage="";
            if(PendingAdmission){LastMessage="正在进入战场";return false;}
            if(index<0||index>=ProgressionRules.StageCount||(!challenge&&!Profile.IsStageUnlocked(index))){LastMessage="请先通关上一关";return false;}
            if(challenge&&(!Profile.IsStageCleared(1)||Profile.challengeDay==Profile.dayStamp)){LastMessage=!Profile.IsStageCleared(1)?"通关第2关后开放每日挑战":"今日挑战次数已使用";return false;}
            int cost=challenge?ProgressionRules.ChallengeCost:ProgressionRules.StageCost;
            if(!ProgressionRules.ConsumeStamina(Profile,cost,DateTime.UtcNow)){LastMessage="体力不足，每6分钟自动恢复1点，离线也有效";return false;}
            PendingAdmission=true;PendingStage=index;PendingChallenge=challenge;PendingChallengeDay=Profile.dayStamp;PendingSeed=seed;
            Profile.pendingAdmissionCost=cost;Profile.pendingAdmissionChallenge=challenge;Profile.pendingAdmissionDay=Profile.dayStamp;
            if(challenge)Profile.challengeDay=Profile.dayStamp;
            Commit();return true;
        }
        public bool ConsumeAdmission(int index,out bool challenge,out string day)
        {challenge=false;day="";if(!PendingAdmission||PendingStage!=index)return false;challenge=PendingChallenge;day=PendingChallengeDay;PendingAdmission=false;Profile.pendingAdmissionCost=0;Commit();return true;}
        public void CancelAdmission()
        {if(!PendingAdmission)return;Profile.stamina+=PendingChallenge?ProgressionRules.ChallengeCost:ProgressionRules.StageCost;if(PendingChallenge&&Profile.challengeDay==PendingChallengeDay)Profile.challengeDay="";PendingAdmission=false;Profile.pendingAdmissionCost=0;Commit();}
        public void RecordTask(int index,int count=1)
        {RefreshDay(DateTime.UtcNow);if(index>=0&&index<5)Profile.dailyProgress[index]=Mathf.Min(ProgressionRules.TaskTargets[index],Profile.dailyProgress[index]+Math.Max(0,count));}
        public bool SubmitTask(int index)
        {
            RefreshDay(DateTime.UtcNow);if(index<0||index>=5||Profile.dailyClaimed[index]||Profile.dailyProgress[index]<ProgressionRules.TaskTargets[index])return false;
            Profile.dailyClaimed[index]=true;Give(ProgressionRules.TaskCoins[index],0);Profile.dailyActivity+=20;Profile.weeklyActivity+=20;Commit();return true;
        }
        private static int SecureRange(int max)
        {byte[] b=new byte[4];using(var rng=RandomNumberGenerator.Create()){uint n,limit=uint.MaxValue-(uint.MaxValue%(uint)max);do{rng.GetBytes(b);n=BitConverter.ToUInt32(b,0);}while(n>=limit);return (int)(n%(uint)max);}}
        private void AddDiamonds(int value){Profile.diamonds=(int)Math.Min(2000000000L,(long)Profile.diamonds+Math.Max(0,value));}
        public bool ClaimActivityChest(bool weekly,int index)
        {
            RefreshDay(DateTime.UtcNow);if(index<0||index>3)return false;int mask=weekly?Profile.weeklyChestMask:Profile.dailyChestMask;
            if((mask&(1<<index))!=0||(weekly?Profile.weeklyActivity:Profile.dailyActivity)<(weekly?ProgressionRules.WeeklyThresholds:ProgressionRules.DailyThresholds)[index])return false;
            if(weekly)Profile.weeklyChestMask|=1<<index;else Profile.dailyChestMask|=1<<index;
            int diamonds=(weekly?ProgressionRules.WeeklyDiamonds:ProgressionRules.DailyDiamonds)[index];AddDiamonds(diamonds);
            BeginRewards(weekly?"每周活跃宝箱":"每日活跃宝箱");LastReward.Add(RewardKind.Diamonds,0,diamonds,"钻石");RandomFragments(weekly?20+index*10:4+index*2);Commit();return true;
        }
        public bool DrawCommandFragments()=>DrawFragments(1);
        public bool UpgradeCommand(int index)
        {
            if(index<0||index>=ProgressionRules.CommandCount)return false;int level=Profile.commandLevels[index],pieces=level==0?10:10+level*5,coins=level==0?0:150*level;
            if(level>=ProgressionRules.CommandMaxLevel(index)||Profile.commandFragments[index]<pieces||Profile.coins<coins)return false;
            Profile.commandFragments[index]-=pieces;Profile.coins-=coins;Profile.commandLevels[index]++;RecordTask(3);Commit();return true;
        }
        public bool UpgradeCommandSlots()
        {
            int current=Profile.commandSlots;if(current>=8||!Profile.IsStageUnlocked(current-2)){LastMessage="请先通关第"+(current-2)+"关";return false;}
            int coins=300*(current-2),diamonds=20*(current-2);if(Profile.coins<coins||Profile.diamonds<diamonds){LastMessage="需要 "+coins+"金币 + "+diamonds+"钻石";return false;}
            Profile.coins-=coins;Profile.diamonds-=diamonds;Profile.commandSlots++;RecordTask(3);Commit();return true;
        }
        public void SetCamera(float value){Profile.cameraSize=Mathf.Clamp(value,2.4f,7.2f);Commit();}
        public bool ShareGame()
        {
            string text="一起玩《军团幸存者》：组建军团，守住荒原防线！";
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))using(var intent=new AndroidJavaObject("android.content.Intent"))
                {intent.Call<AndroidJavaObject>("setAction","android.intent.action.SEND");intent.Call<AndroidJavaObject>("setType","text/plain");intent.Call<AndroidJavaObject>("putExtra","android.intent.extra.TEXT",text);activity.Call("startActivity",intent);}
                LastMessage="已打开系统分享面板";
#else
                GUIUtility.systemCopyBuffer=text;LastMessage="邀请文案已复制，可粘贴分享给朋友";
#endif
                RecordTask(0);Commit();return true;
            }
            catch(Exception){LastMessage="分享暂不可用，请稍后重试";return false;}
        }
        public bool ResetDeveloperProgress()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Application.isMobilePlatform)return false;
            var old=Profile;
            Profile=new LegionProfile{playerLocalId=old.playerLocalId,cameraSize=old.cameraSize,showDamageNumbers=old.showDamageNumbers,colorBlindPatterns=old.colorBlindPatterns,largeText=old.largeText,reduceShake=old.reduceShake};
            Profile.balanceVersion=config.balanceVersion;
            PendingAdmission=PendingChallenge=false;PendingStage=0;PendingSeed=0;PendingChallengeDay="";
            RefreshDay(DateTime.UtcNow);LastMessage="长期成长已重置为初始状态";Commit();return true;
#else
            return false;
#endif
        }
        public bool ClearDeveloperResources()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Application.isMobilePlatform)return false;
            RefreshDay(DateTime.UtcNow);
            Profile.coins=Profile.diamonds=Profile.stamina=Profile.adTickets=Profile.blindBoxes=0;
            Profile.dailyActivity=Profile.weeklyActivity=0;
            Array.Clear(Profile.fragmentTenths,0,Profile.fragmentTenths.Length);
            Array.Clear(Profile.commandFragments,0,Profile.commandFragments.Length);
            Array.Clear(Profile.enhancementFragments,0,Profile.enhancementFragments.Length);
            Profile.staminaTick=Profile.lastTrustedUtcTicks;
            ClearReward();LastMessage="全部资源已归零，体力从现在开始恢复";Commit();return true;
#else
            return false;
#endif
        }
        public bool GrantDeveloperResources()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Application.isMobilePlatform)return false;
            Profile.coins=1000000000;Profile.diamonds=10000000;Profile.stamina=100000;
            for(int i=0;i<ProgressionRules.UnitCount;i++)Profile.fragmentTenths[i]=10000000;for(int i=0;i<ProgressionRules.CommandCount;i++)Profile.commandFragments[i]=100000;for(int i=0;i<40;i++)Profile.enhancementFragments[i]=100000;Profile.adTickets=10000;
            LastMessage="开发者资源已发放";Commit();return true;
#else
            return false;
#endif
        }
    }
}
