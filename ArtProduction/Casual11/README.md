# 轻量商业手游风 11

本轮以用户提供的彩色Q版士兵图作为风格参考，重绘7种我方兵种。每种独立立绘和站场图各1张，另生成8张UI装饰，共22张PNG。使用内置imagegen，完整提示词与输出路径见 `prompts.json`。

## 资源

- 我方站场：`Assets/Resources/Art/FieldScifi02/U*.png`。
- 我方卡片与图标：`Assets/Resources/Art/Slice01/U*.png`。
- UI装饰：`Assets/Resources/Art/Casual11/`。
- 原始PNG：`Final/Field/`、`Final/Portrait/`、`Final/Ui/`。
- 替换前资源和UI源码：`Previous/`。
- 导入锚点、哈希和透明边界：`image-audit.json`。
- 敌军、地面、障碍物、数值与价格保护快照：`before.json` 的 `keep`。

PNG原字节复制，未做脚本像素重绘；保留已有资源GUID。按新透明轮廓重算我方PPU与脚底锚点，保持原显示高度；碰撞和移动数据不变。

配色：红盾卫、蓝白步枪、紫破甲、橙榴弹、白绿医疗、黄工程、青绿裂锋。圆润比例、大块明暗、黑色轮廓，减少划痕与零件细节。

UI由原生组件绘制圆角面板、柔和阴影和高光，采用蓝色面板、黄色主要按钮及明亮图标。8张新装饰替代UI对旧金属风装饰的引用；旧Shop10世界资源仍保留供战场使用。
