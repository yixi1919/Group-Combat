using System;
using UnityEngine;
namespace Legion
{
    public static class ProgressionRules
    {
        public const int CommandCount=15,UnitCount=7,ChapterCount=10,StagesPerChapter=8,StageCount=80;
        public static readonly string[] ChapterNames={"荒原防线","锈蚀边境","废城回声","剧毒沼泽","钢铁壁垒","深层矿区","冰封禁地","灼热熔原","虫巢腹地","终焉战线"};
        public static int UnitMaxLevel(int index)=>index==6?60:30;
        public static int CommandMaxLevel(int index)=>index==6||index==11?1:5;
        public const int StaminaCap=100,RegenSeconds=360,StageCost=10,ChallengeCost=15,SweepCost=8,DrawCost=50;
        public static readonly string[] TaskNames={"发起分享","完成2局作战（每局至少60秒或通关）","通关任意关卡","完成3次升级（兵种/科技/卡牌）","完成3次激励广告"};
        public static readonly int[] TaskTargets={1,2,1,3,3},TaskCoins={40,60,60,60,60};
        public static readonly int[] DailyThresholds={20,40,60,80},WeeklyThresholds={100,250,400,560};
        public static readonly int[] DailyDiamonds={10,15,20,30},WeeklyDiamonds={40,60,100,150};
        public static int CommandIndex(string id)
        {if(string.IsNullOrEmpty(id)||id.Length!=3||id[0]!='C')return -1;int n=(id[1]-'0')*10+id[2]-'0';return n>=19&&n<=28?n-19:n==30?10:n==32?11:n==35?12:n==38?13:n==41?14:-1;}
        public static string CommandId(int index)=>index<10?"C"+(19+index):index==10?"C30":index==11?"C32":index==12?"C35":index==13?"C38":"C41";
        public static float TierAttack(int tier)=>tier==3?2:tier==2?1.5f:1;
        public static float TierHealth(int tier)=>tier==3?5:tier==2?1.8f:1;
        public static void Migrate(LegionProfile p,DateTime utc)
        {
            EnsureFields(p);
            if(p.schemaVersion!=1)return;
            p.schemaVersion=2;p.balanceVersion="0.2";p.stamina=100;p.staminaTick=Math.Max(utc.Ticks,p.lastTrustedUtcTicks);p.commandSlots=3;p.cameraSize=4.8f;
            p.commandLevels=new[]{0,1,0,0,0,0,1,1,0,0,0,0,0,0,0};p.commandFragments=new int[CommandCount];p.dailyProgress=new int[5];p.dailyClaimed=new bool[5];p.weekStamp="";
            p.dailyActivity=p.weeklyActivity=p.dailyChestMask=p.weeklyChestMask=0;
            for(int i=0;i<8;i++)if((p.stageStars[i]&1)!=0){p.firstClearDiamondMask|=1<<i;p.diamonds+=30;}
        }
        private static T[] Resize<T>(T[] old,int length){if(old!=null&&old.Length==length)return old;var a=new T[length];if(old!=null)Array.Copy(old,a,Math.Min(length,old.Length));return a;}
        public static void EnsureFields(LegionProfile p)
        {
            p.stageStars=Resize(p.stageStars,StageCount);p.stageChestClaimed=Resize(p.stageChestClaimed,StageCount);for(int i=0;i<8;i++)if((p.stageChestMask&(1<<i))!=0)p.stageChestClaimed[i]=true;
            if(p.starRevision==0){for(int i=0;i<p.stageStars.Length;i++)if((p.stageStars[i]&1)!=0)p.stageStars[i]=7;p.starRevision=1;}
            if(p.campaignRevision==0){p.shopHour=-1;p.campaignRevision=1;}
            if(p.cameraRevision==0){if(Mathf.Approximately(p.cameraSize,9.6f)||p.cameraSize<=0)p.cameraSize=7.2f;p.cameraSize=Mathf.Clamp(p.cameraSize,2.4f,12);p.cameraRevision=1;}
            if(p.cameraRevision<2){if(Mathf.Approximately(p.cameraSize,7.2f)||p.cameraSize<=0)p.cameraSize=4.8f;p.cameraSize=Mathf.Clamp(p.cameraSize,2.4f,7.2f);p.cameraRevision=2;}
            int old=p.levels==null?0:p.levels.Length;p.levels=Resize(p.levels,UnitCount);p.stars=Resize(p.stars,UnitCount);p.fragmentTenths=Resize(p.fragmentTenths,UnitCount);for(int i=old;i<UnitCount;i++){p.levels[i]=p.stars[i]=1;}
            p.commandLevels=Resize(p.commandLevels,CommandCount);p.commandFragments=Resize(p.commandFragments,CommandCount);
            p.enhancementLevels=Resize(p.enhancementLevels,40);p.enhancementFragments=Resize(p.enhancementFragments,40);p.enhancementUpgradeDays=Resize(p.enhancementUpgradeDays,40);
            p.dailyAdProgress=Resize(p.dailyAdProgress,9);p.shopKinds=Resize(p.shopKinds,9);p.shopIndices=Resize(p.shopIndices,9);p.shopAmounts=Resize(p.shopAmounts,9);p.shopPrices=Resize(p.shopPrices,9);p.shopDiamond=Resize(p.shopDiamond,9);p.shopSold=Resize(p.shopSold,9);
            if(p.stageStars!=null&&p.stageStars.Length>=8)for(int i=0;i<8;i++)if((p.firstClearDiamondMask&(1<<i))!=0)p.stageStars[i]|=7;
            if(p.progressionRevision<5)for(int i=0;i<p.enhancementLevels.Length;i++)if(p.enhancementLevels[i]>0)p.enhancementLevels[i]=Mathf.Clamp(1+Mathf.RoundToInt((p.enhancementLevels[i]-1)*99f/60f),1,100);
            p.progressionRevision=5;
        }
        public static void Refresh(LegionProfile p,DateTime utc)
        {
            long ticks=Math.Max(utc.Ticks,p.lastTrustedUtcTicks);p.lastTrustedUtcTicks=ticks;
            if(p.staminaTick<=0||p.staminaTick>ticks)p.staminaTick=ticks;
            if(p.stamina>=StaminaCap)p.staminaTick=ticks;
            else
            {
                long gain=(ticks-p.staminaTick)/TimeSpan.TicksPerSecond/RegenSeconds;
                if(gain>0){p.stamina=(int)Math.Min(StaminaCap,p.stamina+gain);p.staminaTick=p.stamina>=StaminaCap?ticks:p.staminaTick+gain*RegenSeconds*TimeSpan.TicksPerSecond;}
            }
            var local=new DateTime(ticks,DateTimeKind.Utc).ToLocalTime();string day=local.ToString("yyyyMMdd");
            if(string.CompareOrdinal(day,p.dayStamp)>0){p.dayStamp=day;p.sweepsToday=p.adsToday=p.directedAdsToday=0;p.dailyActivity=p.dailyChestMask=0;p.dailySupplyMask=p.shopAdRefreshes=0;Array.Clear(p.dailyAdProgress,0,9);Array.Clear(p.dailyProgress,0,5);Array.Clear(p.dailyClaimed,0,5);}
            string week=local.Date.AddDays(-(((int)local.DayOfWeek+6)%7)).ToString("yyyyMMdd");
            if(string.CompareOrdinal(week,p.weekStamp)>0){p.weekStamp=week;p.weeklyActivity=p.weeklyChestMask=0;}
        }
        public static int RegenRemaining(LegionProfile p)=>p.stamina>=StaminaCap?0:Mathf.Clamp(RegenSeconds-(int)((p.lastTrustedUtcTicks-p.staminaTick)/TimeSpan.TicksPerSecond),0,RegenSeconds);
        public static bool ConsumeStamina(LegionProfile p,int cost,DateTime now)
        {Refresh(p,now);if(cost<0||p.stamina<cost)return false;p.stamina-=cost;return true;}
    }
}
