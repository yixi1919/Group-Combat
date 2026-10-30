using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class Hud63
{
    static TMP_Text[] Texts(Transform p)=>p.Cast<Transform>().Select(t=>t.GetComponent<TMP_Text>()).Where(t=>t!=null).ToArray();
    static void At(RectTransform r,float x,float y,float w,float h){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;}
    static void Hide(Component c){var n=c.GetComponent<UiSceneNode>();if(n!=null)n.visibleWhenBound=false;c.gameObject.SetActive(false);}
    public static void Apply()
    {
        if(File.Exists("Development/Hud63/applied.txt"))throw new Exception("Hud63 already authored.");
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var top=(RectTransform)bank.safeArea.Find("Telemetry");var deck=(RectTransform)bank.safeArea.Find("CommandDeck");
        top.anchorMin=new Vector2(0,1);top.anchorMax=Vector2.one;top.offsetMin=new Vector2(0,-140);top.offsetMax=Vector2.zero;
        var labels=Texts(top);At(labels[0].rectTransform,.035f,.50f,.385f,.40f);labels[0].fontSizeMax=44;labels[0].fontSizeMin=27;
        At(labels[1].rectTransform,.035f,.16f,.72f,.31f);labels[1].fontSizeMax=30;labels[1].fontSizeMin=23;Hide(labels[2]);
        var population=Texts(deck).Single();population.transform.SetParent(top,false);At(population.rectTransform,.435f,.50f,.335f,.40f);population.fontSizeMax=38;population.fontSizeMin=25;population.text="人口 8 / 12";population.color=new Color(.39f,.81f,1);population.alignment=TextAlignmentOptions.MidlineLeft;
        foreach(var b in top.GetComponentsInChildren<Button>(true))At((RectTransform)b.transform,.80f,.48f,.18f,.42f);
        At((RectTransform)top.Find("ExperienceTrack"),.035f,.045f,.93f,.035f);At((RectTransform)top.Find("Experience"),.035f,.045f,.93f,.035f);Hide(top.Find("BossHealth"));
        deck.anchorMin=deck.anchorMax=Vector2.zero;deck.anchorMax=Vector2.right;deck.offsetMin=Vector2.zero;deck.offsetMax=new Vector2(0,182.5f);
        foreach(var pointer in deck.GetComponentsInChildren<LegionCommandPointer>(true))
        {
            foreach(var label in pointer.GetComponentsInChildren<TMP_Text>(true)){At(label.rectTransform,.08f,.08f,.84f,.84f);label.fontSizeMax=44;label.fontSizeMin=30;label.text="空";label.alignment=TextAlignmentOptions.Center;}
            foreach(var icon in pointer.GetComponentsInChildren<LegionUiIcon>(true))At(icon.rectTransform,.06f,.06f,.88f,.88f);
        }
        foreach(var text in Texts(bank.safeArea))Hide(text);
        var shop=bank.dialogs.Single(d=>d.id=="BattleShop").root;
        foreach(var row in shop.GetComponentsInChildren<Ui61ShopRow>(true))
        {
            var footer=Texts(row.transform).First(t=>t.GetComponent<UiSceneNode>()?.slot==3);At(footer.rectTransform,.365f,.025f,.595f,.20f);footer.richText=true;
            var p=row.summary.rectTransform;var min=p.anchorMin;min.y=.25f;p.anchorMin=min;
        }
        deck.GetComponent<Ui54CommandDeck>().Arrange();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllText("Development/Hud63/applied.txt","HUD compact layout and shop price emphasis authored.");Render();
    }
    public static void Render()
    {
        try
        {
            UiSceneMigration.ExtraPreview=(ui,name)=>
            {
                if(name!="battle-hud")return;var game=ui.Root.GetComponentInParent<LegionGameController>();var world=game.World;int old=world.Profile.commandSlots;var command=world.Cards.Commands[0];
                typeof(CombatWorld).GetProperty("Experience").GetSetMethod(true).Invoke(world,new object[]{CombatMath.ExperienceNeeded(world.Level)*.5f});
                foreach(int capacity in new[]{3,8})
                {
                    world.Profile.commandSlots=capacity;world.Cards.Commands[0]=world.Config.Card("C26");typeof(LegionGameController).GetMethod("RefreshHud",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,null);ui.Flush();
                    var cards=ui.Root.Find("CommandDeck").GetComponentsInChildren<LegionCommandPointer>();if(cards.Length!=capacity)throw new Exception("Wrong visible command slot count");
                    foreach(var card in cards){var text=card.GetComponentInChildren<TMP_Text>();if(text.text!=(card.slot==0?"":"空"))throw new Exception("Command slot has a name label");}
                    typeof(UiSceneMigration).GetMethod("Capture",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{ui,"hud63-"+capacity});
                }
                world.Profile.commandSlots=old;world.Cards.Commands[0]=command;
            };
            UiSceneMigration.RenderBoundPages();
        }
        finally{UiSceneMigration.ExtraPreview=null;}
        Shop61Preview.Render();
        foreach(string size in new[]{"540x960","360x800"})foreach(string name in new[]{"hud63-3","hud63-8"})foreach(string ext in new[]{".png","-overflow.txt"})
        {string folder="Development/Hud63/Verified/"+size;Directory.CreateDirectory(folder);File.Copy("Development/UiSceneMigration/"+size+"/"+name+ext,folder+"/"+name+ext,true);}
    }
    public static void Finish()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GamePlay.unity");if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);
        var bank=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UiSceneCanvas>(true)).Single();var top=bank.safeArea.Find("Telemetry");
        var track=top.Find("ExperienceTrack").GetComponent<Image>();At(track.rectTransform,.035f,.025f,.93f,.06f);
        var skin=track.GetComponent<Ui55Skin>()??track.gameObject.AddComponent<Ui55Skin>();skin.normal=LegionUiSkin.Load("ProgressTrack");skin.pixelMultiplier=10;skin.Apply(track,"ProgressTrack");
        var fill=top.Find("Experience").GetComponent<Image>();At(fill.rectTransform,.038f,.035f,.924f,.04f);fill.sprite=LegionUiSkin.Load("ProgressFill");fill.type=Image.Type.Filled;fill.color=new Color(.30f,.82f,1);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Render();
    }
}
