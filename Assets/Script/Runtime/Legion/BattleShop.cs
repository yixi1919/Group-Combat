using System;
using UnityEngine;
namespace Legion
{
    [Serializable]public sealed class BattleShopPrice {public string id;public int coins;}
    [Serializable]public sealed class BattleShopSettings
    {
        public int startingCoins=40,killCoins=2,summonedKillCoins=1,eliteKillCoins=28,bossKillCoins=80;
        public float priceMultiplier=1.44f;
        public int itemPriceScale=2;
        public BattleShopPrice[] prices;
        public static BattleShopSettings Load()
        {
            var asset=Resources.Load<TextAsset>("Legion/ShopPrices");
            return asset!=null?JsonUtility.FromJson<BattleShopSettings>(asset.text):new BattleShopSettings();
        }
        public static float ProgressPriceMultiplier(float elapsedSeconds)=>1+2.5f*Mathf.Clamp01(elapsedSeconds/600f);
        public int Price(CardOffer offer,float elapsedSeconds=0)
        {
            if(offer.id=="C42")return 1;
            if(offer.id=="C44")return 23;
            int value=25;if(prices!=null)foreach(var p in prices)if(p.id==offer.id){value=p.coins;break;}
            float multiplier=offer.definition!=null&&(offer.definition.category==CardCategory.Recruit||offer.definition.category==CardCategory.Command)?offer.Quantity:offer.rarity==CardRarity.Legendary?3:offer.rarity==CardRarity.Rare?2:1;
            int openingPrice=Mathf.Max(1,Mathf.RoundToInt(value*multiplier*priceMultiplier))*Mathf.Max(1,itemPriceScale);
            float cardDiscount=offer.id=="C15"||offer.id=="C26"?.8f:1f;
            return Mathf.Max(1,Mathf.RoundToInt(openingPrice*cardDiscount*.75f*ProgressPriceMultiplier(elapsedSeconds)));
        }
    }
    public sealed partial class CombatWorld
    {
        public readonly BattleShopSettings ShopSettings=BattleShopSettings.Load();
        public int BattleCoins {get;private set;}
        public int EarnedBattleCoins {get;private set;}
        public bool IsShopping=>IsChoosing&&Cards.Source==DraftSource.Level;
        internal void AwardKillCoins(UnitRuntime unit)
        {
            int coins=unit.IsBoss?ShopSettings.bossKillCoins:unit.isElite?ShopSettings.eliteKillCoins:unit.summoned?ShopSettings.summonedKillCoins:ShopSettings.killCoins;
            coins=Mathf.Max(1,coins);BattleCoins+=coins;EarnedBattleCoins+=coins;TraceEvent("battle_coins",coins+";balance="+BattleCoins);
        }
        internal bool SpendBattleCoins(int price){if(price<0||BattleCoins<price)return false;BattleCoins-=price;return true;}
        public int ShopInterestBonus
        {
            get
            {
                if(!IsShopping||Cards.ShopGoodsTaken||Build.Stack("C42")==0)return 0;
                long bonus=(long)Math.Floor(BattleCoins*(decimal)Build.Value("C42",.3f));
                return (int)Math.Min(int.MaxValue-(long)BattleCoins,Math.Max(0,bonus));
            }
        }
        public bool LeaveShop()
        {
            if(!IsShopping||Cards.PendingRecruit!=null)return false;
            int interest=ShopInterestBonus;
            if(interest>0){BattleCoins+=interest;EarnedBattleCoins=(int)Math.Min(int.MaxValue,(long)EarnedBattleCoins+interest);TraceEvent("shop_interest",interest+";balance="+BattleCoins);}
            TraceEvent("shop_leave",BattleCoins.ToString());CompleteChoice();return true;
        }
    }
}

