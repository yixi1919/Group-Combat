using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public sealed class AudioService : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    private readonly Dictionary<AudioManager.SoundId, AudioClip> clips = new Dictionary<AudioManager.SoundId, AudioClip>();
    private readonly Dictionary<AudioManager.SoundId, float> lastPlayTime = new Dictionary<AudioManager.SoundId, float>();
    private AudioSource bgmSource;
    private AudioSource sfxSource;
    private AudioSource[] combatVoices,feedbackVoices;
    private readonly Dictionary<AudioClip,float> clipTimes=new Dictionary<AudioClip,float>();
    private readonly Dictionary<AudioSource,float> voiceGains=new Dictionary<AudioSource,float>();
    public void PlayManaged(AudioClip clip,float volume,float cooldown,bool feedback,bool terminal=false)
    {
        if(clip==null)return;
        if(clipTimes.TryGetValue(clip,out float last)&&Time.unscaledTime-last<cooldown)return;
        var voices=feedback?feedbackVoices:combatVoices;
        if(terminal){foreach(var source in combatVoices)source.Stop();foreach(var source in feedbackVoices)source.Stop();}
        AudioSource voice=null;foreach(var candidate in voices)if(!candidate.isPlaying){voice=candidate;break;}
        if(voice==null){if(!feedback)return;voice=voices[0];}
        clipTimes[clip]=Time.unscaledTime;voice.clip=clip;voiceGains[voice]=Mathf.Clamp01(volume);voice.volume=GameBootstrap.Instance.Settings.Current.sfxVolume*voiceGains[voice];voice.Play();
    }
    private float lastDirectSound=-100;
    public void PlayMusicClip(AudioClip clip)
    {if(clip==null||bgmSource.clip==clip&&bgmSource.isPlaying)return;bgmSource.clip=clip;bgmSource.loop=true;bgmSource.Play();}

    public void PlayClip(AudioClip clip,float volume=1)
    {
        if(clip==null||Time.unscaledTime-lastDirectSound<0.08f)return;
        lastDirectSound=Time.unscaledTime;sfxSource.PlayOneShot(clip,Mathf.Clamp01(volume));
    }

    private void Awake()
    {
        bgmSource = CreateSource("BGM", true);
        sfxSource = CreateSource("SFX", false);
        combatVoices=new AudioSource[6];feedbackVoices=new AudioSource[3];
        for(int i=0;i<combatVoices.Length;i++)combatVoices[i]=CreateSource("CombatSFX"+i,false);
        for(int i=0;i<feedbackVoices.Length;i++)feedbackVoices[i]=CreateSource("FeedbackSFX"+i,false);
        GameBootstrap.Instance.Settings.Changed += ApplyVolumes;
        ApplyVolumes(GameBootstrap.Instance.Settings.Current);
    }

    private void OnDestroy()
    {
        if (GameBootstrap.Instance != null) GameBootstrap.Instance.Settings.Changed -= ApplyVolumes;
    }

    public void Configure(AudioLibrary library)
    {
        clips.Clear();
        if (library == null) return;
        mixer = library.mixer != null ? library.mixer : mixer;
        if(library.soundClips!=null)foreach (var entry in library.soundClips)
            if (entry!=null&&entry.clip != null && entry.soundId != AudioManager.SoundId.None) clips[entry.soundId] = entry.clip;
        ApplyVolumes(GameBootstrap.Instance.Settings.Current);
    }

    public void PlayBackgroundMusic(AudioManager.SoundId soundId)
    {
        AudioClip clip;
        if (!clips.TryGetValue(soundId, out clip)) { Debug.LogWarning("Missing BGM clip: " + soundId); return; }
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBackgroundMusic() { bgmSource.Stop(); }

    public AudioClip GetClip(AudioManager.SoundId soundId)
    {
        AudioClip clip;
        return clips.TryGetValue(soundId, out clip) ? clip : null;
    }

    public void PlaySoundEffect(AudioManager.SoundId soundId, float volume = 1f)
    {
        AudioClip clip;
        if (!TryGetPlayableClip(soundId, out clip)) return;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public void PlaySoundEffectAt(AudioManager.SoundId soundId, Vector3 position, float volume = 1f)
    {
        AudioClip clip;
        if (!TryGetPlayableClip(soundId, out clip)) return;
        var child=new GameObject("SpatialSFX");child.transform.SetParent(transform);var source = child.AddComponent<AudioSource>();
        source.transform.position = position;
        source.clip = clip;
        source.volume = Mathf.Clamp01(volume)*GameBootstrap.Instance.Settings.Current.sfxVolume;
        source.spatialBlend = 1f;
        source.maxDistance = 100f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.dopplerLevel = 0f;
        source.Play();
        Destroy(child, clip.length);
    }

    private bool TryGetPlayableClip(AudioManager.SoundId soundId, out AudioClip clip)
    {
        if (!clips.TryGetValue(soundId, out clip)) { Debug.LogWarning("Missing SFX clip: " + soundId); return false; }
        float last;
        if (lastPlayTime.TryGetValue(soundId, out last) && Time.unscaledTime - last < 0.05f) return false;
        lastPlayTime[soundId] = Time.unscaledTime;
        return true;
    }

    private AudioSource CreateSource(string sourceName, bool loop)
    {
        var child = new GameObject(sourceName);
        child.transform.SetParent(transform);
        var source = child.AddComponent<AudioSource>();
        source.loop = loop;
        return source;
    }

    private void ApplyVolumes(GameSettings settings)
    {
        foreach(var pair in voiceGains)if(pair.Key!=null)pair.Key.volume=pair.Value*settings.sfxVolume;
        bgmSource.volume = settings.bgmVolume;
        sfxSource.volume = settings.sfxVolume;
        if (mixer != null)
        {
            mixer.SetFloat("BGMVolume", LinearToDecibels(settings.bgmVolume));
            mixer.SetFloat("SFXVolume", LinearToDecibels(settings.sfxVolume));
        }
    }

    private static float LinearToDecibels(float value) { return value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f; }
}
