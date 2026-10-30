import fs from 'node:fs/promises';
import {FileBlob,SpreadsheetFile} from '@oai/artifact-tool';
const path='Assets/Resources/SpawnChapters/Chapter01.xlsx';
const w=await SpreadsheetFile.importXlsx(await FileBlob.load(path));
for(let i=1;i<=8;i++){
 const s=w.worksheets.getItem('关卡'+String(i).padStart(2,'0'));
 s.getRange('J:W').format.columnWidth=18;
 s.getRange('J3:W4').format={fill:'#DCE8F5',font:{name:'Microsoft YaHei',bold:true,color:'#17365D'},verticalAlignment:'center',wrapText:true};
 s.getRange('J5:W24').format={font:{name:'Microsoft YaHei',color:'#0066CC'},verticalAlignment:'center'};
 s.getRange('N3:S4').format.fill='#E4EED8';s.getRange('T3:W4').format.fill='#E8DFF1';
 s.getRange('J3:W24').format.borders={preset:'all',style:'thin',color:'#D9DDE3'};
}
const p=await w.render({sheetName:'关卡03',range:'J3:W10',scale:1,format:'png'});await fs.writeFile('Development/Enemies66/sheets/preview-pools.png',new Uint8Array(await p.arrayBuffer()));
await(await SpreadsheetFile.exportXlsx(w)).save(path);
const b=await SpreadsheetFile.importXlsx(await FileBlob.load('Development/Balance/军团数值平衡表.xlsx'));
b.worksheets.getItem('波次').getRange('K:N').format.columnWidth=18;
b.worksheets.getItem('波次').getRange('K1:N2').format={fill:'#DCE8F5',font:{name:'Microsoft YaHei',bold:true,color:'#17365D'}};
await(await SpreadsheetFile.exportXlsx(b)).save('Development/Balance/军团数值平衡表.xlsx');
await fs.copyFile('Development/Balance/军团数值平衡表.xlsx','Assets/军团数值平衡表.xlsx');
