using System.Collections.Generic;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionGameController
    {
        private Sprite terrainSprite;
        private LegionCombatVfx combatVfx;
        private LegionDeathFade deathFade;
        private LegionExplosionSprites explosionSprites;
        private AlliedAttackVfx73 alliedVfx73;
        private EnemyMeleeVfx77 enemyMelee77;
        private void OnMelee(UnitRuntime source,UnitRuntime target)
        {if(source.IsEnemy)enemyMelee77?.Emit(source,target,World.GameTime);else alliedVfx73?.Melee(source,target,World.GameTime);}
        private void OnSniper(UnitRuntime source,UnitRuntime target)
        {alliedVfx73?.Sniper(source,target,World.GameTime);}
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
        private void OnHeal(UnitRuntime source,UnitRuntime target)
        {alliedVfx73?.Heal(source,target,World.GameTime);}
        private void OnExplosion(Vector2 center,float radius,ExplosionKind kind)
        {if(explosionSprites!=null)explosionSprites.Emit(center,radius,World.GameTime,kind);}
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
            float time=World.GameTime;if(combatVfx!=null)combatVfx.Present(time);if(explosionSprites!=null)explosionSprites.Present(time);UpdateProtectionFields();
            alliedVfx73?.Present(time);
            enemyMelee77?.Present(time);
        }
        private void ReleaseSupportVfx(){if(explosionSprites!=null)explosionSprites.Clear();alliedVfx73?.Clear();enemyMelee77?.Clear();}
    }
}
