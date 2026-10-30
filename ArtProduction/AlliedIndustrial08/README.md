# 我方单位工业科幻美术替换

对应0.5.0，共7个职业、14张独立PNG。使用内置image_gen生成，提示词与原始生成文件路径记录在prompts.json。站场和立绘分别绘制，不以同一图片简单缩放充数。

| 编号 | 职业 | 主体与识别点 |
|---|---|---|
| U01 | 盾卫 | 灰蓝装甲、大盾、青色面罩与盾灯 |
| U02 | 步枪手 | 深灰装甲与暗布料，仅面罩红色 |
| U03 | 破甲手 | 深灰蓝装甲、长狙击枪、少量橙色 |
| U04 | 榴弹机兵 | 厚实机械轮廓、短粗炮管、少量紫色 |
| U05 | 医疗兵 | 暖白服装、医疗包、绿色识别点 |
| U06 | 工程兵 | 军绿工装、大扳手、少量橙色 |
| U07 | 裂锋兵 | 深灰近战装甲、双刃、橙色面罩 |

## 目录

- Final/Field：7张简化站场PNG原图。
- Final/Portrait：7张完整人物立绘PNG原图。
- Previous：替换前图片和.meta备份；裂锋兵此前没有独立立绘。
- before.json、previous-import-geometry.json：替换前高度、透明边界、导入参数与配置哈希。
- prompts.json：最终采用图片的完整提示词、原始文件路径与工具记录。
- image-audit.json：透明边界、GUID、像素文件校验与配置不变校验。

Unity实际使用Assets/Resources/Art/FieldScifi02与Assets/Resources/Art/Slice01，保留已有文件名及GUID，新补U07_Blade立绘。站场导入最大128、立绘最大512，关闭mipmap。原始PNG在项目中完整保留，未用脚本改像素；脚本只读透明通道计算几何，然后原样复制文件。

新站场按旧显示高度标定pixelsPerUnit，脚底中心按透明边界下部校准，保留既有底面碰撞、跳动、翻转、受击和死亡显示逻辑。阴影、血条与融合标识仍由运行时绘制。

招募三选一、单位研究与精英征召统一通过UnitDefinitionSO.PortraitKey使用独立立绘；战场仍使用spriteKey。敌方素材、数值表和战斗配置不在本轮替换范围。

Unity渲染总览、密集站场和UI预览见Development/Verification22。
