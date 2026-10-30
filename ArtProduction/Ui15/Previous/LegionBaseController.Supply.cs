using System;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private bool adBusy;
        private void DrawSupply()
        {
            var p=Meta.Profile;var content=ui.Scroll(body,0,0,1,1,2400);
            ui.Text(content,"宝箱抽碎片",0,.94f,1,.035f,40);var draw=ui.Box(content,"FragmentDraw",0,.835f,1,.09f,LegionUi.Panel);ui.Decoration(draw,"SupplyChest",.015f,.05f,.21f,.90f);
            ui.Text(draw,"随机补给箱",.245f,.62f,.70f,.25f,32,LegionUi.TextInk);ui.Text(draw,"每箱5片同种碎片 · 完全随机",.245f,.39f,.70f,.21f,24,LegionUi.Muted);
            ui.Button(draw,"抽一次 · 50钻",.245f,.08f,.32f,.25f,()=>RewardAct(()=>Meta.DrawFragments(1)),p.diamonds>=50,25);ui.Button(draw,"抽十次 · 400钻",.60f,.08f,.35f,.25f,()=>RewardAct(()=>Meta.DrawFragments(10)),p.diamonds>=400,25);
            ui.Button(content,"胜利盲盒 ×"+p.blindBoxes+" · 开启\n20%钻石 / 80%随机碎片",0,.79f,1,.035f,()=>RewardAct(Meta.OpenBlindBox),p.blindBoxes>0,27);
            ui.Text(content,"每日补给",0,.735f,1,.035f,40);
            string[] names={"金币 ×80","钻石 ×10","随机碎片 ×1","免广告券 ×2","随机碎片 ×3","免广告券 ×8","金币 ×120","钻石 ×15","金币 ×400"};
            for(int i=0;i<9;i++)
            {
                int n=i,need=LegionMetaService.DailyAdNeeds[i];bool claimed=(p.dailySupplyMask&(1<<i))!=0,voucherAllowed=i!=3&&i!=5;
                var box=ui.Box(content,"DailySupply"+i,i%3*.34f,.65f-i/3*.085f,.32f,.075f,LegionUi.Panel);
                ui.Decoration(box,i==0||i==6||i==8?"Coins":i==1||i==7?"Diamonds":i==3||i==5?"Tasks":"Enhancement",.02f,.61f,.23f,.32f);
                ui.Text(box,names[i]+"\n"+(need==0?"免费补给":"广告 "+p.dailyAdProgress[i]+" / "+need),.27f,.51f,.69f,.46f,25,LegionUi.Accent,TMPro.TextAlignmentOptions.Center);
                bool available=need==0||GameBootstrap.Instance.Platform.RewardedAdsAvailable||voucherAllowed&&p.adTickets>0;
                ui.Button(box,claimed?"已领取":need==0?"直接领取":available?"领取":"广告未接入",.04f,.025f,.92f,.45f,()=>{if(need==0)RewardAct(()=>Meta.DailySupplyStep(n));else DailyAdChain(n);},!claimed&&!adBusy&&available,24);
            }
            ui.Text(content,"限时商店",0,.415f,1,.035f,40);var nextHour=new DateTime((p.shopHour+1)*TimeSpan.TicksPerHour,DateTimeKind.Utc).ToLocalTime();ui.Text(content,"下次刷新 "+nextHour.ToString("HH:mm")+" · 广告刷新 "+p.shopAdRefreshes+" / 3",0,.375f,1,.03f,26,LegionUi.Muted);
            ui.Button(content,"广告刷新商店 · 每日最多3次",0,.335f,1,.03f,()=>{string day=Meta.Profile.dayStamp;RequestAd("shop-refresh",true,(tx,v)=>Act(()=>Meta.RefreshShopAd(tx,v,day)));},p.shopAdRefreshes<3&&!adBusy&&(GameBootstrap.Instance.Platform.RewardedAdsAvailable||p.adTickets>0),26);
            for(int i=0;i<9;i++)
            {
                int n=i;var box=ui.Box(content,"ShopItem"+i,i%3*.34f,.25f-i/3*.085f,.32f,.075f,LegionUi.Panel);
                ui.Text(box,Meta.ShopItemName(i)+"\n×"+p.shopAmounts[i],.27f,.51f,.69f,.46f,25,LegionUi.Accent,TMPro.TextAlignmentOptions.Center);
                ui.Button(box,p.shopSold[i]?"已兑换":p.shopPrices[i]+(p.shopDiamond[i]?"钻石":"金币"),.04f,.025f,.92f,.45f,()=>RewardAct(()=>Meta.BuyShop(n)),!p.shopSold[i]&&(p.shopDiamond[i]?p.diamonds:p.coins)>=p.shopPrices[i],24);
            }
            ui.Button(content,"设置",0,.015f,1,.035f,()=>LegionSettingsWindow.Show(ui),true,30);
        }
        private void DailyAdChain(int index)
        {
            var p=Meta.Profile;if((p.dailySupplyMask&(1<<index))!=0)return;string day=p.dayStamp;
            RequestAd("daily-supply-"+index,index!=3&&index!=5,(tx,v)=>
            {
                Meta.ClearReward();if(!Meta.DailySupplyStep(index,tx,v,day)){notice.text="领取条件已变化，请重试";return;}
                if((Meta.Profile.dailySupplyMask&(1<<index))!=0){if(Meta.LastReward!=null)LegionRewardPanel.Show(ui,Meta.LastReward);}else DailyAdChain(index);
            });
        }
        private void RequestAd(string purpose,bool allowVoucher,Action<string,bool> completed)
        {
            if(adBusy)return;
            if(allowVoucher&&Meta.Profile.adTickets>0){completed("voucher-"+Guid.NewGuid().ToString("N"),true);return;}
            if(!GameBootstrap.Instance.Platform.RewardedAdsAvailable){notice.text="广告服务尚未接入，未消耗次数或资源";return;}
            adBusy=true;bool handled=false;GameBootstrap.Instance.Platform.ShowRewarded(purpose,(success,transaction)=>
            {
                if(handled)return;handled=true;adBusy=false;
                if(this==null)return;if(success&&!string.IsNullOrEmpty(transaction))completed(transaction,false);else notice.text="广告未完成，已完成的连续观看进度保留";
            });
        }
    }
}
