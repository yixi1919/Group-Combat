# 我方兵种配色修订

本轮使用内置 image_gen 编辑5张现有单位图，医疗兵沿用原图。透明PNG原样复制，未用脚本改色。

|兵种|低饱和主体|少量鲜艳点缀|
|---|---|---|
|盾卫|钢蓝|青色|
|步枪手|灰深蓝|红色|
|破甲手|灰深蓝|橙色|
|榴弹机兵|灰深蓝|紫色|
|医疗兵|白色、灰色|绿色|
|工程兵|军绿|琥珀橙|

- `Final/`：6张最终原图。
- `Previous/`：本轮改色前原图、几何设置和预览。
- `prompts.json`：每张图的完整生成提示词与参考图记录。
- `image-audit.json`：透明边界和文件哈希。
- `unit-lineup.png`、`crowd-139-units.png`：Unity实际预制体渲染预览。
- 游戏使用目录：`Assets/Resources/Art/FieldScifi02`，保留资源GUID。

执行 `Development/apply_unit_palette.py` 复制原图并按透明边界计算导入几何，然后在Unity执行 `Legion/Art/Refresh Black Contour Units` 刷新美术绑定。保持原有站场高度和脚底锚点。
