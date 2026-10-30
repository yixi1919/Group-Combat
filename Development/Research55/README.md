# 研究子页面美术重装

范围仅限单位研究、强化研究、指令研究。任务、出征、研发、补给四个主页面的 3580 条场景记录均未改变，详见 home-pages-protection.json。

## 素材

Assets/Resources/Art/Research55：9 张生成图片，切分为 77 个 Sprite，包括独立圆角卡牌、按钮、状态栏、进度条、7 个兵种头像、17 个强化图标、15 个指令图标、遗物和三张场景横幅。素材先生成后绑定；提示词记录在 ArtProduction/Research55/prompts.json。新字体为专用 Noto Sans SC Black 子集，字体许可证位于 ArtProduction/Research55/FONT-LICENSE.txt，未修改四个主页面使用的字体。

## 手动调整

打开 Assets/Scenes/LegionBase.unity，在 LegionCanvas / SafeArea / 弹窗与动态列表模板下查找 LegionUnitResearch、LegionEnhancements、LegionCommandLibrary。新增元素名称以 Research55 开头。

- Scroll / Viewport / Content 下保存每张卡牌实体；Ui55ResearchLayout 的 minimum、maximum 控制卡牌自适应高度，UiSceneListLayout 控制间隔。
- Research55Name / Research55Level / Research55Description / Research55Effect 为名称、等级、描述和升级前后效果；可调整 RectTransform、字号与描边材质。
- Research55Portrait 是可点击大图，弹出完整说明。Research55Details 是预先保存在场景中的详情层。
- 原有升级、升星和解锁 Button 保留回调绑定，新视觉直接绑定到这些按钮上；旧的合并文本保留为数据绑定地址，渲染已关闭。
- 布局和元素均保存在场景，运行时只更新数值、状态、进度和滚动列表，不临时绘制 UI。

不应重复执行 Research55Upgrade.Apply；它是一次性的场景制作工具。

## 验证

233 项 EditMode、25 项 PlayMode 测试通过；包含真实升级、升星、解锁、购买费用、按钮重复绑定、详情开关和已有游戏流程。预览尺寸 540×960、360×800、540×1170、540×1200、768×1024；三个研究子页面均未检测到文字溢出。全部 7 / 17 / 15 行素材绑定完整。渲染使用只读测试存档，不改玩家存档。

Verified 下是 Unity 场景渲染截图，不是概念效果图。Windows 可运行版本位于 Builds/Windows/LegionSurvivors.exe。
