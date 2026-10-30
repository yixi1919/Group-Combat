using UnityEngine;
namespace Legion
{
    // Ground footprints authored in the original, untrimmed PNG coordinates (origin bottom left).
    // Transparent padding and the tall upper face are never treated as an impassable rectangle.
    public sealed class LegionObstacle
    {
        public const float Clearance=.12f;
        public readonly Vector2[] Points;
        public readonly Rect Bounds;
        public readonly Vector2 VisualCenter,VisualSize;
        [System.Serializable]private sealed class PathData{public float[] xy;}
        [System.Serializable]private sealed class ChapterData{public float aspect,minx,miny,maxx,maxy;public PathData[] paths;}
        [System.Serializable]private sealed class GeometryData{public ChapterData[] chapters;}
        private static GeometryData geometry;
        public readonly Vector2[][] Paths;
        public LegionObstacle(int chapter,Vector2 center,float width)
        {
            if(geometry==null)geometry=JsonUtility.FromJson<GeometryData>(Resources.Load<TextAsset>("ObstacleFootprints/Geometry").text);
            var source=geometry.chapters[chapter];var min=new Vector2(source.minx,source.miny);var max=new Vector2(source.maxx,source.maxy);
            var origin=(min+max)*.5f;VisualSize=new Vector2(width/(max.x-min.x),width/(max.x-min.x)/source.aspect);
            VisualCenter=center+Vector2.Scale(Vector2.one*.5f-origin,VisualSize);Paths=new Vector2[source.paths.Length][];
            for(int j=0;j<Paths.Length;j++){var xy=source.paths[j].xy;Paths[j]=new Vector2[xy.Length/2];for(int i=0;i<Paths[j].Length;i++)Paths[j][i]=center+Vector2.Scale(new Vector2(xy[i*2],xy[i*2+1])-origin,VisualSize);}
            Points=Paths[0];Bounds=new Rect(center-Vector2.Scale(max-min,VisualSize)*.5f,Vector2.Scale(max-min,VisualSize));
        }
        public static LegionObstacle[] Create(int stage)
        {
            int chapter=LegionBiome.ChapterForStage(stage);
            return stage==1?new[]{new LegionObstacle(chapter,new Vector2(-10,0),8),new LegionObstacle(chapter,new Vector2(10,0),8)}:
                new[]{new LegionObstacle(chapter,new Vector2(-10.5f,9.5f),3),new LegionObstacle(chapter,new Vector2(11,-8.5f),4),new LegionObstacle(chapter,new Vector2(-13,-15),4)};
        }
        public bool Contains(Vector2 p)
        {
            bool inside=false;if(!Bounds.Contains(p))return false;foreach(var path in Paths)for(int i=0,j=path.Length-1;i<path.Length;j=i++)
            {var a=path[i];var b=path[j];if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;}
            return inside;
        }
        private static Vector2 Closest(Vector2 p,Vector2 a,Vector2 b)=>(b-a).sqrMagnitude<.000001f?a:a+(b-a)*Mathf.Clamp01(Vector2.Dot(p-a,b-a)/(b-a).sqrMagnitude);
        public Vector2 Resolve(Vector2 p)
        {
            if(p.x<Bounds.xMin-Clearance||p.x>Bounds.xMax+Clearance||p.y<Bounds.yMin-Clearance||p.y>Bounds.yMax+Clearance)return p;
            bool inside=Contains(p);float best=float.PositiveInfinity;Vector2 nearest=p,normal=Vector2.up;
            foreach(var path in Paths)for(int i=0;i<path.Length;i++)
            {
                var a=path[i];var b=path[(i+1)%path.Length];var q=Closest(p,a,b);float distance=(p-q).sqrMagnitude;
                if(distance<best){best=distance;nearest=q;normal=new Vector2(b.y-a.y,a.x-b.x).normalized;}
            }
            if(!inside&&best>=Clearance*Clearance)return p;
            // Bases use counterclockwise winding; the right-hand edge normal points outwards.
            var direction=best>.000001f?(inside?nearest-p:p-nearest).normalized:normal;
            var result=nearest+direction*(Clearance+.002f);if(Clear(result))return result;
            // At narrow notches the closest edge can push into the opposite edge. Choose a free edge instead.
            float candidateDistance=float.PositiveInfinity;
            foreach(var path in Paths)for(int i=0;i<path.Length;i++)
            {
                var a=path[i];var b=path[(i+1)%path.Length];var q=Closest(p,a,b);var outward=new Vector2(b.y-a.y,a.x-b.x).normalized;
                var candidate=q+outward*(Clearance+.002f);float distance=(candidate-p).sqrMagnitude;
                if(distance<candidateDistance&&Clear(candidate)){candidateDistance=distance;result=candidate;}
            }
            return result;
        }
        private bool Clear(Vector2 p)
        {
            if(Contains(p))return false;
            foreach(var path in Paths)for(int i=0;i<path.Length;i++)if((p-Closest(p,path[i],path[(i+1)%path.Length])).sqrMagnitude<Clearance*Clearance)return false;
            return true;
        }
        private static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        public bool BlocksSegment(Vector2 from,Vector2 to)
        {
            if(Contains(from)||Contains(to))return true;
            foreach(var path in Paths)for(int i=0;i<path.Length;i++)
            {
                var a=path[i];var b=path[(i+1)%path.Length];var delta=to-from;float d=Cross(delta,b-a);
                if(Mathf.Abs(d)>.000001f){float t=Cross(a-from,b-a)/d,u=Cross(a-from,delta)/d;if(t>=0&&t<=1&&u>=0&&u<=1)return true;}
                float distance=Mathf.Min((from-Closest(from,a,b)).sqrMagnitude,(to-Closest(to,a,b)).sqrMagnitude,(a-Closest(a,from,to)).sqrMagnitude,(b-Closest(b,from,to)).sqrMagnitude);
                if(distance<Clearance*Clearance)return true;
            }
            return false;
        }
    }
}


