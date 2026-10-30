using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    public sealed class Battle68Hud:MonoBehaviour
    {
        public GameObject fusionPanel;
        public TMP_Text fusionName,fusionLevel;
        public Image fusionPortrait;
        public void Preview(CombatWorld world,string command,Vector2 point)
        {
            fusionPanel.SetActive(command=="C26");if(command!="C26")return;
            var unit=world.FusionPreview(point,out int count);
            fusionName.text=unit==null?"暂无可融合部队":"预融合："+unit.definition.displayName;
            fusionLevel.text=unit==null?"圆内需3个同类、同阶单位":"3名同类 · "+unit.fusion+"阶 → "+(unit.fusion+1)+"阶";
            fusionPortrait.enabled=unit!=null;
            if(unit!=null){var prefab=Resources.Load<GameObject>(unit.definition.prefabKey);fusionPortrait.sprite=prefab.GetComponent<LegionUnitView>().body.sprite;}
        }
        public void Hide(){fusionPanel.SetActive(false);}
    }
}
