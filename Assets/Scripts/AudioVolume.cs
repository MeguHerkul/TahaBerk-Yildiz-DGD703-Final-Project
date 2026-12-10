using UnityEngine;

/// <summary>
/// Put this next to an AudioSource (music or a sound effect).
/// It scales the source's volume by the Music or SFX volume from the Settings panel.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioVolume : MonoBehaviour
{
    public enum Channel { Music, Sfx }

    [SerializeField] private Channel channel = Channel.Sfx;

    private AudioSource source;
    private float baseVolume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume;   // the volume set in the Inspector
    }

    private void OnEnable()
    {
        GameSettings.VolumeChanged += Apply;
        Apply();
    }

    private void OnDisable()
    {
        GameSettings.VolumeChanged -= Apply;
    }

    private void Apply()
    {
        float setting = channel == Channel.Music ? GameSettings.MusicVolume : GameSettings.SfxVolume;
        source.volume = baseVolume * setting;
    }
}
