using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionGameController
    {
        private Sprite terrainSprite;
        private LegionCombatVfx combatVfx;
        private LegionDeathFade deathFade;
        private void OnMelee(UnitRuntime source,UnitRuntime target)
        {combatVfx.Emit(source.IsEnemy?LegionCombatVfx.Kind.Clamp:LegionCombatVfx.Kind.Slash,source.position,target.position,World.GameTime,source.IsEnemy?(source.definition.kind==UnitKind.IronShell?new Color(.7f,.5f,.3f):new Color(.8f,.19f,.09f)):new Color(.9f,.77f,.4f));}
        private void OnSniper(UnitRuntime source,UnitRuntime target)
        {combatVfx.Emit(LegionCombatVfx.Kind.Laser,source.position,target.position,World.GameTime,Color.red);}
        private readonly Dictionary<Vector2Int,GameObject> terrain=new Dictionary<Vector2Int,GameObject>();
        private readonly Stack<GameObject> terrainPool=new Stack<GameObject>();
        private readonly List<Vector2Int> retiredTiles=new List<Vector2Int>();
        private Vector2Int terrainCenter=new Vector2Int(int.MinValue,int.MinValue);
        public int ActiveTerrainTiles=>terrain.Count;
        private void StreamTerrain()
        {
            if(World==null||terrainSprite==null)return;var center=new Vector2Int(Mathf.FloorToInt(World.Anchor.x/12),Mathf.FloorToInt(World.Anchor.y/12));if(center==terrainCenter)return;terrainCenter=center;
            retiredTiles.Clear();foreach(var pair in terrain)if(Mathf.Abs(pair.Key.x-center.x)>3||Mathf.Abs(pair.Key.y-center.y)>3)retiredTiles.Add(pair.Key);
            foreach(var key in retiredTiles){var tile=terrain[key];tile.SetActive(false);terrainPool.Push(tile);terrain.Remove(key);}
            for(int x=center.x-3;x<=center.x+3;x++)for(int y=center.y-3;y<=center.y+3;y++)
            {
                var key=new Vector2Int(x,y);if(terrain.ContainsKey(key))continue;GameObject tile;
                if(terrainPool.Count>0)tile=terrainPool.Pop();else{tile=new GameObject("TerrainChunk");tile.transform.SetParent(transform,false);var sprite=tile.AddComponent<SpriteRenderer>();sprite.sprite=terrainSprite;sprite.sortingOrder=-1000;}
                tile.transform.position=new Vector3(x*12,y*12,5);tile.transform.localScale=LegionBiome.TileScale(key,new Vector2(12/terrainSprite.bounds.size.x,12/terrainSprite.bounds.size.y));var renderer=tile.GetComponent<SpriteRenderer>();renderer.sprite=terrainSprite;renderer.color=Color.white;tile.name="Terrain_"+x+"_"+y;tile.SetActive(true);terrain.Add(key,tile);
            }
        }
        private sealed class HealVisual {public LineRenderer line;public UnitRuntime source,target;public int sourceGeneration,targetGeneration;public float end;}
        private sealed class CrossVisual {public Transform root;public SpriteRenderer a,b;public Vector2 origin;public float start,end;}
        private sealed class ExplosionVisual {public LegionEffectView view;public Vector2 center;public float radius,start,end;}
        private readonly HealVisual[] healBeams=new HealVisual[64];private readonly CrossVisual[] crosses=new CrossVisual[128];private readonly ExplosionVisual[] explosions=new ExplosionVisual[16];
        private void OnHeal(UnitRuntime source,UnitRuntime target)
        {
            float time=World.GameTime;
            for(int i=0;i<healBeams.Length;i++)
            {
                var beam=healBeams[i];if(beam!=null&&beam.end>time)continue;
                if(beam==null){beam=new HealVisual();healBeams[i]=beam;var go=new GameObject("HealingBeam");go.transform.SetParent(transform,false);beam.line=go.AddComponent<LineRenderer>();beam.line.useWorldSpace=true;beam.line.positionCount=2;beam.line.widthMultiplier=.045f;beam.line.numCapVertices=2;beam.line.sharedMaterial=effectPrefab.GetComponent<LegionEffectView>().line.sharedMaterial;beam.line.sortingOrder=25000;}
                beam.source=source;beam.target=target;beam.sourceGeneration=source.generation;beam.targetGeneration=target.generation;beam.end=time+.25f;beam.line.enabled=true;break;
            }
            for(int i=0;i<crosses.Length;i++)
            {
                var cross=crosses[i];if(cross!=null&&cross.end>time)continue;
                if(cross==null){cross=new CrossVisual();crosses[i]=cross;var root=new GameObject("HealingCross");root.transform.SetParent(transform,false);cross.root=root.transform;var a=new GameObject("Horizontal");a.transform.SetParent(root.transform,false);cross.a=a.AddComponent<SpriteRenderer>();cross.a.sprite=Boot.Assets.Load<Sprite>("Legion/Effects/White");cross.a.sortingOrder=26000;a.transform.localScale=new Vector3(.17f,.045f,1);var b=new GameObject("Vertical");b.transform.SetParent(root.transform,false);cross.b=b.AddComponent<SpriteRenderer>();cross.b.sprite=cross.a.sprite;cross.b.sortingOrder=26000;b.transform.localScale=new Vector3(.045f,.17f,1);}
                cross.origin=target.position+Vector2.up*.25f;cross.start=time;cross.end=time+.8f;cross.root.gameObject.SetActive(true);break;
            }
        }
        private void OnExplosion(Vector2 center,float radius)
        {
            if(combatVfx!=null)combatVfx.Emit(LegionCombatVfx.Kind.Blast,center,center,World.GameTime,new Color(1,.6f,.19f),radius);
            for(int i=0;i<explosions.Length;i++)if(explosions[i]==null||explosions[i].end<=World.GameTime)
            {var v=explosions[i]??new ExplosionVisual();explosions[i]=v;if(v.view==null)v.view=Effect();v.center=center;v.radius=radius;v.start=World.GameTime;v.end=World.GameTime+.4f;break;}
        }
        private readonly LineRenderer[] protectionFields=new LineRenderer[CombatWorld.EntityCapacity];
        private readonly Vector3[] protectionOutline=new Vector3[64];
        private void UpdateProtectionFields()
        {
            bool unlocked=World.Build.Stack("C33")>0;
            for(int i=0;i<World.Entities.Length;i++)
            {
                var u=World.Entities[i];var line=protectionFields[i];bool active=unlocked&&u.Alive&&!u.IsEnemy&&!u.isDecoy&&u.definition.kind==UnitKind.Shield;
                if(!active){if(line!=null)line.enabled=false;continue;}
                if(line==null)
                {
                    var go=new GameObject("ProtectionField"+i);go.transform.SetParent(transform,false);line=go.AddComponent<LineRenderer>();protectionFields[i]=line;
                    line.useWorldSpace=true;line.widthMultiplier=.025f;line.numCapVertices=2;line.sortingOrder=-50;
                    line.sharedMaterial=effectPrefab.GetComponent<LegionEffectView>().line.sharedMaterial;line.startColor=line.endColor=new Color(.4f,.7f,.76f,.30f);
                }
                line.enabled=true;float alpha=World.IsChoosing||Boot.Pause.IsPaused?1:accumulator/CombatWorld.TickInterval;
                var geometry=new SkillGeometry{shape=SkillShape.Circle,origin=Vector2.Lerp(u.previousPosition,u.position,alpha),radius=CombatWorld.ProtectionFieldRadius};
                int count=geometry.Outline(protectionOutline);line.positionCount=count;for(int j=0;j<count;j++)line.SetPosition(j,protectionOutline[j]);
            }
        }
        private void UpdateSupportVfx()
        {
            float time=World.GameTime;if(combatVfx!=null)combatVfx.Present(time);UpdateProtectionFields();
            foreach(var beam in healBeams)if(beam!=null)
            {
                bool active=beam.end>time&&beam.source.Alive&&beam.target.Alive&&beam.source.generation==beam.sourceGeneration&&beam.target.generation==beam.targetGeneration;beam.line.enabled=active;if(!active)continue;
                var color=new Color(.4f,.8f,.5f,Mathf.Clamp01((beam.end-time)/.25f));beam.line.startColor=beam.line.endColor=color;beam.line.SetPosition(0,beam.source.position);beam.line.SetPosition(1,beam.target.position);
            }
            foreach(var cross in crosses)if(cross!=null){bool active=cross.end>time;cross.root.gameObject.SetActive(active);if(!active)continue;float progress=(time-cross.start)/.8f;cross.root.position=cross.origin+Vector2.up*progress*.65f;var color=new Color(.45f,.85f,.55f,1-progress);cross.a.color=cross.b.color=color;}
            foreach(var v in explosions)if(v!=null&&v.view!=null){if(v.end<=time){Boot.Pools.Release(v.view.gameObject);v.view=null;continue;}float t=(time-v.start)/.4f;v.view.Geometry(new SkillGeometry{shape=SkillShape.Circle,origin=v.center,radius=v.radius*(.3f+t*.7f)},new Color(.8f,.62f,.33f,1-t));}
        }
        private void ReleaseSupportVfx(){foreach(var v in explosions)if(v!=null&&v.view!=null){Boot.Pools.Release(v.view.gameObject);v.view=null;}}
    }
}
