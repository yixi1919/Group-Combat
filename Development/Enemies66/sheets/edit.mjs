import fs from 'node:fs/promises';
import {FileBlob,SpreadsheetFile} from '@oai/artifact-tool';
const root=process.cwd();
const book=await SpreadsheetFile.importXlsx(await FileBlob.load(root+'/Development/Balance/军团数值平衡表.xlsx'));
console.log((await book.inspect({kind:'sheet',include:'id,name',maxChars:1500})).ndjson);
const names=['软壳幼虫','硬壳工虫','远射灯囊虫','孢雾菇'];
const kinds=['SoftLarva','ShellWorker','Lantern','SporeMushroom'];
const hp=[8,26,90,65],atk=[4,7,.6,.03],interval=[1.8,1.6,6.5,8],range=[.45,.55,12,8.5],speed=[1.6,1.8,1,.9],armor=[0,8,0,0],threat=[1,2,4,4],scale=[.45,.6,.85,.75];
const descriptions=['小型近战杂兵；低生命、慢速，成群出现，同一目标最多4只同时撕咬。','轻甲近战工虫；比幼虫耐打，第一章后半段怪潮逐渐增多。','超远射程；蓄力1秒后发射慢速闪烁直线弹，命中首个单位造成其最大生命60%的伤害，不追踪，贴近4米内停止开火。','先预警1.6秒，再产生持续4.5秒的椭圆毒雾；每秒造成最大生命3%的伤害，离开即停，同类不叠加，击杀施法者可清除。'];
const units=book.worksheets.getItem('单位');
units.getRange('A18:W21').copyFrom(units.getRange('A14:W17'),'all');
units.getRange('A18:W21').values=names.map((n,i)=>['生效','E'+(i+7).toString().padStart(2,'0'),n,kinds[i],false,false,'Kinetic',hp[i],atk[i],interval[i],range[i],speed[i],armor[i],0,1,0,threat[i],threat[i],0,scale[i],'Legion/Units/E'+(i+7).toString().padStart(2,'0')+'_'+kinds[i],'Art/Enemies66/creatures',descriptions[i]]);
const wave=book.worksheets.getItem('波次');wave.getRange('K1:N2').values=[['E07','E08','E09','E10'],['幼虫权重','工虫权重','远射权重','孢雾权重']];wave.getRange('K3:N22').values=[[0]];
await (await SpreadsheetFile.exportXlsx(book)).save(root+'/Development/Balance/军团数值平衡表.xlsx');
const chapter=await SpreadsheetFile.importXlsx(await FileBlob.load(root+'/Assets/Resources/SpawnChapters/Chapter01.xlsx'));
const weights=[[92,0,0,0,8,0,0,0,0],[90,0,0,0,10,0,0,0,0],[76,12,2,0,8,0,2,0,0],[69,18,3,1,6,1,2,0,0],[63,23,3,2,5,1,2,1,0],[57,28,4,2,5,1,2,1,0],[53,30,4,3,5,1,2,1,1],[49,31,4,3,6,2,3,1,1]];
const extra=['E07','E08','E09','E10','horde_E07','horde_E08','horde_count','elite_E08','elite_E01','elite_E02','summon_E07','summon_E08','lantern_limit','mushroom_limit'];
for(let i=0;i<8;i++){
 const s=chapter.worksheets.getItem('关卡'+(i+1).toString().padStart(2,'0'));
 s.getRange('J3:W4').values=[extra,['软壳幼虫','硬壳工虫','远射灯囊虫','孢雾菇','怪潮幼虫','怪潮工虫','怪潮数量','精英工虫','精英爬行虫','精英铁壳兵','召唤幼虫','召唤工虫','远射在场上限','孢雾在场上限']];
 const rows=[];for(let j=0;j<20;j++){
  const t=j*30,w=[...weights[i]];
  if(i===0&&t<60){w.fill(0);w[0]=100;}
  if(t<(i===2?180:120)||i<2){w[0]+=w[2];w[2]=0;}
  if(t<(i===3?240:180)||i<3){w[0]+=w[3];w[3]=0;}
  if(t>=540){w[0]+=w[2]+w[3]+w[7];w[2]=w[3]=w[7]=0;}
  const a=i<2?100:i<5?85:70;
  rows.push([w[4],w[5],w[6],w[7],w[8],0,w[0],w[1],w[2],w[3],a,100-a,i<2?24:i<5?32:40,i<2?0:i===2?80:60,i<2?100:i===2?20:20,i<3?0:20,i<2?100:85,i<2?0:15,w[2]>0?(i<4?1:2):0,w[3]>0?(i<4?1:2):0]);
 }s.getRange('D5:W24').values=rows;
}
console.log((await chapter.inspect({kind:'region',sheetId:'关卡03',range:'A3:W7',maxChars:1800,tableMaxRows:5,tableMaxCols:23})).ndjson);
try{const p=await chapter.render({sheetName:'关卡03',range:'A3:M10',scale:1,format:'png'});await fs.writeFile(root+'/Development/Enemies66/sheets/preview.png',new Uint8Array(await p.arrayBuffer()));}catch(e){console.log('Preview:',e.message);}
await (await SpreadsheetFile.exportXlsx(chapter)).save(root+'/Assets/Resources/SpawnChapters/Chapter01.xlsx');
await fs.copyFile(root+'/Development/Balance/军团数值平衡表.xlsx',root+'/Assets/军团数值平衡表.xlsx');
console.log('Saved both canonical workbooks.');
