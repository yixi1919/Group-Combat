from pathlib import Path
import csv, json, hashlib
root=Path(__file__).resolve().parents[2]
folder=root/'Development/ConfigSource'
units={
 'U02':'就近攻击，可边移动边射击；移动不会中断射击前摇，朝向由攻击目标决定。',
 'U03':'狙击手优先攻击射程内的高威胁目标，其次重甲目标，同优先级就近攻击；可移动射击，弹道命中单体，不穿透。',
 'U04':'就近攻击；基础爆炸半径0.728米，范围内全部敌人受到伤害，无距离衰减、友军无伤。无甲目标按正常伤害；对重甲的伤害倍率仅33%，仍受护甲数值减免，不适合打重甲。'
}
cards={'C04':'新增1个榴弹机兵；人口+1。就近攻击；无甲目标正常伤害，重甲伤害倍率仅33%，不擅长打重甲。'}
envelope=json.loads((folder/'balance.json').read_text(encoding='utf-8-sig'))
data=json.loads(envelope['payload'])
for item in data['units']:
 if item['id'] in units:item['description']=units[item['id']]
for item in data['cards']:
 if item['id'] in cards:
  item['description']=cards[item['id']]
  for effect in item['effects']:effect['visibleText']=item['description']
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'));envelope['payload']=payload;envelope['contentHash']=hashlib.sha256(payload.encode()).hexdigest()
(folder/'balance.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2),encoding='utf-8')
for name,updates in [('units',units),('cards',cards)]:
 path=folder/(name+'.csv')
 with path.open(encoding='utf-8-sig',newline='') as f:
  reader=csv.DictReader(f);fields=reader.fieldnames;rows=list(reader)
 for row in rows:
  if row['id'] in updates:
   row['description']=updates[row['id']]
   if name=='cards':
    effects=json.loads(row['effects'])
    for effect in effects:effect['visibleText']=row['description']
    row['effects']=json.dumps(effects,ensure_ascii=False)
 with path.open('w',encoding='utf-8',newline='') as f:
  writer=csv.DictWriter(f,fieldnames=fields);writer.writeheader();writer.writerows(rows)
(Path(__file__).parent/'descriptions.json').write_text(json.dumps({'units':[{'id':k,'description':v} for k,v in units.items()],'cards':[{'id':k,'description':v} for k,v in cards.items()]},ensure_ascii=False,indent=2),encoding='utf-8')
print(envelope['contentHash'])
