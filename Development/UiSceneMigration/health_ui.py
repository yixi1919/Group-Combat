from pathlib import Path
p=Path('Assets/Script/Runtime/Legion/LegionUnitView.cs');s=p.read_text(encoding='utf8');a=s.index('            if(healthOutline==null)\n');b=s.index('            healthOutline.gameObject.SetActive',a);s=s[:a]+'            if(healthOutline==null)return;\n'+s[b:];p.write_text(s,encoding='utf8')
