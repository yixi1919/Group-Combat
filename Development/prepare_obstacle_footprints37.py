"""Read source alpha to bake ground collision contours; never edits artwork pixels."""
from pathlib import Path
from collections import defaultdict
import json,re,hashlib
from PIL import Image
ROOT=Path(__file__).resolve().parents[1]
design=ROOT/'ArtProduction/Biomes14/ground-footprints37.json'
if not design.exists():
    code=(ROOT/'Assets/Script/Runtime/Legion/LegionObstacle.cs').read_text('utf-8-sig')
    blocks=re.findall(r'P\(([^()]+)\)',code[code.index('private static readonly Vector2[][] Bases'):code.index('private static Vector2[] P')])
    images=sorted((ROOT/'Assets/Resources/Art/Biomes14').glob('*/Obstacle.png'))
    items=[dict(name=p.parent.name,points=[float(n.replace('f','')) for n in b.split(',')]) for p,b in zip(images,blocks)]
    design.write_text(json.dumps(items,indent=2),'utf-8')
items=json.loads(design.read_text('utf-8'));chapters=[];N=256
def simplify(points,epsilon=.7):
    if len(points)<3:return points
    a,b=points[0],points[-1];dx,dy=b[0]-a[0],b[1]-a[1];length=(dx*dx+dy*dy)**.5
    distances=[abs(dx*(p[1]-a[1])-dy*(p[0]-a[0]))/length if length else ((p[0]-a[0])**2+(p[1]-a[1])**2)**.5 for p in points]
    far=max(range(len(points)),key=distances.__getitem__)
    return simplify(points[:far+1],epsilon)[:-1]+simplify(points[far:],epsilon) if distances[far]>epsilon else [a,b]
def contains(x,y,points):
    inside=False
    for a,b in zip(points,points[1:]+points[:1]):
        if (a[1]>y)!=(b[1]>y) and x<(b[0]-a[0])*(y-a[1])/(b[1]-a[1])+a[0]:inside=not inside
    return inside
for item in items:
    source=ROOT/'Assets/Resources/Art/Biomes14'/item['name']/'Obstacle.png'
    image=Image.open(source).convert('RGBA');W,H=image.size;alpha=image.getchannel('A');pts=list(zip(item['points'][::2],item['points'][1::2]))
    mask=set()
    for y in range(N):
        for x in range(N):
            if not contains((x+.5)/N,(y+.5)/N,pts):continue
            samples=[((x+dx)/N,(y+dy)/N) for dx,dy in [(-1,-1),(2,-1),(-1,2),(2,2),(.5,.5)]]
            if all(alpha.getpixel((min(W-1,int(u*W)),min(H-1,int((1-v)*H))))>220 for u,v in samples):mask.add((x,y))
    edges=defaultdict(set)
    for x,y in sorted(mask):
        for neighbor,a,b in [((x,y-1),(x,y),(x+1,y)),((x+1,y),(x+1,y),(x+1,y+1)),((x,y+1),(x+1,y+1),(x,y+1)),((x-1,y),(x,y+1),(x,y))]:
            if neighbor not in mask:edges[a].add(b)
    paths=[];dirs={(1,0):0,(0,1):1,(-1,0):2,(0,-1):3}
    while edges:
        start=min(edges);current=start;loop=[];previous=None
        while True:
            loop.append(current);choices=edges[current]
            if previous is None:nxt=min(choices)
            else:
                d=dirs[(current[0]-previous[0],current[1]-previous[1])]
                nxt=min(choices,key=lambda p:{1:0,0:1,3:2,2:3}[(dirs[(p[0]-current[0],p[1]-current[1])]-d)%4])
            choices.remove(nxt)
            if not choices:del edges[current]
            previous,current=current,nxt
            if current==start:break
        simplified=[]
        for i,b in enumerate(loop):
            a,c=loop[i-1],loop[(i+1)%len(loop)]
            if (b[0]-a[0])*(c[1]-b[1])!=(b[1]-a[1])*(c[0]-b[0]):simplified.append(b)
        if len(simplified)>=4:
            far=max(range(1,len(simplified)),key=lambda i:(simplified[i][0]-simplified[0][0])**2+(simplified[i][1]-simplified[0][1])**2)
            smooth=simplify(simplified[:far+1])[:-1]+simplify(simplified[far:]+simplified[:1])[:-1]
            if len(smooth)>=3:paths.append(dict(xy=[n/N for p in smooth for n in p]))
    paths.sort(key=lambda p:len(p['xy']),reverse=True)
    minx,miny=min(p[0] for p in pts),min(p[1] for p in pts);maxx,maxy=max(p[0] for p in pts),max(p[1] for p in pts)
    chapters.append(dict(aspect=W/H,minx=minx,miny=miny,maxx=maxx,maxy=maxy,sourceHash=hashlib.sha256(source.read_bytes()).hexdigest(),paths=paths))
    print(item['name'],sum(len(p['xy'])//2 for p in paths),'vertices',flush=True)
out=ROOT/'Assets/Resources/ObstacleFootprints';out.mkdir(exist_ok=True)
(out/'Geometry.json').write_text(json.dumps(dict(chapters=chapters),separators=(',',':')),'utf-8')
