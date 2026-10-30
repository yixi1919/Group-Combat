"""Read-only HSV statistics of opaque colored armor, excluding accent hues and outlines."""
from pathlib import Path
from PIL import Image
import colorsys,json,sys
base=Path(sys.argv[1]);result=[]
for path in sorted((base/'Final').glob('U*.png')):
    if path.stem.startswith('U05'):continue
    green=path.stem.startswith('U06');values=[]
    for r,g,b,a in Image.open(path).convert('RGBA').get_flattened_data():
        if a<250:continue
        h,s,v=colorsys.rgb_to_hsv(r/255,g/255,b/255)
        # Cool blue armor vs warm olive armor. Accent hues are disjoint.
        is_output=path.stem.startswith(('U02','U03','U04'))
        keep=(s<.4) if is_output else (s>.025 and ((.12<h<.32) if green else (.53<h<.73)))
        if v>.12 and keep:
            values.append(s*100)
    values.sort()
    assert values,path
    result.append(dict(unit=path.stem,armorPixels=len(values),median=round(values[len(values)//2],2),p95=round(values[int(len(values)*.95)],2),p99=round(values[int(len(values)*.99)],2),method='HSV opaque base-color pixels; outputs include neutral armor/metal; shield and engineer use armor hue ranges; excludes vivid accents and dark outlines'))
(base/'saturation-audit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
