# 蓝色结算与战斗特效 85

- 精英敌人HP倍率6→12，攻击等其他参数保留。
- B01/B02 visualScale 2→1.4；Boss闪白0.1→0.05秒。
- E08硬壳工虫speed 1.8→1.26。
- 紫色直线弹幕（Boss/E09）新增原生ParticleSystem，世界空间紫色小粒子、渐隐缩小；按战斗时间推进，池复用清空。
- 技能预警新增红色半透明填充Mesh，随前摇推进alpha由0.06→0.55，触发攻击时清除填充。原轮廓保留。
- 星星保持固定变换；只改变光晕透明度和范围。
- 新生成透明蓝色金属面板素材Art/Blue85/Panel，用于成功、失败、出征确认、撤离确认。
- 图鉴入口卡片蓝色；图鉴正文补齐同字体字形，所有敌人行为文案缺字数0。
- 奖励弹窗正文与数量用Regular字体，标题保留粗体。

效果图：ArtProduction/Blue85/Concept-A.png、Concept-B.png。
实际UI预览：本目录540x960、360x800；硬壳工虫详情：Development/Blue85-final/540x960/worker-codex.png。
验证：Boss82Tests 15/15；编辑器检查精英倍率12、Boss大小1.4、E08速度1.26、粒子生成7个、预警填充网格成功。
主Excel被占用，已另存Development/Balance/军团数值平衡表-85更新.xlsx；JSON/CSV、Unity SO及sourceTables已同步。
本次未打包。尚未在EXE/安卓实机进行效果与性能测试。
