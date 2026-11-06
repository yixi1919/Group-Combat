using System;
using System.Collections.Generic;
namespace Legion
{
    [Serializable]
    public sealed class LegionProfile
    {
        public int schemaVersion=2,progressionRevision=5;
        public int adTickets,blindBoxes,stageChestMask,dailySupplyMask,shopAdRefreshes;
        public int[] enhancementLevels=new int[40],enhancementFragments=new int[40],dailyAdProgress=new int[9];
        public string[] enhancementUpgradeDays=new string[40];
        public long shopHour=-1;
        public int[] shopKinds=new int[9],shopIndices=new int[9],shopAmounts=new int[9],shopPrices=new int[9];
        public bool[] shopDiamond=new bool[9],shopSold=new bool[9];
        public float bestChallengeTime;
        public string bestChallengeDay="";
        public int EnhancementLevel(string id){int i=RunBuild.Index(id);return i>=0&&i<40&&enhancementLevels!=null?UnityEngine.Mathf.Clamp(enhancementLevels[i],1,100):1;}
        public float EnhancementPower(string id)=>.5f+(EnhancementLevel(id)-1)/99f;

        public string balanceVersion="0.3",playerLocalId=Guid.NewGuid().ToString("N");
        public int diamonds,stamina=100,commandSlots=3,firstClearDiamondMask;
        public long staminaTick;
        public int pendingAdmissionCost;public bool pendingAdmissionChallenge;public string pendingAdmissionDay="";
        public float cameraSize=4.8f;public int cameraRevision,campaignRevision;
        public int starRevision;
        public bool[] stageChestClaimed=new bool[ProgressionRules.StageCount];
        public bool ChestClaimed(int index)=>index>=0&&index<ProgressionRules.StageCount&&((index<8&&(stageChestMask&(1<<index))!=0)||(stageChestClaimed!=null&&index<stageChestClaimed.Length&&stageChestClaimed[index]));
        public int[] commandLevels={0,1,0,0,0,0,1,1,0,0,0,0,0,0,0},commandFragments=new int[ProgressionRules.CommandCount];
        public int[] dailyProgress=new int[5];public bool[] dailyClaimed=new bool[5];
        public int dailyActivity,weeklyActivity,dailyChestMask,weeklyChestMask;
        public string weekStamp="",challengeDay="";
        public int coins,technology,armorTechnology,initialUnitBonus,fragmentTarget,completedRuns,claimedChests,signInCount;
        public int[] fragmentTenths=new int[7],levels={1,1,1,1,1,1,1},stars={1,1,1,1,1,1,1},stageStars=new int[ProgressionRules.StageCount];
        public bool relicEquipped,showDamageNumbers=true,colorBlindPatterns=true,largeText,reduceShake=true;
        public string dayStamp="",signInDay="",firstWinDay="";
        public long lastTrustedUtcTicks;
        public int sweepsToday,adsToday,directedAdsToday;
        public List<string> claims=new List<string>(),discovered=new List<string>();
        public bool IsStageCleared(int index)=>index>=0&&index<stageStars.Length&&(stageStars[index]&(starRevision==0?1:4))!=0;
        public bool IsStageUnlocked(int index)=>index==0||index>0&&index<ProgressionRules.StageCount&&(IsStageCleared(index-1)||(index<=8&&(firstClearDiamondMask&(1<<(index-1)))!=0));
        public bool RelicUnlocked=>IsStageCleared(7);
        public int CommandLevel(string id){int i=ProgressionRules.CommandIndex(id);return i<0||commandLevels==null||i>=commandLevels.Length?0:commandLevels[i];}
    }
    public sealed class RunResult
    {
        public string runId,reason;
        public int stageIndex,aliveAllies,initialAllies=6,bonusCoins,seed,kills;
        public bool victory,intervened;
        public float time;
        public float[] damageByKind=new float[7],healingByKind=new float[7];
        public int coinsAwarded,fragmentTenthsAwarded,starMask;
        public int stageCoinsAwarded,firstWinCoinsAwarded,bonusCoinsAwarded;
        public int[] survivorCounts=new int[7];
        public bool isChallenge;public string challengeEntryDay;
        public int diamondsAwarded,blindBoxesAwarded;
        public RewardBundle fragmentRewards;
    }
}
