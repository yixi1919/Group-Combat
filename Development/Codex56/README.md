# 怪物图鉴重装修

按照 ArtProduction/Codex56 中两张已确认效果图实现：双列四行总览，怪物详情的扫描台展示、属性数据格、行为说明、左右翻页、返回和底部导航。全部控件保存为 LegionBase 场景实体。

## 范围

- 仅修改 LegionCodexList、LegionCodex 两个弹窗模板。
- 四个主页面的 3580 条场景记录均未改变，报告见 home-pages-protection.json。
- 普通怪物使用现有新版平涂造型，另存高清图鉴导入配置，避免局内低分辨率设置导致放大模糊。局内资源、碰撞和怪物属性不变。
- 首领使用新增卡通图鉴插画。钢铁督军采用独立 PNG，避免图集相邻角色的碎片进入画面。
- 怪物顺序统一为六种普通怪物、两种首领。未发现卡显示通用剪影问号，详情隐藏名称、真实形象和属性。
- 名称、生命、甲值、攻击、移速和发现数来自实际配置与玩家进度。毒爆虫说明使用当前即时接敌爆炸机制和实际半径常量，避免沿用旧说明。
- 首领与蚀甲兽的长说明精简为可读行为摘要，不显示实现细节。底部导航关闭图鉴两层后切到目标主页面。

## 手动编辑

打开 Assets/Scenes/LegionBase.unity，在 LegionCanvas / SafeArea / 弹窗与动态列表模板中查找 LegionCodexList 和 LegionCodex。

新节点以 Codex56 开头。总览的八个原始 Button 放在 Codex56Grid 下，绑定地址保持不变；Codex56Enemy、Codex56Name、Codex56Question、Codex56Boss 分别是怪物、名称、问号、首领标识。详情中 EnemyPortrait 为大图，Codex56Stats 为属性格，Codex56Behavior 为行为面板。Ui56Codex 只更新数据和状态，不运行时创建面板。

素材在 Assets/Resources/Art/Codex56，包含背景、UI图集、首领、脚印和行为示意，Enemies 是六张高清图鉴版本。新字体仅供图鉴使用，字体许可证和生成记录在 ArtProduction/Codex56 中。

## 预览

Verified 中是实际 Unity 画面，使用只读测试进度：580金币、27钻石、6/8发现；不修改玩家存档。包含五种尺寸下的总览、爬行虫、首领、蚀甲兽、未发现、全部发现状态。文字溢出检查结果保存为对应的 overflow.txt。

素材生成和场景迁移是一次性编辑器制作流程，不应再次执行 Codex56Upgrade.Apply。
