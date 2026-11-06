using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private float supplyScrollPosition=1;
        private TMP_Text shopCountdown;
        private const float SupplyHeight=3165;
        private RectTransform SupplyBox(Transform content,string name,float top,float height,float x=0,float width=1,Color? color=null)
        {return ui.Box(content,name,x,1-(top+height)/SupplyHeight,width,height/SupplyHeight,color);}
        private void DrawSupply()
        {
            if(ui.Root.GetComponent<UiFontAtlasRepair>()==null)ui.Root.gameObject.AddComponent<UiFontAtlasRepair>();
            var p=Meta.Profile;var content=ui.Scroll(body,0,0,1,1,SupplyHeight);
            content.parent.GetComponent<ScrollRect>().scrollSensitivity=35;var hitArea=UiSceneComponent.Get<Image>(content.parent.gameObject);hitArea.color=Color.clear;hitArea.raycastTarget=true;
            var title=SupplyBox(content,"SupplyTitle",0,85,0,1,new Color(.15f,.29f,.27f));ui.Text(title,"补给",0,0,1,1,58,Color.white,TextAlignmentOptions.Center);
            var draw=SupplyBox(content,"FragmentDraw",120,450,0,1,new Color(.22f,.39f,.34f));
            SupplyWell(draw,.02f,.045f,.96f,.73f,new Color(.88f,.97f,.77f));Art45(draw,"SupplyChest",.035f,.07f,.35f,.69f);ui.Text(draw,"抽碎片",.025f,1-76f/450,.95f,76f/450,62);
            DrawPriceButton(draw,"抽一次",50,.425f,.31f,.25f,.40f,()=>RewardAct(()=>Meta.DrawFragments(1)),p.diamonds>=50);
            DrawPriceButton(draw,"抽十次",400,.705f,.31f,.25f,.40f,()=>RewardAct(()=>Meta.DrawFragments(10)),p.diamonds>=400);
            Art45(draw,"DiscountBadge",.90f,.63f,.10f,.20f);ui.Text(draw,"8折",.90f,.63f,.10f,.20f,34,Color.white,TextAlignmentOptions.Center);
            var blind=ui.Box(draw,"BlindBox",.425f,.06f,.53f,.21f,new Color(.87f,.96f,.81f));Art45(blind,"BlindGift",.015f,.05f,.15f,.9f);
            TaskInk(blind,"胜利盲盒 ×"+p.blindBoxes,.18f,.06f,.52f,.88f,34);
            PaintedButton(blind,"开启",.73f,.08f,.25f,.84f,()=>RewardAct(Meta.OpenBlindBox),p.blindBoxes>0,"ButtonGreen",40);
            var daily=SupplyBox(content,"DailySection",610,960,0,1,new Color(.22f,.39f,.34f));SupplyText(daily,"每日补给",.025f,1-76f/960,.95f,76f/960,62);
            int[] amounts={Meta.SupplyCoins(0),10,1,2,3,8,Meta.SupplyCoins(6),15,Meta.SupplyCoins(8)};
            for(int i=0;i<9;i++)
            {
                int n=i,need=LegionMetaService.DailyAdNeeds[i];bool claimed=(p.dailySupplyMask&(1<<i))!=0,voucherAllowed=i!=3&&i!=5;
                bool useVoucher=need>0&&voucherAllowed&&p.adTickets>0;bool available=need==0||GameBootstrap.Instance.Platform.RewardedAdsAvailable||useVoucher;
                var card=SupplyBox(content,"DailySupply"+i,710+i/3*290,260,.025f+i%3*.325f,.30f,new Color(.88f,.97f,.79f));
                var well=SupplyWell(card,.035f,.32f,.93f,.635f,i==3||i==5||i==4?new Color(.58f,.86f,.97f):new Color(.88f,.96f,.72f));
                string icon=i==0||i==6||i==8?"CoinPile":i==1||i==7?"DiamondPile":i==3||i==5?"TicketStack":"ShardBadge";
                SupplyArt(well,icon,.11f,.08f,.73f,.84f,icon=="ShardBadge"?(i==4?new Color(.73f,.43f,1):LegionUi.Amber):Color.white);
                SupplyText(well,"×"+amounts[i],.49f,.015f,.47f,.40f,55,TextAlignmentOptions.Right);
                if(need==0){var free=ui.Box(card,"FreeTag",.035f,.785f,.37f,.17f,LegionUi.Amber);TaskInk(free,"免费",.03f,0,.94f,1,36);}
                if(need>0&&p.dailyAdProgress[i]>0)ui.Text(card,p.dailyAdProgress[i]+"/"+need,.05f,.76f,.9f,.22f,28,LegionUi.Amber,TextAlignmentOptions.Right);
                string label=claimed?"已领取":need==0?"领取":available?(useVoucher?"免广 ×":"观看 ×")+Mathf.Max(1,need-p.dailyAdProgress[i]):"暂不可用";
                var button=PaintedButton(card,label,.055f,.05f,.89f,.225f,()=>{if(need==0)RewardAct(()=>Meta.DailySupplyStep(n));else DailyAdChain(n);},!claimed&&!adBusy&&available,need==0?"ButtonGreen":"ButtonBlue",38);
                button.name="DailyClaim"+i;
                if(need>0&&button.interactable){LegionUiSkin.Apply(button.image,"ButtonBlue",new Color(.20f,.67f,.97f));SupplyVideo(button);}
                UiSceneComponent.Get<CanvasGroup>(well.gameObject).alpha=claimed?.48f:1f;
            }
            var shop=SupplyBox(content,"ShopSection",1610,1395,0,1,new Color(.22f,.39f,.34f));
            var shopHeader=ui.Box(shop,"ShopHeader",0,1-84f/1395,1,84f/1395);
            ui.Text(shopHeader,"限时商店",.025f,.05f,.40f,.95f,62);Picture(shopHeader,"Clock",.435f,.20f,.07f,.65f);shopCountdown=SupplyText(shopHeader,"",.51f,.15f,.17f,.70f,34,TextAlignmentOptions.Center);
            var refresh=PaintedButton(shopHeader,"刷新 "+p.shopAdRefreshes+"/3",.70f,.13f,.285f,.79f,()=>{string day=Meta.Profile.dayStamp;RequestAd("shop-refresh",true,(tx,v)=>Act(()=>Meta.RefreshShopAd(tx,v,day)));},p.shopAdRefreshes<3&&!adBusy&&(GameBootstrap.Instance.Platform.RewardedAdsAvailable||p.adTickets>0),"ButtonGreen",33);refresh.name="ShopRefresh";SupplyVideo(refresh);
            for(int i=0;i<9;i++)
            {
                int n=i;var card=SupplyBox(content,"ShopItem"+i,1720+i/3*430,400,.025f+i%3*.325f,.30f,new Color(.88f,.97f,.79f));
                var name=TaskInk(card,Meta.ShopItemName(i),.035f,.85f,.93f,.12f,41);name.alignment=TextAlignmentOptions.Center;name.enableWordWrapping=false;
                var kind=(RewardKind)p.shopKinds[i];int index=p.shopIndices[i];
                var well=SupplyWell(card,.045f,.245f,.91f,.575f,SupplyRewardColor(kind,index));well.name="ProductPortraitWell";
                var art=ui.Box(well,"ProductArt",.045f,.035f,.91f,.93f);ui.RewardArt(art,kind,index,0,0,1,1);
                SupplyArt(well,"ShardBadge",.035f,.025f,.24f,.29f,LegionUi.Amber).name="ProductShardBadge";
                SupplyText(well,"×"+p.shopAmounts[i],.51f,.015f,.46f,.31f,56,TextAlignmentOptions.Right).name="ProductQuantity";
                bool affordable=(p.shopDiamond[i]?p.diamonds:p.coins)>=p.shopPrices[i];
                var b=PaintedButton(card,p.shopSold[i]?"已兑换":p.shopPrices[i].ToString(),.055f,.05f,.89f,.165f,()=>RewardAct(()=>Meta.BuyShop(n)),!p.shopSold[i]&&affordable,"ButtonGold",43);b.name="ShopBuy"+i;
                if(!p.shopSold[i]){Picture(b.transform,p.shopDiamond[i]?"Diamonds":"Coins",.12f,.08f,.24f,.84f);foreach(var t in b.GetComponentsInChildren<TMP_Text>()){t.rectTransform.anchorMin=new Vector2(.37f,.02f);t.rectTransform.anchorMax=new Vector2(.96f,.98f);}}
                else{var dim=ui.Box(well,"SoldOverlay",0,0,1,1,new Color(0,0,0,.40f));dim.GetComponent<Image>().raycastTarget=false;}
            }
            var settings=SupplyBox(content,"SettingsEntry",3045,80);var settingButton=PaintedButton(settings,"设置",0,0,1,1,()=>LegionSettingsWindow.Show(ui),true,"ButtonBlue",36);settingButton.name="SettingsButton";
            RefreshWallet();Canvas.ForceUpdateCanvases();content.parent.GetComponent<ScrollRect>().verticalNormalizedPosition=supplyScrollPosition;
        }
        private void DrawPriceButton(Transform parent,string title,int price,float x,float y,float w,float h,UnityEngine.Events.UnityAction action,bool enabled)
        {
            var b=PaintedButton(parent,"",x,y,w,h,action,enabled,"ButtonGold");b.name="DrawFragments"+price;
            SupplyText(b.transform,title,.03f,.51f,.94f,.43f,47,TextAlignmentOptions.Center);Picture(b.transform,"Diamonds",.13f,.08f,.29f,.36f);
            SupplyText(b.transform,price.ToString(),.43f,.05f,.52f,.42f,46,TextAlignmentOptions.Center);
        }
    }
}
