"""Read PNG alpha bounds for Unity SpriteRect; never edits image pixels."""
from pathlib import Path
import json
from PIL import Image
root=Path('Assets/Resources/Art/Ui45');items=[]
for p in sorted(root.glob('*.png')):
    im=Image.open(p).convert('RGBA')
    box=(0,0,*im.size) if p.stem=='ResearchHero' else im.getchannel('A').point(lambda a:255 if a>8 else 0).getbbox()
    l,t,r,b=box
    items.append(dict(name=p.stem,x=l,y=im.height-b,w=r-l,h=b-t))
Path('ArtProduction/Ui45/import-regions.json').write_text(json.dumps(dict(items=items),indent=2),encoding='utf8')
