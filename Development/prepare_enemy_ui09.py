"""Back up enemy artwork, UI sources and exact balance hashes before replacement."""
from pathlib import Path
from PIL import Image
import json,hashlib,shutil
ROOT=Path(__file__).resolve().parent.parent;BASE=ROOT/'ArtProduction/EnemyIndustrial09'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def prepare():
 BASE.mkdir(parents=True,exist_ok=True)
 if (BASE/'before.json').exists():print('Existing backup preserved');return
 geometry=ROOT/'ArtProduction/FieldScifi02/import-geometry.json';data=json.loads(geometry.read_text(encoding='utf-8-sig'));shutil.copy2(geometry,BASE/'previous-import-geometry.json');units=[]
 for g in data['entries']:
  name=g['name']
  if name.startswith('U'):continue
  path=ROOT/'Assets/Resources/Art/FieldScifi02'/(name+'.png');im=Image.open(path);box=im.getchannel('A').point(lambda a:255 if a>=128 else 0).getbbox()
  units.append(dict(name=name,width=im.width,height=im.height,opaqueBounds=box,oldGeometry=g,visibleHeight=(box[3]-box[1])/g['pixelsPerUnit']*g.get('bodyScale',1)))
  for kind,folder in [('Field','FieldScifi02'),('Portrait','Slice01')]:
   dest=BASE/'Previous'/kind;dest.mkdir(parents=True,exist_ok=True);src=ROOT/'Assets/Resources/Art'/folder/(name+'.png')
   for p in [src,src.with_suffix('.png.meta')]:
    if p.exists():shutil.copy2(p,dest/p.name)
 ui=BASE/'Previous/UI';ui.mkdir(parents=True,exist_ok=True)
 for name in ['LegionUi.cs','LegionBaseController.cs','LegionBaseController.Research.cs','LegionBaseController.Supply.cs','LegionGameController.cs']:
  shutil.copy2(ROOT/'Assets/Script/Runtime/Legion'/name,ui/name)
 config={str(p.relative_to(ROOT)).replace('\\','/'):sha(p) for p in (ROOT/'Assets/Resources/Legion').rglob('*.asset')}
 allies={str(p.relative_to(ROOT)).replace('\\','/'):sha(p) for folder in ['FieldScifi02','Slice01'] for p in (ROOT/'Assets/Resources/Art'/folder).glob('U*.png')}
 (BASE/'before.json').write_text(json.dumps(dict(units=units,configAssets=config,alliedArt=allies),ensure_ascii=False,indent=2),encoding='utf-8');print('Enemy art, UI sources and config hashes backed up')
if __name__=='__main__':prepare()
