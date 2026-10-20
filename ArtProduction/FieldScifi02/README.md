# 低饱和科幻场景单位 第二版

本批基于 FieldChibi01 的 13 种小单位调整，目标是在保持 32–48 像素辨识度的同时，降低饱和度、减弱玩具感，转向克制的科幻战术风格。

主色改为蓝灰、灰青、砂灰、灰紫、锈褐与橄榄灰。头盔和机械外壳增加少量大切面，面罩收窄为功能性观察窗，发光仅作小面积身份提示。继续省略装甲纹理、铆钉、划痕、复杂关节与密集装饰，避免回到第一批立绘的细节密度。

## 文件与接入

- 透明精灵：`Assets/Resources/Art/FieldScifi02/`
- 视觉 Prefab：`Assets/Resources/Art/FieldScifi02/Prefabs/`
- 图集：`Assets/Art/FieldScifi02/FieldScifi02.spriteatlas`
- 场景：`Assets/Scenes/FieldScifiCrowdPreview.unity`
- 全套与尺寸检查：`contact-sheet.png`
- 新旧对照：`before-after.png`
- 百人静态排版：`crowd-390x844.png`
- Unity 实际渲染：`unity-crowd-390x844.png`

```csharp
var prefab = GameBootstrap.Instance.Assets.Load<GameObject>(
    "Art/FieldScifi02/Prefabs/U02_Rifleman");
var unit = GameBootstrap.Instance.Pools.Spawn(prefab, position, Quaternion.identity);
```

普通单位导入上限 128、Boss 256，按 alpha 可见边界统一站场高度，普通单位 1 米、Boss 2.2 米。Pivot 以可见底边设置落点。美术尺寸不改变碰撞、射程或技能数据。旧两批资源保留，可通过资源路径选择版本。

编辑器菜单 `Tools > Legion Survivors > Build Field Scifi Art` 生成视觉 Prefab 与图集；`Create Field Scifi Crowd Preview` 创建 120 小单位＋2 Boss 的独立检查场景。当前为单方向单帧素材，Prefab 仅含 SpriteRenderer。

## 来源与检查

使用内置 image_gen 调整原 Q 版，以新版盾卫为统一风格参考。腐蚀母巢的编辑请求发生生成错误，因此按相同识别轮廓重新生成；其余单位以原图编辑。提示词与来源见 `prompts.json`、`sources.json`。预览脚本只排版诊断图，原始美术不经程序改画。

`palette-validation.json` 比较透明原图中 alpha 大于 128 且亮度大于 64/255 的像素 HSV 饱和度，逐单位等权平均；该指标用于核对降饱和，不代表辨识率。辨识度仍通过 32/48/64 像素对照与竖屏场景目视检查。

百人场景是静态美术检查，不代表动态混战遮挡或 Android 真机性能已经验收。

最终检查：13 张透明 PNG 的 alpha 与可见边缘通过，32/48/64 像素缩略图已检查；13 个 Prefab 的 Sprite 引用及图集绑定通过；390×844 的 Unity 相机截图已目视检查。单位等权平均 HSV 饱和度由 0.6959 降至 0.1918（按上文像素筛选口径），用于确认降饱和幅度，不作为识别率指标。编译完成且无错误日志。
