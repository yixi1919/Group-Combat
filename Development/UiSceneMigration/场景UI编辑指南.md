# 场景 UI 编辑指南

## 不同手机比例适配

LegionCanvas 上的 Ui Phone Layout 会自动读取运行设备的 Screen.safeArea，避开刘海和手势条。背景铺满屏幕；货币栏、底部导航和战斗 HUD 按安全区域边缘定位，中间页面伸缩。Canvas Scaler 使用 Scale With Screen Size / Expand，以 1080×1920 为设计基准；宽屏和平板的内容居中，避免横向拉宽。

Ui Scene Canvas 检视器可切换 9:16、9:19.5、9:20 和 3:4 预览。模拟刘海时，在 Ui Phone Layout 勾选 Preview Safe Area，在 Preview Insets 填写左、下、右、上边距（当前预览分辨率的像素）；这些模拟边距不会用于正式运行。

保留顶栏、底栏的顶部/底部固定锚点，以及页面根对象的上下拉伸锚点。调整内部按钮、字号、描边仍按下面的方法进行。安全区域根对象及背景的边界由适配组件维护，避免手动修改这些边界。

## 从哪里开始

在 Unity 的 Project 面板双击 `Assets/Scenes/LegionBase.unity`。这一个场景保存任务、出征、研发、补给四个页面，以及研究子页和通用弹窗的实体。

在 Hierarchy 中展开 `LegionBase → LegionCanvas`，选中 `LegionCanvas`，在 Inspector 的 **Ui Scene Canvas** 组件上点击“任务 / 出征 / 研发 / 补给”预览按钮。按钮会选中相应页面，可按 F 在 Scene 中聚焦。

页面实体位于 `LegionCanvas → SafeArea → Tasks / Expedition / Research / Supply`。共享货币栏、背景和底部导航也在 SafeArea 下。默认展示研发页，运行时仍按原来的导航规则进入页面。

局内 UI 请打开 `Assets/Scenes/GamePlay.unity`，在 `LegionCanvas → SafeArea` 编辑 HUD、战令栏。商店、招募、暂停、结算等在“弹窗与动态列表模板”下；也可以通过 Ui Scene Canvas 的弹窗按钮预览。

## 怎样调整

- **位置、大小和纵向拉伸**：编辑对象的 RectTransform。保持需要随屏幕拉伸的 Anchor，调整 Offset 或锚点范围。整个页面的可用范围也可以在页面根 RectTransform 中调整。
- **字体和黑色描边**：编辑 TextMeshProUGUI 的 Font、Font Size、Auto Size 上下限、Alignment、Wrapping 和 Material Preset。描边在字体材质的 Outline 参数中；要只改一处，先复制材质再赋给该文字，避免修改共享材质影响全局。
- **面板和图标**：编辑 Image 的 Source Image、Type、Color。边框的 Outline 组件也会保留场景中的设置。
- **列表间距**：商品、研究卡片、奖励等动态列表由 Ui Scene List Layout 排列。调整 Row Height、Spacing、Columns 和 Padding。列表行本身及其内部图标、文字均是可编辑实体；运行时新增条目从已有实体模板复制。
- **保存**：在停止运行的状态编辑，按 Ctrl+S 保存场景。Play 模式下的修改通常不会保存。

## 绑定与状态

Ui Scene Node 的 `Preserve Design` 默认开启，使运行时刷新数据时保留场景布局、字号、字体材质等。`Visible When Bound` 可以永久隐藏某项。不要删除此组件或修改其隐藏绑定地址；不要删除按钮、滑条等原有功能组件。

数量、价格、进度、名称和交互事件仍由代码绑定。启用 `Bind Graphic` 的图片会随业务状态更新，例如锁定灰色、稀有度、头像和按钮状态；其布局仍可编辑。文字内容和状态文字颜色同样由业务数据刷新。

固定页面不会在每次刷新时销毁重建。弹窗从场景中的完整模板复制，关闭时销毁该实例；列表超出预存条目时复制已有行模板。游戏中的动态数量仍正常工作。

首次迁移菜单已阻止重复覆盖。不要调用编辑器迁移脚本重新烘焙，否则会用旧的作者工具覆盖手工布局。迁移前场景和单位预制体备份在本目录的 `Before` 下。

单位血条的四条黑边在 `Assets/Resources/Legion/Units` 各单位预制体的 `HealthOutline` 中，可独立编辑。世界里的地面、障碍、爆炸和投射物属于战斗表现，不是 UI，此次没有改变其生成机制。
