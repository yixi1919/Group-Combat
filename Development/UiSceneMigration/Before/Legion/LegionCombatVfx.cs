using UnityEngine;
namespace Legion
{
    /// <summary>Bounded reusable geometry effects; uses battle time, so pause freezes animations.</summary>
    public sealed class LegionCombatVfx:MonoBehaviour
    {
        public enum Kind { Clamp,Laser,Blast,Shards,Slash }
        private sealed class Item
        {public GameObject go;public Mesh mesh;public MeshRenderer renderer;public Kind kind;public Vector2 origin,end;public float start,duration,radius;public Color color;public int seed;}
        private readonly Item[] items=new Item[96];private int cursor;
        private readonly Vector3[] vertices=new Vector3[192];private readonly Color[] colors=new Color[192];private readonly int[] triangles=new int[192];private int count;
        public Material material;
        public void Emit(Kind kind,Vector2 origin,Vector2 end,float time,Color color,float radius=1,int seed=0)
        {
            int slot=-1;for(int j=0;j<items.Length;j++){int i=(cursor+j)%items.Length;if(items[i]==null||time>=items[i].start+items[i].duration){slot=i;break;}}
            if(slot<0)slot=cursor;cursor=(slot+1)%items.Length;var v=items[slot];
            if(v==null){v=new Item();items[slot]=v;v.go=new GameObject("CombatVfx"+slot,typeof(MeshFilter),typeof(MeshRenderer));v.go.transform.SetParent(transform,false);v.mesh=new Mesh();v.mesh.MarkDynamic();v.go.GetComponent<MeshFilter>().sharedMesh=v.mesh;v.renderer=v.go.GetComponent<MeshRenderer>();v.renderer.sharedMaterial=material;v.renderer.sortingOrder=27000;}
            v.kind=kind;v.origin=origin;v.end=end;v.start=time;v.duration=kind==Kind.Laser?.18f:kind==Kind.Shards?.55f:kind==Kind.Blast?.38f:.24f;v.color=color;v.radius=radius;v.seed=seed;v.go.SetActive(true);
        }
        private void Triangle(Vector2 a,Vector2 b,Vector2 c,Color color)
        {if(count+3>vertices.Length)return;vertices[count]=a;vertices[count+1]=b;vertices[count+2]=c;for(int j=0;j<3;j++){colors[count+j]=color;triangles[count+j]=count+j;}count+=3;}
        private void Strip(Vector2 a,Vector2 b,float width,Color color)
        {var n=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;Triangle(a-n,a+n,b+n,color);Triangle(a-n,b+n,b-n,color);}
        public void Present(float time)
        {
            foreach(var v in items)if(v!=null&&v.go.activeSelf)
            {
                float t=(time-v.start)/v.duration;if(t>=1){v.go.SetActive(false);continue;}count=0;var c=v.color;c.a*=1-t;Vector2 center=v.end+Vector2.up*.35f;
                if(v.kind==Kind.Laser){Strip(v.origin+Vector2.up*.4f,center,.13f*(1-t)+.015f,new Color(1,.08f,.06f,c.a));Strip(v.origin+Vector2.up*.4f,center,.035f,new Color(1,.85f,.78f,c.a));}
                else if(v.kind==Kind.Clamp||v.kind==Kind.Slash)
                {
                    // Two thick tapered crescents close over the victim, like the supplied jaws.
                    float spread=Mathf.Lerp(.20f,.015f,Mathf.Clamp01(t*2));
                    Vector2 forward=(v.end-v.origin).normalized;if(forward.sqrMagnitude<.01f)forward=Vector2.up;
                    Vector2 right=new Vector2(forward.y,-forward.x);float scale=v.kind==Kind.Clamp?.7f:1;
                    for(int side=-1;side<=1;side+=2)for(int j=0;j<7;j++)
                    {float a=Mathf.Lerp(-1.05f,1.05f,j/7f),b=Mathf.Lerp(-1.05f,1.05f,(j+1)/7f);var p=center+(right*side*(spread+Mathf.Cos(a)*.12f)+forward*Mathf.Sin(a)*.22f)*scale;var q=center+(right*side*(spread+Mathf.Cos(b)*.12f)+forward*Mathf.Sin(b)*.22f)*scale;Strip(p,q,(.02f+Mathf.Sin((j+.5f)/7*Mathf.PI)*.06f)*scale,c);}
                }
                else if(v.kind==Kind.Blast)
                {float radius=v.radius*(.25f+t*.75f);for(int j=0;j<20;j++){float a=j*Mathf.PI*.1f,b=(j+1)*Mathf.PI*.1f;Vector2 p=v.end+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,q=v.end+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius;Triangle(v.end,p,q,new Color(c.r,c.g,c.b,c.a*.13f));Strip(p,q,.06f*(1-t)+.02f,c);}}
                else
                {
                    Color.RGBToHSV(v.color,out float hue,out float saturation,out float brightness);c=Color.HSVToRGB(hue,Mathf.Min(1,saturation*1.4f),.95f);c.a=v.color.a*(1-t);
                for(int j=0;j<12;j++)
                {float a=j*2.399963f+v.seed*.73f;var dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));var p=v.origin+Vector2.up*.35f+dir*(.12f+t*(.5f+(j%3)*.15f))+Vector2.up*(Mathf.Sin(t*Mathf.PI)*.3f-t*t*.4f);var n=new Vector2(-dir.y,dir.x);float size=.065f*(1-t);Triangle(p+dir*size,p-dir*size+n*size,p-dir*size-n*size,c);}
                }
                v.mesh.Clear();v.mesh.SetVertices(vertices,0,count);v.mesh.SetColors(colors,0,count);v.mesh.SetTriangles(triangles,0,count,0);v.mesh.RecalculateBounds();
            }
        }
        public static Color BodyColor(UnitKind kind)=>kind==UnitKind.Crawler?new Color(.74f,.20f,.12f):kind==UnitKind.IronShell?new Color(.28f,.52f,.72f):kind==UnitKind.Stinger?new Color(.58f,.18f,.9f):kind==UnitKind.Bomber?new Color(.52f,.95f,.12f):kind==UnitKind.Drone?new Color(.18f,.55f,.95f):kind==UnitKind.SiegeBeast?new Color(.9f,.40f,.12f):new Color(.45f,.40f,.36f);
        private void OnDestroy(){foreach(var v in items)if(v!=null){if(Application.isPlaying)Destroy(v.mesh);else DestroyImmediate(v.mesh);}}
    }
}
