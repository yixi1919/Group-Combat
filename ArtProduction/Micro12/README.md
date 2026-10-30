# 手机极简站场 12

仅替换7张我方站场小人。卡牌详细立绘、UI、敌人、地面、障碍物、战斗数值不变，已对保护快照校验文件哈希。

采用大头短身、粗纯黑描边、大色块与标志性工具，减少装甲分缝、反光和零件。颜色与职业延续上一版：红盾、蓝步枪、紫长枪、橙榴弹、白绿医疗、黄扳手、青双刃。

- 正式资源：`Assets/Resources/Art/FieldScifi02/U*.png`。
- 原始生成图：`Final/Field/`；旧站场图及meta：`Previous/Field/`。
- 内置imagegen完整提示词：`prompts.json`。
- 导入审计、原高度、透明边界、GUID：`image-audit.json`。
- 保护文件与旧几何快照：`before.json`、`previous-import-geometry.json`。
- Unity预览与报告：`Development/Verification27/`，包括24/32/40像素实际高度对照及139单位同屏预览。

生成PNG以原字节复制，无脚本像素重绘。保持既有GUID、显示高度和碰撞，重新计算我方脚底锚点与PPU。卡片继续引用Slice01详细立绘，不指向极简站场图。
