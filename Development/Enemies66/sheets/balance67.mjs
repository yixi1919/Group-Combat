import fs from 'node:fs/promises';
import {FileBlob,SpreadsheetFile} from '@oai/artifact-tool';
const path='Development/Balance/军团数值平衡表.xlsx';
const w=await SpreadsheetFile.importXlsx(await FileBlob.load(path));
const stages=w.worksheets.getItem('关卡');stages.getRange('K3:K4').values=[[1]];
const units=w.worksheets.getItem('单位');units.getRange('X1:X2').values=[['spawnCount'],['每次选中生成数量']];units.getRange('X3:X21').values=[[1]];units.getRange('X18').values=[[2]];
units.getRange('X:X').format.columnWidth=22;units.getRange('X1:X2').format={fill:'#DCE8F5',font:{bold:true,color:'#17365D'},wrapText:true};
console.log((await w.inspect({kind:'region',sheetId:'关卡',range:'A1:L4',maxChars:900})).ndjson);
await(await SpreadsheetFile.exportXlsx(w)).save(path);await fs.copyFile(path,'Assets/军团数值平衡表.xlsx');
const p=await w.render({sheetName:'单位',range:'R17:X21',format:'png',scale:1});await fs.writeFile('Development/Balance67/workbook.png',new Uint8Array(await p.arrayBuffer()));

