using DG.Tweening;
using UnityEngine;

/// <summary>
/// Music and sound effects of a scene (one in MainMenu, one in Game).
/// Other scripts call AudioManager.Play(Sound.Coin) etc. Music and SFX follow the volume sliders
/// in Settings (Master is the AudioListener volume, set by GameSettings).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public enum Sound
    {
        Jump, Land, Coin, Star, LifeUp, Checkpoint, Hurt, Spring, Lever, Chest, Button,
        Dialogue, Teleport, UIHover, UIClick, UIOpen, UIClose, UISwitch, Win, Lose,
        FlagRaise, Slide, Pop, MenuStart, Vanish
    }

    private static AudioManager instance;

    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip winMusic;               // loops on the Level Clear screen after the jingle
    [SerializeField] private AudioClip loseMusic;              // loops on the Game Over screen after the jingle
    [SerializeField] private float musicLevel = 0.5f;          // music is a bit quieter than the effects
    [SerializeField] private AudioClip ambience;               // quiet birds in the background (follows the SFX volume)
    [SerializeField] private float ambienceLevel = 0.25f;
    [SerializeField] private AudioClip[] sounds;               // in the order of the Sound enum
    [SerializeField] private float[] levels;                   // per sound loudness (optional)

    private AudioSource musicSource, sfxSource, ambienceSource;

    private void Awake()
    {
        instance = this;
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.ignoreListenerPause = true;
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.ignoreListenerPause = true;
        ambienceSource = gameObject.AddComponent<AudioSource>();
        ambienceSource.clip = ambience;
        ambienceSource.loop = true;
        ambienceSource.playOnAwake = false;
        AudioListener.volume = GameSettings.MasterVolume;
        Apply();
        if (music != null) musicSource.Play();
        if (ambience != null) ambienceSource.Play();
    }

    private void OnEnable() => GameSettings.VolumeChanged += Apply;
    private void OnDisable() => GameSettings.VolumeChanged -= Apply;

    private void OnDestroy()
    {
        if (instance == this) instance = null;
        DOTween.Kill(this);
    }

    private void Apply()
    {
        musicSource.volume = GameSettings.MusicVolume * musicLevel;
        sfxSource.volume = GameSettings.SfxVolume;
        ambienceSource.volume = GameSettings.SfxVolume * ambienceLevel;
    }

    /// <summary>Play a sound effect. pitchRange adds a little random pitch so repeated sounds don't feel robotic.</summary>
    public static void Play(Sound sound, float pitchRange = 0f)
    {
        if (instance == null) return;
        int i = (int)sound;
        if (instance.sounds == null || i >= instance.sounds.Length || instance.sounds[i] == null) return;
        float level = instance.levels != null && i < instance.levels.Length && instance.levels[i] > 0f ? instance.levels[i] : 1f;
        instance.sfxSource.pitch = 1f + Random.Range(-pitchRange, pitchRange);
        instance.sfxSource.PlayOneShot(instance.sounds[i], level);
    }


    /// <summary>Level Clear / Game Over: after the jingle, start the result loop.</summary>
    public static void PlayResultMusic(bool won, float delay)
    {
        if (instance == null) return;
        AudioClip clip = won ? instance.winMusic : instance.loseMusic;
        if (clip == null) return;
        DOVirtual.DelayedCall(delay, () =>
        {
            if (instance == null) return;
            instance.musicSource.DOKill();
            instance.musicSource.clip = clip;
            instance.musicSource.volume = GameSettings.MusicVolume * instance.musicLevel;
            instance.musicSource.Play();
        }, true).SetTarget(instance);
    }

    /// <summary>Fade the music out (result screens).</summary>
    public static void StopMusic(float time = 0.6f)
    {
        if (instance == null || !instance.musicSource.isPlaying) return;
        DOTween.To(() => instance.musicSource.volume, v => instance.musicSource.volume = v, 0f, time)
            .SetUpdate(true).SetTarget(instance.musicSource).OnComplete(() => instance.musicSource.Stop());
    }
}
