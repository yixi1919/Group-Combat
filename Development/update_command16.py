from pathlib import Path
from copy import copy
import json
from openpyxl import load_workbook
from import_balance_workbook import decode,write_export
root=Path(__file__).resolve().parents[1]
path=root/'Development/Balance/军团数值平衡表.xlsx'
w=load_workbook(path)
rows={'卡牌':['C41','铁拳','Command',False,65,99,None,0,'全军对重甲敌人的攻击伤害额外提高20%，持续12秒。'],
      '卡牌效果':['C41','C41_HeavyDamage','all_allies','Status',.2,12,1,'heavy_attack','Expire','对重甲攻击伤害+20%，持续12秒']}
for name,row in rows.items():
 s=w[name]
 if any(r[0]=='C41' for r in s.values):continue
 n=s.max_row+1;s.append(row)
 for c in range(1,s.max_column+1):s.cell(n,c)._style=copy(s.cell(n-1,c)._style)
 s.row_dimensions[n].height=s.row_dimensions[n-1].height
for row in w['元数据']:
 if row[0].value=='balanceVersion':row[1].value='0.7.0'
w.save(path)
old=load_workbook(root/'ArtProduction/Combat16/balance-before.xlsx',data_only=False)
for name in old.sheetnames:
 for row in old[name]:
  for c in row:
   if name=='元数据' and c.coordinate=='B4':continue
   assert c.value==w[name][c.coordinate].value,(name,c.coordinate)
data,drafts=decode(path);h=write_export(data,root/'Development/ConfigSource');print(json.dumps(dict(cards=len(data['cards']),variants=len(data['cardVariants']),hash=h),ensure_ascii=False))
