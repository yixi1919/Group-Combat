from pathlib import Path
p=Path(__file__).with_name('build.mjs')
s=p.read_text(encoding='utf-8-sig')
s=s.replace("new URL('.',import.meta.url).pathname.replace(/^\\/([A-Za-z]:)/,'$1')", "fileURLToPath(new URL('.',import.meta.url))")
s=s.replace("SUMPRODUCT(C${r}:F${r},'兵种'!N9:N12)","C${r}*'兵种'!N9+D${r}*'兵种'!N10+E${r}*'兵种'!N11+F${r}*'兵种'!N12")
s=s.replace("SUMPRODUCT(E${r}:H${r},'兵种'!I5:I8)","E${r}*'兵种'!I5+F${r}*'兵种'!I6+G${r}*'兵种'!I7+H${r}*'兵种'!I8")
s=s.replace("SUMPRODUCT(O${r}:R${r},'兵种'!J5:J8)","O${r}*'兵种'!J5+P${r}*'兵种'!J6+Q${r}*'兵种'!J7+R${r}*'兵种'!J8")
p.write_text(s,encoding='utf-8')
