using System.Collections.Generic;
using UnityEngine;

namespace Legion
{
    /// <summary>Semantic events, independent cooldowns and reserved feedback voices.</summary>
    public enum Sfx { Click,Denied,Rifle,Piercing,Grenade,Melee,Impact,Explosion,EnemyDeath,AllyDeath,Heal,Pickup,Warning,Command,Upgrade,Reward,Victory,Defeat }
    public static class LegionSfx
    {
        private static readonly Dictionary<Sfx,AudioClip> clips=new Dictionary<Sfx,AudioClip>();
        public static void Play(Sfx id,float volume=1)
        {
            if(!Application.isPlaying||GameBootstrap.Instance==null||GameBootstrap.Instance.Audio==null)return;
            if(!clips.TryGetValue(id,out var clip)){clip=Resources.Load<AudioClip>("Legion/Audio/Sfx/"+id);clips[id]=clip;}
            bool feedback=id==Sfx.Warning||id==Sfx.AllyDeath||id>=Sfx.Command;
            float cooldown=id==Sfx.Warning?1.2f:id==Sfx.Pickup?.14f:id==Sfx.Heal?.35f:id==Sfx.EnemyDeath?.18f:.08f;
            GameBootstrap.Instance.Audio.PlayManaged(clip,volume,cooldown,feedback,id==Sfx.Victory||id==Sfx.Defeat);
        }
    }
}
