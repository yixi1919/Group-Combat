"""Install generated palette edits byte-for-byte; preserve sprite ground anchors and heights."""
import hashlib,json,shutil,sys
from pathlib import Path
from PIL import Image

ROOT=Path(__file__).resolve().parent.parent
BASE=ROOT/(sys.argv[1] if len(sys.argv)>1 else 'ArtProduction/UnitPalette04')
def apply():
    previous=json.loads((ROOT/'ArtProduction/BlackContour03/before.json').read_text(encoding='utf-8'))
    geometry=ROOT/'ArtProduction/FieldScifi02/import-geometry.json'
    data=json.loads(geometry.read_text(encoding='utf-8'))
    audit=[]
    for old in previous['units']:
        name=old['name']
        if not name.startswith('U') or (len(sys.argv)>2 and name not in sys.argv[2:]):continue
        source=BASE/'Final'/f'{name}.png'
        im=Image.open(source)
        assert im.mode=='RGBA' and im.getchannel('A').getextrema()[0]==0,name
        x0,y0,x1,y1=im.getchannel('A').point(lambda a:255 if a>=128 else 0).getbbox()
        assert x0>0 and y0>0 and x1<im.width and y1<im.height,name
        ox0,oy0,ox1,oy1=old['opaqueBounds'];g=old['oldGeometry']
        rx=(g['pivotX']*old['width']-ox0)/(ox1-ox0)
        ry=(old['height']*(1-g['pivotY'])-oy0)/(oy1-oy0)
        entry=dict(name=name,pixelsPerUnit=(y1-y0)/old['visibleHeight'],pivotX=(x0+rx*(x1-x0))/im.width,pivotY=1-(y0+ry*(y1-y0))/im.height,bodyScale=1)
        for index,current in enumerate(data['entries']):
            if current['name']==name:data['entries'][index]=entry;break
        audit.append(dict(name=name,size=list(im.size),opaqueBounds=[x0,y0,x1,y1],sha256=hashlib.sha256(source.read_bytes()).hexdigest()))
    for item in audit:shutil.copy2(BASE/'Final'/(item['name']+'.png'),ROOT/'Assets/Resources/Art/FieldScifi02'/(item['name']+'.png'))
    geometry.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
    (BASE/'image-audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),encoding='utf-8')
    print(f'Installed {len(audit)} allied sprites; preserved other geometry and original visible heights.')
if __name__=='__main__':apply()
