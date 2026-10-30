"""Backup existing ally art and record sprite geometry. Does not edit image pixels."""
from pathlib import Path
from PIL import Image
import json,shutil,hashlib,re
ROOT=Path(__file__).resolve().parent.parent;BASE=ROOT/'ArtProduction/AlliedIndustrial08'
NAMES=['U01_ShieldGuard','U02_Rifleman','U03_ArmorBreaker','U04_GrenadeMech','U05_Medic','U06_Engineer','U07_Blade']
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def prepare():
 BASE.mkdir(parents=True,exist_ok=True)
 if (BASE/'before.json').exists():print('Backup already exists; preserving it');return
 geometry=ROOT/'ArtProduction/FieldScifi02/import-geometry.json';data=json.loads(geometry.read_text(encoding='utf-8-sig'));byname={r['name']:r for r in data['entries']}
 shutil.copy2(geometry,BASE/'previous-import-geometry.json');units=[]
 for name in NAMES:
  field=ROOT/'Assets/Resources/Art/FieldScifi02'/(name+'.png');portrait=ROOT/'Assets/Resources/Art/Slice01'/(name+'.png');im=Image.open(field);box=im.getchannel('A').point(lambda a:255 if a>=128 else 0).getbbox();g=byname[name]
  units.append(dict(name=name,width=im.width,height=im.height,opaqueBounds=box,oldGeometry=g,visibleHeight=(box[3]-box[1])/g['pixelsPerUnit']*g.get('bodyScale',1)))
  for kind,path in [('Field',field),('Portrait',portrait)]:
   folder=BASE/'Previous'/kind;folder.mkdir(parents=True,exist_ok=True)
   for p in [path,path.with_suffix('.png.meta')]:
    if p.exists():shutil.copy2(p,folder/p.name)
 files={str(p.relative_to(ROOT)).replace('\\','/'):sha(p) for p in (ROOT/'Assets/Resources/Legion').rglob('*.asset')}
 enemies={str(p.relative_to(ROOT)).replace('\\','/'):sha(p) for p in (ROOT/'Assets/Resources/Art/FieldScifi02').glob('*.png') if not p.name.startswith('U')}
 (BASE/'before.json').write_text(json.dumps(dict(units=units,configAssets=files,enemyArt=enemies),ensure_ascii=False,indent=2),encoding='utf-8')
 print('Backed up field and portrait art, geometry and configuration hashes')
if __name__=='__main__':prepare()
