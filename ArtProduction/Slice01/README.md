# 第一批美术素材交付说明

本批服务于第一关 S0101 的可玩纵切，内容 ID 与上一级《军团幸存者_详细游戏策划案.docx》《军团幸存者_数值平衡与配置表.xlsx》v0.1 对齐。范围为六兵种、五普通敌人、两 Boss、开放战场地面。不是第一章完整内容制作，也不包含战斗系统实现。

## 读取结论

- 初始编队为 2×U01 盾卫、3×U02 步枪手、1×U05 医疗兵，占人口 9/12；U03 提供重甲反制。
- U04 榴弹机兵、U06 工程兵都是机械；医疗兵只能治疗生物，工程兵负责机械维修。外观以机器关节和工具区别。
- E02 铁壳兵、E05 护盾蜂为机械，E01/E03/E04 为生物；蜂虽悬浮，仍使用地面碰撞。
- B01 腐蚀母巢为重甲生物，240 秒出现；B02 钢铁督军为重甲机械，540 秒出现。造型不可把两者画成同类虫王。
- 最小切片先验证引导移动、自动战斗、招募三选一、轻重甲差异、治疗和可躲避预警，再扩展局外包装。
- 架构由 GameBootstrap 提供 Assets、Pools、Pause、Scenes 等服务；美术 Prefab 通过 AssetService 加载，实体通过 PoolService 生成，不新增单例。

## 资源路径与接入

PNG 位于 `Assets/Resources/Art/Slice01/`，原始生成文件保持 RGBA；单位导入上限 256，Boss 512，地面 1024。美术源图不缩放覆盖。无 mipmap，双线性采样，主体中心 Pivot。

Unity 菜单 `Tools > Legion Survivors > Build Slice01 Art Prefabs` 创建同名视觉 Prefab，并维护 `Assets/Art/Slice01/Slice01.spriteatlas`。重复运行不会覆盖已有 Prefab 的游戏逻辑。资源加载示例：

```csharp
var prefab = GameBootstrap.Instance.Assets.Load<GameObject>(
    "Art/Slice01/Prefabs/U02_Rifleman");
var entity = GameBootstrap.Instance.Pools.Spawn(prefab, position, Quaternion.identity);
```

美术对照场景为 `Assets/Scenes/Slice01ArtPreview.unity`，可直接打开检查全套角色；该场景仅展示素材。钢铁督军最终使用 `B02_IronWarlord_v2`，第一版因贴边保留于 `SourceDrafts`，不进入运行时资源。

Prefab 只有 SpriteRenderer。碰撞体、AI、血量、攻击、动画和池生命周期由玩法层添加；不能用 PNG 外轮廓生成碰撞。碰撞半径按游戏数值单独配置。普通单位画布高度 1.2 米，Boss 3.2 米，仅为表现初始比例，不代表射程或碰撞半径。

## 首批表现约定

蓝灰护甲与青色标记用于友军；敌军采用暖色/紫色和不同大轮廓。盾牌、长枪、粗重反器材枪、榴弹炮、医疗包、扳手分别承担职业识别。原图为单方向静态精灵，可先通过横向翻转、移动轻摆、攻击位移和受击闪白实现切片反馈。尚无逐帧行走、八方向转身与死亡动画。

地面使用低对比度材质，避免抢占单位和危险区层级；平铺接缝须在实际镜头检查，生成的可平铺意图不能视作无缝验证。

危险圈、扇形、冲锋矩形必须由同一技能几何同时驱动命中和可视预警，采用运行时几何/UI 图形，禁止从角色美术推算命中范围。毒爆圈半径 1.8 米、母巢扇形 60°、督军冲锋 8×1.8 米、炮击半径 1.6 米。

建议层级：地面 -100、掉落 -10、实体 0 起按 Y 排序、战斗特效 100、预警 200、HUD 屏幕空间。青色友军轮廓、形状化危险提示需在实机追加验证。

## 验收与后续

素材检查包括 alpha 通道、边缘留白、ID 齐全、Unity Sprite 导入、视觉 Prefab 引用及 C# 编译；只报告实际完成的验证。静态素材交付不等于 Demo 已可玩，也不代表低端 Android 性能通过。

后续优先补：实战尺寸识别测试、预警与投射物几何、受击/攻击反馈、首关可玩闭环；再补动作帧、音效、卡牌专用插画和基地 UI。

生成方式：内置 image_gen，透明主体与不透明地面分别生成。完整英文提示词保存在 `prompts.json`，资产路径与来源记录在 `manifest.json`，美术对照预览见 `preview.html`。

最终检查：14 张 PNG，13 张透明角色均存在 alpha 且可见像素不触画布边缘；14 个 Prefab 的 SpriteRenderer 引用有效；角色图集成功打包 13 个 Sprite；Unity 2022.3.51f1c1 编译完成，最终控制台无错误或警告。已目视检查对照图及 64 像素缩略图，未做 Android 真机混战与地面接缝验收。`sources.json` 记录生成原始路径，B02 修正提示词与来源见 `B02-correction.json`。
