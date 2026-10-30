using UnityEngine;
namespace Legion
{
    public sealed class Ui54Art:MonoBehaviour
    {
        public static Sprite Symbol(LegionUiIcon.Kind kind)
        {
            string name=kind==LegionUiIcon.Kind.Syringe?"Syringe":kind==LegionUiIcon.Kind.Rage?"Fist":kind==LegionUiIcon.Kind.Blast?"Blast":kind==LegionUiIcon.Kind.Flag?"Flag":kind==LegionUiIcon.Kind.Defense?"Shield":kind==LegionUiIcon.Kind.Population?"Population":kind==LegionUiIcon.Kind.Heal?"Heart":kind==LegionUiIcon.Kind.Core?"Core":null;
            return name==null?null:Ui54Skin.Art(name);
        }
        public static Sprite Reward(RewardKind kind,int index)
        {
            string name=kind==RewardKind.Coins?"Coins":kind==RewardKind.Diamonds?"Diamond":kind==RewardKind.AdTicket?"Video":kind==RewardKind.BlindBox?"Chest":kind==RewardKind.UnitFragment?(index==0?"GuardFragment":index==1?"RifleFragment":index==4?"MedicFragment":null):null;
            return name==null?null:Ui54Skin.Art(name);
        }
    }
}
