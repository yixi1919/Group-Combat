using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LegionUiFrame:MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;float inset=2,corner=Mathf.Min(24,Mathf.Min(r.width,r.height)*.19f);
            RectLine(vh,r.xMin+inset,r.yMin+inset,r.width-2*inset,1,color*.42f);
            RectLine(vh,r.xMin+inset,r.yMax-inset-1,r.width-2*inset,1,color*.42f);
            RectLine(vh,r.xMin+inset,r.yMin+inset,1,r.height-2*inset,color*.42f);
            RectLine(vh,r.xMax-inset-1,r.yMin+inset,1,r.height-2*inset,color*.42f);
            foreach(int x in new[]{-1,1})foreach(int y in new[]{-1,1})
            {
                float px=x<0?r.xMin+8:r.xMax-8,py=y<0?r.yMin+8:r.yMax-8;
                RectLine(vh,x<0?px:px-corner,py-1,corner,2,color);
                RectLine(vh,px-1,y<0?py:py-corner,2,corner,color);
            }
        }
        private static void RectLine(VertexHelper vh,float x,float y,float w,float h,Color c)
        {
            int i=vh.currentVertCount;vh.AddVert(new Vector3(x,y),c,Vector2.zero);vh.AddVert(new Vector3(x,y+h),c,Vector2.zero);vh.AddVert(new Vector3(x+w,y+h),c,Vector2.zero);vh.AddVert(new Vector3(x+w,y),c,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
    }
}
