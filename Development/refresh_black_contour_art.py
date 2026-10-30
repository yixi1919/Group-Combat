"""Copy approved generated sprites and derive Unity import geometry from their alpha.

This does not edit image pixels. Generated PNGs are copied byte-for-byte.
"""
from pathlib import Path
from PIL import Image
import hashlib,json,re,shutil,sys
ROOT=Path(__file__).resolve().parent.parent
BASE=ROOT/'ArtProduction/BlackContour03'

def apply(partial=False):
    before=json.loads((BASE/'before.json').read_text(encoding='utf-8'));entries=[];audit=[];pending=[]
    for old in before['units']:
        name=old['name'];source=BASE/'Final'/f'{name}.png'
        if not source.is_file():
            assert partial,f'Missing final sprite: {name}'
            entries.append(old['oldGeometry']);pending.append(name);continue
        im=Image.open(source);assert im.mode=='RGBA',f'No alpha: {name}'
        alpha=im.getchannel('A');assert alpha.getextrema()[0]==0,f'No transparent padding: {name}'
        box=alpha.point(lambda value:255 if value>=128 else 0).getbbox();assert box is not None
        x0,y0,x1,y1=box;assert x0>0 and y0>0 and x1<im.width and y1<im.height,f'Clipped silhouette: {name}'
        ox0,oy0,ox1,oy1=old['opaqueBounds'];g=old['oldGeometry']
        relative_x=(g['pivotX']*old['width']-ox0)/(ox1-ox0)
        relative_ground=(old['height']*(1-g['pivotY'])-oy0)/(oy1-oy0)
        px=x0+relative_x*(x1-x0);py=y0+relative_ground*(y1-y0)
        entry=dict(name=name,pixelsPerUnit=(y1-y0)/old['visibleHeight'],pivotX=max(0,min(1,px/im.width)),pivotY=max(0,min(1,1-py/im.height)),bodyScale=1)
        entries.append(entry)
        opaque=black=accent=0
        for r,g,b,a in im.get_flattened_data():
            if a<200:continue
            opaque+=1
            if max(r,g,b)<=16:black+=1
            if max(r,g,b)>=180 and max(r,g,b)-min(r,g,b)>=80:accent+=1
        assert black/max(1,opaque)>.01,f'No substantial black contour: {name}'
        target=ROOT/'Assets/Resources/Art/FieldScifi02'/f'{name}.png';meta=target.with_suffix('.png.meta');guid=re.search(r'^guid: (\w+)',meta.read_text(),re.M).group(1)
        audit.append(dict(name=name,size=[im.width,im.height],opaqueBounds=box,visibleHeight=old['visibleHeight'],blackFraction=round(black/max(1,opaque),4),accentFraction=round(accent/max(1,opaque),4),spriteGuid=guid,sha256=hashlib.sha256(source.read_bytes()).hexdigest()))
    for item in audit:shutil.copy2(BASE/'Final'/(item['name']+'.png'),ROOT/'Assets/Resources/Art/FieldScifi02'/(item['name']+'.png'))
    (ROOT/'ArtProduction/FieldScifi02/import-geometry.json').write_text(json.dumps(dict(entries=entries),ensure_ascii=False,indent=2),encoding='utf-8')
    (BASE/'image-audit.json').write_text(json.dumps(dict(count=len(audit),pending=pending,units=audit),ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(dict(replaced=len(audit),pending=pending,transparent=True,blackContours=True,pixelEdits=False),ensure_ascii=False))
if __name__=='__main__':apply('--partial' in sys.argv)
