using UnityEngine;
namespace Legion
{
 public sealed class PurpleProjectileTrail85:MonoBehaviour
 {
  ParticleSystem particles;float last=-1;float carry;
  public void Present(Vector2 position,float time)
  {
   if(particles==null){var go=new GameObject("Purple fading particles");go.transform.SetParent(transform,false);particles=go.AddComponent<ParticleSystem>();var main=particles.main;main.playOnAwake=false;main.loop=false;main.simulationSpace=ParticleSystemSimulationSpace.World;main.scalingMode=ParticleSystemScalingMode.Shape;main.maxParticles=128;main.startSize=.055f;main.startLifetime=.45f;main.startSpeed=0;var emission=particles.emission;emission.enabled=false;var shape=particles.shape;shape.enabled=false;var color=particles.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(new Color(.8f,.25f,1),0),new GradientColorKey(new Color(.35f,.05f,.7f),1)},new[]{new GradientAlphaKey(.85f,0),new GradientAlphaKey(0,1)});color.color=gradient;var size=particles.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));var renderer=go.GetComponent<ParticleSystemRenderer>();renderer.material=new Material(Shader.Find("Sprites/Default"));renderer.sortingOrder=23999;particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
   float dt=last<0?0:Mathf.Clamp(time-last,0,.1f);last=time;if(dt<=0)return;
   particles.Simulate(dt,false,false);carry+=dt*70;int n=Mathf.FloorToInt(carry);carry-=n;
   for(int i=0;i<n;i++){var p=new ParticleSystem.EmitParams{position=(Vector3)position+(Vector3)(Random.insideUnitCircle*.10f),velocity=(Vector3)(Random.insideUnitCircle*.12f),startSize=Random.Range(.025f,.075f),startLifetime=Random.Range(.25f,.55f),startColor=new Color(.8f,.25f,1,.85f)};particles.Emit(p,1);}
  }
  public void Clear(){last=-1;carry=0;if(particles!=null)particles.Clear();}
  void OnDestroy(){if(particles!=null)Destroy(particles.GetComponent<ParticleSystemRenderer>().sharedMaterial);}
 }
 public sealed class HazardFill85:MonoBehaviour
 {
  Mesh mesh;MeshRenderer renderer;
  public void Present(SkillGeometry geometry,float progress)
  {
   if(mesh==null){var go=new GameObject("Filled red warning");go.transform.SetParent(transform,false);mesh=new Mesh();go.AddComponent<MeshFilter>().sharedMesh=mesh;renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=new Material(Shader.Find("Sprites/Default"));renderer.sortingOrder=99;}
   var outline=new Vector3[64];int count=geometry.Outline(outline);if(count>1&&(outline[0]-outline[count-1]).sqrMagnitude<.0001f)count--;var vertices=new Vector3[count+1];Vector3 center=Vector3.zero;for(int i=0;i<count;i++)center+=outline[i];center/=count;vertices[0]=center;var colors=new Color[count+1];for(int i=0;i<=count;i++)colors[i]=new Color(1,.04f,.025f,Mathf.Lerp(.06f,.55f,Mathf.Clamp01(progress)));for(int i=0;i<count;i++)vertices[i+1]=outline[i];var triangles=new int[count*3];for(int i=0;i<count;i++){triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=(i+1)%count+1;}mesh.Clear();mesh.vertices=vertices;mesh.triangles=triangles;mesh.colors=colors;mesh.RecalculateBounds();renderer.enabled=true;
  }
  public void Clear(){if(renderer!=null)renderer.enabled=false;}
  void OnDestroy(){if(mesh!=null)Destroy(mesh);if(renderer!=null)Destroy(renderer.sharedMaterial);}
 }
}
