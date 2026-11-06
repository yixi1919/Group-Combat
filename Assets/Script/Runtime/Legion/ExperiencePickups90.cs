using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
 public sealed class ExperiencePickupRuntime
 {public bool active;public Vector2 position;public float amount,angle;public Color color;}
 public sealed partial class CombatWorld
 {
  public readonly List<ExperiencePickupRuntime> ExperiencePickups=new List<ExperiencePickupRuntime>();
  readonly Vector2[] pickupAllyPositions=new Vector2[60];readonly float[] pickupAllyRadii=new float[60];
  public float PickupRadius=>.65f*(1+Mathf.Clamp(Build.Stack("C44")*Build.Value("C44",.2f),0,1));
  public float EnemyDensityMultiplier=>CombatMath.EnemyCountMultiplier(GameTime)*(Stage.index<8&&GameTime<180?1.15f:1);
  static uint DropHash(ref uint state){state^=state<<13;state^=state>>17;state^=state<<5;return state;}
  static Color ExperienceColor(string id)
  {switch(id){case "E01":case "B01":return new Color(.95f,.23f,.08f);case "E02":return new Color(.6f,.65f,.75f);case "E03":return new Color(.65f,.3f,.95f);case "E04":return new Color(.5f,.9f,.12f);case "E05":return new Color(.1f,.8f,1);case "E06":return new Color(.6f,.7f,.4f);case "E07":return new Color(1,.68f,.32f);case "E08":return new Color(1,.85f,.1f);case "E09":return new Color(.7f,.35f,1);case "E10":return new Color(.9f,.3f,.65f);default:return new Color(.55f,.65f,.8f);}}
  void DropExperience(UnitRuntime source)
  {
   float total=((EnemyDefinitionSO)source.definition).experience*KillExperienceMultiplier;if(total<=0)return;
   uint rng=(uint)source.entityId*2654435761u+Seed+1;if(rng==0)rng=1;
   int max=Mathf.Clamp(Mathf.CeilToInt(total),1,20),count=1+(int)(DropHash(ref rng)%(uint)max);float each=total/count;
   for(int i=0;i<count;i++)
   {
    ExperiencePickupRuntime pick=null;foreach(var candidate in ExperiencePickups)if(!candidate.active){pick=candidate;break;}
    if(pick==null&&ExperiencePickups.Count<8192){pick=new ExperiencePickupRuntime();ExperiencePickups.Add(pick);}
    float amount=i==count-1?total-each*(count-1):each;
    if(pick==null){ExperiencePickupRuntime nearest=null;float best=float.MaxValue;foreach(var candidate in ExperiencePickups){float d=(candidate.position-source.position).sqrMagnitude;if(d<best){best=d;nearest=candidate;}}nearest.amount+=amount;continue;}
    float angle=(DropHash(ref rng)%36000)*.01f;float distance=.08f+(DropHash(ref rng)%650)*.001f;
    pick.active=true;pick.amount=amount;pick.angle=angle;pick.color=ExperienceColor(source.definition.id);pick.position=source.position+new Vector2(Mathf.Cos(angle*Mathf.Deg2Rad),Mathf.Sin(angle*Mathf.Deg2Rad))*distance;
   }
  }
  void PickupExperienceTick()
  {
   int count=0;float radius=PickupRadius;
   foreach(var ally in Entities)if(ally.Alive&&!ally.IsEnemy&&!ally.isDecoy&&count<pickupAllyPositions.Length){pickupAllyPositions[count]=ally.position;pickupAllyRadii[count++]=Mathf.Pow(radius+ally.FootRadius,2);}
   foreach(var pick in ExperiencePickups)if(pick.active)
    for(int i=0;i<count;i++)if((pickupAllyPositions[i]-pick.position).sqrMagnitude<=pickupAllyRadii[i])
    {Experience+=pick.amount;pick.active=false;TraceEvent("experience_pickup","");break;}
  }
 }
 public sealed class ExperiencePickupView90:MonoBehaviour
 {
  readonly List<SpriteRenderer> views=new List<SpriteRenderer>();Sprite sprite;Texture2D texture;
  void EnsureSprite(){if(sprite!=null)return;texture=new Texture2D(32,20,TextureFormat.RGBA32,false);for(int y=0;y<20;y++)for(int x=0;x<32;x++){float r=Mathf.Sqrt(Mathf.Pow((x-15.5f)/15,2)+Mathf.Pow((y-9.5f)/9,2));float shade=r>.75f?.25f:Mathf.Lerp(1,.65f,r/.75f);texture.SetPixel(x,y,new Color(shade,shade,shade,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.85f,1,r))));}texture.Apply();sprite=Sprite.Create(texture,new Rect(0,0,32,20),Vector2.one*.5f,160);}
  public void Present(CombatWorld world)
  {
   EnsureSprite();while(views.Count<world.ExperiencePickups.Count){var go=new GameObject("Experience oval");go.transform.SetParent(transform,false);var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sortingOrder=120;views.Add(renderer);}
   for(int i=0;i<views.Count;i++){var view=views[i];var p=world.ExperiencePickups[i];view.enabled=p.active;if(!p.active)continue;view.transform.position=p.position;view.transform.rotation=Quaternion.Euler(0,0,p.angle+world.GameTime*20);view.color=p.color;}
  }
  void OnDestroy(){if(sprite!=null)Destroy(sprite);if(texture!=null)Destroy(texture);}
 }
}
