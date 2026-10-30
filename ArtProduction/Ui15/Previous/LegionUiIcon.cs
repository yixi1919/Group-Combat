using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    // Native vector icon family: consistent strokes, no icon texture memory or font dependencies.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LegionUiIcon:MaskableGraphic
    {
        public enum Kind { Task,Expedition,Research,Supply,Unit,Enhancement,Command,Attack,Defense,Population,Slots,Codex,Coins,Diamond,Stamina,Heal,Target,Blast,Frost,Fusion,Flag,Repair,Skull,Chain,Rage,Scope,Pulse,Core }
        public Kind kind;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;float scale=Mathf.Min(r.width,r.height);Vector2 center=r.center;
            switch(kind)
            {
                case Kind.Task:Frame(vh,center,scale,.25f,.34f);Line(vh,center,scale,-.13f,-.02f,-.02f,-.13f);Line(vh,center,scale,-.02f,-.13f,.17f,.13f);break;
                case Kind.Expedition:Line(vh,center,scale,-.28f,-.28f,.26f,.30f);Line(vh,center,scale,.26f,.30f,.08f,.25f);Line(vh,center,scale,.26f,.30f,.21f,.11f);Line(vh,center,scale,-.17f,.08f,.12f,-.20f);Line(vh,center,scale,-.26f,-.13f,-.12f,-.27f);break;
                case Kind.Research:case Kind.Enhancement:Line(vh,center,scale,-.14f,.34f,.14f,.34f);Line(vh,center,scale,-.08f,.34f,-.08f,.10f);Line(vh,center,scale,.08f,.34f,.08f,.10f);Line(vh,center,scale,-.08f,.10f,-.30f,-.30f);Line(vh,center,scale,.08f,.10f,.30f,-.30f);Line(vh,center,scale,-.30f,-.30f,.30f,-.30f);Line(vh,center,scale,-.19f,-.12f,.19f,-.12f);break;
                case Kind.Supply:case Kind.Slots:Frame(vh,center,scale,.32f,.29f);Line(vh,center,scale,-.32f,.10f,.32f,.10f);Line(vh,center,scale,0,.29f,0,-.29f);break;
                case Kind.Unit:case Kind.Population:Diamond(vh,center+Vector2.up*scale*.15f,scale*.2f);Line(vh,center,scale,-.28f,-.32f,-.21f,-.04f);Line(vh,center,scale,-.21f,-.04f,.21f,-.04f);Line(vh,center,scale,.21f,-.04f,.28f,-.32f);break;
                case Kind.Attack:Line(vh,center,scale,-.13f,-.32f,-.13f,.18f);Line(vh,center,scale,.13f,-.32f,.13f,.18f);Line(vh,center,scale,-.13f,.18f,0,.34f);Line(vh,center,scale,0,.34f,.13f,.18f);Line(vh,center,scale,-.13f,-.06f,.13f,-.06f);break;
                case Kind.Defense:Line(vh,center,scale,-.28f,.30f,.28f,.30f);Line(vh,center,scale,-.28f,.30f,-.25f,-.10f);Line(vh,center,scale,.28f,.30f,.25f,-.10f);Line(vh,center,scale,-.25f,-.10f,0,-.34f);Line(vh,center,scale,.25f,-.10f,0,-.34f);break;
                case Kind.Command:case Kind.Codex:Frame(vh,center,scale,.30f,.31f);Line(vh,center,scale,0,-.31f,0,.31f);Line(vh,center,scale,-.20f,.12f,-.07f,.12f);Line(vh,center,scale,.07f,.12f,.20f,.12f);break;
                case Kind.Diamond:Diamond(vh,center,scale*.36f);Line(vh,center,scale,-.36f,0,.36f,0);break;
                case Kind.Heal:Line(vh,center,scale,0,-.32f,0,.32f);Line(vh,center,scale,-.32f,0,.32f,0);break;
                case Kind.Target:Frame(vh,center,scale,.29f,.29f);Line(vh,center,scale,-.43f,0,.43f,0);Line(vh,center,scale,0,-.43f,0,.43f);Diamond(vh,center,scale*.11f);break;
                case Kind.Blast:for(int k=0;k<8;k++){float a=k*Mathf.PI/4;Vector2 d=new Vector2(Mathf.Cos(a),Mathf.Sin(a));Line(vh,center,scale,d.x*.23f,d.y*.23f,d.x*.42f,d.y*.42f);}Diamond(vh,center,scale*.18f);break;
                case Kind.Frost:for(int k=0;k<3;k++){float a=k*Mathf.PI/3;Vector2 d=new Vector2(Mathf.Cos(a),Mathf.Sin(a));Line(vh,center,scale,-d.x*.38f,-d.y*.38f,d.x*.38f,d.y*.38f);}break;
                case Kind.Fusion:Diamond(vh,center+Vector2.left*scale*.17f,scale*.22f);Diamond(vh,center+Vector2.right*scale*.17f,scale*.22f);break;
                case Kind.Flag:Line(vh,center,scale,-.24f,-.36f,-.24f,.35f);Line(vh,center,scale,-.24f,.35f,.32f,.30f);Line(vh,center,scale,.32f,.30f,.23f,.02f);Line(vh,center,scale,.23f,.02f,-.24f,.07f);break;
                case Kind.Repair:Line(vh,center,scale,-.3f,-.3f,.15f,.15f);Line(vh,center,scale,.15f,.15f,.08f,.36f);Line(vh,center,scale,.15f,.15f,.36f,.08f);Line(vh,center,scale,.08f,.36f,.23f,.36f);Line(vh,center,scale,.36f,.08f,.36f,.23f);break;
                case Kind.Skull:Frame(vh,center,scale,.27f,.29f);Line(vh,center,scale,-.17f,.08f,-.08f,.08f);Line(vh,center,scale,.08f,.08f,.17f,.08f);Line(vh,center,scale,-.14f,-.17f,.14f,-.17f);break;
                case Kind.Chain:Diamond(vh,center+Vector2.one*scale*.13f,scale*.22f);Diamond(vh,center-Vector2.one*scale*.13f,scale*.22f);break;
                case Kind.Rage:Line(vh,center,scale,-.30f,-.26f,0,.32f);Line(vh,center,scale,0,.32f,.30f,-.26f);Line(vh,center,scale,-.18f,-.22f,0,.10f);Line(vh,center,scale,0,.10f,.18f,-.22f);break;
                case Kind.Scope:Diamond(vh,center,scale*.33f);Line(vh,center,scale,-.4f,0,.4f,0);Line(vh,center,scale,0,-.4f,0,.4f);break;
                case Kind.Pulse:Line(vh,center,scale,-.4f,0,-.18f,0);Line(vh,center,scale,-.18f,0,-.07f,.28f);Line(vh,center,scale,-.07f,.28f,.07f,-.28f);Line(vh,center,scale,.07f,-.28f,.18f,0);Line(vh,center,scale,.18f,0,.4f,0);break;
                case Kind.Core:Frame(vh,center,scale,.3f,.3f);Diamond(vh,center,scale*.18f);break;
                case Kind.Stamina:Line(vh,center,scale,.12f,.35f,-.19f,-.03f);Line(vh,center,scale,-.19f,-.03f,.06f,-.03f);Line(vh,center,scale,.06f,-.03f,-.12f,-.35f);break;
                default:Diamond(vh,center,scale*.31f);Diamond(vh,center,scale*.16f);break;
            }
        }
        private void Frame(VertexHelper vh,Vector2 c,float s,float x,float y){Line(vh,c,s,-x,-y,x,-y);Line(vh,c,s,x,-y,x,y);Line(vh,c,s,x,y,-x,y);Line(vh,c,s,-x,y,-x,-y);}
        private void Diamond(VertexHelper vh,Vector2 c,float s){Line(vh,c,s,0,1,1,0);Line(vh,c,s,1,0,0,-1);Line(vh,c,s,0,-1,-1,0);Line(vh,c,s,-1,0,0,1);}
        private void Line(VertexHelper vh,Vector2 c,float s,float x0,float y0,float x1,float y1)
        {
            Vector2 a=c+new Vector2(x0,y0)*s,b=c+new Vector2(x1,y1)*s,n=new Vector2(-(b-a).y,(b-a).x).normalized*Mathf.Max(1.5f,Mathf.Min(rectTransform.rect.width,rectTransform.rect.height)*.035f);int start=vh.currentVertCount;
            vh.AddVert(a-n,color,Vector2.zero);vh.AddVert(a+n,color,Vector2.zero);vh.AddVert(b+n,color,Vector2.zero);vh.AddVert(b-n,color,Vector2.zero);vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
        }
    }
}
