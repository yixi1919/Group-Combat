from pathlib import Path
import json,hashlib,re
ROOT=Path(__file__).resolve().parent.parent;BASE=ROOT/'ArtProduction/AlliedIndustrial08'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((BASE/'before.json').read_text(encoding='utf-8'));audit=json.loads((BASE/'image-audit.json').read_text(encoding='utf-8'));count=0
for path,expected in before['configAssets'].items():assert sha(ROOT/path)==expected,('Balance changed',path)
for path,expected in before['enemyArt'].items():assert sha(ROOT/path)==expected,('Enemy art changed',path)
for unit in audit['units']:
 for kind,record in unit['images'].items():
  destination=ROOT/record['destination'];assert sha(destination)==record['sha256'];meta=destination.with_suffix('.png.meta');assert meta.is_file()
  guid=re.search(r'^guid: (\w+)',meta.read_text(),re.M).group(1)
  if record['previousGuid']:assert guid==record['previousGuid'],('GUID changed',unit['name'],kind)
  record['guid']=guid;count+=1
assert count==14
audit.update(assetCount=14,existingGuidsPreserved=True,postImportBalanceUnchanged=True,postImportEnemiesUnchanged=True)
(BASE/'image-audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),encoding='utf-8');(ROOT/'Development/Verification22/asset-audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),encoding='utf-8');print('PASS: 14 assets, existing GUIDs, SO hashes and enemy images verified')
