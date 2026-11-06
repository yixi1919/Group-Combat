"""Conservative resource-flow model; optional tech, random loot and repeat first-win excluded."""
import json,math
from pathlib import Path
out=Path(__file__).parent
rows=[];wallet=80;levels=[1]*7;total_replays=0;armor=technology=initial=0
for i in range(80):
    target=math.floor(max(0,i-1)*174/78)
    wanted=[1+target//6+(1 if n<target%6 else 0) for n in range(6)]
    wanted.append(wanted[1] if i>=8 else 1)
    cost=0
    for j in range(7):
        while levels[j]<wanted[j]:
            k=levels[j]-1;cost+=int(math.floor(240+16*k+.2*k*k+.5));levels[j]+=1
    armor_target=int(i*.8);technology_target=min(9,i//8);initial_target=min(4,i//16)
    equipment_cost=0
    while armor<armor_target:equipment_cost+=180+16*armor;armor+=1
    while technology<technology_target:equipment_cost+=250+150*technology;technology+=1
    while initial<initial_target:equipment_cost+=1200*(initial+1);initial+=1
    cost+=equipment_cost
    coins=100+7*i if i<2 else 140+10*i
    previous=max(0,i-1);old=100+7*previous if previous<2 else 140+10*previous
    replays=max(0,math.ceil((cost-wallet)/old));wallet+=replays*old-cost
    wallet+=2*coins+(100 if i==0 else 0)
    rows.append(dict(stage=i+1,upgrades=target+(levels[6]-1)+armor+technology+initial,unit_upgrades=target+(levels[6]-1),armor_level=armor,technology_level=technology,initial_bonus=initial,cost=cost,equipment_cost=equipment_cost,repeat_runs=replays,coins_after_clear=wallet,win_coins=coins,first_clear_chest=coins,repeat_diamonds=2+i//16))
    total_replays+=replays
(out/'economy-model.json').write_text(json.dumps(dict(assumptions='Six basic roles upgraded evenly; Blade catches up to Rifle level from chapter 2; reference armor/technology/initial recruits; 80 sign-in coins once, first-win coins once; stage chest claimed; no ads or random loot. A conservative pacing estimate, not a battle win-rate.',total_replays=total_replays,rows=rows),ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(total_replays=total_replays,first_12=[r['repeat_runs'] for r in rows[:12]],late_8=[r['repeat_runs'] for r in rows[-8:]])))
