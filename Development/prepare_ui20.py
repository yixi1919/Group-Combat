"""Read generated alpha only; Unity imports and crops sprites natively without editing PNG pixels."""
from pathlib import Path
import json
from PIL import Image
root=Path(__file__).resolve().parents[1]
items=[]
for p in (root/'Assets/Resources/Art/Ui20/Skins').glob('*.png'):
 im=Image.open(p).convert('RGBA');alpha=im.getchannel('A');box=alpha.point(lambda v:255 if v>24 else 0).getbbox() if p.stem!='Background' else (0,0,*im.size)
 l,t,r,b=box
 short=min(r-l,b-t)
 items.append(dict(name=p.stem,x=l,y=im.height-b,w=r-l,h=b-t,border=0 if p.stem=='Background' else round(short*(.18 if p.stem.startswith('Card') else .14)),borderX=round(short*.52) if p.stem.startswith('Button') else 0,borderY=round(short*.30) if p.stem.startswith('Button') else 0))
(root/'ArtProduction/Ui20/import-regions.json').write_text(json.dumps(dict(items=items),indent=2),encoding='utf-8')
print('Prepared native import regions:',len(items))
