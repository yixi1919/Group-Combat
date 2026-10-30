import fs from 'node:fs/promises';
import {FileBlob,SpreadsheetFile} from '@oai/artifact-tool';
const path='Development/Balance/军团数值平衡表.xlsx';const w=await SpreadsheetFile.importXlsx(await FileBlob.load(path));
w.worksheets.getItem('单位').getRange('H18').values=[[4]];
w.worksheets.getItem('卡牌').getRange('I27').values=[['圆内3名同兵种、同阶单位融合升1阶，最高3阶。优先选择距圆心最近的可融合组合；3阶需要9名初始单位，融合后只占1人口。']];
w.worksheets.getItem('卡牌效果').getRange('J29').values=w.worksheets.getItem('卡牌').getRange('I27').values;
await(await SpreadsheetFile.exportXlsx(w)).save(path);await fs.copyFile(path,'Assets/军团数值平衡表.xlsx');
