# 盾卫标记、传奇徽章、暂停设计与数值调整

- 盾卫左上青点是小额临时护盾的青色条（宽度按护盾/最大生命缩放），不是新技能或伤害效果。移除盾卫的该渲染指示；保留其护盾数值和抵挡伤害逻辑。池化释放/生成时同时清理生命与护盾条，避免复用残留。
- 「传说」的「说」不在原 Research55Black 字体源文件及 SDF 中，因此退回 NotoSansSC Regular 字库，造成字号/字重不一致。为现有 900 字重字体追加同体系同 UPM 的「说」字形，并将其烘焙进原静态 SDF 字库，保留原字形 ID。两字现在使用同一字库、pointSize、scale。
- 字形来源：Adobe Source Han Sans SC Heavy（1000 UPM、900 weight，与项目的 Noto Sans SC Black 一致），SIL OFL 许可见 `ArtProduction/Research55/FONT-LICENSE.txt`。官方源：https://github.com/adobe-fonts/source-han-sans/blob/release/OTF/SimplifiedChinese/SourceHanSansSC-Heavy.otf 。合并脚本 `add-badge-glyph.py`；不引入运行时动态字体依赖。
- 升级需求：`15+13*(n-1)`，15、28、41、54、67……。
- 商品价格在原开局价上乘 `1+2.5*clamp(战斗秒数/600,0,1)`，进度 0/25/50/75/100% 对应 1/1.625/2.25/2.875/3.5 倍，结果取整。刷新费仍为 100、300、500……。

## 暂停面板概念图

通过内置 imagegen、以当前战地商店和旧暂停图为参考分别生成，保存于 `ArtProduction/Pause76`。本轮交付三版供比较，尚未选定并迁移暂停界面布局。

- A-armory.png：军械库暂停，军团地图插画、纵向金色主按钮/银蓝次按钮，最接近当前商店。
- B-terminal.png：战术终端，地图屏幕为主，功能按钮带图标。
- C-loadout.png：整备功能卡，四个大尺寸功能卡按 2×2 排布。

## 验证

59 项相关测试通过（Ui76Tests、Progression75Tests、Allied73Tests、HealthAndDeathVisualTests、Shop16Tests、LevelChoiceRegressionTests）。涵盖四种护盾数值的显示移除与实际伤害吸收、字库覆盖及两个字的实际渲染字体/字号/比例、经验与价格曲线、购买扣款和刷新费。

`540x960/legendary-badge-fixed.png`、`360x800/legendary-badge-fixed.png` 已检查，两种尺寸无文字溢出。
