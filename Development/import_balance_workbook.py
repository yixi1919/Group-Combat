"""Read an editable XLSX, validate it completely, then export the existing Unity decoder format.

No tuning multipliers are applied: worksheet values are final SO base values.
Draft rows never produce definitions. openpyxl is used only to READ spreadsheets.
"""
from pathlib import Path
import argparse, csv, hashlib, json, math, shutil, sys
from datetime import datetime
from openpyxl import load_workbook

ROOT=Path(__file__).resolve().parent.parent
DEFAULT=ROOT/'Development/Balance/军团数值平衡表.xlsx'
KINDS=['Shield','Rifle','ArmorBreaker','Grenadier','Medic','Engineer','Crawler','IronShell','Stinger','Bomber','Drone','Hive','Warlord','SiegeBeast','Blade','SoftLarva','ShellWorker','Lantern','SporeMushroom']
DAMAGE=['None','Kinetic','Piercing','Explosive'];CATEGORIES=['Recruit','Upgrade','Command','Legendary'];OPS=['Add','Multiply','Instant','Spawn','Status']
NUMBERS=['hp','attack','interval','range','speed','armor','population','aoeLimit','healing','threat','xp','spawnTime','visualScale']

class BalanceError(ValueError):pass
def require(test,message):
    if not test:raise BalanceError(message)
def records(book,name):
    require(name in book.sheetnames,f'缺少工作表：{name}')
    rows=list(book[name].values);keys=list(rows[0]);out=[]
    require(len(set(k for k in keys if k))==len([k for k in keys if k]),f'{name}字段键重复')
    for n,row in enumerate(rows[2:],3):
        if not row or all(value is None for value in row):continue
        out.append(dict(zip(keys,row),_cell=f'{name}!第{n}行'))
    return out
def text(r,key,empty=False):
    v=r.get(key)
    if empty and v is None:return ''
    require(isinstance(v,str) and (empty or v.strip()),f'{r["_cell"]} {key}应填写文本')
    return v.strip()
def number(r,key,minimum=0,integer=False,positive=False):
    v=r.get(key);require(isinstance(v,(float,int)) and not isinstance(v,bool) and math.isfinite(v),f'{r["_cell"]} {key}缺失或不是有效数字（公式须先在Excel计算并保存）')
    require(v>=minimum and (not positive or v>0),f'{r["_cell"]} {key}不在允许范围')
    if integer:require(int(v)==v,f'{r["_cell"]} {key}必须是整数')
    return int(v) if integer else v
def boolean(r,key):
    v=r.get(key);require(isinstance(v,bool),f'{r["_cell"]} {key}应为Excel TRUE/FALSE')
    return v
def enum(r,key,options):
    v=text(r,key);require(v in options,f'{r["_cell"]} {key}无效：{v}');return options.index(v)
def resource(r,key,suffix):
    v=text(r,key);require('..' not in v and not v.startswith(('/', '\\')) and ':' not in v and '\\' not in v,f'{r["_cell"]} {key}必须为Resources相对路径')
    if suffix:require((ROOT/'Assets/Resources'/f'{v}{suffix}').is_file(),f'{r["_cell"]} 图片不存在：{v}{suffix}')
    return v
def unique(rows,label):
    ids=[r['id'] for r in rows];require(len(ids)==len(set(ids)),label+'编号重复')

