using UnityEngine;
using UnityEngine.UI;
namespace Legion
{
    // Sprite-based UI icons support native Image atlas batching and preserve their full colors.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LegionUiIcon:Image
    {
        public enum Kind { Task,Expedition,Research,Supply,Unit,Enhancement,Command,Attack,Defense,Population,Slots,Codex,Coins,Diamond,Stamina,Heal,Target,Blast,Frost,Fusion,Flag,Repair,Skull,Chain,Rage,Scope,Pulse,Core,Syringe }
        private Kind iconKind;
        public Kind kind {get=>iconKind;set{if(iconKind==value&&sprite!=null)return;iconKind=value;sprite=GetComponent<Ui54Art>()!=null?(Ui54Art.Symbol(value)??LegionUiAssets.Icon(value)):LegionUiAssets.Icon(value);LegionUiAssets.Style(this);SetMaterialDirty();SetVerticesDirty();}}
    }
}
