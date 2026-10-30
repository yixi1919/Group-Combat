using System;
using System.IO;
using System.Linq;
using Legion;
using UnityEngine;

public static class Ui80Preview
{
    public static void Render()
    {
        Directory.CreateDirectory("Development/Ui80");File.WriteAllText("Development/Ui80/hud-zoom-actions.txt","");
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var capture=typeof(UiSceneMigration).GetMethod("Capture",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name=="battle-hud")
                {
                    var game=ui.Root.GetComponentInParent<LegionGameController>();var zoom=ui.Root.GetComponentInChildren<BattleHudZoom80>();var canvas=ui.Root.GetComponentInParent<Canvas>();var rect=(RectTransform)zoom.transform;
                    var point=RectTransformUtility.WorldToScreenPoint(canvas.worldCamera,rect.TransformPoint(rect.rect.center));if((bool)typeof(LegionGameController).GetMethod("InBattle",flags).Invoke(game,new object[]{point}))throw new InvalidOperationException("HUD zoom overlaps battle input.");
                    zoom.OnPointerDown(null);zoom.slider.value=60;if(Mathf.Abs(game.battleCamera.orthographicSize-7.2f)>.001f)throw new InvalidOperationException("Far zoom failed.");
                    game.World.SetMoveInput(Vector2.right);typeof(LegionGameController).GetMethod("ReadInput",flags).Invoke(game,null);if((Vector2)typeof(CombatWorld).GetField("input",flags).GetValue(game.World)!=Vector2.zero)throw new InvalidOperationException("Zoom moved squad.");
                    zoom.slider.value=20;if(Mathf.Abs(game.battleCamera.orthographicSize-2.4f)>.001f)throw new InvalidOperationException("Near zoom failed.");zoom.slider.value=40;zoom.OnPointerUp(null);capture.Invoke(null,new object[]{ui,"battle-hud-zoom"});File.AppendAllText("Development/Ui80/hud-zoom-actions.txt","PASS: near/far, instant camera update, header hit exclusion, movement blocked while dragging\n");
                }
                if(name=="shop-states")
                {
                    var game=ui.Root.GetComponentInParent<LegionGameController>();var w=game.World;for(int i=0;i<3;i++){w.Cards.Sold[i]=false;w.Cards.Offers[i]=new CardOffer(w.Config.Card("C06"),"C06",800+i,i==0?CardRarity.Common:i==1?CardRarity.Rare:CardRarity.Legendary);}
                    typeof(LegionGameController).GetMethod("ShowChoices",flags).Invoke(game,null);capture.Invoke(null,new object[]{ui,"engineer-font-fixed"});
                }
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"})foreach(string name in new[]{"battle-hud-zoom","engineer-font-fixed"})
        {
            string output="Development/Ui80/"+size+"/";Directory.CreateDirectory(output);foreach(string suffix in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/"+name+suffix,output+name+suffix,true);
        }
    }
}
