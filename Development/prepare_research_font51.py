from pathlib import Path
import sys
sys.path.insert(0,'C:/Users/yixi/.codex/tools/research-font51')
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
from fontTools import subset
src=TTFont('C:/Windows/Fonts/NotoSansSC-VF.ttf')
print([(a.axisTag,a.minValue,a.maxValue) for a in src['fvar'].axes])
license_text='\n\n'.join(dict.fromkeys(n.toUnicode() for n in src['name'].names if n.nameID in (0,13,14)))
Path('ArtProduction/Ui51/FONT-LICENSE.txt').write_text(license_text,encoding='utf8')
font=instantiateVariableFont(src,{'wght':900},inplace=False)
chars=''.join(Path(p).read_text(encoding='utf-8-sig') for p in ['Assets/Script/Runtime/Legion/LegionBaseController.Research50.cs','Assets/Script/Runtime/Legion/LegionBaseController.Pages39.cs'])+'任务出征研发补给0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz+-+%/ ·›<>：，（）已完成满级'
options=subset.Options();options.name_IDs=['*'];options.name_legacy=True;options.name_languages=['*'];options.layout_features=['*']
subsetter=subset.Subsetter(options=options);subsetter.populate(text=chars);subsetter.subset(font)
font.save('Assets/Resources/Art/Ui51/ResearchBlack.ttf')
Path('ArtProduction/Ui51/characters.txt').write_text(''.join(sorted(set(chars))),encoding='utf8')
print('Subset black font saved')
