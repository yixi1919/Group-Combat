# 手机极简小怪 13

替换E01–E06六种普通敌人站场图，精英复用相同图片与原有放大逻辑。粗黑外轮廓、少量鲜明色块、夸张关键剪影，对齐我方极简站场风格。保留Boss、图鉴详细插画、我方单位、UI与地面/障碍物。

- 正式资源：`Assets/Resources/Art/FieldScifi02/E*.png`。
- 原始生成PNG：`Final/Field/`；旧站场图和meta：`Previous/Field/`。
- 内置imagegen生成提示词：`prompts.json`。
- 导入边界、锚点、显示高度、文件哈希和GUID：`image-audit.json`。
- 保护文件与旧几何记录：`before.json`、`previous-import-geometry.json`。
- Unity预览和报告：`Development/Verification28/`，包含24/32/40像素对照和大量单位同屏预览。

保留原显示高度与GUID，依据透明轮廓重算PPU和脚底锚点；护盾蜂保留原悬浮基准。碰撞与数值不变。死亡碎片颜色同步新身体主色，粒子尺寸和扩散范围不变。
