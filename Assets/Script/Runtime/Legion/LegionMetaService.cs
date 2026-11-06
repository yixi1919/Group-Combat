using System;
using System.IO;
using UnityEngine;

namespace Legion
{
    public sealed partial class LegionMetaService:MonoBehaviour
    {
        public LegionProfile Profile {get;private set;}
        public string RecoveryNotice {get;private set;}
        public bool IsReadOnly {get;private set;}
        private LegionGameConfig config;
        private string filePath;
        private bool savePending;private float retrySaveAt;
        public uint PendingSeed;
        public event Action Changed;
        private void Awake()
        {
            config=GameBootstrap.Instance.LegionConfig.Data;
            filePath=Path.Combine(Application.persistentDataPath,"saves","legion-profile.json");
            if(AtomicJsonStore.TryRead(filePath,out LegionProfile future,out bool fallback)&&!fallback&&future.schemaVersion>2)
            {Profile=new LegionProfile();IsReadOnly=true;RecoveryNotice="存档来自更新版本，已保留原文件。请使用对应版本继续游戏。";RefreshDay(DateTime.UtcNow);return;}
            if(AtomicJsonStore.TryRead(filePath,out LegionProfile saved,out bool recovered,PrepareLoadedProfile))
            {
                if(saved!=null&&saved.stageStars!=null&&saved.stageStars.Length>=8)ProgressionRules.Migrate(saved,DateTime.UtcNow);
                if(IsValid(saved)){Profile=saved;if(recovered)RecoveryNotice="主存档异常，已从备份恢复进度。";}
                else {Profile=new LegionProfile();IsReadOnly=true;RecoveryNotice="存档版本或数据异常。已保留文件，当前可游玩但不覆盖进度。";}
            }
            else
            {
                Profile=new LegionProfile();
                if(File.Exists(filePath)||File.Exists(filePath+".bak")||File.Exists(filePath+".tmp")){IsReadOnly=true;RecoveryNotice="存档及备份无法读取。已保留文件，当前可游玩但不保存进度。";}
            }
            bool refunded=RecoverInterruptedAdmission(Profile);RefreshDay(DateTime.UtcNow);if(refunded){RecoveryNotice="上次进入战场中断，已返还体力。";Commit();}
        }
        public static bool RecoverInterruptedAdmission(LegionProfile p)
        {
            int cost=p.pendingAdmissionCost;if(cost!=ProgressionRules.StageCost&&cost!=ProgressionRules.ChallengeCost)return false;
            p.stamina=(int)Math.Min(2000000000L,(long)p.stamina+cost);
            if(p.pendingAdmissionChallenge&&p.challengeDay==p.pendingAdmissionDay)p.challengeDay="";
            p.pendingAdmissionCost=0;p.pendingAdmissionChallenge=false;p.pendingAdmissionDay="";return true;
        }
        public static bool PrepareLoadedProfile(LegionProfile p)
        {
            if(p==null||(p.schemaVersion!=1&&p.schemaVersion!=2)||p.stageStars==null||p.stageStars.Length<8)return false;
            ProgressionRules.Migrate(p,DateTime.UtcNow);return IsValid(p);
        }
        public static bool IsValid(LegionProfile p)
        {
            if(p==null||p.schemaVersion!=2||p.coins<0||p.technology<0||p.technology>10||p.armorTechnology<0||p.armorTechnology>100||p.initialUnitBonus<0||p.initialUnitBonus>5||p.levels==null||p.levels.Length!=ProgressionRules.UnitCount||p.stars==null||p.stars.Length!=ProgressionRules.UnitCount||p.fragmentTenths==null||p.fragmentTenths.Length!=ProgressionRules.UnitCount||p.stageStars==null||p.stageStars.Length!=ProgressionRules.StageCount||p.claims==null||p.discovered==null||p.diamonds<0||p.stamina<0||p.commandSlots<3||p.commandSlots>8||p.cameraSize<2.4f||p.cameraSize>7.2f||p.commandLevels==null||p.commandLevels.Length!=ProgressionRules.CommandCount||p.commandFragments==null||p.commandFragments.Length!=ProgressionRules.CommandCount||p.dailyProgress==null||p.dailyProgress.Length!=5||p.dailyClaimed==null||p.dailyClaimed.Length!=5)return false;
            if(p.adTickets<0||p.blindBoxes<0||p.enhancementLevels==null||p.enhancementLevels.Length!=40||p.enhancementFragments==null||p.enhancementFragments.Length!=40||p.enhancementUpgradeDays==null||p.enhancementUpgradeDays.Length!=40||p.dailyAdProgress==null||p.dailyAdProgress.Length!=9||p.dailySupplyMask<0||p.dailySupplyMask>511||p.stageChestMask<0||p.stageChestMask>255||p.shopAdRefreshes<0||p.shopAdRefreshes>3)return false;
            for(int i=0;i<40;i++)if(p.enhancementLevels[i]<0||p.enhancementLevels[i]>100||p.enhancementFragments[i]<0)return false;
            for(int i=0;i<ProgressionRules.CommandCount;i++)if(p.commandLevels[i]<0||p.commandLevels[i]>5||p.commandFragments[i]<0)return false;
            for(int i=0;i<ProgressionRules.UnitCount;i++)if(p.levels[i]<1||p.levels[i]>ProgressionRules.UnitMaxLevel(i)||p.stars[i]<1||p.stars[i]>5||p.fragmentTenths[i]<0)return false;
            for(int i=0;i<ProgressionRules.StageCount;i++)if(p.stageStars[i]<0||p.stageStars[i]>7)return false;
            if(p.stageChestClaimed==null||p.stageChestClaimed.Length!=ProgressionRules.StageCount||p.shopKinds==null||p.shopKinds.Length!=9||p.shopIndices==null||p.shopIndices.Length!=9||p.shopAmounts==null||p.shopAmounts.Length!=9||p.shopPrices==null||p.shopPrices.Length!=9||p.shopDiamond==null||p.shopDiamond.Length!=9||p.shopSold==null||p.shopSold.Length!=9||float.IsNaN(p.cameraSize)||float.IsInfinity(p.cameraSize)||p.lastTrustedUtcTicks<0||p.lastTrustedUtcTicks>DateTime.MaxValue.Ticks||p.staminaTick<0||p.staminaTick>DateTime.MaxValue.Ticks)return false;
            if(p.dailyChestMask<0||p.dailyChestMask>15||p.weeklyChestMask<0||p.weeklyChestMask>15||p.sweepsToday<0||p.sweepsToday>10||p.dailyActivity<0||p.weeklyActivity<0)return false;
            if(p.pendingAdmissionCost!=0&&p.pendingAdmissionCost!=ProgressionRules.StageCost&&p.pendingAdmissionCost!=ProgressionRules.ChallengeCost)return false;
            for(int i=0;i<9;i++)if(p.shopKinds[i]<0||p.shopKinds[i]>(int)RewardKind.BlindBox||p.shopIndices[i]<0||p.shopAmounts[i]<0||p.shopPrices[i]<0||p.dailyAdProgress[i]<0)return false;
            return true;
        }
        public void RefreshDay(DateTime utc)
        {
            ProgressionRules.Refresh(Profile,utc);if(EnsureShop())Commit();
        }
        public void Commit()
        {
            if(!IsReadOnly)
            {
                try{AtomicJsonStore.Write(filePath,Profile,IsValid);savePending=false;if(RecoveryNotice!=null&&RecoveryNotice.StartsWith("进度保存失败"))RecoveryNotice="进度已重新保存。";}
                catch(Exception e){savePending=true;retrySaveAt=Time.unscaledTime+5;RecoveryNotice="进度保存失败，当前奖励仍保留在内存中："+e.Message;Debug.LogWarning(RecoveryNotice);}
            }
            Changed?.Invoke();
        }
        private void Give(int coins,int fragmentTenths){Award(RewardKind.Coins,0,coins);RandomFragments(Math.Max(0,fragmentTenths/10));}
        public bool Discover(string id)
        {
            if(Profile.discovered.Contains(id))return false;
            Profile.discovered.Add(id);Profile.claims.Add("encyclopedia:"+id);Give(20,0);Commit();return true;
        }
        public bool ClaimRun(RunResult result)
        {
            if(result==null||string.IsNullOrEmpty(result.runId)||result.runId.Length>128||result.stageIndex<0||result.stageIndex>=config.stages.Length||float.IsNaN(result.time)||float.IsInfinity(result.time)||result.time<0||result.bonusCoins<0)return false;
            if(result.isChallenge&&(string.IsNullOrEmpty(result.challengeEntryDay)||result.challengeEntryDay.Length!=8))return false;
            string claim="run:"+result.runId;if(Profile.claims.Contains(claim))return false;BeginRewards();
            RefreshDay(DateTime.UtcNow);bool replay=Profile.IsStageCleared(result.stageIndex);var stage=config.stages[result.stageIndex];
            float factor=result.victory?1:CombatMath.FailureRewardFactor(result.time);
            int stageCoins=Mathf.Max(1,Mathf.FloorToInt(stage.coins*factor));
            int coins=(int)Math.Min(2000000000L,(long)stageCoins+result.bonusCoins);
            int fragments=result.victory?stage.fragments*10:0;
            result.stageCoinsAwarded=stageCoins;result.bonusCoinsAwarded=Mathf.Max(0,result.bonusCoins);
            int mask=CombatMath.ProgressStarMask(result.time*600f/CombatWorld.StageDuration(result.stageIndex),result.victory);
            if(!result.isChallenge)Profile.stageStars[result.stageIndex]|=mask;
            if(result.victory||result.time>=60)RecordTask(1);
            if(result.victory)RecordTask(2);
            if(result.isChallenge)
            {
                string challengeClaim="challenge:"+result.challengeEntryDay;
                if(result.victory&&!Profile.claims.Contains(challengeClaim)){Profile.claims.Add(challengeClaim);AddDiamonds(50);result.diamondsAwarded=50;}
            }
            if(result.victory)
            {
                if(replay&&!result.isChallenge){int gems=CampaignProgression.ReplayDiamonds(result.stageIndex);Award(RewardKind.Diamonds,0,gems);result.diamondsAwarded=gems;}
                // First-clear gems are claimed from the chest beside this stage.
                Profile.completedRuns++;Award(RewardKind.BlindBox,0,1);result.blindBoxesAwarded=1;
                if(result.isChallenge&&(Profile.bestChallengeTime<=0||result.time<Profile.bestChallengeTime)){Profile.bestChallengeTime=result.time;Profile.bestChallengeDay=Profile.dayStamp;}
                if(Profile.firstWinDay!=Profile.dayStamp){Profile.firstWinDay=Profile.dayStamp;coins=(int)Math.Min(2000000000L,(long)coins+100);fragments+=30;result.firstWinCoinsAwarded=100;}
            }
            Profile.claims.Add(claim);Give(coins,fragments);
            result.fragmentRewards=LastReward;
            result.coinsAwarded=coins;result.fragmentTenthsAwarded=fragments;result.starMask=mask;
            Commit();return true;
        }
        public bool ClaimSignIn()=>DailySupplyStep(0);
        public bool ClaimChest(){LastMessage="请在出征页面领取副本首通宝箱";return false;}
        public bool Sweep(int stageIndex)=>SweepReward(stageIndex);
        public bool UpgradeUnit(int index)
        {
            if(index<0||index>=ProgressionRules.UnitCount)return false;int level=Profile.levels[index];if(level>=ProgressionRules.UnitMaxLevel(index))return false;int cost=config.levelCosts[level-1];
            if(Profile.coins<cost)return false;Profile.coins-=cost;Profile.levels[index]++;RecordTask(3);Commit();return true;
        }
        public bool UpgradeStar(int index)
        {
            if(index<0||index>=ProgressionRules.UnitCount)return false;
            int star=Profile.stars[index];if(star>=5||Profile.coins<config.starCoins[star]||Profile.fragmentTenths[index]<config.starFragments[star]*10)return false;
            Profile.coins-=config.starCoins[star];Profile.fragmentTenths[index]-=config.starFragments[star]*10;Profile.stars[index]++;RecordTask(3);Commit();return true;
        }
        public bool UpgradeTechnology()
        {
            int price=TechnologyCost;if(Profile.technology>=10||Profile.coins<price)return false;
            Profile.coins-=price;Profile.technology++;RecordTask(3);Commit();return true;
        }
        public bool UpgradeArmor()
        {
            int price=ArmorCost;if(Profile.armorTechnology>=100||Profile.coins<price)return false;
            Profile.coins-=price;Profile.armorTechnology++;RecordTask(3);Commit();return true;
        }
        public bool UpgradeInitialUnits()
        {
            int price=InitialUnitCost;if(Profile.initialUnitBonus>=5||Profile.coins<price)return false;
            Profile.coins-=price;Profile.initialUnitBonus++;RecordTask(3);Commit();return true;
        }
        public void ToggleRelic(){if(!Profile.RelicUnlocked)return;Profile.relicEquipped=!Profile.relicEquipped;Commit();}
        public bool ClaimAd(string transactionId,int coins,int fragments)
        {
            if(coins<0||fragments<0||fragments>100000)return false;
            RefreshDay(DateTime.UtcNow);string claim="ad:"+transactionId;
            if(string.IsNullOrEmpty(transactionId)||Profile.claims.Contains(claim))return false;
            Profile.claims.Add(claim);Profile.adsToday++;Give(coins,fragments*10);RecordTask(4);Commit();return true;
        }
        private void OnApplicationPause(bool paused){if(!paused)RefreshDay(DateTime.UtcNow);Commit();}
        private void OnApplicationFocus(bool focused){if(focused){RefreshDay(DateTime.UtcNow);Commit();}}
        private void OnApplicationQuit(){if(Profile!=null)Commit();}
        private void Update(){if(savePending&&Time.unscaledTime>=retrySaveAt)Commit();}
    }
}