def decode(source):
    source=Path(source);book=load_workbook(source,data_only=True,read_only=True)
    meta={r['key']:r['value'] for r in records(book,'元数据')};require(meta.get('schemaVersion')==1,'不支持的工作簿schemaVersion')
    units=[];drafts=[];all_ids=set()
    for r in records(book,'单位'):
        id=text(r,'id');require(id not in all_ids,'单位编号重复：'+id);all_ids.add(id)
        status=text(r,'status');require(status in ('生效','草稿'),r['_cell']+' 导入状态只能是生效或草稿')
        if status=='草稿':drafts.append(id);continue
        u={k:text(r,k) for k in ['id','name','description']};u.update(kind=enum(r,'kind',KINDS),damageType=enum(r,'damageType',DAMAGE),heavy=boolean(r,'heavy'),mechanical=boolean(r,'mechanical'))
        for k in NUMBERS:u[k]=number(r,k,integer=k in ('population','aoeLimit','threat'),positive=k in ('hp','interval','speed','visualScale','aoeLimit'))
        u['spawnCount']=number(r,'spawnCount',integer=True,positive=True) if r.get('spawnCount') is not None else 1
        require(u['spawnCount']<=8,r['_cell']+' 每次生成数量不能超过8')
        require(u['visualScale']<=4,r['_cell']+' 体型倍率超过4，请先核查')
        if u['kind']<6 or u['kind']==14:require(u['population']>0,r['_cell']+' 玩家单位必须占人口')
        elif u['kind'] not in (11,12):require(u['threat']>0,r['_cell']+' 普通敌人预算消耗必须大于0')
        require((u['kind'] in (11,12))==u['id'].startswith('B'),r['_cell']+' Boss编号与行为类型不一致')
        u['prefabKey']=resource(r,'prefabKey',None);u['spriteKey']=resource(r,'spriteKey','.png');units.append(u)
    require(len(units)>=13,'不能移除基础13种单位；新单位可先设为草稿')
    originals=[u for u in units if not (u['id'].startswith('E') and u['id'][1:].isdigit() and int(u['id'][1:])>=11)]
    require(len({u['kind'] for u in originals})==len(originals),'基础单位行为类型不可重复；敌人变种请使用E11起的新编号')
    for u in units:
        if u not in originals:require(u['kind']>=6 and u['kind'] not in (11,12,14),'变种只能复用已有小怪行为')
    # Preserve legacy indices used by the six playable roles and two bosses, then append additions.
    units.sort(key=lambda u:(u not in originals,u['kind'],u['id']));by_id={u['id']:u for u in units}
    require([u['id'] for u in units[:13]]==['U01','U02','U03','U04','U05','U06','E01','E02','E03','E04','E05','B01','B02'],'基础单位编号、行为类型或顺序被更改')
    cards=[]
    for r in records(book,'卡牌'):
        c={k:text(r,k,empty=k in ('requiredUnit','description')) for k in ['id','name','requiredUnit','description']}
        c.update(category=enum(r,'category',CATEGORIES),rare=boolean(r,'rare'),weight=number(r,'weight',integer=True,positive=True),maxStacks=number(r,'maxStacks',integer=True,positive=True),requiredCount=number(r,'requiredCount',integer=True),effects=[])
        require(not c['requiredUnit'] or c['requiredUnit'] in by_id,r['_cell']+' 前置单位不存在');cards.append(c)
    unique(cards,'卡牌');require(len(cards)>=44,'当前版本要求保留至少44个卡牌家族；新增机制须先接代码')
    by_card={c['id']:c for c in cards}
    for r in records(book,'卡牌效果'):
        id=text(r,'cardId');require(id in by_card,r['_cell']+' 所属卡牌不存在')
        e={k:text(r,k,empty=k=='visibleText') for k in ['effectId','targetTag','multiplierGroup','undoRule','visibleText']}
        e.update(operation=enum(r,'operation',OPS),value=number(r,'value',minimum=-1000000),duration=number(r,'duration'),maxStacks=number(r,'maxStacks',integer=True,positive=True));by_card[id]['effects'].append(e)
    require(all(c['effects'] for c in cards),'每张卡必须有至少一个效果')
    effect_ids=[e['effectId'] for c in cards for e in c['effects']];require(len(effect_ids)==len(set(effect_ids)),'效果编号重复')
    waves=[];enemy_ids=[u['id'] for u in units if u['kind']>=6 and u['kind'] not in (11,12,14)]
    for r in records(book,'波次'):
        w={k:number(r,k) for k in ('start','end','budget')};w['id']=text(r,'id');weights=[]
        for id in enemy_ids:weights.append(number(r,id))
        for id in drafts:require(r.get(id) in (None,0),r['_cell']+' 草稿单位'+id+'不可设置非零刷怪权重')
        require(w['end']>w['start'],r['_cell']+' 结束时间必须大于开始时间');total=sum(weights);require(total>0,r['_cell']+' 生效单位权重总和必须大于0')
        w['ratios']=[v/total for v in weights];w['enemyIds']=enemy_ids;waves.append(w)
    unique(waves,'波次');require(len(waves)==20,'当前十分钟流程需要20个30秒波次')
    waves.sort(key=lambda w:w['start']);require(all(w['start']==i*30 and w['end']==(i+1)*30 for i,w in enumerate(waves)),'波次必须连续覆盖0～600秒，每段30秒')
    stages=[]
    for r in records(book,'关卡'):
        s={k:text(r,k) for k in ('id','name','mechanic')}
        s.update({k:number(r,k,integer=True) for k in ('index','coins','fragments')});s.update({k:number(r,k,positive=True) for k in ('multiplier','enemyHealthScale','enemyDamageScale','bossHealthScale','budgetScale','enemyDamageTakenMultiplier')});s['enemyStrength']=number(r,'enemyStrength',positive=True) if r.get('enemyStrength') is not None else 1;stages.append(s)
    unique(stages,'关卡');stages.sort(key=lambda s:s['index']);require([s['index'] for s in stages]==list(range(80)),'关卡序号必须为0～79')
    growth=records(book,'单位升级');require([r['level'] for r in growth]==list(range(1,61)),'单位升级页必须为等级1～60（仅裂锋兵可超过30级，60级为占位）')
    levels=[number(r,'coins',integer=True,positive=r['level']<60) for r in growth]
    stars=records(book,'星级成长');require([r['star'] for r in stars]==list(range(5)),'星级成长必须保留索引0～4')
    data=dict(schemaVersion=1,balanceVersion=str(meta['balanceVersion']),sourceHash=hashlib.sha256(source.read_bytes()).hexdigest(),units=units,cards=cards,waves=waves,stages=stages,levelCosts=levels,
              starCoins=[number(r,'coins',integer=True) for r in stars],starFragments=[number(r,'fragments',integer=True) for r in stars],starMultipliers=[number(r,'multiplier',positive=True) for r in stars])
    variants=[]
    for c in cards:
        for tier in ([2] if c['category']==3 or c['id'] in ('C33','C34','C37','C42') else [0,1] if c['category'] in (0,2) else [0,1,2]):
            variants.append(dict(id=c['id']+'_'+['Common','Rare','Legendary'][tier],familyId=c['id'],rarity=['普通','稀有','传奇'][tier],quantity=2 if tier==1 and c['category'] in (0,2) else 1,effectMultiplier=tier+1 if c['category']==1 and c['id'] not in ('C33','C34','C37','C42') else 1))
    data.update(cardVariants=variants,rarityProbabilities=[75,20,5],encounters=dict(eliteTimesEarly=[180,360],eliteTimesLater=[150,300,450],legendarySupplyTime=300,finalBossTime=540))
    book.close();return data,drafts

