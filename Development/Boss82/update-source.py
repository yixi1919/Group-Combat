from pathlib import Path
import csv,json,hashlib
root=Path(__file__).resolve().parents[2];folder=root/'Development/ConfigSource'
changes={
 'B01':{'hp':9600,'visualScale':1.4,'spriteKey':'Art/Boss82/B01','description':'巨型腐蚀母巢。保留酸液扇形、召唤与半血毒池，额外周期旋转扫射10发子弹。'},
 'B02':{'hp':6864,'visualScale':1.4,'spriteKey':'Art/Boss82/B02','description':'巨型钢铁督军。保留冲锋、三点炮击与半血召唤，额外周期旋转扫射10发子弹。'}
}
env=json.loads((folder/'balance.json').read_text(encoding='utf-8-sig'));data=json.loads(env['payload'])
for unit in data['units']:
 if unit['id'] in changes:unit.update(changes[unit['id']])
for stage in data['stages']:stage.setdefault('enemyStrength',1)
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'));env['payload']=payload;env['contentHash']=hashlib.sha256(payload.encode()).hexdigest();(folder/'balance.json').write_text(json.dumps(env,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['units','stages']:
 path=folder/(name+'.csv')
 with path.open(encoding='utf-8-sig',newline='') as f:r=csv.DictReader(f);fields=r.fieldnames;rows=list(r)
 if name=='stages' and 'enemyStrength' not in fields:fields.append('enemyStrength')
 for row in rows:
  if name=='units' and row['id'] in changes:row.update({k:str(v) for k,v in changes[row['id']].items()})
  if name=='stages':row['enemyStrength']=str(next(s['enemyStrength'] for s in data['stages'] if s['id']==row['id']))
 with path.open('w',encoding='utf-8',newline='') as f:w=csv.DictWriter(f,fieldnames=fields);w.writeheader();w.writerows(rows)
(Path(__file__).parent/'boss-records.json').write_text(json.dumps({'units':[dict(id=k,**v) for k,v in changes.items()]},ensure_ascii=False,indent=2),encoding='utf-8')
print(env['contentHash'])
