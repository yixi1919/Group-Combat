"""Read cached workbook values, export reproducible prototype data (never formula text)."""
from pathlib import Path
from openpyxl import load_workbook
import json, hashlib, csv

ROOT = Path(__file__).resolve().parent.parent
SOURCE = next(ROOT.parent.glob('*.xlsx'))
book = load_workbook(SOURCE, data_only=True)
def rows(sheet):
    return [list(r) for r in book[sheet].values if r[0] is not None][3:]
def records(sheet, prefix):
    return [list(r) for r in book[sheet].values if isinstance(r[0],str) and r[0].startswith(prefix) and r[0][1:].isdigit()]
names = ['U01_ShieldGuard','U02_Rifleman','U03_ArmorBreaker','U04_GrenadeMech','U05_Medic','U06_Engineer','E01_Crawler','E02_IronShell','E03_Stinger','E04_ToxicBomber','E05_ShieldDrone','B01_CorrosiveHive','B02_IronWarlord']
units=[]
for i,r in enumerate(records('兵种属性','U')):
    units.append(dict(id=r[0],name=r[1],kind=i,heavy=r[2]=='重甲',mechanical=r[3]=='机械',damageType={'无':0,'动能':1,'穿甲':2,'爆破':3}[r[5]],hp=r[6],attack=r[7],interval=r[8],range=r[9],speed=r[10],armor=r[11],population=r[12],aoeLimit=r[13],healing=r[14],threat=0,xp=0,description=r[15]))
for i,r in enumerate(records('敌人','E')):
    units.append(dict(id=r[0],name=r[1],kind=i+6,heavy=r[2]=='重甲',mechanical=r[3]=='机械',damageType={'动能':1,'穿甲':2,'爆破':3}[r[4]],hp=r[5],attack=r[6],interval=r[7],range=4 if i==2 else 0.8,speed=r[8],armor=r[9],population=0,aoeLimit=1,healing=0,threat=r[10],xp=r[11],description=r[12]))
for i,r in enumerate(records('Boss','B')):
    units.append(dict(id=r[0],name=r[1],kind=i+11,heavy=True,mechanical=i==1,damageType=1,hp=r[3],attack=r[5],interval=1,range=1.2,speed=0.8 if i==0 else 1.3,armor=r[4],population=0,aoeLimit=1,healing=0,threat=0,xp=r[7],spawnTime=r[2],description=r[9]+'；'+r[10]+'；'+r[11]))
for i,u in enumerate(units):
    u.setdefault('spawnTime',0)
    if i>=6:u['xp']*=.5
    if 6<=i<11:u['speed']*=1.5
    u['prefabKey']='Legion/Units/'+names[i]
    u['spriteKey']='Art/FieldScifi02/'+names[i]
    if i<6:
        u['speed']=[3.3,2.6,2.5,2.25,2.7,2.35][i]
        for field in ('hp','attack','healing'):u[field]*=.75
        u['population']=1
