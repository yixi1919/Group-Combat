from pathlib import Path
import sys
sys.path.insert(0,sys.argv[2])
from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.cu2quPen import Cu2QuPen
root=Path(__file__).resolve().parents[2]
path=root/'Assets/Resources/Art/Research55/Research55Black.ttf'
target=TTFont(path);source=TTFont(sys.argv[1]);changed=False
assert target['head'].unitsPerEm==source['head'].unitsPerEm==1000
assert target['OS/2'].usWeightClass==source['OS/2'].usWeightClass==900
for char in '磁力吸附任意己方单位的经验颗粒拾取范围每层提高20%，最多5层（提高100%）。各品质效果相同，固定23战币，不受价格系数影响。经验颗粒拾取范围已叠加层当前米固定价格':
 code=ord(char)
 if code in target.getBestCmap():continue
 source_name=source.getBestCmap()[code];name='ui80_'+format(code,'04X');pen=TTGlyphPen(None)
 source.getGlyphSet()[source_name].draw(Cu2QuPen(pen,max_err=1,reverse_direction=True))
 order=list(target.getGlyphOrder());target['glyf'][name]=pen.glyph();target.setGlyphOrder(order+[name])
 target['hmtx'].metrics[name]=source['hmtx'].metrics[source_name]
 if 'vmtx' in target:target['vmtx'].metrics[name]=source['vmtx'].metrics[source_name]
 for table in target['cmap'].tables:
  if table.isUnicode():table.cmap[code]=name
 changed=True
if changed:target.save(path)
print('Source font includes both missing glyphs:',all(ord(c) in TTFont(path).getBestCmap() for c in '磁力吸附任意己方单位的经验颗粒拾取范围每层提高20%，最多5层（提高100%）。各品质效果相同，固定23战币，不受价格系数影响。经验颗粒拾取范围已叠加层当前米固定价格'))
