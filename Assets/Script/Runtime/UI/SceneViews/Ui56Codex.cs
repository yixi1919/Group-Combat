using System;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    // Scene-owned controls. Only discovery state and definition data change at runtime.
    public sealed class Ui56Codex:MonoBehaviour
    {
        [Serializable]public sealed class Entry{public Button button;public Image art;public TMP_Text title,question;public GameObject boss;public UnitDefinitionSO definition;}
        public bool overview;
        public Entry[] entries;
        public TMP_Text found,enemyName,number,armorTag,biologyTag,health,armor,attack,speed,behavior;
        public Image portrait;
        public GameObject unknown,stats,bossTag,behaviorDiagram;
        public Button back,topBack;
        public Button previousPage,nextPage;
        int page;Action<UnitDefinitionSO> selectEnemy;
        public Button[] tabs,targets;
        public string selectedId="E01";
        UnitDefinitionSO[] definitions;
        static readonly Dictionary<string,Sprite> artCache=new Dictionary<string,Sprite>();
        public static Sprite Art(string key)
        {
            if(artCache.TryGetValue(key,out var result)&&result!=null)return result;
            foreach(var sheet in new[]{"background","frames","bosses","warlord"})foreach(var sprite in Resources.LoadAll<Sprite>("Art/Codex56/"+sheet))artCache[sprite.name]=sprite;
            return artCache.TryGetValue(key,out result)?result:null;
        }
        public static Sprite EnemyArt(UnitDefinitionSO d)
        {
            if(d.kind>=UnitKind.SoftLarva)return Enemy66Art.Creature(d.id);if(d.IsBoss)return Resources.Load<Sprite>("Art/Boss82/"+d.id)??Art(d.id);string key="enemy:"+d.id;if(artCache.TryGetValue(key,out var found)&&found!=null)return found;
            found=Resources.LoadAll<Sprite>("Art/Codex56/Enemies/"+System.IO.Path.GetFileName(d.spriteKey)).FirstOrDefault();if(found==null)found=Resources.Load<Sprite>(d.spriteKey);artCache[key]=found;return found;
        }
        void OnEnable()
        {
            if(previousPage!=null){previousPage.onClick.RemoveAllListeners();previousPage.onClick.AddListener(()=>TurnPage(-1));}
            if(nextPage!=null){nextPage.onClick.RemoveAllListeners();nextPage.onClick.AddListener(()=>TurnPage(1));}
            if(topBack!=null&&back!=null){topBack.onClick.RemoveAllListeners();topBack.onClick.AddListener(()=>back.onClick.Invoke());}
            if(tabs==null)return;
            for(int i=0;i<tabs.Length;i++){int n=i;if(tabs[i]==null)continue;tabs[i].onClick.RemoveAllListeners();tabs[i].onClick.AddListener(()=>Navigate(n));}
        }
        void Navigate(int index)
        {
            var host=transform.parent;var boot=GameBootstrap.Instance;
            foreach(var page in host.GetComponentsInChildren<Ui56Codex>())if(page.transform.parent==host){var panel=page.GetComponent<UiPanel>();if(boot!=null)boot.UI.Unregister(panel);page.gameObject.SetActive(false);if(Application.isPlaying)Destroy(page.gameObject);else DestroyImmediate(page.gameObject);}
            if(targets!=null&&targets[index]!=null)targets[index].onClick.Invoke();
        }
        public void BindList(UnitDefinitionSO[] enemies,Action<UnitDefinitionSO> select=null){definitions=enemies;selectEnemy=select;page=0;OnEnable();Refresh();}
        void TurnPage(int direction){if(definitions==null||entries==null||entries.Length==0)return;page=Mathf.Clamp(page+direction,0,(definitions.Length-1)/entries.Length);LegionSfx.Play(Sfx.Click,.3f);Refresh();}
        public void BindEnemy(UnitDefinitionSO enemy,UnitDefinitionSO[] enemies){selectedId=enemy.id;definitions=enemies;OnEnable();Refresh();}
        public void Refresh()
        {
            var boot=GameBootstrap.Instance;var profile=boot?.LegionMeta?.Profile;
            if(definitions==null){var config=boot?.LegionConfig?.Data??Resources.Load<LegionGameConfig>("Legion/GameConfig");if(config==null)return;definitions=config.units.Where(d=>d.IsEnemy).OrderBy(d=>d.IsBoss).ThenBy(d=>d.id,StringComparer.Ordinal).ToArray();}
            if(overview)
            {
                if(entries==null||entries.Length==0)return;int count=profile==null?0:definitions.Count(d=>profile.discovered.Contains(d.id));int pages=Mathf.Max(1,Mathf.CeilToInt(definitions.Length/(float)entries.Length));
                if(previousPage!=null){previousPage.gameObject.SetActive(page>0);previousPage.interactable=page>0;}
                if(nextPage!=null){nextPage.gameObject.SetActive(page<pages-1);nextPage.interactable=page<pages-1;}
                for(int i=0;i<entries.Length;i++)
                {
                    var e=entries[i];int entryIndex=page*entries.Length+i;e.button.gameObject.SetActive(entryIndex<definitions.Length);if(entryIndex>=definitions.Length){e.definition=null;continue;}
                    var d=definitions[entryIndex];e.definition=d;bool known=profile!=null&&profile.discovered.Contains(d.id);
                    if(selectEnemy!=null){e.button.onClick.RemoveAllListeners();e.button.onClick.AddListener(()=>{LegionSfx.Play(Sfx.Click,.3f);selectEnemy(d);});}
                    e.title.text=known?d.displayName:"未发现";e.art.sprite=known?EnemyArt(d):Resources.Load<Sprite>("Art/FieldScifi02/E01_Crawler");e.art.color=known?CampaignProgression.VariantColor(d.id):Color.black;e.question.gameObject.SetActive(!known);e.boss.SetActive(known&&d.IsBoss);
                    var skin=e.button.GetComponent<Ui55Skin>();skin.normal=Art(!known?"UnknownCard":d.IsBoss?"BossCard":"EnemyCard");skin.disabled=skin.normal;skin.Apply(e.button.image,"Panel");e.button.interactable=known;
                }
                if(found!=null)found.text="已发现 <color=#FFD938>"+count+"</color> / "+definitions.Length+"   "+(page+1)+"/"+pages;
                return;
            }
            var enemy=definitions.FirstOrDefault(d=>d.id==selectedId);if(enemy==null)return;bool discovered=profile!=null&&profile.discovered.Contains(enemy.id);int index=Array.IndexOf(definitions,enemy);
            enemyName.text=discovered?enemy.displayName:"未发现";number.text=(index+1).ToString("00")+" / "+definitions.Length.ToString("00");portrait.sprite=discovered?EnemyArt(enemy):null;portrait.enabled=discovered;unknown.SetActive(!discovered);bossTag.SetActive(discovered&&enemy.IsBoss);
            portrait.color=CampaignProgression.VariantColor(enemy.id);
            armorTag.text=discovered?(enemy.heavy?"重甲":"轻甲"):"未知";biologyTag.text=discovered?(enemy.mechanical?"机械":"生物"):"未知";
            health.text=discovered?EnemyRatings82.Health(enemy):"—";armor.text=discovered?EnemyRatings82.Armor(enemy):"—";attack.text=discovered?EnemyRatings82.Attack(enemy):"—";speed.text=discovered?EnemyRatings82.Speed(enemy):"—";
            behavior.text=discovered?Behavior(enemy):"击破此敌军后\n解锁详细资料";
            if(behaviorDiagram!=null)behaviorDiagram.SetActive(discovered&&enemy.id=="E01");
        }
        static string Behavior(UnitDefinitionSO d)
        {
            switch(d.id)
            {
                case "E07":return "低生命慢速杂兵，成群近战。\n同一目标最多4只同时撕咬。";
                case "E08":return "带少量护甲的工虫。\n生命和攻击高于幼虫，常随怪潮出现。";
                case "E09":return "蓄力1秒后发射闪烁慢弹，不追踪。\n命中首个单位造成最大生命60%伤害。\n贴近4米内停火，击杀可清除其子弹。";
                case "E10":return "红椭圆预警1.6秒，随后毒雾4.5秒。\n每秒损失最大生命3%，离开即停。\n同类不叠加，击杀可清除毒区。";
                case "E04":return "接近我方单位立即自爆。\n爆炸半径 "+CombatWorld.BomberExplosionRadius.ToString("0.#")+"米，提前击杀可阻止。";
                case "E06":return "厚甲重型生物，短程酸液射击。\n抵达射程后停步射击，第二章起出现。";
                case "B01":return "预警后扇形酸液攻击，周期召唤爬行虫。\n半血后释放毒池；额外周期旋转扫射10发子弹。";
                case "B02":return "预警后冲锋，并向三处区域炮击。\n半血后召唤铁壳兵；额外周期旋转扫射10发子弹。";
                default:return d.description.Replace("；","\n").Replace(";","\n");
            }
        }
    }
}
