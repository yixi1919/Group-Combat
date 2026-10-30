# 主体饱和度修订

使用内置 image_gen 编辑原单位图。仅调整5种我方兵种主体护甲，医疗兵沿用原图，鲜艳识别区域保留。生成图片原样复制，脚本仅检查像素统计和导入边界。

- 目标：步枪手、破甲手、榴弹机兵主体HSV饱和度低于15%；盾卫与工程兵约23%。
- `Final/`为选用图片，`Previous/`为修改前备份。
- `prompts.json`为完整提示词；`saturation-audit.json`为实际HSV抽样统计。
- 统计排除透明背景、深色轮廓与鲜艳点缀。输出兵统计包含中性护甲与金属；盾卫蓝色护甲按色相0.53～0.73、工程兵军绿按0.12～0.32筛选。统计不等同于人工逐像素材质蒙版。
- 游戏实际使用目录：`Assets/Resources/Art/FieldScifi02`。
- 复制和几何安装：`Development/apply_unit_palette.py ArtProduction/UnitSaturation05`，随后Unity菜单`Legion/Art/Refresh Black Contour Units`。
