from pathlib import Path
import sys,re
sys.path.insert(0, 'C:/Users/yixi/.codex/tools/research-font51')
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
from fontTools import subset
root=Path('Assets/Resources/Art/Codex56')
src=TTFont('C:/Windows/Fonts/NotoSansSC-VF.ttf')
font=instantiateVariableFont(src, {'wght':900}, inplace=False)
files=list(Path('Assets/Script/Runtime').rglob('*.cs'))+list(Path('Assets/Resources/Legion').rglob('*.asset'))
chars=''.join(p.read_text(encoding='utf-8-sig') for p in files)+'敌军图鉴怪物详情基础属性行为特点已发现首次击破解锁图鉴生命甲值攻击移速返回图鉴点击怪物查看详情首领轻甲重甲生物机械×→米仅需解锁固定效果满星首次碎片不足金币不足0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz%+/-·'
chars=re.sub(r'\\u([0-9a-fA-F]{4})',lambda m:chr(int(m[1],16)),chars)
chars=''.join(sorted(c for c in set(chars) if not c.isspace()))
options=subset.Options();options.name_IDs=['*'];options.name_legacy=True;options.name_languages=['*'];options.layout_features=['*']
subsetter=subset.Subsetter(options=options);subsetter.populate(text=chars);subsetter.subset(font)
font.save(str(root/'Codex56Black.ttf'))
Path('ArtProduction/Codex56/characters.txt').write_text(chars,encoding='utf8')
Path('ArtProduction/Codex56/FONT-LICENSE.txt').write_text('\n\n'.join(dict.fromkeys(n.toUnicode() for n in src['name'].names if n.nameID in (0,13,14))),encoding='utf8')
print('Prepared',len(chars),'characters')
