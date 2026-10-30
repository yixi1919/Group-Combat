from pathlib import Path
p=Path('Assets/Script/Runtime/Legion/LegionBaseController.cs');s=p.read_text(encoding='utf8');old='for(int i=body.childCount-1;i>=0;i--){var child=body.GetChild(i).gameObject;child.SetActive(false);if(Application.isPlaying)Destroy(child);else DestroyImmediate(child);}'
s=s.replace(old,'if(ui.SceneBound)ui.BeginPage(new[]{"Tasks","Expedition","Research","Supply"}[tab],body);else '+old)
s=s.replace('else DrawSupply();renderedTab=tab;','else DrawSupply();renderedTab=tab;ui.Flush();')
p.write_text(s,encoding='utf8')
p=Path('Assets/Script/Runtime/Legion/LegionBaseController.Expedition41.cs');s=p.read_text(encoding='utf8').replace('            bool expedition=true;','            if(ui.SceneBound)return;\n            bool expedition=true;');p.write_text(s,encoding='utf8')
p=Path('Assets/Script/Runtime/Legion/LegionBaseController.Research51.cs');s=p.read_text(encoding='utf8').replace('            var font=Resources.Load','            if(ui.SceneBound)return;\n            var font=Resources.Load');p.write_text(s,encoding='utf8')
p=Path('Assets/Script/Runtime/Legion/LegionBaseController.Research.cs');s=p.read_text(encoding='utf8')
s=s.replace('old.gameObject.SetActive(false);Destroy(old.gameObject);','if(ui.SceneBound)ui.ResetRegion(panel,"Scroll");else{old.gameObject.SetActive(false);Destroy(old.gameObject);}')
s=s.replace('position;\n        }','position;ui.Flush();\n        }')
p.write_text(s,encoding='utf8')
p=Path('Assets/Script/Runtime/Legion/LegionUi.cs');s=p.read_text(encoding='utf8')
s=s.replace('button.interactable=enabled;Text(r,label,','button.interactable=enabled;string boundIcon=label=="设置"?"Settings":label.Contains("排行榜")?"Trophy":label.StartsWith("扫荡")?"Sweep":"";if(boundIcon.Length>0)this.Decoration(r,boundIcon,.04f,.17f,.20f,.66f);Text(r,label,')
p.write_text(s,encoding='utf8')
# Distinct modal variants have their own editable roots.
p=Path('Assets/Script/Runtime/Legion/LegionGameController.cs');s=p.read_text(encoding='utf8').replace('modal=ui.Modal("LegionChoice");','modal=ui.Modal("LegionChoice",World.Cards.PendingRecruit!=null?"RecruitPicker":World.Cards.PendingCommand!=null?"CommandReplacement":World.IsShopping?"BattleShop":"RewardChoice");');p.write_text(s,encoding='utf8')
p=Path('Assets/Script/Runtime/Legion/LegionSettingsSession.cs');s=p.read_text(encoding='utf8').replace('GameBootstrap.Instance.Pause.SetPaused(this,true);','if(GameBootstrap.Instance!=null)GameBootstrap.Instance.Pause?.SetPaused(this,true);');p.write_text(s,encoding='utf8')
p=Path('Assets/Script/Runtime/Legion/LegionChoiceGuard.cs');s=p.read_text(encoding='utf8').replace('gameObject.AddComponent<CanvasGroup>()','UiSceneComponent.Get<CanvasGroup>(gameObject)');p.write_text(s,encoding='utf8')
