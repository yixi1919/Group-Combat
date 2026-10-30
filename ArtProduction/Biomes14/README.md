# 十章地皮场景 14

10套地面和配套障碍物，共20张原始PNG，使用内置imagegen生成。完整提示词与原始输出路径见 `prompts.json`；文件尺寸、透明通道和哈希见 `image-audit.json`。PNG原字节复制，未作脚本像素重绘。

|章|场景|目录|
|---|---|---|
|1|荒原防线：沙地与砂岩|01_Wasteland|
|2|锈蚀边境：红土与废弃箱|02_RustFrontier|
|3|废城回声：街区铺地与碎混凝土|03_RuinedCity|
|4|剧毒沼泽：泥地苔藓与沼石|04_ToxicMarsh|
|5|钢铁壁垒：基地地板与路障|05_SteelBase|
|6|深层矿区：矿洞岩地与晶矿|06_DeepMine|
|7|冰封禁地：积雪与冰岩|07_Frozen|
|8|灼热熔原：火山岩与熔石|08_Molten|
|9|虫巢腹地：菌毯与甲壳丘|09_Hive|
|10|终焉战线：深蓝堡垒铺地与防御块|10_LastFront|

正式资源：`Assets/Resources/Art/Biomes14/<目录>/Ground.png` 和 `Obstacle.png`。原始图备份：`Final/`。原有战斗控制器备份与保护文件哈希：`Previous/`、`before.json`。

`LegionBiome` 按关卡索引除以8选择章节主题，十章各8关不变。每次战斗只加载本章地面与障碍物，地面保留49区块流式更新和对象回收。相邻块交替镜像，边缘采样同一侧源像素；取消随机地块着色，避免色差接缝。地面不增加碰撞；障碍物仍使用原碰撞矩形。

预览：`Development/Verification29/biomes-overview.png` 与各主题子目录的139单位同屏图。单位、Boss、UI与数值原文件均保留。
