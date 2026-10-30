using TMPro;
using UnityEngine;
namespace Legion
{
    public sealed partial class LegionBaseController
    {
        private static Material researchTextMaterial,researchHeadingMaterial;
        private void ApplyResearchTypography()
        {
            if(ui.SceneBound)return;
            var font=Resources.Load<TMP_FontAsset>("Art/Ui51/ResearchBlack SDF");if(font==null)return;
            if(researchTextMaterial==null)
            {
                researchTextMaterial=ResearchMaterial(font,.18f);researchHeadingMaterial=ResearchMaterial(font,.24f);
            }
            foreach(var text in body.GetComponentsInChildren<TMP_Text>())
            {
                text.font=font;text.fontStyle=FontStyles.Normal;text.fontWeight=FontWeight.Regular;
                text.fontSharedMaterial=text.fontSizeMax>=60?researchHeadingMaterial:researchTextMaterial;
                text.fontSizeMin=Mathf.Max(20,text.fontSizeMax*.70f);text.enableWordWrapping=false;text.extraPadding=true;
            }
            foreach(string counter in new[]{"Coins","Diamonds","AdTicket"})
            {
                var text=ui.Root.Find("Wallet"+counter).GetComponentInChildren<TMP_Text>();text.font=font;text.fontStyle=FontStyles.Normal;text.fontSharedMaterial=researchTextMaterial;text.fontSizeMax=58;text.fontSizeMin=43;
            }
            foreach(var button in navigation)foreach(var text in button.GetComponentsInChildren<TMP_Text>())
            {text.font=font;text.fontStyle=FontStyles.Normal;text.fontSharedMaterial=researchTextMaterial;text.fontSizeMax=47;text.fontSizeMin=35;}
        }
        private static Material ResearchMaterial(TMP_FontAsset font,float outline)
        {
            var material=new Material(font.material){name="Research black font outline "+outline,hideFlags=HideFlags.HideAndDontSave};
            material.SetFloat(ShaderUtilities.ID_FaceDilate,.18f);material.SetFloat(ShaderUtilities.ID_OutlineWidth,outline);material.SetColor(ShaderUtilities.ID_OutlineColor,Color.black);material.EnableKeyword("OUTLINE_ON");return material;
        }
    }
}
