using System.IO;
using System.Linq;
using Legion;
using UnityEngine;

public static class Combat78Preview
{
    public static void Render()
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var capture=typeof(UiSceneMigration).GetMethod("Capture",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name=="ShowUnits")
                {
                    var row=ui.Root.GetComponentsInChildren<Ui55ResearchRow>().First(r=>r.itemId=="U04"||r.name=="U04");row.Refresh();row.detailsButton.onClick.Invoke();capture.Invoke(null,new object[]{ui,"grenadier-details"});row.detailsPanel.gameObject.SetActive(false);
                }
                if(name=="shop-states")
                {
                    var game=ui.Root.GetComponentInParent<LegionGameController>();var w=game.World;
                    for(int i=0;i<3;i++){w.Cards.Sold[i]=false;w.Cards.Offers[i]=new CardOffer(w.Config.Card("C04"),"C04",780+i,i==0?CardRarity.Common:i==1?CardRarity.Rare:CardRarity.Legendary);}
                    typeof(LegionGameController).GetMethod("ShowChoices",flags).Invoke(game,null);capture.Invoke(null,new object[]{ui,"grenadier-shop"});
                }
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"})foreach(string name in new[]{"grenadier-details","grenadier-shop"})
        {
            string output="Development/Combat78/"+size+"/";Directory.CreateDirectory(output);
            foreach(string suffix in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/"+name+suffix,output+name+suffix,true);
        }
    }
}
