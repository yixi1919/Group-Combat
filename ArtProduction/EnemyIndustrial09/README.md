# 敌军与界面美术 09

八种敌方单位（E01–E06、B01、B02），每种独立站场图和图鉴插画各一张。

- 正式站场资源：`Assets/Resources/Art/FieldScifi02/`。
- 正式图鉴资源：`Assets/Resources/Art/Slice01/`。
- `Final/` 保存原始生成PNG；`Previous/` 保存替换前图片、meta及UI源码。
- `prompts.json` 保存完整生成提示词及原始输出路径。
- `image-audit.json` 保存透明通道、边界、GUID和文件哈希核验结果。
- `Development/Verification23/` 保存Unity实际渲染预览和验证结果。

站场采用简化块面和清楚轮廓；图鉴增加材质细节。主体为低饱和石墨、灰钢或灰紫，酸绿、紫光和橙光仅作为功能识别。保留原有显示高度，重新按透明轮廓计算PPU与脚底锚点。

界面由 `LegionUi.cs` 和 `LegionUiIcon.cs` 原生绘制：深石墨导航、浅色纸面、切角卡片、统一线条图标、琥珀色主操作与青色选中状态。没有采用整屏烘焙图片，文字、滚动、触控和资源状态仍保持动态。

数值SO和我方PNG未改动；旧资源GUID保留。新增图鉴图片由Unity创建自己的meta。
