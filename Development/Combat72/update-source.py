from pathlib import Path
import csv,hashlib,json

root=Path(__file__).resolve().parents[2]
folder=root/'Development/ConfigSource'
card=json.loads((Path(__file__).parent/'card.json').read_text(encoding='utf-8-sig'))
card['name']=card.pop('displayName')
envelope=json.loads((folder/'balance.json').read_text(encoding='utf-8-sig'))
data=json.loads(envelope['payload'])
data['cards']=[c for c in data['cards'] if c['id']!='C42']+[card]
variant=dict(id='C42_Legendary',familyId='C42',rarity='传奇',quantity=1,effectMultiplier=1)
data['cardVariants']=[v for v in data['cardVariants'] if v['familyId']!='C42']+[variant]
for u in data['units']:
    if u['id']=='E07':u['speed']=1.28
for s in data['stages']:
    if s['id']=='S0101':s['multiplier']=0.9;s['budgetScale']=1.2
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'))
envelope['payload']=payload;envelope['contentHash']=hashlib.sha256(payload.encode()).hexdigest()
(folder/'balance.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2),encoding='utf-8')
(folder/'card-variants.json').write_text(json.dumps(data['cardVariants'],ensure_ascii=False,indent=2),encoding='utf-8')
for table in ['cards','units','stages']:
    path=folder/(table+'.csv')
    with path.open(encoding='utf-8-sig',newline='') as f:
        reader=csv.DictReader(f);fields=reader.fieldnames;rows=list(reader)
    if table=='cards':
        new={k:json.dumps(card[k],ensure_ascii=False) if isinstance(card[k],list) else str(card[k]) if isinstance(card[k],bool) else card[k] for k in fields}
        rows=[r for r in rows if r['id']!='C42']+[new]
    for row in rows:
        if table=='units' and row['id']=='E07':row['speed']='1.28'
        if table=='stages' and row['id']=='S0101':row['multiplier']='0.9';row['budgetScale']='1.2'
    with path.open('w',encoding='utf-8',newline='') as f:
        writer=csv.DictWriter(f,fieldnames=fields);writer.writeheader();writer.writerows(rows)
print('Updated source snapshot, variants and CSVs for C42 / E07 / S0101. contentHash='+envelope['contentHash'])
