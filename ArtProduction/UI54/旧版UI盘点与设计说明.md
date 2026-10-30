# UI54 旧版界面盘点与目标图

本轮只做盘点和目标效果图，未修改任何运行界面、数值或业务规则。

## 判断口径

四个主页已经完成专门换皮。下列界面多已使用通用按钮皮肤、图标或单位图片，但还没有完成与主页一致的专门美术、排版和信息层级设计，不能说完全没有图片素材。

| 范围 | 现有面板/状态 | 当前问题 | 首批目标图 |
|---|---|---|---|
| 获得奖励 | LegionRewards；每日补给/扫荡/宝箱等奖励复用 | 通用弹窗、奖励卡小、缺少明确奖励焦点 | 01 |
| 战斗 HUD | Telemetry、CommandDeck、CommandDetails、Boss条 | 顶底大块通用底板、信息密度和指令卡视觉弱 | 02 |
| 战地商店 | BattleShop | 通用卡面、状态与价格信息层级弱 | 03 |
| 开局/精英增援 | RewardChoice、RecruitPicker | 沿用旧选卡框，需复用商店新规范并保留不同购买规则 | 后续变体 |
| 确认出征 | LegionStageConfirm | 通用文字弹窗、体力与奖励缺少图形分区 | 04 |
| 结算 | LegionResult；胜利/失败/撤离 | 大段文字、奖励和统计未分区 | 05，失败另做变体 |
| 单位研究 | LegionUnitResearch | 小头像、属性和碎片混排、升级升星按钮不突出 | 06 |
| 强化研究 | LegionEnhancements | 通用长条列表，缺少当前/下一级视觉比较 | 07 |
| 指令研究 | LegionCommandLibrary | 同上，解锁/成长/固定效果的状态层级弱 | 08 |
| 图鉴 | LegionCodexList、LegionCodex | 通用列表与文字详情，需专门图鉴布局 | 后续 |
| 挑战/记录 | LegionChallenge、LegionLeaderboard | 通用说明板；排行实际仅本机记录，无联网排行 | 后续 |
| 设置 | LegionSettings；基地和战斗复用 | 通用滑条及底板 | 后续 |
| 体力补充 | LegionRefill | 通用确认弹窗 | 可沿04规范扩展 |
| 暂停/撤离 | LegionPause、LegionQuit | 通用按钮板，缺少状态层级 | 后续 |

已换皮保留：任务、出征、研发、补给四个主页，以及现有单位/敌人/地面素材。

## 首批目标图

- 01-rewards：获得奖励，Targets/01-rewards.png
- 02-battle-hud：局内 HUD，Targets/02-battle-hud.png
- 03-battle-shop：战地商店，Targets/03-battle-shop.png
- 04-stage-confirm：确认出征，Targets/04-stage-confirm.png
- 05-battle-results：战斗结算，Targets/05-battle-results.png
- 06-unit-research：单位研究，Targets/06-unit-research.png
- 07-enhancement-research：强化研究，Targets/07-enhancement-research.png
- 08-command-research：指令研究，Targets/08-command-research.png

## 设计约束与实现注意

- 平涂、粗黑轮廓、彩色图标；黄主操作、绿领取/解锁、深灰禁用、红不足。
- 基地研究子页沿用紫色系；奖励/确认采用暖浅色面板；战斗类使用低遮挡深色底。
- 首批为AI生成的目标草图，不直接作为最终整屏贴图。需要从确认后的方向生成可伸缩框、独立图标、按钮及状态素材，并继续绑定场景实体。
- 所有数字只是排版示例，不能作为平衡配置或改规则的依据。图中个别技能说明、按钮可用状态、背景导航出现生成偏差：集结旗实际固定2倍移速；碎片不足不能升级；导航保持现有任务/出征/研发/补给四页，不能按背景示意新增系统。
- HUD图中的战场是视觉衬景，不表示替换本项目地面、敌人或障碍物。
- 商店保留付费刷新递增、广告刷新每局3次、全都要每局1次；奖励、星级、升级费用以当前代码和数据为准。

生成方式：内置 image_gen；完整提示词记录在 prompts.json。

