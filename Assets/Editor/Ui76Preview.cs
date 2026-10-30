using System.IO;
using Legion;
using UnityEngine;

public static class Ui76Preview
{
    public static void Render()
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var capture=typeof(UiSceneMigration).GetMethod("Capture",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name!="choice-1")return;
                var game=ui.Root.GetComponentInParent<LegionGameController>();var w=game.World;w.Cards.Draw(DraftSource.Milestone);
                string[] ids={"L01","L02","L03"};for(int i=0;i<3;i++)w.Cards.Offers[i]=new CardOffer(w.Config.Card(ids[i]),ids[i],760+i,CardRarity.Legendary);
                typeof(LegionGameController).GetMethod("ShowChoices",flags).Invoke(game,null);capture.Invoke(null,new object[]{ui,"legendary-badge-fixed"});
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        foreach(string size in new[]{"540x960","360x800"})
        {
            string output="Development/Ui76/"+size+"/";Directory.CreateDirectory(output);
            foreach(string suffix in new[]{".png","-overflow.txt"})File.Copy("Development/UiSceneMigration/"+size+"/legendary-badge-fixed"+suffix,output+"legendary-badge-fixed"+suffix,true);
        }
    }
}
