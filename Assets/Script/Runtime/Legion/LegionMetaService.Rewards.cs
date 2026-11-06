using System;
using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionMetaService
    {
        public RewardBundle LastReward {get;private set;}
        public void ClearReward(){LastReward=null;}
        private void BeginRewards(string title="获得奖励"){LastReward=new RewardBundle{title=title};}
        private string RewardName(RewardKind kind,int index)
        {
            switch(kind){case RewardKind.Coins:return "金币";case RewardKind.Diamonds:return "钻石";case RewardKind.AdTicket:return "免广告券";case RewardKind.BlindBox:return "胜利盲盒";case RewardKind.UnitFragment:return GameBootstrap.Instance.LegionConfig.Unit("U0"+(index+1)).displayName+"碎片";case RewardKind.CommandFragment:return GameBootstrap.Instance.LegionConfig.Card(ProgressionRules.CommandId(index)).displayName+"碎片";default:return GameBootstrap.Instance.LegionConfig.Card("C"+(index+1).ToString("00")).displayName+"碎片";}
        }
        private void Award(RewardKind kind,int index,int amount)
        {
            if(amount<=0)return;if(LastReward==null)BeginRewards();
            switch(kind)
            {
                case RewardKind.Coins:Profile.coins=(int)Math.Min(2000000000L,(long)Profile.coins+amount);break;
                case RewardKind.Diamonds:AddDiamonds(amount);break;
                case RewardKind.UnitFragment:Profile.fragmentTenths[index]=(int)Math.Min(2000000000L,(long)Profile.fragmentTenths[index]+amount*10L);break;
                case RewardKind.CommandFragment:Profile.commandFragments[index]=(int)Math.Min(2000000000L,(long)Profile.commandFragments[index]+amount);break;
                case RewardKind.EnhancementFragment:Profile.enhancementFragments[index]=(int)Math.Min(2000000000L,(long)Profile.enhancementFragments[index]+amount);break;
                case RewardKind.AdTicket:Profile.adTickets+=amount;break;
                case RewardKind.BlindBox:Profile.blindBoxes+=amount;break;
            }
            LastReward.Add(kind,index,amount,RewardName(kind,index));
        }
        private RewardEntry RandomShard()
        {
            var types=new List<RewardEntry>();for(int i=0;i<ProgressionRules.UnitCount;i++)if(i!=6||Profile.IsStageUnlocked(8))types.Add(new RewardEntry{kind=RewardKind.UnitFragment,index=i});
            foreach(var c in config.cards)if(c.category==CardCategory.Command)types.Add(new RewardEntry{kind=RewardKind.CommandFragment,index=ProgressionRules.CommandIndex(c.id)});else if(c.category==CardCategory.Upgrade&&!c.FixedEnhancement&&c.id!="C43"&&c.id!="C44")types.Add(new RewardEntry{kind=RewardKind.EnhancementFragment,index=RunBuild.Index(c.id)});
            return types[SecureRange(types.Count)];
        }
        private void RandomFragments(int pieces){for(int i=0;i<pieces;i++){var e=RandomShard();Award(e.kind,e.index,1);}}
        public bool DrawFragments(int count)
        {
            if(count!=1&&count!=10)return false;int price=count==1?50:400;if(Profile.diamonds<price){LastMessage="钻石不足";return false;}
            Profile.diamonds-=price;BeginRewards(count==1?"碎片宝箱":"十连碎片宝箱");for(int i=0;i<count;i++){var e=RandomShard();Award(e.kind,e.index,5);}Commit();return true;
        }
        public bool OpenBlindBox()
        {
            if(Profile.blindBoxes<=0)return false;Profile.blindBoxes--;BeginRewards("胜利盲盒");if(SecureRange(100)<20)Award(RewardKind.Diamonds,0,5+SecureRange(6));else RandomFragments(1+SecureRange(3));Commit();return true;
        }
        public bool ClaimStageChest(int index)
        {
            if(index<0||index>=ProgressionRules.StageCount||!Profile.IsStageCleared(index)||Profile.ChestClaimed(index))return false;
            BeginRewards("首通宝箱 · "+config.stages[index].displayName);Profile.stageChestClaimed[index]=true;if(index<8)Profile.stageChestMask|=1<<index;Award(RewardKind.Coins,0,Mathf.Max(100,config.stages[index].coins));RandomFragments(5);
            if(index>=8||(Profile.firstClearDiamondMask&(1<<index))==0){Award(RewardKind.Diamonds,0,30);if(index<8)Profile.firstClearDiamondMask|=1<<index;}Commit();return true;
        }
        public const int StaminaRefillPrice=30;
        public bool RefillStamina()
        {
            RefreshDay(DateTime.UtcNow);if(Profile.stamina>=100||Profile.diamonds<StaminaRefillPrice)return false;
            Profile.diamonds-=StaminaRefillPrice;Profile.stamina=100;Profile.staminaTick=Profile.lastTrustedUtcTicks;Commit();return true;
        }
        public int ArmorCost=>180+16*Profile.armorTechnology;
        public int InitialUnitCost=>1200*(Profile.initialUnitBonus+1);
        public int TechnologyCost=>250+150*Profile.technology;
        public int SupplyCoins(int index)
        {int highest=0;for(int i=0;i<ProgressionRules.StageCount;i++)if(Profile.IsStageCleared(i))highest=i;float scale=index==0?.8f:index==6?1.2f:4;return Mathf.FloorToInt(config.stages[highest].coins*scale);}
        public int EnhancementCost(string id){int level=Profile.EnhancementLevel(id);return 150+15*level;}
        public int EnhancementPieces(string id)=>1+Profile.EnhancementLevel(id)/20;
        public bool UpgradeEnhancement(string id)
        {
            RefreshDay(DateTime.UtcNow);int i=RunBuild.Index(id);var card=GameBootstrap.Instance.LegionConfig.Card(id);if(card==null||card.FixedEnhancement||card.category!=CardCategory.Upgrade||i<0||i>=40)return false;
            int level=Profile.EnhancementLevel(id);if(level>=100){LastMessage="该项研究已完成";return false;}
            int price=EnhancementCost(id),pieces=EnhancementPieces(id);if(Profile.coins<price||Profile.enhancementFragments[i]<pieces)return false;
            Profile.coins-=price;Profile.enhancementFragments[i]-=pieces;Profile.enhancementLevels[i]=level+1;Profile.enhancementUpgradeDays[i]=Profile.dayStamp;RecordTask(3);Commit();return true;
        }
        public static readonly int[] DailyAdNeeds={0,0,0,1,2,3,1,2,3};
        private bool AcceptAd(string transaction,bool voucher)
        {
            if(string.IsNullOrEmpty(transaction)||Profile.claims.Contains("ad:"+transaction))return false;
            if(voucher){if(Profile.adTickets<=0)return false;Profile.adTickets--;}
            else{Profile.adsToday++;RecordTask(4);}
            Profile.claims.Add("ad:"+transaction);return true;
        }
        public bool DailySupplyStep(int index,string transaction=null,bool voucher=false,string expectedDay=null)
        {
            RefreshDay(DateTime.UtcNow);if(index<0||index>=9||(expectedDay!=null&&expectedDay!=Profile.dayStamp)||(Profile.dailySupplyMask&(1<<index))!=0)return false;
            int required=DailyAdNeeds[index];if(required>0)
            {
                if((index==3||index==5)&&voucher)return false;
                if(!AcceptAd(transaction,voucher))return false;Profile.dailyAdProgress[index]++;
                if(Profile.dailyAdProgress[index]<required){Commit();return true;}
            }
            BeginRewards("每日补给");Profile.dailySupplyMask|=1<<index;
            switch(index){case 0:Award(RewardKind.Coins,0,SupplyCoins(0));break;case 1:Award(RewardKind.Diamonds,0,10);break;case 2:RandomFragments(1);break;case 3:Award(RewardKind.AdTicket,0,2);break;case 4:RandomFragments(3);break;case 5:Award(RewardKind.AdTicket,0,8);break;case 6:Award(RewardKind.Coins,0,SupplyCoins(6));break;case 7:Award(RewardKind.Diamonds,0,15);break;case 8:Award(RewardKind.Coins,0,SupplyCoins(8));break;}Commit();return true;
        }
        private bool EnsureShop()
        {
            long hour=Profile.lastTrustedUtcTicks/TimeSpan.TicksPerHour;if(hour<=Profile.shopHour)return false;Profile.shopHour=hour;RefreshShopItems();return true;
        }
        private void RefreshShopItems()
        {
            var used=new HashSet<string>();for(int i=0;i<9;i++)
            {
                RewardEntry e;do{e=RandomShard();}while(!used.Add(e.kind+":"+e.index));
                Profile.shopKinds[i]=(int)e.kind;Profile.shopIndices[i]=e.index;Profile.shopAmounts[i]=1+SecureRange(5);Profile.shopDiamond[i]=i%2==0;Profile.shopPrices[i]=Profile.shopAmounts[i]*(Profile.shopDiamond[i]?15:600);Profile.shopSold[i]=false;
            }
        }
        public string ShopItemName(int index)
        {
            var kind=(RewardKind)Profile.shopKinds[index];string name=RewardName(kind,Profile.shopIndices[index]);
            bool fragment=kind==RewardKind.UnitFragment||kind==RewardKind.CommandFragment||kind==RewardKind.EnhancementFragment;
            return fragment&&name.EndsWith("碎片",StringComparison.Ordinal)?name.Substring(0,name.Length-2)+"（碎片）":name;
        }
        public bool BuyShop(int index)
        {
            RefreshDay(DateTime.UtcNow);if(index<0||index>=9||Profile.shopSold[index])return false;int price=Profile.shopPrices[index];
            if(Profile.shopDiamond[index]){if(Profile.diamonds<price)return false;Profile.diamonds-=price;}else{if(Profile.coins<price)return false;Profile.coins-=price;}
            Profile.shopSold[index]=true;BeginRewards("限时商店");Award((RewardKind)Profile.shopKinds[index],Profile.shopIndices[index],Profile.shopAmounts[index]);Commit();return true;
        }
        public bool RefreshShopAd(string transaction,bool voucher=false,string expectedDay=null)
        {
            RefreshDay(DateTime.UtcNow);if((expectedDay!=null&&expectedDay!=Profile.dayStamp)||Profile.shopAdRefreshes>=3||!AcceptAd(transaction,voucher))return false;
            Profile.shopAdRefreshes++;RefreshShopItems();Commit();return true;
        }
        public bool SweepReward(int index,string transaction=null,bool voucher=false)
        {
            RefreshDay(DateTime.UtcNow);if(index<0||index>=ProgressionRules.StageCount||!Profile.IsStageCleared(index)||Profile.sweepsToday>=10||Profile.stamina<ProgressionRules.SweepCost)return false;
            if(Profile.sweepsToday>=3&&!AcceptAd(transaction,voucher))return false;
            if(!ProgressionRules.ConsumeStamina(Profile,ProgressionRules.SweepCost,DateTime.UtcNow))return false;
            Profile.sweepsToday++;BeginRewards("扫荡完成");Award(RewardKind.Coins,0,Mathf.FloorToInt(config.stages[index].coins*.8f));RandomFragments(2);Commit();return true;
        }
        public int LatestUnclearedStage(){for(int i=0;i<ProgressionRules.StageCount;i++)if(!Profile.IsStageCleared(i))return i;return ProgressionRules.StageCount-1;}
        public bool CompleteLatestDeveloperStage()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(Application.isMobilePlatform)return false;int index=LatestUnclearedStage();return ClaimRun(new RunResult{runId="dev-"+Guid.NewGuid().ToString("N"),stageIndex=index,victory=true,time=599,aliveAllies=6,intervened=true});
#else
            return false;
#endif
        }
    }
}
