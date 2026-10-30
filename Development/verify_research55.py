from pathlib import Path
import re,json
before=Path('Development/Research55/Before/LegionBase.unity').read_text(encoding='utf-8-sig')
after=Path('Assets/Scenes/LegionBase.unity').read_text(encoding='utf-8-sig')
def records(text):
    return {m[1]:m[0] for m in re.finditer(r'^--- !u!\d+ &(-?\d+)\n.*?(?=^--- !u!|\Z)',text,re.M|re.S)}
a,b=records(before),records(after)
report={}
for page in ['Tasks','Expedition','Research','Supply']:
    root=re.search(r'- id: '+page+r'\s+root: \{fileID: (-?\d+)\}',before)[1]
    pending=[root];seen=set()
    while pending:
        key=pending.pop()
        if key in seen:continue
        seen.add(key);record=a[key]
        if record.startswith('--- !u!224'):
            pending+=re.findall(r'm_GameObject: \{fileID: (-?\d+)\}',record)
            children=re.search(r'm_Children:(.*?)(?:\n  m_Father:)',record,re.S)
            if children:pending+=re.findall(r'fileID: (-?\d+)',children[1])
        if record.startswith('--- !u!1 '):
            comps=re.search(r'm_Component:(.*?)(?:\n  m_Layer:)',record,re.S)
            if comps:pending+=re.findall(r'fileID: (-?\d+)',comps[1])
    changed=[k for k in seen if a[k]!=b.get(k)]
    report[page]={'records':len(seen),'changed':len(changed),'ids':changed}
Path('Development/Research55/home-pages-protection.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print(json.dumps(report,indent=2))
