"""Append the missing glyph to the existing weight-900 font without changing old glyph IDs.
Usage: python add-badge-glyph.py SOURCE_HAN_SC_HEAVY_OTF [FONTTOOLS_DIRECTORY]
Adobe Source Han Sans SC Heavy and Noto Sans SC Black share 1000 UPM / 900 weight.
"""
from pathlib import Path
import sys
if len(sys.argv)>2: sys.path.insert(0,sys.argv[2])
from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.cu2quPen import Cu2QuPen

root=Path(__file__).resolve().parents[2]
path=root/'Assets/Resources/Art/Research55/Research55Black.ttf'
target=TTFont(path)
source=TTFont(sys.argv[1])
assert target['head'].unitsPerEm==source['head'].unitsPerEm==1000
assert target['OS/2'].usWeightClass==source['OS/2'].usWeightClass==900
codepoint=ord('说')
if codepoint not in target.getBestCmap():
    source_name=source.getBestCmap()[codepoint]
    glyph_name='uni8BF4'
    pen=TTGlyphPen(None)
    source.getGlyphSet()[source_name].draw(Cu2QuPen(pen,max_err=1,reverse_direction=True))
    original_order=list(target.getGlyphOrder())
    target['glyf'][glyph_name]=pen.glyph()
    target.setGlyphOrder(original_order+[glyph_name])
    target['hmtx'].metrics[glyph_name]=source['hmtx'].metrics[source_name]
    if 'vmtx' in target: target['vmtx'].metrics[glyph_name]=source['vmtx'].metrics[source_name]
    for table in target['cmap'].tables:
        if table.isUnicode(): table.cmap[codepoint]=glyph_name
    target.save(path)
print('Font source contains 说:',codepoint in TTFont(path).getBestCmap())
