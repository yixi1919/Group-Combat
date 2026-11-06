# 步枪兵射程与射程延伸

U02基础射程5.5→2.75。C43射程延伸：每层+10%基础射程，加法叠加，上限99层；需要至少1名步枪兵。所有品质固定10%，不受局外研究影响，不生成研究碎片。普通商店基础价20（沿用全局价格体系）。

已同步：balance.json/contentHash、units.csv、cards.csv、主Excel单位/卡牌/卡牌效果页、U02/C43 SO、GameConfig卡池、ShopPrices、新生成透明图标、商店与卡牌图标引用、详情预览。

Excel预览：excel-preview.png。Unity补同步与验证入口：Range83Upgrade.Apply，待编辑器退出Play并刷新脚本后自动执行Temp/range83.request。验证目标基础2.75、两层3.3。当前尚未执行编辑器验证；未打包。
