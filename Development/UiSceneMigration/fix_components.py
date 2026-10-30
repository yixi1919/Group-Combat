from pathlib import Path
import re
for p in Path('Assets/Script/Runtime/Legion').glob('*.cs'):
 s=p.read_text(encoding='utf8');s=re.sub(r'(ui\.Box\([^;]*?\))\.UiSceneComponent.Get<Image>\(gameObject\)',r'UiSceneComponent.Get<Image>(\1.gameObject)',s);s=s.replace('content.UiSceneComponent.Get<Image>(parent.gameObject)','UiSceneComponent.Get<Image>(content.parent.gameObject)');p.write_text(s,encoding='utf8')
