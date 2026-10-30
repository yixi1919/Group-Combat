using UnityEngine;
namespace Legion
{
    public static class LegionSettingsWindow
    {
        public static void Show(LegionUi ui)
        {
            var boot=GameBootstrap.Instance;if(boot.UI.IsOpen("LegionSettings"))return;var panel=ui.Modal("LegionSettings");var session=UiSceneComponent.Get<LegionSettingsSession>(panel.gameObject);ui.Text(panel,"设置",.08f,.83f,.84f,.08f,54);
            var bgm=ui.Text(panel,"背景音乐 "+Mathf.RoundToInt(boot.Settings.Current.bgmVolume*100)+"%",.08f,.71f,.84f,.06f,34);
            ui.Slider(panel,"BGM",.08f,.65f,.84f,0,1,boot.Settings.Current.bgmVolume,v=>{boot.Settings.SetBgmVolume(v);bgm.text="背景音乐 "+Mathf.RoundToInt(v*100)+"%";});
            var sfx=ui.Text(panel,"音效 "+Mathf.RoundToInt(boot.Settings.Current.sfxVolume*100)+"%",.08f,.54f,.84f,.06f,34);
            ui.Slider(panel,"SFX",.08f,.48f,.84f,0,1,boot.Settings.Current.sfxVolume,v=>{boot.Settings.SetSfxVolume(v);sfx.text="音效 "+Mathf.RoundToInt(v*100)+"%";});
            var camera=ui.Text(panel,"镜头视野 "+Mathf.RoundToInt(boot.LegionMeta.Profile.cameraSize/12*100)+"%",.08f,.37f,.84f,.06f,34);
            ui.Slider(panel,"Camera",.08f,.31f,.84f,20,60,boot.LegionMeta.Profile.cameraSize/12*100,v=>{boot.LegionMeta.Profile.cameraSize=BattleHudZoom80.SizeForPercent(v);camera.text="镜头视野 "+Mathf.RoundToInt(v)+"%";});
            ui.Text(panel,"近 20                 默认 40                 远 60",.08f,.24f,.84f,.055f,25,LegionUi.Muted);
            ui.Button(panel,"完成",.08f,.09f,.84f,.08f,session.Close);
        }
    }
}
