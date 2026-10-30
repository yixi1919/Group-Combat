using UnityEngine;
namespace Legion
{
    public sealed class LegionEffectView:MonoBehaviour,IPoolable
    {
        public SpriteRenderer sprite;public LineRenderer line;
        private readonly Vector3[] points=new Vector3[64];
        private MeshRenderer drop;private Mesh dropMesh;private Vector2 lastPoint;private int projectileId=-1;
        public void Projectile(ProjectileRuntime p)
        {
            bool rifle=p.sourceDefinition!=null&&p.sourceDefinition.kind==UnitKind.Rifle;
            if(rifle&&drop==null){var go=new GameObject("Teardrop",typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(transform,false);drop=go.GetComponent<MeshRenderer>();drop.sharedMaterial=line.sharedMaterial;drop.sortingOrder=24000;dropMesh=new Mesh();dropMesh.vertices=new[]{new Vector3(-.22f,0),new Vector3(.015f,.055f),new Vector3(.10f,.035f),new Vector3(.12f,0),new Vector3(.10f,-.035f),new Vector3(.015f,-.055f)};dropMesh.triangles=new[]{0,1,2,0,2,3,0,3,4,0,4,5};dropMesh.colors=new[]{Color.yellow,Color.yellow,Color.yellow,Color.white,Color.yellow,Color.yellow};go.GetComponent<MeshFilter>().sharedMesh=dropMesh;}
            if(drop!=null)drop.enabled=rifle;
            Vector2 direction=projectileId==p.id?p.position-lastPoint:p.destination-p.position;if(direction.sqrMagnitude<.00001f)direction=p.destination-p.position;
            if(drop!=null&&direction.sqrMagnitude>.00001f)drop.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
            if(drop!=null)drop.transform.localScale=Vector3.one*.5f;
            lastPoint=p.position;projectileId=p.id;line.enabled=false;sprite.enabled=!rifle;
            sprite.color=p.sourceDefinition!=null&&p.sourceDefinition.kind==UnitKind.SiegeBeast?new Color(.55f,.65f,.36f):p.kind==DamageKind.Piercing?new Color(.95f,.12f,.1f):new Color(.85f,.76f,.5f);transform.position=p.position;transform.localScale=rifle?Vector3.one:new Vector3(.10f,.10f,1);
        }
        public void Geometry(SkillGeometry geometry,Color color)
        {if(drop!=null)drop.enabled=false;sprite.enabled=false;line.enabled=true;transform.position=Vector3.zero;transform.localScale=Vector3.one;line.startColor=line.endColor=color;int count=geometry.Outline(points);line.positionCount=count;for(int i=0;i<count;i++)line.SetPosition(i,points[i]);}
        public void OnSpawned(){projectileId=-1;if(drop!=null)drop.enabled=false;line.enabled=sprite.enabled=false;}
        public void OnReleased(){if(drop!=null)drop.enabled=false;line.enabled=sprite.enabled=false;}
        private void OnDestroy(){if(dropMesh!=null){if(Application.isPlaying)Destroy(dropMesh);else DestroyImmediate(dropMesh);}}
    }
}
