from pathlib import Path
root=Path(__file__).resolve().parents[1]
p=root/'Assets/Script/Runtime/Legion/LegionUi.cs';s=p.read_text(encoding='utf-8-sig')
a=s.index('        private static Sprite panelShape;');b=s.index('        public LegionUi(',a);s=s[:a]+s[b:]
old='if(color.HasValue){var image=go.AddComponent<Image>();image.color=color.Value;if(color.Value==Panel){image.sprite=PanelShape;image.type=Image.Type.Sliced;Frame(r,new Color(.30f,.57f,.86f,.85f));var shadow=go.AddComponent<Shadow>();shadow.effectColor=new Color(.01f,.03f,.09f,.40f);shadow.effectDistance=new Vector2(0,-5);}}return r;'
assert old in s;s=s.replace(old,'if(color.HasValue){var image=go.AddComponent<Image>();LegionUiSkin.Box(image,name,w,h,color.Value);}return r;')
s=s.replace('t.overflowMode=TextOverflowModes.Ellipsis;return t;','t.overflowMode=TextOverflowModes.Ellipsis;LegionUiSkin.Outline(t);if(size>=34)t.fontStyle=FontStyles.Bold;return t;')
old='var r=Box(parent,label,x,y,w,h,Panel);bool primary=enabled&&(label.StartsWith("确认")||label.StartsWith("提交")||label.StartsWith("抽十次")||label=="领取");r.GetComponent<Image>().color=primary?Amber:new Color(.08f,.32f,.66f);Frame(r,primary?new Color(1f,.94f,.48f):new Color(.28f,.67f,1f));'
new='var r=Box(parent,label,x,y,w,h,Panel);bool primary=label.StartsWith("确认")||label.StartsWith("进入")||label.StartsWith("提交")||label.StartsWith("抽")||label.Contains("挑战")||label=="领取"||label=="继续战斗"||label=="全都要";bool rewarded=label.Contains("广告")||label.Contains("免费")||label.Contains("直接领取");LegionUiSkin.Apply(r.GetComponent<Image>(),!enabled?"ButtonDisabled":rewarded?"ButtonGreen":primary?"ButtonGold":"ButtonBlue");'
assert old in s;s=s.replace(old,new)
s=s.replace('enabled?(primary?new Color(.15f,.18f,.28f):TextInk):Muted','enabled?TextInk:Muted')
old='{var old=target.Find("RoundedFrame");if(old!=null){old.GetComponent<LegionUiFrame>().color=color;return;}var frame=Box(target,"RoundedFrame",0,0,1,1).gameObject.AddComponent<LegionUiFrame>();frame.color=color;frame.raycastTarget=false;}'
assert old in s;s=s.replace(old,'{var image=target.GetComponent<Image>();if(image==null)image=target.gameObject.AddComponent<Image>();LegionUiSkin.Apply(image,LegionUiSkin.RarityFrame(color));}')
s=s.replace('if(image!=null&&image.color.a>.75f)return image.color.grayscale>.5f;','if(image!=null&&image.color.a>.75f)return image.sprite==null&&image.color.grayscale>.5f;')
old='var r=Box(Root,"Navigation-"+label,.035f+index*.235f,.035f,.225f,.095f,new Color(.10f,.21f,.37f));r.GetComponent<Image>().sprite=PanelShape;r.GetComponent<Image>().type=Image.Type.Sliced;Frame(r,new Color(.24f,.45f,.69f));'
assert old in s;s=s.replace(old,'var r=Box(Root,"Navigation-"+label,.035f+index*.235f,.035f,.225f,.095f,Panel);LegionUiSkin.Apply(r.GetComponent<Image>(),"TabIdle");')
s=s.replace('Icon(r,icon,.34f,.43f,.32f,.46f,Muted);','Icon(r,icon,.18f,.35f,.64f,.62f,Muted);')
s=s.replace('Box(r,"SelectedRule",.16f,.965f,.68f,.022f,Accent);','')
s=s.replace('button.GetComponent<Image>().color=selected?new Color(.08f,.40f,.73f):new Color(.10f,.21f,.37f);','LegionUiSkin.Apply(button.GetComponent<Image>(),selected?"TabSelected":"TabIdle");')
s=s.replace('var color=selected?Accent:Muted;','var color=selected?Color.white:TextInk;')
p.write_text(s,encoding='utf-8')
p=root/'Assets/Script/Runtime/Legion/LegionUiAssets.cs';s=p.read_text(encoding='utf-8-sig').replace('Art/Ui15/','Art/Ui20/Icons/');p.write_text(s,encoding='utf-8')
p=root/'Assets/Script/Runtime/Legion/LegionUiFrame.cs';p.write_text('''using UnityEngine.UI;
namespace Legion
{
    // Compatibility type for older serialized references; the new theme uses imported sliced sprites.
    public sealed class LegionUiFrame:Image {}
}
''',encoding='utf-8')
