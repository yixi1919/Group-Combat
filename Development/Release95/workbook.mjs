import fs from 'node:fs/promises';
import {FileBlob,SpreadsheetFile} from '@oai/artifact-tool';
const path='Development/Balance/军团数值平衡表.xlsx';
if(process.argv[2]==='economy'){
 const live=await SpreadsheetFile.importXlsx(await FileBlob.load(path));const sheet=live.worksheets.getItem('关卡');const data=sheet.getRange('A3:M82').values;
 for(let i=0;i<80;i++){data[i][4]=i<2?100+7*i:140+10*i;data[i][11]=data[i][11].replace(/^建议主力Lv\.\d+；/,`建议主力Lv.${1+Math.ceil(Math.floor(Math.max(0,i-1)*174/78)/6)}、防具Lv.${Math.floor(i*.8)}；`);}
 sheet.getRange('A3:M82').values=data;await live.recalculate();await(await SpreadsheetFile.exportXlsx(live)).save(path);
 await fs.writeFile('Development/Release95/final-economy-preview.png',new Uint8Array(await(await live.render({sheetName:'关卡',range:'A1:H10',scale:1,format:'png'})).arrayBuffer()));
 const targets=JSON.parse(await fs.readFile('Development/Release95/campaign-targets.json','utf8'));targets.targets.forEach((r,i)=>{r.coins=data[i][4];r.armorLevel=Math.floor(i*.8);r.technologyLevel=Math.min(9,Math.floor(i/8));r.initialBonus=Math.min(4,Math.floor(i/16));});await fs.writeFile('Development/Release95/campaign-targets.json',JSON.stringify(targets,null,2));process.exit(0);
}
const original='Development/Release95/Before/balance.xlsx';
const exists=async p=>{try{await fs.access(p);return true;}catch{return false;}};
const wb=await SpreadsheetFile.importXlsx(await FileBlob.load(await exists(original)?original:path));
console.log((await wb.inspect({kind:'sheet',include:'id,name',maxChars:1800})).ndjson);
console.log(JSON.stringify(wb.worksheets.getItem('关卡').getRange('A3:L5').values));
if(process.argv[2]!=='edit')process.exit(0);
await fs.mkdir('Development/Release95/Before',{recursive:true});
if(!await exists(original))await fs.copyFile(path,original);
await fs.writeFile('Development/Release95/balance-before.png',new Uint8Array(await (await wb.render({sheetName:'关卡',range:'A1:H9',scale:1,format:'png'})).arrayBuffer()));
const units=wb.worksheets.getItem('单位'),rows=units.getRange('A3:X21').values;
const snapshot=JSON.parse(await fs.readFile('Development/Release95/current-assets.json','utf8'));
const kinds=['Shield','Rifle','ArmorBreaker','Grenadier','Medic','Engineer','Crawler','IronShell','Stinger','Bomber','Drone','Hive','Warlord','SiegeBeast','Blade','SoftLarva','ShellWorker','Lantern','SporeMushroom'];
const fields=units.getRange('A1:X1').values[0];
for(const row of rows){const u=snapshot.units.find(x=>x.id===row[1]);if(!u)throw new Error('Source asset missing');for(let j=0;j<fields.length;j++){let key=fields[j];if(key==='status')continue;let v=key==='name'?u.displayName:key==='kind'?kinds[u.kind]:key==='damageType'?['None','Kinetic','Piercing','Explosive'][u.damageType]:key==='xp'?(u.experience??0):key==='spawnTime'?(u.spawnTime??0):u[key];if(v!==undefined)row[j]=v;}}
units.getRange('A3:X21').values=rows;
const bomber=rows.find(r=>r[1]==='E04');bomber[8]=8;bomber[22]='接触/蓄力自爆造成攻击力10倍的爆炸伤害；基础攻击8，优先射杀或走位避开，升级生命与护甲可提高容错。';units.getRange('A3:X21').values=rows;
const cards=wb.worksheets.getItem('卡牌'),effects=wb.worksheets.getItem('卡牌效果');
const cardRows=snapshot.cards.map(c=>[c.id,c.displayName,['Recruit','Upgrade','Command','Legendary'][c.category],!!c.rare,c.weight,c.maxStacks,c.requiredUnit??'',c.requiredCount,c.description]);
cards.getRange('A3:I100').clear({applyTo:'contents'});cards.getRange(`A3:I${cardRows.length+2}`).values=cardRows;
const effectRows=snapshot.cards.flatMap(c=>c.effects.map(e=>[c.id,e.effectId,e.targetTag,['Add','Multiply','Instant','Spawn','Status'][e.operation],e.value,e.duration,e.maxStacks,e.multiplierGroup,e.undoRule,e.visibleText??'']));
effects.getRange('A3:J200').clear({applyTo:'contents'});effects.getRange(`A3:J${effectRows.length+2}`).values=effectRows;
const pairs=[['E02','锈甲卫虫','E03','锈针射手'],['E03','巷道猎手','E05','巡街护盾蜂'],['E04','瘴气爆虫','E01','沼行兽'],['E02','堡垒甲虫','E06','攻城蚀甲兽'],['E06','矿脉蚀甲兽','E02','晶壳卫虫'],['E03','霜针猎手','E01','雪原疾行兽'],['E04','熔核爆虫','E06','熔甲巨兽'],['E05','巢卫护盾蜂','E01','巢群疾行兽'],['E02','终焉重甲卫','E03','终焉穿刺者']];
const variants=[];
for(let chapter=2;chapter<=10;chapter++)for(let j=0;j<2;j++){
 const pair=pairs[chapter-2],base=rows.find(r=>r[1]===pair[j*2]);if(!base)throw new Error('Missing base');
 const row=[...base],id='E'+(11+(chapter-2)*2+j);row[1]=id;row[2]=pair[j*2+1];
 // Each variant has a readable tradeoff; compensate its spawn-budget cost.
 if(j===0){row[7]=Number(row[7])*1.25;row[11]=Number(row[11])*.85;row[19]=Number(row[19])*1.1;}
 else{row[7]=Number(row[7])*.8;row[11]=Number(row[11])*1.15;row[9]=Number(row[9])*.9;}
 row[16]=Math.max(1,Math.round(Number(row[16])*(j===0?1.2:1.05)));row[17]=Number(row[17])*(j===0?1.2:1.05);
 row[22]=`第${chapter}章变种；${j===0?'生命+25%、移速-15%，体型略大':'生命-20%、移速+15%、攻击间隔-10%'}。沿用${base[2]}行为，章节配色区分。`;
 variants.push({id,chapter,base:base[1],name:row[2]});
 const n=22+variants.length-1;units.getRange(`A${n}:X${n}`).copyFrom(units.getRange('A21:X21'),'all');units.getRange(`A${n}:X${n}`).values=[row];
}
const waves=wb.worksheets.getItem('波次');
waves.getRange('O1:AF2').values=[variants.map(v=>v.id),variants.map(v=>v.name+'权重')];
waves.getRange('O3:AF22').values=Array.from({length:20},()=>Array(18).fill(0));
const stages=wb.worksheets.getItem('关卡'),data=stages.getRange('A3:L82').values;
const targets=[];
for(let i=0;i<80;i++){
 const r=data[i],level=1+Math.ceil(Math.floor(Math.max(0,i-1)*174/78)/6);r[4]=i<2?100+7*i:140+10*i;
 if(i>=2){const t=(i-2)/77;r[3]=+(1+.005*(i-2)).toFixed(5);r[6]=+(.65+1.7*t).toFixed(5);r[7]=+(.45+.55*t).toFixed(5);r[8]=+(.45+1.75*t).toFixed(5);r[9]=+(.75+.2*t).toFixed(5);}
 r[11]=`建议主力Lv.${level}；${i<8?'荒原混编':pairs[Math.floor(i/8)-1][1]+' / '+pairs[Math.floor(i/8)-1][3]}；${i%8===7?'章节决战':i%8===3?'精英压力':'稳步推进'}。金币可重复刷取，签到加速养成。`;
 targets.push({stage:i+1,recommendedLevel:level,coins:r[4],health:r[3]*r[6],damage:Math.sqrt(r[3])*r[7],budget:r[3]*r[9]});
}
stages.getRange('A3:L82').values=data;stages.getRange('M1:M82').copyFrom(stages.getRange('K1:K82'),'all');stages.getRange('M1:M2').values=[['enemyStrength'],['敌军额外强度']];stages.getRange('M3:M82').values=Array.from({length:80},()=>[1]);
stages.getRange('M1:M82').format.columnWidth=18;
const growth=wb.worksheets.getItem('单位升级');growth.getRange('B3:B62').values=Array.from({length:60},(_,i)=>[i===59?0:Math.round(240+16*i+.2*i*i)]);
wb.worksheets.getItem('元数据').getRange('B4').values=[['0.9.95']];
await wb.recalculate();await (await SpreadsheetFile.exportXlsx(wb)).save(path);
await fs.writeFile('Development/Release95/balance-after.png',new Uint8Array(await (await wb.render({sheetName:'关卡',range:'A1:H9',scale:1,format:'png'})).arrayBuffer()));
await fs.writeFile('Development/Release95/campaign-targets.json',JSON.stringify({variants,targets},null,2));
for(let chapter=1;chapter<=10;chapter++){
 const file=`Assets/Resources/SpawnChapters/Chapter${String(chapter).padStart(2,'0')}.xlsx`;
 const saved=`Development/Release95/Before/Chapter${chapter}.xlsx`;if(!await exists(saved))await fs.copyFile(file,saved);
 const b=await SpreadsheetFile.importXlsx(await FileBlob.load(saved));const added=variants.filter(x=>x.chapter===chapter);
 for(let s=0;s<8;s++){
  const sh=b.worksheets.getItem(`关卡${String(s+1).padStart(2,'0')}`);
  if(chapter===1){
   if(s<2)continue;
   const values=sh.getRange('D5:M24').values;
   for(const r of values){r[0]=8;r[1]=s>=4?.3+(s-4)*.1:0;r[2]=2+.1*(s-2);r[3]=s>=3?.15*(s-2):0;r[4]=s>=4?.15*(s-3):0;r[5]=0;r[7]=12+(s-2);r[6]=100-r.reduce((sum,x,i)=>i===6?sum:sum+Number(x),0);}
   sh.getRange('D5:M24').values=values;
   sh.getRange('N5:P24').values=Array.from({length:20},()=>[85-(s-2),15+(s-2),32+(s-2)]);
   continue;
  }
  const ids=['E01','E02','E03','E04','E05','E06','E07','E08',...added.map(v=>v.id)];
  const eliteIds=added.map(v=>v.base==='E04'?'E08':v.id);
  const extra=['horde_E07','horde_E08','horde_count',...eliteIds.map(id=>'elite_'+id),'summon_E07','summon_E08','lantern_limit','mushroom_limit'];
  sh.getRange('D3:V4').values=[[...ids,...extra],[...ids.map(id=>variants.find(v=>v.id===id)?.name??rows.find(r=>r[1]===id)?.[2]??id),...extra]];
  const values=[];
  for(let wave=0;wave<20;wave++){
   const p=(chapter-2)/8,v=.4+wave*.045+s*.035+p*.5;
   const r=[2+.6*p,.4+.1*p,1+.4*p,.15+.3*p,.2+.3*p,chapter>=5?.3+.1*p:.05,0,15+2*p,v,v];
   r[6]=100-r.reduce((a,x)=>a+x,0);
   values.push([...r,80,20,37+chapter-2,60,40,85,15,0,0].map(x=>+x.toFixed(4)));
  }
  sh.getRange('D5:V24').values=values;sh.getRange('J3:V24').format.columnWidth=16;
 }
 await b.recalculate();await (await SpreadsheetFile.exportXlsx(b)).save(file);console.log('Updated chapter '+chapter);
}