def write_export(data,destination,backup=True):
    dest=Path(destination);dest.mkdir(parents=True,exist_ok=True)
    if backup and (dest/'balance.json').exists():
        b=ROOT/'Development/Balance/ImportBackups'/datetime.now().strftime('%Y%m%d-%H%M%S-%f');b.mkdir(parents=True)
        for p in dest.iterdir():
            if p.is_file():shutil.copy2(p,b/p.name)
    payload=json.dumps(data,ensure_ascii=False,separators=(',',':'));envelope=dict(schemaVersion=1,balanceVersion=data['balanceVersion'],contentHash=hashlib.sha256(payload.encode()).hexdigest(),payload=payload)
    (dest/'balance.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2),encoding='utf-8')
    (dest/'card-variants.json').write_text(json.dumps(data['cardVariants'],ensure_ascii=False,indent=2),encoding='utf-8')
    for key in ('units','cards','waves','stages'):
        with (dest/(key+'.csv')).open('w',encoding='utf-8',newline='') as f:
            writer=csv.DictWriter(f,fieldnames=list(data[key][0]));writer.writeheader()
            for row in data[key]:writer.writerow({k:json.dumps(v,ensure_ascii=False) if isinstance(v,list) else str(v) if isinstance(v,bool) else v for k,v in row.items()})
    return envelope['contentHash']

def main(argv=None):
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('workbook',nargs='?',default=str(DEFAULT));parser.add_argument('--export',action='store_true');parser.add_argument('--output',default=str(ROOT/'Development/ConfigSource'));parser.add_argument('--report',default=str(ROOT/'Development/Balance/validation.json'));args=parser.parse_args(argv)
    try:
        data,drafts=decode(args.workbook);result=dict(valid=True,units=len(data['units']),cards=len(data['cards']),waves=len(data['waves']),drafts=drafts,source=str(args.workbook))
        if args.export:result['hash']=write_export(data,args.output)
        report=Path(args.report);report.parent.mkdir(parents=True,exist_ok=True);report.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False));return 0
    except (BalanceError,ValueError,KeyError,OSError) as e:
        message=str(e);report=Path(args.report);report.parent.mkdir(parents=True,exist_ok=True);report.write_text(json.dumps(dict(valid=False,error=message),ensure_ascii=False,indent=2),encoding='utf-8');print(message,file=sys.stderr);return 1
if __name__=='__main__':sys.exit(main())


