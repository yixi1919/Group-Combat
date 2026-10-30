using UnityEngine;
namespace Legion
{
    /// <summary>Unbounded integer cells hashed into reusable buckets; collisions are filtered by cell coordinates.</summary>
    public sealed class SpatialHashGrid
    {
        private const int Buckets=2048;
        private readonly int[] heads=new int[Buckets],next,xs,ys;
        private readonly UnitRuntime[] units;
        public SpatialHashGrid(UnitRuntime[] entities){units=entities;next=new int[entities.Length];xs=new int[entities.Length];ys=new int[entities.Length];for(int i=0;i<heads.Length;i++)heads[i]=-1;}
        private static int Hash(int x,int y){unchecked{return ((x*73856093)^(y*19349663))&(Buckets-1);}}
        public void Rebuild()
        {
            for(int i=0;i<heads.Length;i++)heads[i]=-1;
            for(int i=0;i<units.Length;i++)if(units[i].Alive){xs[i]=Mathf.FloorToInt(units[i].position.x/2);ys[i]=Mathf.FloorToInt(units[i].position.y/2);int h=Hash(xs[i],ys[i]);next[i]=heads[h];heads[h]=i;}
        }
        public int Query(Vector2 point,float radius,int[] buffer)
        {
            if(buffer.Length<units.Length)throw new System.ArgumentException("Range buffer must accommodate every entity.");
            int count=0;float squared=radius*radius;
            int xmin=Mathf.FloorToInt((point.x-radius)/2),xmax=Mathf.FloorToInt((point.x+radius)/2),ymin=Mathf.FloorToInt((point.y-radius)/2),ymax=Mathf.FloorToInt((point.y+radius)/2);
            for(int y=ymin;y<=ymax;y++)for(int x=xmin;x<=xmax;x++)for(int slot=heads[Hash(x,y)];slot>=0;slot=next[slot])
                if(xs[slot]==x&&ys[slot]==y&&units[slot].Alive&&(units[slot].position-point).sqrMagnitude<=squared)buffer[count++]=slot;
            return count;
        }
    }
}
