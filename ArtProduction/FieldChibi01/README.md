# 场景 Q 版小单位素材

这批用于百人同屏的实际战场单位。第一批 `Slice01` 详细角色图保留用于卡牌/图鉴。本批保留同一兵种 ID，重新制作大头短身、粗轮廓和单一职业道具的极简形象。

## 设计与辨识

普通单位可见高度目标 32–48 屏幕像素。头部约占一半，身体与脚缩短，去掉装甲纹理、铆钉、划痕、复杂关节、材质高光和细小装饰。采用大色块与独立轮廓共同区分兵种。

| ID | 单位 | 主要辨识信息 |
| --- | --- | --- |
| U01 | 盾卫 | 蓝色圆头、大青色方盾 |
| U02 | 步枪手 | 浅蓝圆头、短粗步枪 |
| U03 | 破甲手 | 橙色圆头、长粗反甲枪 |
| U04 | 榴弹机兵 | 紫色圆机体、短粗炮口 |
| U05 | 医疗兵 | 白帽、青色十字、药包 |
| U06 | 工程兵 | 黄色方头、大扳手 |
| E01 | 爬行虫 | 红色扁圆、短爪 |
| E02 | 铁壳兵 | 灰色六角外壳、方脚 |
| E03 | 针刺虫 | 紫色尖体、突出长针 |
| E04 | 毒爆虫 | 黄绿大圆腹 |
| E05 | 护盾蜂 | 红色 V 形翼、紫色核心 |
| B01 | 腐蚀母巢 | 紫色大虫、两个绿色毒囊 |
| B02 | 钢铁督军 | 红色方机体、粗炮臂 |

参考方向为 [Right Click to Necromance 官方页面](https://juicybeast.itch.io/right-click-to-necromance) 中的群体单位可读性；本批为原创建模式样的 2D 位图角色，未提取其素材。

## 路径与导入

- 场景精灵：`Assets/Resources/Art/FieldChibi01/*.png`
- 视觉 Prefab：`Assets/Resources/Art/FieldChibi01/Prefabs/`
- 图集：`Assets/Art/FieldChibi01/FieldChibi01.spriteatlas`
- 百人预览场景：`Assets/Scenes/FieldChibiCrowdPreview.unity`
- 检查图：`contact-sheet.png`，每单位包含 32/48/64 像素三个可见尺寸。
- 竖屏布局检查：`crowd-390x844.png`，120 个普通单位与 2 个 Boss。原生 390×844 查看，放大不代表手机实际大小。
- Unity 实际渲染截图：`unity-crowd-390x844.png`，来自上述场景的 390×844 正交相机，使用本批导入后的纹理和 SpriteRenderer。

普通单位导入上限 128，Boss 256；透明 RGBA，关闭 mipmap，Clamp，双线性过滤。`import-geometry.json` 按 alpha 可见边界统一尺寸，并以可见底边设置落点 Pivot，使原图留白差异不会改变站场比例；后续动作制作可再按脚底位置微调。普通单位可见高度 1 米、Boss 2.2 米，均为美术比例，不改变碰撞、护甲或技能数值。

编辑器菜单 `Tools > Legion Survivors > Build Field Chibi Art` 创建视觉 Prefab 并打包图集；`Create Field Chibi Crowd Preview` 创建独立的 120 小单位＋2 Boss 检查场景。已有 Prefab 不会被重复构建覆盖。场景仅供静态站场检查，未加入战斗 AI。

通过现有服务加载和出池：

```csharp
var prefab = GameBootstrap.Instance.Assets.Load<GameObject>(
    "Art/FieldChibi01/Prefabs/U02_Rifleman");
var unit = GameBootstrap.Instance.Pools.Spawn(prefab, position, Quaternion.identity);
```

素材只包含 SpriteRenderer。表现层按脚底世界 Y 排序；单位转向可用 `flipX`，当前均为单方向静态精灵。碰撞体、寻敌、血量、动作和池重置仍由玩法层实现。

## 检查边界

百人检查图只展示静态视觉密度，不代表 Android 性能、动态遮挡、粒子与伤害数字叠加后的可读性已经通过。需要在实际镜头中控制重叠、缩放和特效层级；32 像素为本轮检查尺寸，继续缩小或完全遮挡会损失身份线索。

生成方式为内置 image_gen；完整提示词与源图来源见 `prompts.json`、`sources.json`。源图不经后处理改画，预览脚本仅排版诊断图。`manifest.json` 记录 ID、加载路径、alpha 边界、像素尺寸和导入上限。

本轮已检查 13 张 PNG 的 alpha 与边缘、32/48/64 像素对照、13 个视觉 Prefab 的 Sprite 引用、图集绑定与 122 单位的 Unity 相机截图。所有角色可见像素未贴画布边缘。Unity 编译完成，最终无错误日志。截图阶段发现项目当前未启用 SRP，改用内置管线相机完成实际渲染；此前的 SRP 截图请求警告已定位。
