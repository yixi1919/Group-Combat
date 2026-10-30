using UnityEngine;
namespace Legion
{
    // Bounded world-space effects. Uses the battle clock, so pause also freezes the animation.
    public sealed class Enemy66Feedback:MonoBehaviour
    {
        public CombatWorld world;public Camera viewCamera;
        readonly SpriteRenderer[] pops=new SpriteRenderer[32],signals=new SpriteRenderer[CombatWorld.EntityCapacity];
        readonly float[] born=new float[32];int next;float lastSound=-100;
        SpriteRenderer Renderer(string name,int order)
        {var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(transform,false);var r=go.GetComponent<SpriteRenderer>();r.sortingOrder=order;return r;}
        public bool Pop(UnitRuntime u)
        {
            if(u.hp>0||u.definition.kind!=UnitKind.SoftLarva&&u.definition.kind!=UnitKind.ShellWorker)return false;
            int i=next++%pops.Length;if(pops[i]==null)pops[i]=Renderer("LarvaPop",24000);pops[i].sprite=Enemy66Art.Effect("Pop");pops[i].transform.position=u.position;born[i]=world.GameTime;
            bool sound=world.GameTime-lastSound>=.065f;if(sound)lastSound=world.GameTime;return sound;
        }
        void LateUpdate()
        {
            if(world==null||viewCamera==null)return;float time=world.GameTime;
            for(int i=0;i<pops.Length;i++)if(pops[i]!=null){float t=(time-born[i])/.2f;pops[i].enabled=t<1;pops[i].color=new Color(1,1,1,1-Mathf.Clamp01(t));pops[i].transform.localScale=Vector3.one*((.17f+.23f*Mathf.Clamp01(t))/pops[i].sprite.bounds.size.x);}
            foreach(var u in world.Entities)
            {
                bool active=u.Alive&&u.definition.kind==UnitKind.Lantern&&u.teachingCasting;
                if(!active){if(signals[u.slot]!=null)signals[u.slot].enabled=false;continue;}
                var point=viewCamera.WorldToViewportPoint(u.position);bool outside=point.x<.06f||point.x>.94f||point.y<.12f||point.y>.89f;
                var r=signals[u.slot];if(r==null)r=signals[u.slot]=Renderer("LanternWarning",24500);r.enabled=true;r.color=Color.white;
                if(outside)
                {
                    var clamped=new Vector3(Mathf.Clamp(point.x,.06f,.94f),Mathf.Clamp(point.y,.12f,.89f),point.z);r.transform.position=viewCamera.ViewportToWorldPoint(clamped);r.sprite=Enemy66Art.Effect("Arrow");var direction=point-clamped;r.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);r.transform.localScale=Vector3.one*(.6f/r.sprite.bounds.size.x);
                }
                else
                {
                    r.sprite=Enemy66Art.Effect("Orb"+(Mathf.FloorToInt(time*6)%3));r.transform.position=(Vector3)u.position+Vector3.up*.6f;r.transform.rotation=Quaternion.identity;float pulse=.22f+.12f*(.5f+.5f*Mathf.Sin(time*Mathf.PI*4));r.transform.localScale=Vector3.one*(pulse/r.sprite.bounds.size.x);
                }
            }
        }
    }
}
