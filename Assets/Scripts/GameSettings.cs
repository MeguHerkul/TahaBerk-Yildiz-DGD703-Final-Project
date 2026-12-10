using System;
using UnityEngine;

/// <summary>
/// Player settings (volumes and graphics quality), saved with PlayerPrefs.
/// The Settings panel writes them; AudioVolume and the game read them.
/// </summary>
public static class GameSettings
{
    private const string MasterKey = "Settings_MasterVolume";
    private const string MusicKey = "Settings_MusicVolume";
    private const string SfxKey = "Settings_SfxVolume";
    private const string QualityKey = "Settings_Quality";

    /// <summary>Called when a volume changes, so playing sounds can update.</summary>
    public static event Action VolumeChanged;

    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat(MasterKey, 1f);
        set
        {
            PlayerPrefs.SetFloat(MasterKey, value);
            AudioListener.volume = value;   // master volume of every sound in the game
            VolumeChanged?.Invoke();
        }
    }

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicKey, 0.8f);
        set
        {
            PlayerPrefs.SetFloat(MusicKey, value);
            VolumeChanged?.Invoke();
        }
    }

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat(SfxKey, 1f);
        set
        {
            PlayerPrefs.SetFloat(SfxKey, value);
            VolumeChanged?.Invoke();
        }
    }

    public static int Quality
    {
        get => PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        set
        {
            PlayerPrefs.SetInt(QualityKey, value);
            QualitySettings.SetQualityLevel(value, true);
        }
    }

    private const string ResolutionKey = "Settings_Resolution";   // "1920x1080"
    private const string FullscreenKey = "Settings_Fullscreen";

    /// <summary>Screen sizes the monitor supports, biggest last, without duplicates (refresh rates ignored).</summary>
    public static Vector2Int[] Resolutions()
    {
        var list = new System.Collections.Generic.List<Vector2Int>();
        foreach (Resolution r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (!list.Contains(size)) list.Add(size);
        }
        if (list.Count == 0) list.Add(new Vector2Int(Screen.width, Screen.height));
        return list.ToArray();
    }

    public static Vector2Int Resolution
    {
        get
        {
            string saved = PlayerPrefs.GetString(ResolutionKey, "");
            string[] parts = saved.Split('x');
            if (parts.Length == 2 && int.TryParse(parts[0], out int w) && int.TryParse(parts[1], out int h))
                return new Vector2Int(w, h);
            return new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
        }
        set
        {
            PlayerPrefs.SetString(ResolutionKey, value.x + "x" + value.y);
            ApplyScreen();
        }
    }

    public static bool Fullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            ApplyScreen();
        }
    }

    private static void ApplyScreen()
    {
        Vector2Int size = Resolution;
        Screen.SetResolution(size.x, size.y, Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
    }

    /// <summary>Apply the saved settings once when the game starts.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySaved()
    {
        AudioListener.volume = MasterVolume;
        if (PlayerPrefs.HasKey(QualityKey))
        {
            QualitySettings.SetQualityLevel(Quality, true);
        }
        if (!Application.isEditor && (PlayerPrefs.HasKey(ResolutionKey) || PlayerPrefs.HasKey(FullscreenKey)))
        {
            ApplyScreen();
        }
    }
}