cards=[]
values={'C07':(.12,0),'C08':(.15,0),'C09':(10,0),'C10':(.15,0),'C11':(.15,0),'C12':(.25,0),'C13':(.2,0),'C14':(.2,0),'C15':(1,0),'C16':(.15,0),'C17':(1,0),'C18':(.2,8),'C19':(.4,6),'C20':(.25,0),'C21':(.3,0),'C22':(3,3),'C23':(20,6),'C24':(.4,5),'C25':(.3,5),'C26':(2.2,0),'C27':(1,4),'C28':(60,0),'L01':(.25,0),'L02':(.5,0),'L03':(.6,0),'L04':(3,0)}
secondary={'C09':(-.03,'speed_add'),'L01':(-.08,'speed_add'),'L04':(.4,'radius_add'),'L02':(.2,'proc_chance'),'C19':(-.1,'current_hp_nonlethal')}
for r in records('升级卡牌池',('C','L')):
    category={'招募':0,'强化':1,'战术指令':2,'传奇':3}[r[2]]
    value,duration=values.get(r[0],(1,0))
    target=r[7] or ('biological_allies' if r[0] in ('C19','C20') else 'mechanical_allies' if r[0]=='C21' else 'enemies' if r[0] in ('C22','C23','C28') else 'all_allies')
    effect=dict(effectId=r[0],targetTag=target,operation=3 if category==0 else (4 if duration else 2) if category==2 else 0,value=value,duration=duration,maxStacks=r[5],multiplierGroup={'C07':'attack_add','C08':'health_add','C09':'armor_add','C10':'attack_speed_add','C11':'heavy_tag_add','C12':'radius_add','C19':'attack_speed_add','C23':'armor_subtract','C24':'ranged_reduction','C25':'speed_add','L01':'independent_reduction'}.get(r[0],'run_additive'),undoRule='expire_or_consume' if category==2 else 'run_end',visibleText=r[9])
    effects=[effect]
    if r[0] in secondary:
        v,group=secondary[r[0]];effects.append(dict(effect,effectId=r[0]+'_secondary',value=v,multiplierGroup=group))
    card=dict(id=r[0],name=r[1],category=category,rare=r[3]!='普通',weight=r[4],maxStacks=r[5],requiredUnit=r[7] or '',requiredCount=r[8],description=r[9],effects=effects)
    if r[0]=='C15':
        card['maxStacks']=16;card['description']='按成色增加1、2、3人口，至多60。';effects[0]['maxStacks']=16
    if r[0]=='C26':
        card['description']='范围内2个同兵种一阶合成二阶（1.5倍火力）；4个二阶合成三阶（2倍火力，共消耗8个初始兵）。融合后只占1人口。';effects[0]['value']=1.5
    if r[0]=='C28':
        card['name']='轨道轰炸';card['description']='半径3米造成180点爆破伤害；每升1级伤害+20%，范围+0.3米。';effects[0]['value']=180
    for e in effects:e['visibleText']=card['description']
    if r[0]=='C07':continue
    if category==0:card['description']='新增1个'+r[1].replace('招募','')+'；人口+1。'
    if category==1:
        card['description']={'C08':'提高全军最大生命，补足新增生命差。','C09':'提高盾卫甲值，略微降低移速。','C10':'提高步枪手攻速。','C11':'提高破甲手对重甲伤害。','C12':'扩大榴弹爆破半径。','C13':'提高医疗兵治疗量。','C14':'提高工程师维修量。','C15':'普通/稀有/传奇增加1/2/3人口；研究每10级增加1点初始人口上限。','C16':'盾卫至少2名时，提升附近步枪手火力。','C17':'同时拥有医疗兵与工程师时，提高两者治疗距离。','C18':'新招募单位获得临时护盾。'}.get(r[0],card['description'])
        if r[0]=='C15':card['maxStacks']=48;effects[0]['maxStacks']=48
    if r[0]=='C26':card['weight']=36
    if category==2:card['description']=card['description'].replace('每升1级伤害+20%，范围+0.3米。','局外满级伤害与范围最多提高20%。')
    for e in effects:e['visibleText']=card['description']
    cards.append(card)
for cid,name,category,value,duration,desc,unit in [('C29','防爆装甲',1,.2,0,'降低全军受到的爆炸伤害。',''),('C30','战术驻扎',2,.7,10,'全军驻扎10秒：减伤70%，移速降至30%。',''),('C31','殉爆核心',1,80,0,'盾卫阵亡时自爆，对周围敌人造成爆破伤害。','U01'),('C32','快速招募',2,1,0,'立即获得队伍中数量最少的兵种1名；并列时随机，在已有兵种中选择。','')]:
    effect=dict(effectId=cid,targetTag='all_allies',operation=4 if category==2 else 0,value=value,duration=duration,maxStacks=99 if category==2 else 5,multiplierGroup='run_additive',undoRule='expire_or_consume' if category==2 else 'run_end',visibleText=desc)
    cards.append(dict(id=cid,name=name,category=category,rare=True,weight=12,maxStacks=effect['maxStacks'],requiredUnit=unit,requiredCount=1 if unit else 0,description=desc,effects=[effect]))
