# 工程兵字形、简洁红钩与局内视野滑条

## 字形

工程兵商店说明中的「理、闲」原本缺失于 Research55Black 主字库，会切换到备用字体。现已使用与现有 Noto Sans SC Black 同体系、1000 UPM / 900 字重的 Source Han Sans SC Heavy 补入两字，保留原字形 ID，并烘焙进原静态 SDF；整段说明实测全部使用同一字库、字号。

合并脚本 `add-font-glyphs.py`，沿用 `Development/Ui76` 的字体来源和 SIL OFL 许可。`ArtProduction/Research55/characters.txt` 同步补字。

## 简洁红钩

重新用原生 SVG 绘制五帧纯红曲线，没有纹理、渐变和高光，渲染为透明 PNG。资产 `Assets/Resources/Art/EnemyMelee80/Clamp.png`，SVG 源文件和生成脚本位于 `ArtProduction/EnemyMelee80`。

张角依次为 120、90、60、30、0 度；以敌人侧固定铰点为旋转中心，朝受击单位开合。动画仍使用原有五帧播放、固定位置和方向、体型缩放、末帧渐隐逻辑。导入图集保持相同 pivot，后侧铰点不会随帧跳动。前向长度按 SVG 实际几何归一化。

## 顶栏视野滑条

GamePlay 的 Telemetry 右下空白区新增「视野」横向滑条。左侧近景、右侧远景。后续按用户要求更新为 20%–60% 范围，即 orthographicSize 2.4–7.2，默认 40% / 4.8，设置页同步。

镜头配置迁移版本为 2：旧默认 60% 改为 40%；其他旧自定义值限制在新范围内；迁移后用户主动设为 60% 会保留，不会再次重置。此次范围调整不打包。

- 拖动即时修改 profile.cameraSize 和相机，不暂停游戏。
- 与设置页共享同一字段，设置页修改后滑条同步。
- 松手/结束拖动/失焦/控件停用时保存；不逐像素写盘。
- 拖动期间阻止战场移动输入，并清除之前的移动手势，避免拖出顶栏后误移动。
- 缩短左侧关卡/时间文本区域，保持暂停键和视野控制不重叠。

## 验证

27/27 EditMode 测试通过：Ui80Tests、Ui76Tests、Combat77Tests、Allied74Tests、Shop61PresentationTests。包含整段工程兵字体的实际渲染、纯色红钩像素和角度、原夹击固定方向/渐隐、相机实时变化和范围、设置同步、拖动输入隔离、保存的顶栏布局。

两种尺寸（540×960、360×800）均执行了真实 HUD 滑条的近/远缩放、相机更新和输入隔离检查（`hud-zoom-actions.txt`），界面预览无文字溢出。截图包括 `battle-hud-zoom.png` 和 `engineer-font-fixed.png`。
