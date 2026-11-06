from pathlib import Path
import json,csv,hashlib
folder=Path('Development/ConfigSource');p=folder/'balance.json';env=json.loads(p.read_text(encoding='utf-8-sig'));data=json.loads(env['payload']);u=next(x for x in data['units'] if x['id']=='U02');old=u['range'];u['range']=old/2
card={'id':'C43','name':'射程延伸','requiredUnit':'U02','description':'步枪兵射程每层提高基础射程的10%，可重复叠加；各品质均为10%，不受局外研究影响。','category':1,'rare':False,'weight':8,'maxStacks':99,'requiredCount':1,'effects':[{'effectId':'C43_RifleRange','targetTag':'U02','multiplierGroup':'rifle_range_add','undoRule':'run_end','visibleText':'步枪兵射程+10%，可叠加。','operation':0,'value':.1,'duration':0,'maxStacks':99}]}
data['cards']=[x for x in data['cards'] if x['id']!='C43']+[card]
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'));env.update(payload=payload,contentHash=hashlib.sha256(payload.encode()).hexdigest());p.write_text(json.dumps(env,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['units','cards']:
 p=folder/(name+'.csv')
 with p.open(encoding='utf-8-sig',newline='') as f:r=csv.DictReader(f);fields=r.fieldnames;rows=list(r)
 if name=='units':
  for row in rows:
   if row['id']=='U02':row['range']=str(u['range'])
 else:
  rows=[r for r in rows if r['id']!='C43'];row={k:card.get(k,'') for k in fields};row['effects']=json.dumps(card['effects'],ensure_ascii=False);rows.append(row)
 with p.open('w',encoding='utf-8',newline='') as f:w=csv.DictWriter(f,fields);w.writeheader();w.writerows(rows)
p=Path('Assets/Script/Runtime/Legion/RunBuild.cs');s=p.read_text(encoding='utf-8').replace('id!="C15"&&profile','id!="C15"&&id!="C43"&&profile');p.write_text(s,encoding='utf-8')
p=Path('Assets/Script/Runtime/Legion/CardService.cs');s=p.read_text(encoding='utf-8').replace('!definition.FixedEnhancement?(int)rarity','!definition.FixedEnhancement&&id!="C43"?(int)rarity');p.write_text(s,encoding='utf-8')
p=Path('Assets/Script/Runtime/Legion/LegionMetaService.Rewards.cs');s=p.read_text(encoding='utf-8').replace('c.category==CardCategory.Upgrade&&!c.FixedEnhancement','c.category==CardCategory.Upgrade&&!c.FixedEnhancement&&c.id!="C43"');p.write_text(s,encoding='utf-8')
p=Path('Assets/Script/Runtime/Legion/LegionBaseController.Research.cs');s=p.read_text(encoding='utf-8').replace('if(card.FixedEnhancement){','if(id=="C43"){ui.Text(row,card.displayName+" · 可叠加\\n"+card.description,.18f,.08f,.53f,.84f,31);ui.Button(row,"每层10%",.74f,.1f,.24f,.8f,()=>{},false,30);continue;}\n                if(card.FixedEnhancement){');p.write_text(s,encoding='utf-8')
p=Path('Assets/Script/Runtime/UI/SceneViews/Ui61Shop.cs');s=p.read_text(encoding='utf-8').replace('if(key=="C42")','if(key=="C43")return Resources.Load<Sprite>("Art/Cards83/C43");\n            if(key=="C42")');p.write_text(s,encoding='utf-8')
p=Path('Assets/Resources/Legion/ShopPrices.json');v=json.loads(p.read_text(encoding='utf-8-sig'));v['prices']=[r for r in v['prices'] if r['id']!='C43']+[{'id':'C43','coins':20}];p.write_text(json.dumps(v,ensure_ascii=False,indent=2),encoding='utf-8')
Path('Development/Range83/config.json').write_text(json.dumps({'oldRange':old,'range':u['range'],'card':card},ensure_ascii=False),encoding='utf-8')
print('Range',old,'->',u['range'])
