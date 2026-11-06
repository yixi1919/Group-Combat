import {FileBlob,SpreadsheetFile} from '@oai/artifact-tool';
const p='Development/Balance/军团数值平衡表.xlsx';const w=await SpreadsheetFile.importXlsx(await FileBlob.load(p));const s=w.worksheets.getItemAt(0);const v=s.getRange('A1:X100').values;for(let i=0;i<v.length;i++){if(['B01','B02'].includes(v[i][1]))s.getRange(`T${i+1}`).values=[[1.4]];if(v[i][1]==='E08')s.getRange(`L${i+1}`).values=[[1.26]];}await(await SpreadsheetFile.exportXlsx(w)).save("Development/Balance/军团数值平衡表-85更新.xlsx");console.log('Boss scales and E08 speed saved');

