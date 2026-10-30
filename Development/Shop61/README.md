# 战地商店重装修（Shop61）

按用户选定的石墨蓝仓库效果图落地，仅修改 GamePlay 的 BattleShop 模板。LegionBase 场景及四个主页面保持原样。

## 美术与布局

- 使用内置 imagegen 生成 8 张项目内 PNG：仓库背景、招募单位、两组强化、指令、传奇、卡框按钮、品质徽章与操作图标。生成提示见 `ArtProduction/Shop61/prompts.json`。
- 美术资源保存在 `Assets/Resources/Art/Shop61/`，导入为 64 个切片，覆盖 44 个商品定义。额外后勤商品按生命、火力、扩编、治疗等用途匹配图标。
- 普通蓝钢、稀有紫色、传说金色商品框；黄色主按钮；深蓝次级按钮；白字黑描边。
- 取消原来对整个商店的统一降饱和度处理。其他 UI 不受影响。
- 商品卡显示核心效果；点击“详情”查看完整的原始动态数值说明，点击卡面仍为购买。详情按钮不扣战币。
- 已售罄覆盖半透明黑层，战币不足和已售罄显示红字。保留原有商品价格、稀有度、购买规则、人口/卡槽限制、刷新和广告规则。

## 场景中的手动调整位置

打开 `Assets/Scenes/GamePlay.unity`，找到 `LegionCanvas` 上 `UiSceneCanvas` 的 `dialogs` 列表，定位 id 为 `BattleShop` 的 root（弹窗与动态列表模板中的商店）。

- `Offer0`～`Offer2`：卡片整体布局与 `Ui61ShopRow` 引用。
- `CardArt`：商店专用插画的位置、大小。
- `ShopSummary`：核心效果文字。
- `ShopRarityBadge`：品质徽章。
- `ItemDetailsButton`：详情入口。
- `ShopItemDetails`：完整说明弹窗。
- 根节点上的四个原有按钮：继续战斗、刷新、广告刷新、全都要。

这些都是保存的 UI 实体。运行时仅绑定数据、插画和状态，不创建新的商店布局。`Shop61Upgrade.Apply/Refine` 是一次性迁移方法，不应重复执行。

## 验证

- 四个主页面保护：LegionBase 场景修改前后 SHA256 一致，见 `home-before.json` / `home-after.json`。
- 渲染尺寸：540×960、360×800、540×1170、768×1024，见 `Verified/`。
- 每个尺寸检查：普通/稀有/传说、售罄与不足、长指令说明、大字设置、完整详情。溢出文本检查输出为空。
- `interaction-check.txt` 验证详情打开/关闭不购买、卡面购买正确扣币并增加人口、付费刷新后价格递增。
- 编辑器测试和运行测试结果另存于本文件夹。Windows 可运行版本位于 `Builds/Windows/LegionSurvivors.exe`。

生成过程的首轮批处理及预览有导入中间态/场景恢复记录，最终以 `Verified/`、最终测试及构建结果为准。

最终结果：238 项 EditMode、25 项 PlayMode 全部通过。Windows 构建成功，0 错误、0 警告。
