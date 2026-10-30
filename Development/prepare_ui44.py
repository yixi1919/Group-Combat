from pathlib import Path
from PIL import Image
import json
items=[]
for p in Path('Assets/Resources/Art/Ui44').glob('*.png'):
 im=Image.open(p).convert('RGBA');box=(0,0,*im.size) if p.stem=='TaskChallenge' else im.getchannel('A').point(lambda a:255 if a>8 else 0).getbbox();l,t,r,b=box;items.append(dict(name=p.stem,x=l,y=im.height-b,w=r-l,h=b-t));print(p.stem,im.size,box)
Path('ArtProduction/Ui44/import-regions.json').write_text(json.dumps(dict(items=items),indent=2),encoding='utf-8')
