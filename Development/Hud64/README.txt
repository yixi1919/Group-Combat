HUD64

底栏现在以“槽位实际高度 + 上下各 8 参考像素”计算高度，不再使用固定的大高度。UiPhoneLayout 不再管理 CommandDeck 的高度，避免 LateUpdate 把它恢复成旧值。
人口颜色改为更亮的蓝色 (#52F0FF)，位置由横向 43.5% 改到 36.5%，战币区域相应收紧。
暂停按钮改为方形双竖线图标，保留原 Button、暂停及恢复回调，隐藏原文字节点。

新素材使用内置 imagegen 生成：Assets/Resources/Art/Hud64/PauseButton.png。
生成提示词：ArtProduction/Hud64/prompts.json。仅通过 Unity Sprite Rect 裁切透明边距，未改动原图。

验证：540×960、360×800，分别检查 3/8 槽；没有文本溢出。
运行测试 2 项通过：底栏在等待多个 LateUpdate 后仍保持贴合高度；真实暂停图标按钮点击会暂停游戏并可恢复。

最新 Windows 版本已更新，构建 0 错误、0 警告。
