using UnityEngine;
namespace Legion
{
    /// <summary>Shared campaign targets. Unit levels are the deterministic main progression route.</summary>
    public static class CampaignProgression
    {
        public static int TargetUpgrades(int index)=>Mathf.FloorToInt(Mathf.Clamp(index-1,0,78)*174f/78);
        public static int RecommendedLevel(int index)=>1+Mathf.CeilToInt(TargetUpgrades(index)/6f);
        public static int RecommendedArmor(int index)=>Mathf.FloorToInt(Mathf.Clamp(index,0,79)*.8f);
        public static void ApplyRecommended(LegionProfile profile,int index)
        {int upgrades=TargetUpgrades(index);for(int i=0;i<6;i++)profile.levels[i]=1+upgrades/6;int[] order={4,1,0,3,2,5};for(int i=0;i<upgrades%6;i++)profile.levels[order[i]]++;profile.levels[6]=profile.levels[1];profile.armorTechnology=RecommendedArmor(index);profile.technology=Mathf.Clamp(index/8,0,9);profile.initialUnitBonus=Mathf.Clamp(index/16,0,4);}
        public static int ReplayDiamonds(int index)=>2+Mathf.Clamp(index,0,79)/16;
        public static int VariantChapter(string id)=>id!=null&&id.StartsWith("E")&&int.TryParse(id.Substring(1),out int n)&&n>=11&&n<=28?2+(n-11)/2:0;
        public static Color VariantColor(string id)
        {
            switch(VariantChapter(id)){case 2:return new Color(1,.70f,.45f);case 3:return new Color(.62f,.8f,1);case 4:return new Color(.64f,1,.44f);case 5:return new Color(.65f,.72f,.85f);case 6:return new Color(.8f,.55f,1);case 7:return new Color(.4f,.9f,1);case 8:return new Color(1,.48f,.3f);case 9:return new Color(1,.55f,.83f);case 10:return new Color(.9f,.4f,.5f);default:return Color.white;}
        }
    }
}
