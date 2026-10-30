# UI scene migration completed

- Serialized pages and all reachable modal templates saved in Assets/Scenes/LegionBase.unity and Assets/Scenes/GamePlay.unity.
- Runtime reuses fixed entities, clones scene-authored dynamic rows/dialogs, and binds data and callbacks. Missing serialized canvas/components fail explicitly.
- RectTransform, TMP fonts/materials/typography and Image Outline edits survive rebinding. Data-driven graphic states remain dynamic.
- Health border entities serialized in unit prefabs.
- Inspector page/dialog preview and Chinese editing guide provided. First-migration menu refuses accidental rerun over migrated scenes.
- Actual bound scene previews rendered at 540x960 and 360x800; overflow reports empty. Binding scenarios all passed.
- Full EditMode: 224 passed, 0 failed. PlayMode: 25 passed, 0 failed.
- Windows development build succeeded, 0 errors, 0 warnings (181312357 bytes).
- Original user active scene Assets/0.unity preserved.
- Migration backups retained under Before/. Do not rerun authoring bake over user scene edits.
