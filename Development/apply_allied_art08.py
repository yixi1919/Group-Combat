"""Install 14 generated PNGs byte-for-byte; derive foot pivots from alpha only."""
from pathlib import Path
from PIL import Image
import json,shutil,hashlib,re
ROOT=Path(__file__).resolve().parent.parent;BASE=ROOT/'ArtProduction/AlliedIndustrial08'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def apply():
 before=json.loads((BASE/'before.json').read_text(encoding='utf-8'));geometry=json.loads((BASE/'previous-import-geometry.json').read_text(encoding='utf-8-sig'));entries={e['name']:e for e in geometry['entries']};audit=[]
 for unit in before['units']:
  name=unit['name'];images={}
  for kind,folder in [('Field','FieldScifi02'),('Portrait','Slice01')]:
   source=BASE/'Final'/kind/(name+'.png');im=Image.open(source);assert im.mode=='RGBA',(name,kind,im.mode)
   alpha=im.getchannel('A');assert alpha.getextrema()[0]==0,(name,kind,'missing alpha');mask=alpha.point(lambda a:255 if a>=128 else 0);box=mask.getbbox();assert box is not None
   x0,y0,x1,y1=box;assert x0>0 and y0>0 and x1<im.width and y1<im.height,(name,kind,'clipped')
   destination=ROOT/'Assets/Resources/Art'/folder/(name+'.png');meta=destination.with_suffix('.png.meta');guid=re.search(r'^guid: (\w+)',meta.read_text(),re.M).group(1) if meta.exists() else None
   if kind=='Field':
    # Keep the original displayed height, and anchor at the center of the visible boots.
    footTop=int(y0+(y1-y0)*.88);feet=mask.crop((x0,footTop,x1,y1)).getbbox();footX=x0+(feet[0]+feet[2])/2 if feet else (x0+x1)/2
    old=unit['oldGeometry'];oldBox=unit['opaqueBounds'];groundFraction=(unit['height']*(1-old['pivotY'])-oldBox[1])/(oldBox[3]-oldBox[1]);groundY=y0+groundFraction*(y1-y0)
    entries[name]=dict(name=name,pixelsPerUnit=(y1-y0)/unit['visibleHeight'],pivotX=footX/im.width,pivotY=max(0,min(1,1-groundY/im.height)),bodyScale=1)
   shutil.copy2(source,destination);assert sha(source)==sha(destination)
   opaque=black=accent=0
   for r,g,b,a in im.get_flattened_data():
    if a<200:continue
    opaque+=1
    if max(r,g,b)<=20:black+=1
    if max(r,g,b)>=160 and max(r,g,b)-min(r,g,b)>=80:accent+=1
   images[kind]=dict(source=str(source.relative_to(ROOT)).replace('\\','/'),destination=str(destination.relative_to(ROOT)).replace('\\','/'),width=im.width,height=im.height,opaqueBounds=box,previousGuid=guid,sha256=sha(source),blackFraction=black/max(1,opaque),accentFraction=accent/max(1,opaque))
  audit.append(dict(name=name,visibleHeight=unit['visibleHeight'],images=images))
 geometry['entries']=[entries[e['name']] for e in geometry['entries']];(ROOT/'ArtProduction/FieldScifi02/import-geometry.json').write_text(json.dumps(geometry,ensure_ascii=False,indent=2),encoding='utf-8')
 for path,expected in before['configAssets'].items():assert sha(ROOT/path)==expected,('Changed balance asset',path)
 for path,expected in before['enemyArt'].items():assert sha(ROOT/path)==expected,('Changed enemy art',path)
 (BASE/'image-audit.json').write_text(json.dumps(dict(units=audit,transparent=True,pixelEdits=False,unchangedBalance=True,unchangedEnemies=True),ensure_ascii=False,indent=2),encoding='utf-8')
 print('Installed 7 field sprites and 7 portraits; preserved balance, enemy images and existing GUIDs')
if __name__=='__main__':apply()
