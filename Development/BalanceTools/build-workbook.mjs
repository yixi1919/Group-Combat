import fs from 'node:fs/promises';
import path from 'node:path';
import {Workbook,SpreadsheetFile} from '@oai/artifact-tool';
const root=path.resolve(import.meta.dirname,'../..'), out=path.join(root,'Development/Balance');
const src=JSON.parse(await fs.readFile(path.join(out,'current-so-snapshot.json'),'utf8'));
const draft=process.argv.includes('--with-draft')&&!src.units.some(u=>u.id==='E06');
const wb=Workbook.create(), previews=path.join(root,'Development/Verification11/workbook');
await fs.mkdir(previews,{recursive:true});
const kinds=['Shield','Rifle','ArmorBreaker','Grenadier','Medic','Engineer','Crawler','IronShell','Stinger','Bomber','Drone','Hive','Warlord','SiegeBeast'];
const damages=['None','Kinetic','Piercing','Explosive'], categories=['Recruit','Upgrade','Command','Legendary'];
const ops=['Add','Multiply','Instant','Spawn','Status'];
const col=n=>{let s='';for(n++;n;n=Math.floor((n-1)/26))s=String.fromCharCode(65+(n-1)%26)+s;return s;};
const sheets=[];
function table(name,fields,rows,{widths={},numeric=[],validation={}}={}){
 const sh=wb.worksheets.add(name);sheets.push(sh);sh.showGridLines=false;
 const last=col(fields.length-1),end=rows.length+2;
 sh.getRange(`A1:${last}${end}`).values=[fields.map(f=>f[0]),fields.map(f=>f[1]),...rows];
 sh.getRange(`A1:${last}${end}`).format.font={name:'Arial',size:11,color:'#25364A'};
 sh.getRange(`A1:${last}${end}`).format.rowHeight=28;
 sh.getRange(`A1:${last}2`).format={fill:'#25364A',font:{name:'Arial',size:11,color:'#FFFFFF',bold:true},rowHeight:30,wrapText:true};
 for(let c=0;c<fields.length;c++)sh.getRange(`${col(c)}1:${col(c)}${end}`).format.columnWidth=widths[fields[c][0]]??18;
 for(let r=3;r<=end;r++)if(r%2===1)sh.getRange(`A${r}:${last}${r}`).format.fill='#F0F4F8';
 for(const field of numeric){const c=col(fields.findIndex(f=>f[0]===field));const ci=fields.findIndex(f=>f[0]===field);const whole=rows.every(r=>r[ci]==null||Number.isInteger(r[ci]));sh.getRange(`${c}3:${c}${end}`).setNumberFormat(whole?'0':'0.000');}
 for(const [field,values] of Object.entries(validation)){const c=col(fields.findIndex(f=>f[0]===field));sh.getRange(`${c}3:${c}${end+30}`).dataValidation={rule:{type:'list',values}};}
 for(let c=0;c<fields.length;c++)if(['description','visibleText'].includes(fields[c][0])){sh.getRange(`${col(c)}3:${col(c)}${end}`).format.wrapText=true;for(let r=0;r<rows.length;r++)if(String(rows[r][c]??'').length>50)sh.getRange(`A${r+3}:${last}${r+3}`).format.rowHeight=58;}
 sh.freezePanes.freezeRows(2);sh.freezePanes.freezeColumns(Math.min(2,fields.length));return sh;
}
const unitFields=[['status','导入状态'],['id','唯一编号'],['name','显示名称'],['kind','行为类型'],['heavy','重甲'],['mechanical','机械'],['damageType','伤害类型'],['hp','生命'],['attack','单次攻击'],['interval','攻击间隔/秒'],['range','攻击距离/米'],['speed','移速/米每秒'],['armor','甲值'],['population','占用人口'],['aoeLimit','群攻上限'],['healing','治疗/秒'],['threat','生成预算消耗'],['xp','击杀经验'],['spawnTime','Boss时间/秒'],['visualScale','体型倍率'],['prefabKey','单位预制体资源键'],['spriteKey','站场图片资源键'],['description','说明']];
const unitRows=src.units.map(u=>unitFields.map(([k])=>k==='status'?'生效':k==='kind'?kinds[u.kind]:k==='damageType'?damages[u.damageType]:k==='visualScale'?u.visualScale??1:u[k]));
if(draft){const d={status:'草稿',id:'E06',name:'蚀甲兽',kind:'SiegeBeast',heavy:true,mechanical:false,damageType:'Kinetic',prefabKey:'Legion/Units/E06_SiegeBeast',spriteKey:'Art/FieldScifi02/E06_SiegeBeast',description:'厚甲重型生物，低频短程酸液射击。生命、甲值较高，射程短、攻速低；抵达射程后停步射击，不继承针刺虫后撤逻辑。'};unitRows.push(unitFields.map(([k])=>d[k]??null));}
const unitSheet=table('单位',unitFields,unitRows,{numeric:unitFields.slice(7,20).map(f=>f[0]),widths:{status:12,id:10,name:16,kind:20,prefabKey:42,spriteKey:42,description:85},validation:{status:['生效','草稿'],kind:kinds,damageType:damages}});
if(draft)unitSheet.getRange(`H${unitRows.length+2}:T${unitRows.length+2}`).format.fill='#FFF0C2';
const cardFields=[['id','卡牌编号'],['name','名称'],['category','类型'],['rare','旧稀有标记'],['weight','抽取权重'],['maxStacks','本局叠加上限'],['requiredUnit','前置单位编号'],['requiredCount','前置单位数量'],['description','描述']];
table('卡牌',cardFields,src.cards.map(c=>cardFields.map(([k])=>k==='category'?categories[c.category]:c[k])),{numeric:['weight','maxStacks','requiredCount'],widths:{description:95,name:20},validation:{category:categories}});
const effectFields=[['cardId','所属卡牌'],['effectId','效果编号'],['targetTag','目标标记'],['operation','运算类型'],['value','基础数值'],['duration','时长/秒'],['maxStacks','叠加上限'],['multiplierGroup','乘区'],['undoRule','撤销规则'],['visibleText','显示说明']];
table('卡牌效果',effectFields,src.cards.flatMap(c=>c.effects.map(e=>effectFields.map(([k])=>k==='cardId'?c.id:k==='operation'?ops[e.operation]:e[k]))),{numeric:['value','duration','maxStacks'],widths:{targetTag:25,multiplierGroup:28,visibleText:95},validation:{operation:ops}});
const enemyIds=[...src.units.filter(u=>u.kind>=6&&u.kind!==11&&u.kind!==12).map(u=>u.id),...(draft?['E06']:[])];
const waveFields=[['id','波次编号'],['start','开始/秒'],['end','结束/秒'],['budget','每30秒基础预算'],...enemyIds.map(id=>[id,id+'刷怪权重'])];
table('波次',waveFields,src.waves.map(w=>[w.id,w.start,w.end,w.budget,...enemyIds.map(id=>{const ix=(w.enemyIds?.length?w.enemyIds:['E01','E02','E03','E04','E05']).indexOf(id);return ix>=0?w.ratios[ix]:null;})]),{numeric:waveFields.slice(1).map(f=>f[0]),widths:{budget:25}});
const stageFields=[['id','关卡编号'],['name','关卡名称'],['index','顺序/从0开始'],['multiplier','基础强度倍率'],['coins','胜利金币'],['fragments','胜利碎片'],['enemyHealthScale','小怪生命倍率'],['enemyDamageScale','敌人伤害倍率'],['bossHealthScale','Boss生命倍率'],['budgetScale','刷怪预算倍率'],['enemyDamageTakenMultiplier','敌方受伤倍率'],['mechanic','关卡机制说明']];
table('关卡',stageFields,src.stages.map(s=>stageFields.map(([k])=>s[k])),{numeric:stageFields.slice(2,-1).map(f=>f[0]),widths:{name:20,mechanic:24,enemyDamageTakenMultiplier:28}});
table('单位升级',[['level','当前等级'],['coins','升到下一级金币']],src.levelCosts.map((v,i)=>[i+1,v]),{numeric:['level','coins']});
table('星级成长',[['star','星级'],['fragments','升到此星级碎片'],['coins','升到此星级金币'],['multiplier','此星级倍率']],src.starCoins.map((v,i)=>[i,src.starFragments[i],v,src.starMultipliers[i]]),{numeric:['star','fragments','coins','multiplier']});
table('元数据',[['key','字段'],['value','值']],[['schemaVersion',1],['balanceVersion',src.balanceVersion],['sourceHash',src.sourceHash],['origin','当前Unity SO实际数值；不再应用旧表的额外乘数']],{widths:{key:26,value:100}});
const guide=[['步骤','操作'],['1','修改单位、卡牌效果、波次或关卡等数据；第1行是字段键，第2行是中文说明，第3行开始为数据。'],['2','草稿单位不导入，数值可以为空。要投入使用，先补齐所有数值，再把导入状态改成“生效”。'],['3','在波次表的E06列填权重：0表示该波不出场，正数表示可刷出；与其他敌人权重一起自动归一化。'],['4','保存并关闭Excel，在Unity菜单 Legion > Balance > Validate Workbook 校验。'],['5','校验通过后运行 Legion > Balance > Import Workbook To SO。选择此xlsx，生成SO和预制体。'],['6','从Bootstrap进入关卡验证；原有SO编号不变，引用与meta保留。数值不是对旧表的增量，而是最终基础值。'],['7','当前表覆盖SO字段。爆炸10倍、精英时点、普通/稀有/传奇概率等仍在代码里；本表不会假装这些已可编辑。'],['单位','interval是攻击间隔，数值越大攻击越慢。蚀甲兽使用远程弹丸，射程可按短射程设计；interval越大攻速越低。'],['体型','visualScale控制体型与脚底碰撞，1是普通体型；美术预览的大小不代表最终数值。'],['重甲','heavy为TRUE；mechanical为FALSE是生物。酸液只表现为弹丸，无额外毒伤或减甲机制。'],['星级','star=0是初始0星；1～4为后续星级索引，沿用当前项目逻辑。'],['导入范围','导表不改场景、不改存档、不开始战斗。草稿不会进入图鉴、不会刷出、不会生成单位SO。'],['来源','基于当前SO反向导出，原始快照文件 current-so-snapshot.json 保留作核对。']];
const readme=table('使用说明',[['item','项目'],['instruction','说明']],guide.slice(1),{widths:{item:18,instruction:128}});readme.tabColor='#25364A';readme.getRange('B3:B15').format.wrapText=true;readme.getRange('A3:B15').format.rowHeight=46;
if(draft)table('蚀甲兽设计',[['item','项目'],['description','设计说明']],[['名称','蚀甲兽 / E06 / SiegeBeast'],['定位','慢节奏重甲远程生物，靠耐久和甲值逼近，不依赖高射程或高攻速。'],['外形','低饱和灰蓝甲壳、宽背低伏、多足、短促酸液喷口，简洁清晰。'],['行为','接近最近友军；进入射程停步，攻击冷却由表中interval驱动；不后撤。'],['完成范围','站场图片、独立美术预览预制体、远程行为、弹丸表现、导表接入已准备。'],['待你完成','单位页E06所有数值、导入状态；波次页E06权重。当前没有E06单位SO。']],{widths:{item:20,description:110}});
wb.recalculate();
console.log((await wb.inspect({kind:'table',range:'单位!A13:L16',include:'values,formulas',tableMaxRows:4,tableMaxCols:12,maxChars:2500})).ndjson);
console.log((await wb.inspect({kind:'match',searchTerm:'#REF!|#DIV/0!|#VALUE!|#NAME\\?|#NUM!',options:{useRegex:true,maxResults:20},maxChars:1500})).ndjson);
for(const s of sheets){const lastRow=Math.min(s.getUsedRange().values.length,8);const png=await wb.render({sheetName:s.name,range:`A1:${s.name==='单位'?'L':s.name==='卡牌效果'?'G':s.name==='关卡'?'F':s.name==='波次'?col(waveFields.length-1):s.name==='卡牌'?'H':s.name==='元数据'?'B':s.name==='使用说明'||s.name==='蚀甲兽设计'?'B':'D'}${lastRow}`,scale:1,format:'png'});await fs.writeFile(path.join(previews,s.name+'.png'),new Uint8Array(await png.arrayBuffer()));}
const draftPreview=await wb.render({sheetName:'单位',range:'A12:T16',scale:1,format:'png'});await fs.writeFile(path.join(previews,'E06草稿.png'),new Uint8Array(await draftPreview.arrayBuffer()));
await (await SpreadsheetFile.exportXlsx(wb)).save(path.join(out,'军团数值平衡表.xlsx'));
console.log(JSON.stringify({output:path.join(out,'军团数值平衡表.xlsx'),units:unitRows.length,draft,sheets:sheets.length}));
