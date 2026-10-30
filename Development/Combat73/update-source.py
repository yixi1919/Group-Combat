from pathlib import Path
import csv,json,hashlib
root=Path(__file__).resolve().parents[2];folder=root/'Development/ConfigSource'
unit=json.loads((Path(__file__).parent/'U04.json').read_text(encoding='utf-8-sig'))
card=json.loads((Path(__file__).parent/'L04.json').read_text(encoding='utf-8-sig'))
envelope=json.loads((folder/'balance.json').read_text(encoding='utf-8-sig'));data=json.loads(envelope['payload'])
for item in data['units']:
    if item['id']=='U04':item['description']=unit['description'];item['aoeLimit']=unit['aoeLimit']
for item in data['cards']:
    if item['id']=='L04':item['description']=card['description'];item['effects']=card['effects']
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'));envelope['payload']=payload;envelope['contentHash']=hashlib.sha256(payload.encode()).hexdigest()
(folder/'balance.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['units','cards']:
    path=folder/(name+'.csv')
    with path.open(encoding='utf-8-sig',newline='') as f:reader=csv.DictReader(f);fields=reader.fieldnames;rows=list(reader)
    for row in rows:
        if name=='units' and row['id']=='U04':row['description']=unit['description'];row['aoeLimit']=str(unit['aoeLimit'])
        if name=='cards' and row['id']=='L04':row['description']=card['description'];row['effects']=json.dumps(card['effects'],ensure_ascii=False)
    with path.open('w',encoding='utf-8',newline='') as f:writer=csv.DictWriter(f,fieldnames=fields);writer.writeheader();writer.writerows(rows)
print('Synchronized grenade area-damage definition and descriptions. '+envelope['contentHash'])