desc='盾卫周围0.8米内的其他队友受到伤害降低10%；多个力场不叠加，每局限选1次。固定效果。'
effect=dict(effectId='C33',targetTag='nearby_allies',operation=0,value=.1,duration=0,maxStacks=1,multiplierGroup='protection_field_unique',undoRule='run_end',visibleText=desc)
cards.append(dict(id='C33',name='防护力场',category=1,rare=True,weight=12,maxStacks=1,requiredUnit='U01',requiredCount=1,description=desc,effects=[effect]))
desc='普通远程敌人优先瞄准盾卫；投影诱饵的吸引优先级更高，Boss技能不受影响。每局限选1次。'
effect=dict(effectId='C34',targetTag='ranged_enemies',operation=0,value=1,duration=0,maxStacks=1,multiplierGroup='bait_unique',undoRule='run_end',visibleText=desc)
cards.append(dict(id='C34',name='诱饵',category=1,rare=True,weight=12,maxStacks=1,requiredUnit='U01',requiredCount=1,description=desc,effects=[effect]))
desc='全队破甲手（狙击手）射程提高50%，持续8秒；优先攻击毒爆虫、护盾蜂等危险目标。'
effect=dict(effectId='C35',targetTag='armor_breakers',operation=4,value=.5,duration=8,maxStacks=99,multiplierGroup='focus_fire',undoRule='expire_or_consume',visibleText=desc)
cards.append(dict(id='C35',name='集中攻击',category=2,rare=True,weight=12,maxStacks=99,requiredUnit='U03',requiredCount=1,description=desc,effects=[effect]))
waves=[]
for r in book['刷怪波次'].values:
    if isinstance(r[0],int):
        waves.append(dict(id='W%02d'%r[0],start=r[1],end=r[2],budget=r[3]*1.6*(2 if r[1]<300 else 1.2),ratios=list(r[6:11])))
stages=[]
mechanics=['开放战场','宽阔通道','针刺虫增援','毒爆虫增援','护盾蜂集群','双向包围','战地补给','边境决战']
for i,r in enumerate(records('章节关卡','S01')):
    tuning=[(.18,.08,.12,1),(.12,.08,.08,1),(.65,.45,.45,.75)][i] if i<3 else (1,1,1,1)
    stages.append(dict(id=r[0],name=r[7],index=i,multiplier=r[4],coins=r[5],fragments=r[6],mechanic=mechanics[i],enemyHealthScale=tuning[0],enemyDamageScale=tuning[1],bossHealthScale=tuning[2],budgetScale=tuning[3],enemyDamageTakenMultiplier=1.5 if i==0 else 1.2 if i==1 else 1))
costs=[int(r[3]) for r in book['基础单位成长'].values if isinstance(r[0],int)]
data=dict(schemaVersion=1,balanceVersion='0.4.0',sourceHash=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
          units=units,cards=cards,waves=waves,stages=stages,levelCosts=costs,
          starFragments=[0,20,40,80,140],starCoins=[0,500,1000,2000,4000],starMultipliers=[1,1.08,1.16,1.24,1.32])
variants=[]
for card in cards:
    tiers=[2] if card['category']==3 or card['id'] in ('C33','C34') else [0,1] if card['category'] in (0,2) else [0,1,2]
    for tier in tiers:
        variants.append(dict(id=card['id']+'_'+['Common','Rare','Legendary'][tier],familyId=card['id'],rarity=['普通','稀有','传奇'][tier],quantity=2 if tier==1 and card['category'] in (0,2) else 1,effectMultiplier=tier+1 if card['category']==1 and card['id'] not in ('C33','C34') else 1))
data['cardVariants']=variants;data['rarityProbabilities']=[75,20,5]
data['encounters']=dict(eliteTimesEarly=[180,360],eliteTimesLater=[150,300,450],legendarySupplyTime=300,finalBossTime=540)
payload=json.dumps(data,ensure_ascii=False,separators=(',',':'))
envelope=dict(schemaVersion=1,balanceVersion='0.4.0',contentHash=hashlib.sha256(payload.encode()).hexdigest(),payload=payload)
dest=ROOT/'Development/ConfigSource'; dest.mkdir(parents=True,exist_ok=True)
(dest/'card-variants.json').write_text(json.dumps(variants,ensure_ascii=False,indent=2),encoding='utf-8')
(dest/'balance.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2),encoding='utf-8')
for name in ['units','cards','waves','stages']:
    with (dest/(name+'.csv')).open('w',encoding='utf-8',newline='') as f:
        writer=csv.DictWriter(f,fieldnames=list(data[name][0]));writer.writeheader()
        for row in data[name]:
            writer.writerow({k:json.dumps(v,ensure_ascii=False) if isinstance(v,list) else str(v) if isinstance(v,bool) else v for k,v in row.items()})
print(json.dumps(dict(units=len(units),cards=len(cards),waves=len(waves),stages=len(stages),hash=envelope['contentHash']),ensure_ascii=False))
