from pathlib import Path
import csv, json, hashlib
root=Path(__file__).resolve().parents[2]
folder=root/'Development/ConfigSource'
unit_text='可修理机械单位，也有一定的作战能力。优先维修范围内受伤的机械单位；没有维修目标时攻击敌人，维修与攻击不同时进行。'
card_text='新增1个工程兵；人口+1。可修理机械单位，也有一定作战能力；优先维修，空闲时攻击。'
envelope=json.loads((folder/'balance.json').read_text(encoding='utf-8-sig'))
data=json.loads(envelope['payload'])
for item in data['units']:
    if item['id']=='U06': item['description']=unit_text
for item in data['cards']:
    if item['id']=='C06':
        item['description']=card_text
        for effect in item['effects']: effect['visibleText']=card_text
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'))
envelope['payload']=payload
envelope['contentHash']=hashlib.sha256(payload.encode()).hexdigest()
(folder/'balance.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['units','cards']:
    path=folder/(name+'.csv')
    with path.open(encoding='utf-8-sig',newline='') as f:
        reader=csv.DictReader(f); fields=reader.fieldnames; rows=list(reader)
    for row in rows:
        if name=='units' and row['id']=='U06': row['description']=unit_text
        if name=='cards' and row['id']=='C06':
            row['description']=card_text
            effects=json.loads(row['effects'])
            for effect in effects: effect['visibleText']=card_text
            row['effects']=json.dumps(effects,ensure_ascii=False)
    with path.open('w',encoding='utf-8',newline='') as f:
        writer=csv.DictWriter(f,fieldnames=fields);writer.writeheader();writer.writerows(rows)
print(envelope['contentHash'])
