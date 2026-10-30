"""Artifact-tool is unavailable in this host's bundled node_modules; author with bundled openpyxl.
Generate the ten editable source workbooks, and read the saved files back for validation/previews.
"""
from pathlib import Path
import json,re
from openpyxl import Workbook,load_workbook
from openpyxl.styles import Font,PatternFill,Alignment
from openpyxl.worksheet.datavalidation import DataValidation
from openpyxl.formatting.rule import CellIsRule
from PIL import Image,ImageDraw,ImageFont
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Assets/Resources/SpawnChapters'
VERIFY=ROOT/'Development/Verification37'
THEMES=[[80,8,7,5,0,0],[52,24,10,6,3,5],[38,14,30,8,6,4],[36,14,12,26,8,4],[32,28,12,8,16,4],[30,22,12,8,8,20],[36,20,20,8,8,8],[28,18,12,28,6,8],[30,18,12,14,20,6],[24,20,18,14,12,12]]
CHAPTERS=re.findall(r'"([^"]+)"',re.search(r'ChapterNames=\{([^}]+)\}',(ROOT/'Assets/Script/Runtime/Legion/ProgressionRules.cs').read_text('utf-8-sig')).group(1))
FOCUSES=[0,1,2,3,4,5,-1,-1]
BUDGETS=[float(re.search(r'\n  budget: ([\d.]+)',(ROOT/f'Assets/Resources/Legion/Definitions/W{i:02}.asset').read_text('utf-8')).group(1)) for i in range(1,21)]
audit=[]
for chapter in range(10):
    wb=Workbook();wb.remove(wb.active)
    for stage in range(8):
        s=wb.create_sheet(f'关卡{stage+1:02}');s.sheet_view.showGridLines=False;s.sheet_properties.tabColor='245A81'
        s.merge_cells('A1:I1');s['A1']=f'第{chapter+1}章 · {CHAPTERS[chapter]} / 第{stage+1}关'
        s.merge_cells('A2:I2');s['A2']='相对权重，无需合计100；0=不生成，全0=暂停小怪。普通/群怪/精英/召唤共用；Boss事件独立。保存后切回Unity自动导入。'
        s.append(['start','end','budget','E01','E02','E03','E04','E05','E06'])
        s.append(['开始/秒','结束/秒','预算/30秒','爬行虫','铁壳兵','针刺虫','毒爆虫','护盾蜂','蚀甲兽'])
        for window in range(20):
            phase=window/19
            weights=[max(0,round(n*((1.22-.42*phase) if k==0 else (.65+.7*phase)))) for k,n in enumerate(THEMES[chapter])]
            if FOCUSES[stage]>=0:weights[FOCUSES[stage]]=round(weights[FOCUSES[stage]]*1.5+6)
            if stage==6:weights[2]+=8;weights[4]+=6
            if stage==7:weights[1]+=8;weights[3]+=7;weights[5]+=5
            if chapter==0:
                weights[5]=0;weights[4]=0 if window<4 else (8 if stage>=4 else 3)
                if stage==0:
                    if window<2:weights[2]=0
                    if window<4:weights[1]=0
                    if window<5:weights[3]=0
            if chapter==1 and window<4:weights[5]=0
            if chapter==0 and stage==5:weights[0]-=10;weights[1]+=10
            s.append([window*30,(window+1)*30,BUDGETS[window],*weights])
        for row in s.iter_rows():
            for cell in row:
                cell.font=Font(name='Arial',size=11,color='1766AD' if cell.row>=5 else '17365D')
                cell.alignment=Alignment(vertical='center',horizontal='right' if cell.row>=5 else 'center')
                if cell.row>=5:cell.fill=PatternFill('solid',fgColor='F0F4F8' if cell.column<=3 else 'FFF9E7');cell.number_format='0.00' if cell.column==3 else '0'
                elif cell.row in (3,4):cell.fill=PatternFill('solid',fgColor='DCE8F4');cell.font=Font(name='Arial',size=11,bold=True,color='17365D')
        s['A1'].font=Font(name='Arial',size=16,bold=True,color='FFFFFF');s['A1'].fill=PatternFill('solid',fgColor='17365D');s['A1'].alignment=Alignment(horizontal='left',vertical='center')
        s['A2'].font=Font(name='Arial',size=10,color='526479');s['A2'].alignment=Alignment(horizontal='left',vertical='center',wrap_text=True)
        for row in range(3,25):s.row_dimensions[row].height=25
        s.row_dimensions[1].height=32;s.row_dimensions[2].height=40
        for col in 'ABCDEFGHI':s.column_dimensions[col].width=13 if col!='C' else 16
        validation=DataValidation(type='decimal',operator='between',formula1=0,formula2=1000000,allow_blank=False);validation.errorTitle='数值无效';validation.error='请填写大于等于0的数值。0表示不生成。';validation.showErrorMessage=True;s.add_data_validation(validation);validation.add('A5:I24')
        s.conditional_formatting.add('D5:I24',CellIsRule(operator='equal',formula=['0'],font=Font(color='999999'),fill=PatternFill('solid',fgColor='E8EDF1')))
        s.freeze_panes='D5';s.print_options.horizontalCentered=True;s.print_area='A1:I24';s.sheet_properties.pageSetUpPr.fitToPage=True;s.page_setup.orientation='landscape';s.page_setup.paperSize=s.PAPERSIZE_A4;s.page_setup.fitToWidth=1;s.page_setup.fitToHeight=1
    file=OUT/f'Chapter{chapter+1:02}.xlsx';wb.save(file)
    check=load_workbook(file,data_only=False)
    for stage,s in enumerate(check):
        assert s.max_row==24 and s.max_column==9 and s.freeze_panes=='D5'
        rows=list(s.iter_rows(min_row=5,values_only=True));assert rows[0][0]==0 and rows[-1][1]==600
        assert all(isinstance(v,(int,float)) and v>=0 for r in rows for v in r)
        if chapter==0:assert all(r[8]==0 for r in rows)
        audit.append(dict(chapter=chapter+1,sheet=s.title,first=rows[0],last=rows[-1]))
    # Render every worksheet's changed view from the saved XLSX, two columns/four rows.
    image=Image.new('RGB',(2040,1740),'white');draw=ImageDraw.Draw(image)
    font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15);bold=ImageFont.truetype('C:/Windows/Fonts/msyhbd.ttc',18)
    for k,s in enumerate(check):
        x=20+(k%2)*1010;y=15+(k//2)*430
        draw.rectangle((x,y,x+990,y+38),fill='#17365D');draw.text((x+8,y+7),s['A1'].value,font=bold,fill='white')
        draw.text((x+8,y+46),'权重0=不生成，所有时间段均独立；蓝字为可编辑数值。',font=font,fill='#526479')
        for ri,row in enumerate([3,4,5,6,7,8,9,10]):
            yy=y+76+ri*38
            for ci in range(9):
                xx=x+ci*110;value=s.cell(row,ci+1).value
                color='#DCE8F4' if row<=4 else '#E8EDF1' if value==0 and ci>=3 else '#F0F4F8' if ci<3 else '#FFF9E7'
                draw.rectangle((xx,yy,xx+109,yy+37),fill=color)
                text=str(value) if ci!=2 or row<=4 else f'{value:.2f}'
                draw.text((xx+8,yy+8),text,font=font,fill='#17365D' if row<=4 else '#1766AD')
    image.save(VERIFY/f'chapter{chapter+1}-sheets.png')
    print(f'Chapter {chapter+1}: 8 sheets / 160 windows validated',flush=True)
(VERIFY/'workbook-audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),'utf-8')
