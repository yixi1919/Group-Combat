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
        public uint PendingSeed;
        public event Action Changed;
        private void Awake()
        {
            config=GameBootstrap.Instance.LegionConfig.Data;
            filePath=Path.Combine(Application.persistentDataPath,"saves","legion-profile.json");
            if(GameBootstrap.Instance.Saves.TryLoadDocument("legion-profile",out LegionProfile saved,out bool recovered))
            {
                if(saved!=null&&saved.stageStars!=null&&saved.stageStars.Length>=8)ProgressionRules.Migrate(saved,DateTime.UtcNow);
                if(IsValid(saved)){Profile=saved;if(recovered)RecoveryNotice="主存档异常，已从备份恢复进度。";}
                else {Profile=new LegionProfile();IsReadOnly=true;RecoveryNotice="存档版本或数据异常。已保留文件，当前可游玩但不覆盖进度。";}
            }
            else
            {
                Profile=new LegionProfile();
                if(File.Exists(filePath)||File.Exists(filePath+".bak")){IsReadOnly=true;RecoveryNotice="存档及备份无法读取。已保留文件，当前可游玩但不保存进度。";}
            }
            RefreshDay(DateTime.UtcNow);
        }
        public static bool IsValid(LegionProfile p)
        {
            if(p==null||p.schemaVersion!=2||p.coins<0||p.technology<0||p.technology>10||p.armorTechnology<0||p.armorTechnology>100||p.initialUnitBonus<0||p.initialUnitBonus>5||p.levels==null||p.levels.Length!=ProgressionRules.UnitCount||p.stars==null||p.stars.Length!=ProgressionRules.UnitCount||p.fragmentTenths==null||p.fragmentTenths.Length!=ProgressionRules.UnitCount||p.stageStars==null||p.stageStars.Length!=ProgressionRules.StageCount||p.claims==null||p.discovered==null||p.diamonds<0||p.stamina<0||p.commandSlots<3||p.commandSlots>8||p.cameraSize<2.4f||p.cameraSize>12||p.commandLevels==null||p.commandLevels.Length!=ProgressionRules.CommandCount||p.commandFragments==null||p.commandFragments.Length!=ProgressionRules.CommandCount||p.dailyProgress==null||p.dailyProgress.Length!=5||p.dailyClaimed==null||p.dailyClaimed.Length!=5)return false;
            if(p.adTickets<0||p.blindBoxes<0||p.enhancementLevels==null||p.enhancementLevels.Length!=40||p.enhancementFragments==null||p.enhancementFragments.Length!=40||p.enhancementUpgradeDays==null||p.enhancementUpgradeDays.Length!=40||p.dailyAdProgress==null||p.dailyAdProgress.Length!=9||p.dailySupplyMask<0||p.dailySupplyMask>511||p.stageChestMask<0||p.stageChestMask>255||p.shopAdRefreshes<0||p.shopAdRefreshes>3)return false;
            for(int i=0;i<40;i++)if(p.enhancementLevels[i]<0||p.enhancementLevels[i]>100||p.enhancementFragments[i]<0)return false;
            for(int i=0;i<ProgressionRules.CommandCount;i++)if(p.commandLevels[i]<0||p.commandLevels[i]>5||p.commandFragments[i]<0)return false;
            for(int i=0;i<ProgressionRules.UnitCount;i++)if(p.levels[i]<1||p.levels[i]>ProgressionRules.UnitMaxLevel(i)||p.stars[i]<1||p.stars[i]>5||p.fragmentTenths[i]<0)return false;
            for(int i=0;i<ProgressionRules.StageCount;i++)if(p.stageStars[i]<0||p.stageStars[i]>7)return false;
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
                try{GameBootstrap.Instance.Saves.SaveDocument("legion-profile",Profile);}
                catch(Exception e){RecoveryNotice="进度保存失败，当前奖励仍保留在内存中："+e.Message;Debug.LogWarning(RecoveryNotice);}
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
            BeginRewards();string claim="run:"+result.runId;if(Profile.claims.Contains(claim))return false;
            RefreshDay(DateTime.UtcNow);var stage=config.stages[result.stageIndex];
            float factor=result.victory?1:CombatMath.FailureRewardFactor(result.time);
            int coins=Mathf.FloorToInt(stage.coins*factor)+(factor>0?result.bonusCoins:0);
            int fragments=result.victory?stage.fragments*10:0;
            result.stageCoinsAwarded=Mathf.FloorToInt(stage.coins*factor);result.bonusCoinsAwarded=factor>0?result.bonusCoins:0;
            int mask=0;
            if(result.victory||result.time>=60)RecordTask(1);
            if(result.victory)RecordTask(2);
            if(result.isChallenge)
            {
                string challengeClaim="challenge:"+result.challengeEntryDay;
                if(result.victory&&!Profile.claims.Contains(challengeClaim)){Profile.claims.Add(challengeClaim);AddDiamonds(50);result.diamondsAwarded=50;}
            }
            if(result.victory)
            {
                mask=1;if(result.aliveAllies>=Mathf.CeilToInt(result.initialAllies*0.5f))mask|=2;if(result.intervened)mask|=4;
                if(!result.isChallenge)
                {
                    Profile.stageStars[result.stageIndex]|=mask;
                    // First-clear gems are claimed from the chest beside this stage.
                }
                Profile.completedRuns++;Award(RewardKind.BlindBox,0,1);result.blindBoxesAwarded=1;
                if(result.isChallenge&&(Profile.bestChallengeTime<=0||result.time<Profile.bestChallengeTime)){Profile.bestChallengeTime=result.time;Profile.bestChallengeDay=Profile.dayStamp;}
                if(Profile.firstWinDay!=Profile.dayStamp){Profile.firstWinDay=Profile.dayStamp;coins+=100;fragments+=30;result.firstWinCoinsAwarded=100;}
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
            RefreshDay(DateTime.UtcNow);string claim="ad:"+transactionId;
            if(string.IsNullOrEmpty(transactionId)||Profile.claims.Contains(claim))return false;
            Profile.claims.Add(claim);Profile.adsToday++;Give(coins,fragments*10);RecordTask(4);Commit();return true;
        }
        private void OnApplicationPause(bool paused){if(!paused)RefreshDay(DateTime.UtcNow);Commit();}
        private void OnApplicationFocus(bool focused){if(focused){RefreshDay(DateTime.UtcNow);Commit();}}
    }
}
