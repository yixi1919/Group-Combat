using System;
using UnityEngine;
namespace Legion
{
    [Serializable]public sealed class BattleShopPrice {public string id;public int coins;}
    [Serializable]public sealed class BattleShopSettings
    {
        public int startingCoins=40,killCoins=3,summonedKillCoins=1,eliteKillCoins=35,bossKillCoins=100;
        public float priceMultiplier=1.44f;
        public BattleShopPrice[] prices;
        public static BattleShopSettings Load()
        {
            var asset=Resources.Load<TextAsset>("Legion/ShopPrices");
            return asset!=null?JsonUtility.FromJson<BattleShopSettings>(asset.text):new BattleShopSettings();
        }
        public int Price(CardOffer offer)
        {
            int value=25;if(prices!=null)foreach(var p in prices)if(p.id==offer.id){value=p.coins;break;}
            float multiplier=offer.definition!=null&&(offer.definition.category==CardCategory.Recruit||offer.definition.category==CardCategory.Command)?offer.Quantity:offer.rarity==CardRarity.Legendary?3:offer.rarity==CardRarity.Rare?2:1;
            return Mathf.Max(1,Mathf.RoundToInt(value*multiplier*priceMultiplier));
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
        public bool LeaveShop(){if(!IsShopping||Cards.PendingRecruit!=null)return false;TraceEvent("shop_leave",BattleCoins.ToString());CompleteChoice();return true;}
    }
}

