from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent
p=ROOT/'Assets/Editor/LegionAlliedArt08.cs';s=p.read_text(encoding='utf-8-sig').replace('LegionAlliedArt08','LegionEnemy09Preview').replace('Verification22','Verification23').replace('ApplyAndPreview','ApplyAndRender').replace('!u.IsEnemy','u.IsEnemy').replace('我方单位','敌方单位').replace('卡片立绘','图鉴插画').replace('allied-field-and-portraits.png','enemy-field-and-portraits.png').replace('7 allied field sprites, 7 independent card portraits','8 enemy field sprites, 8 independent codex illustrations')
(ROOT/'Assets/Editor/LegionEnemy09Preview.cs').write_text(s,encoding='utf-8')
p=ROOT/'Assets/Editor/LegionAllied08UiPreview.cs';s=p.read_text(encoding='utf-8-sig').replace('LegionAllied08UiPreview','LegionUi09Preview').replace('Verification22','Verification23').replace('coins=1000000000,diamonds=1000000','coins=48250,diamonds=3260,blindBoxes=1')
s=s.replace('Set(boot,"Assets",root.AddComponent<AssetService>());','Set(boot,"Assets",root.AddComponent<AssetService>());Set(boot,"Platform",new OfflinePlatformService());meta.RefreshDay(DateTime.UtcNow);')
s=s.replace('ui.Box(ui.Root,"Content",.05f,.17f,.9f,.61f)','ui.Box(ui.Root,"Content",.04f,.17f,.92f,.60f,LegionUi.Paper)')
s=s.replace('ui.Text(ui.Root,"金币 1000000000    钻石 1000000",.05f,.80f,.9f,.06f,27);','ui.Text(ui.Root,"金币 48,250    钻石 3,260    体力 100",.05f,.80f,.9f,.06f,27);')
s=s.replace('ui.Button(ui.Root,nav[i],.04f+i*.235f,.075f,.215f,.065f,()=>{});','ui.SelectNavigation(ui.Navigation(nav[i],(LegionUiIcon.Kind)i,i,()=>{}),i==2);')
s=s.replace('            // Exercise research purchases without a live save or callbacks into gameplay.','''            ui.Root.Find("LegionChoice").gameObject.SetActive(false);Field(game,"modal",null);
            var body=(RectTransform)typeof(LegionBaseController).GetField("body",Flags).GetValue(controller);
            foreach(Transform child in body)child.gameObject.SetActive(false);Call(controller,"DrawTasks");Capture(camera,tex,rt,"tasks");
            foreach(Transform child in body)child.gameObject.SetActive(false);profile.stageStars[0]=3;profile.stageStars[1]=1;Call(controller,"DrawExpedition");Capture(camera,tex,rt,"expedition");
            foreach(Transform child in body)child.gameObject.SetActive(false);Call(controller,"DrawSupply");Capture(camera,tex,rt,"supply");
            var rewards=new RewardBundle{title="获得补给"};rewards.Add(RewardKind.Diamonds,0,50,"钻石");rewards.Add(RewardKind.UnitFragment,0,3,"盾卫碎片");var rewardPanel=LegionRewardPanel.Show(ui,rewards);Capture(camera,tex,rt,"rewards");rewardPanel.gameObject.SetActive(false);
            foreach(var d in config.Data.units)if(d.IsEnemy)profile.discovered.Add(d.id);
            typeof(LegionBaseController).GetMethod("ShowEnemy",Flags).Invoke(controller,new object[]{config.Unit("E06")});Capture(camera,tex,rt,"codex");
            // No save or gameplay state is loaded during preview.''')
start=s.index('            if(!meta.UpgradeArmor()');end=s.index('\n        }\n        finally',start);s=s[:start]+s[end:]
(ROOT/'Assets/Editor/LegionUi09Preview.cs').write_text(s,encoding='utf-8')
p=ROOT/'Assets/Editor/LegionBlackContourArt.cs';s=p.read_text(encoding='utf-8-sig').replace('bundleVersion="0.5.0"','bundleVersion="0.5.1"');p.write_text(s,encoding='utf-8')
print('Preview helpers prepared')
