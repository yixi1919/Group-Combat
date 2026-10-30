using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Legion;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Read-only binding and render scenarios; no profile or scene saves.
public static class Shop61Preview
{
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    static void Set(object o,string name,object value)=>o.GetType().GetProperty(name,Flags).GetSetMethod(true).Invoke(o,new[]{value});
    static void Field(object o,string name,object value)=>o.GetType().GetField(name,Flags).SetValue(o,value);
    static void Call(object o,string name)=>o.GetType().GetMethod(name,Flags).Invoke(o,null);
    public static void Render()
    {
        if(!EditorSceneManager.GetSceneManagerSetup().Any(s=>s.isLoaded))EditorSceneManager.OpenScene("Assets/Scenes/LegionBase.unity");var setup=EditorSceneManager.GetSceneManagerSetup();var context=EditorSceneManager.NewPreviewScene();var fake=new GameObject("Read-only shop preview");SceneManager.MoveGameObjectToScene(fake,context);fake.SetActive(false);
        try
        {
            var boot=fake.AddComponent<GameBootstrap>();typeof(GameBootstrap).GetProperty("Instance",Flags|BindingFlags.Static).GetSetMethod(true).Invoke(null,new object[]{boot});
            var config=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var meta=fake.AddComponent<LegionMetaService>();Set(meta,"IsReadOnly",true);Field(meta,"config",config.Data);
            Set(boot,"LegionConfig",config);Set(boot,"LegionMeta",meta);Set(boot,"Assets",fake.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());Set(boot,"Pause",fake.AddComponent<PauseService>());Set(boot,"UI",fake.AddComponent<UIService>());
            var settings=fake.AddComponent<GameSettingsService>();Set(settings,"Current",new GameSettings());Set(boot,"Settings",settings);
            var profile=new LegionProfile();ProgressionRules.EnsureFields(profile);Set(meta,"Profile",profile);meta.RefreshDay(DateTime.UtcNow);
            foreach(var size in new[]{new Vector2Int(540,960),new Vector2Int(360,800),new Vector2Int(540,1170),new Vector2Int(768,1024)})
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/GamePlay.unity",OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);var controller=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<LegionGameController>(true)).Single();
                var ui=new LegionUi(controller.transform,AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/NotoSansSC-Regular SDF 1.asset"));Field(controller,"ui",ui);
                var world=new CombatWorld(config,meta.Profile,0,94);world.StartRun();Set(controller,"World",world);Call(controller,"BuildHud");world.Cards.Draw(DraftSource.Level);Set(world,"IsChoosing",true);Set(world,"BattleCoins",1000);
                var go=new GameObject("Shop capture camera");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.transform.position=Vector3.back*10;var target=new RenderTexture(size.x,size.y,24);camera.targetTexture=target;var canvas=ui.Root.GetComponentInParent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                for(int mode=0;mode<5;mode++)
                {
                    world.Cards.Offers[0]=new CardOffer(config.Card(mode==2?"C19":"C01"),mode==2?"C19":"C01",101,CardRarity.Common);
                    world.Cards.Offers[1]=new CardOffer(config.Card(mode==2?"C38":"C08"),mode==2?"C38":"C08",102,CardRarity.Rare);
                    world.Cards.Offers[2]=new CardOffer(config.Card(mode==2?"C40":"L01"),mode==2?"C40":"L01",103,mode==2?CardRarity.Rare:CardRarity.Legendary);
                    world.Cards.Sold[1]=mode==1;Set(world,"BattleCoins",mode==1?0:1000);meta.Profile.largeText=mode==3;
                    Call(controller,"ShowChoices");ui.Flush();
                    foreach(var row in ui.Root.Find("LegionChoice").GetComponentsInChildren<Ui61ShopRow>())
                    {
                        var label=row.GetComponentsInChildren<TMP_Text>().FirstOrDefault(t=>t.text.Contains(" 战币"));if(label==null)continue;
                        if(!label.text.Contains("<size=140%>"))throw new Exception("Price number is not enlarged.");
                        string expected=mode==1?"#FF474D":"#63ED80";if(!label.text.Contains(expected))throw new Exception("Price affordability color is wrong.");
                    }
                    if(mode==4)
                    {
                        var row=ui.Root.Find("LegionChoice").GetComponentInChildren<Ui61ShopRow>();int coins=world.BattleCoins;row.detailsButton.onClick.Invoke();
                        if(!row.details.gameObject.activeSelf||world.BattleCoins!=coins||world.Cards.Sold[0])throw new Exception("Details must open without buying the card.");
                    }
                    Canvas.ForceUpdateCanvases();camera.Render();var old=RenderTexture.active;RenderTexture.active=target;var tex=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,size.x,size.y),0,0);tex.Apply();RenderTexture.active=old;
                    string dir="Development/Shop61/Verified/"+size.x+"x"+size.y;Directory.CreateDirectory(dir);string name=new[]{"shop","states","commands","large-text","details"}[mode];File.WriteAllBytes(dir+"/"+name+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
                    var modal=ui.Root.Find("LegionChoice");File.WriteAllLines(dir+"/"+name+"-overflow.txt",modal.GetComponentsInChildren<TMP_Text>().Where(t=>t.enabled&&t.isTextOverflowing).Select(t=>t.text.Replace("\n"," ")));
                    if(mode==4)
                    {
                        var row=modal.GetComponentInChildren<Ui61ShopRow>();row.details.close.onClick.Invoke();if(row.details.gameObject.activeSelf)throw new Exception("Details close failed");
                        int coins=world.BattleCoins,population=world.Population,price=world.Cards.Price(world.Cards.Offers[0]);row.GetComponent<Button>().onClick.Invoke();
                        if(!world.Cards.Sold[0]||world.BattleCoins!=coins-price||world.Population!=population+1)throw new Exception("Serialized shop purchase callback failed");
                        if(!world.Cards.Roll()||world.Cards.RollPrice!=200)throw new Exception("Paid refresh callback rules failed");
                        File.WriteAllText(dir+"/interaction-check.txt","Details open/close: passed\nPurchase and population/coins: passed\nPaid refresh escalation: passed\n");
                    }
                }
                camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(target);EditorSceneManager.CloseScene(scene,true);
            }
        }
        finally
        {
            typeof(GameBootstrap).GetProperty("Instance",Flags|BindingFlags.Static).GetSetMethod(true).Invoke(null,new object[]{null});EditorSceneManager.ClosePreviewScene(context);EditorSceneManager.RestoreSceneManagerSetup(setup);
        }
    }
}
