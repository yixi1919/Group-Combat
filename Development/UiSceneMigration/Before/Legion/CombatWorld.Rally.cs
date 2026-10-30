using UnityEngine;
namespace Legion
{
    public sealed partial class CombatWorld
    {
        private readonly Vector2[] rallyNodes=new Vector2[16],rallyRoute=new Vector2[16];
        private readonly float[] rallyDistances=new float[16];
        private readonly int[] rallyParents=new int[16];
        private readonly bool[] rallyVisited=new bool[16];
        private int rallyRouteCount,rallyRouteIndex;
        private void BeginRally(Vector2 destination)
        {
            rallyDestination=destination;rallyNodes[0]=Anchor;rallyNodes[1]=destination;int count=2;
            // Visibility graph around the existing static obstacles. No per-frame path allocation.
            foreach(var rect in Obstacles)
            {
                rallyNodes[count++]=new Vector2(rect.xMin-.34f,rect.yMin-.34f);
                rallyNodes[count++]=new Vector2(rect.xMax+.34f,rect.yMin-.34f);
                rallyNodes[count++]=new Vector2(rect.xMax+.34f,rect.yMax+.34f);
                rallyNodes[count++]=new Vector2(rect.xMin-.34f,rect.yMax+.34f);
            }
            for(int i=0;i<count;i++){rallyDistances[i]=float.PositiveInfinity;rallyParents[i]=-1;rallyVisited[i]=false;}rallyDistances[0]=0;
            for(int step=0;step<count;step++)
            {
                int best=-1;for(int i=0;i<count;i++)if(!rallyVisited[i]&&(best<0||rallyDistances[i]<rallyDistances[best]))best=i;
                if(best<0||float.IsPositiveInfinity(rallyDistances[best]))break;if(best==1)break;rallyVisited[best]=true;
                for(int i=0;i<count;i++)if(!rallyVisited[i]&&i!=best&&RallySegmentClear(rallyNodes[best],rallyNodes[i]))
                {float distance=rallyDistances[best]+Vector2.Distance(rallyNodes[best],rallyNodes[i]);if(distance<rallyDistances[i]){rallyDistances[i]=distance;rallyParents[i]=best;}}
            }
            rallyRouteCount=0;for(int i=1;i>0&&rallyRouteCount<rallyRoute.Length;i=rallyParents[i])rallyRoute[rallyRouteCount++]=rallyNodes[i];
            for(int i=0;i<rallyRouteCount/2;i++){var p=rallyRoute[i];rallyRoute[i]=rallyRoute[rallyRouteCount-1-i];rallyRoute[rallyRouteCount-1-i]=p;}
            rallyRouteIndex=0;input=Vector2.zero;IsRallying=rallyRouteCount>0;
        }
        private bool RallySegmentClear(Vector2 from,Vector2 to)
        {
            foreach(var obstacle in ObstacleShapes)if(obstacle.BlocksSegment(from,to))return false;
            return true;
        }
    }
}

