using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LegionUiFrame:MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;float inset=2,radius=Mathf.Min(18,Mathf.Min(r.width,r.height)*.18f);Vector2 previous=default(Vector2),first=default(Vector2);bool hasPrevious=false;
            for(int corner=0;corner<4;corner++)
            {
                Vector2 center=new Vector2(corner==0||corner==3?r.xMax-radius-inset:r.xMin+radius+inset,corner<2?r.yMax-radius-inset:r.yMin+radius+inset);
                for(int step=0;step<=7;step++)
                {
                    float angle=(corner*90+step*90f/7)*Mathf.Deg2Rad;Vector2 point=center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
                    if(hasPrevious)Line(vh,previous,point,2,color);else first=point;previous=point;hasPrevious=true;
                }
            }
            Line(vh,previous,first,2,color);
            // A short soft highlight gives the rounded cards a toy-like raised surface.
            Line(vh,new Vector2(r.xMin+radius+4,r.yMax-7),new Vector2(r.xMax-radius-4,r.yMax-7),2,new Color(1,1,1,.17f));
        }
        private static void Line(VertexHelper vh,Vector2 a,Vector2 b,float width,Color c)
        {
            Vector2 normal=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;int i=vh.currentVertCount;vh.AddVert(a-normal,c,Vector2.zero);vh.AddVert(a+normal,c,Vector2.zero);vh.AddVert(b+normal,c,Vector2.zero);vh.AddVert(b-normal,c,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
    }
}
