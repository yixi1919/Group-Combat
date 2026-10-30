# 正式己方弹幕与技能素材

来源：Projectile71/allied-projectiles-concept.svg 的可编辑矢量形态，导出为透明RGBA PNG动画并接入运行时。没有依赖图片生成服务或付费后备API。

正式资源位于 Assets/Resources/Art/Allied73：17张横向序列图，每张8帧，共136帧。每帧256×256，使用共同裁切范围与统一中心，避免播放抖动。保留亮内芯、本体同色系主体及深色轮廓。

- U01：红色盾击弧与命中。
- U02：蓝色水滴弹与命中。
- U03：紫色穿甲弹、短时射线与命中。
- U04：橙色榴弹、命中及8帧范围爆炸。
- U05：绿色治疗光束、脉冲与上浮十字。
- U06：金黄色维修光束、脉冲与方形火花，兼作工程兵攻击弹。
- U07：青色双刀弧及命中。

导入工具：Assets/Editor/Allied73Upgrade.cs。运行时：AlliedVfxArt73、AlliedAttackVfx73、LegionEffectView、LegionExplosionSprites。
动画使用战斗时间，暂停时停止；瞬时特效使用192个SpriteRenderer的有界复用池。投射物使用现有特效池。

contact-sheet.png 为素材总览；游戏组件渲染预览位于 Development/Combat73/allied-vfx-sand.png 和 allied-vfx-purple.png。
