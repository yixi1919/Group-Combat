using System;
using UnityEngine;
namespace Legion
{
    public static class ProgressionRules
    {
        public const int CommandCount=13;
        public const int StaminaCap=100,RegenSeconds=360,StageCost=10,ChallengeCost=15,SweepCost=8,DrawCost=50;
        public static readonly string[] TaskNames={"发起分享","完成2局作战（每局至少60秒或通关）","通关任意关卡","完成3次升级（兵种/科技/卡牌）","完成3次激励广告"};
        public static readonly int[] TaskTargets={1,2,1,3,3},TaskCoins={40,60,60,60,60};
        public static readonly int[] DailyThresholds={20,40,60,80},WeeklyThresholds={100,250,400,560};
        public static readonly int[] DailyDiamonds={10,15,20,30},WeeklyDiamonds={40,60,100,150};
        public static int CommandIndex(string id)
        {if(string.IsNullOrEmpty(id)||id.Length!=3||id[0]!='C')return -1;int n=(id[1]-'0')*10+id[2]-'0';return n>=19&&n<=28?n-19:n==30?10:n==32?11:n==35?12:-1;}
        public static string CommandId(int index)=>index<10?"C"+(19+index):index==10?"C30":index==11?"C32":"C35";
        public static float TierAttack(int tier)=>tier==3?2:tier==2?1.5f:1;
        public static float TierHealth(int tier)=>tier==3?5:tier==2?1.8f:1;
        public static void Migrate(LegionProfile p,DateTime utc)
        {
            EnsureFields(p);
            if(p.schemaVersion!=1)return;
            p.schemaVersion=2;p.balanceVersion="0.2";p.stamina=100;p.staminaTick=Math.Max(utc.Ticks,p.lastTrustedUtcTicks);p.commandSlots=3;p.cameraSize=9.6f;
            p.commandLevels=new[]{0,1,0,0,0,0,1,1,0,0,0,0,0};p.commandFragments=new int[CommandCount];p.dailyProgress=new int[5];p.dailyClaimed=new bool[5];p.weekStamp="";
            p.dailyActivity=p.weeklyActivity=p.dailyChestMask=p.weeklyChestMask=0;
            for(int i=0;i<8;i++)if((p.stageStars[i]&1)!=0){p.firstClearDiamondMask|=1<<i;p.diamonds+=30;}
        }
        private static T[] Resize<T>(T[] old,int length){if(old!=null&&old.Length==length)return old;var a=new T[length];if(old!=null)Array.Copy(old,a,Math.Min(length,old.Length));return a;}
        public static void EnsureFields(LegionProfile p)
        {
            p.commandLevels=Resize(p.commandLevels,CommandCount);p.commandFragments=Resize(p.commandFragments,CommandCount);
            p.enhancementLevels=Resize(p.enhancementLevels,40);p.enhancementFragments=Resize(p.enhancementFragments,40);p.enhancementUpgradeDays=Resize(p.enhancementUpgradeDays,40);
            p.dailyAdProgress=Resize(p.dailyAdProgress,9);p.shopKinds=Resize(p.shopKinds,9);p.shopIndices=Resize(p.shopIndices,9);p.shopAmounts=Resize(p.shopAmounts,9);p.shopPrices=Resize(p.shopPrices,9);p.shopDiamond=Resize(p.shopDiamond,9);p.shopSold=Resize(p.shopSold,9);
            if(p.stageStars!=null&&p.stageStars.Length==8)for(int i=0;i<8;i++)if((p.firstClearDiamondMask&(1<<i))!=0)p.stageStars[i]|=1;
            p.progressionRevision=4;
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
