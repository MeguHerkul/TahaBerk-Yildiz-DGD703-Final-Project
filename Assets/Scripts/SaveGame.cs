using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Save / Continue with PlayerPrefs. The game is saved when the player reaches a checkpoint and when
/// they go back to the main menu: last checkpoint, lives, coins, stars and which coins/stars are already taken.
/// A finished run (win or game over) deletes the save. The main menu shows Continue only when a save exists.
/// </summary>
public static class SaveGame
{
    public const string HasGame = "Save_HasGame";
    private const string CheckpointKey = "Save_Checkpoint";
    private const string LivesKey = "Save_Lives";
    private const string CoinsKey = "Save_Coins";
    private const string StarsKey = "Save_Stars";
    private const string TowardKey = "Save_Toward";
    private const string TakenKey = "Save_Taken";

    public static readonly string[] AllKeys = { HasGame, CheckpointKey, LivesKey, CoinsKey, StarsKey, TowardKey, TakenKey };

    // ids of coins / stars picked up in this run (loaded ones + new ones)
    private static readonly HashSet<string> taken = new HashSet<string>();

    public static bool Exists => PlayerPrefs.HasKey(HasGame);

    /// <summary>A collectible's id is its position in the level (they never move).</summary>
    public static string IdOf(Vector3 p) =>
        Mathf.RoundToInt(p.x * 10f) + "_" + Mathf.RoundToInt(p.y * 10f) + "_" + Mathf.RoundToInt(p.z * 10f);

    public static void MarkTaken(Vector3 position) => taken.Add(IdOf(position));
    public static bool IsTaken(Vector3 position) => taken.Contains(IdOf(position));

    /// <summary>Start of the game scene: read the save (or start clean).</summary>
    public static bool Load(out Vector3 checkpoint, out int lives, out int coins, out int stars, out int toward)
    {
        taken.Clear();
        checkpoint = Vector3.zero; lives = coins = stars = toward = 0;
        if (!Exists) return false;

        string[] p = PlayerPrefs.GetString(CheckpointKey, "").Split(';');
        if (p.Length == 3)
            checkpoint = new Vector3(F(p[0]), F(p[1]), F(p[2]));
        lives = PlayerPrefs.GetInt(LivesKey, 3);
        coins = PlayerPrefs.GetInt(CoinsKey, 0);
        stars = PlayerPrefs.GetInt(StarsKey, 0);
        toward = PlayerPrefs.GetInt(TowardKey, 0);
        foreach (string id in PlayerPrefs.GetString(TakenKey, "").Split('|'))
            if (id.Length > 0) taken.Add(id);
        return p.Length == 3;
    }

    public static void Save(Vector3 checkpoint, int lives, int coins, int stars, int toward)
    {
        PlayerPrefs.SetInt(HasGame, 1);
        PlayerPrefs.SetString(CheckpointKey, S(checkpoint.x) + ";" + S(checkpoint.y) + ";" + S(checkpoint.z));
        PlayerPrefs.SetInt(LivesKey, lives);
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.SetInt(StarsKey, stars);
        PlayerPrefs.SetInt(TowardKey, toward);
        PlayerPrefs.SetString(TakenKey, string.Join("|", taken));
        PlayerPrefs.Save();
        Debug.Log("[SaveGame] saved at " + checkpoint + ", lives " + lives + ", coins " + coins + ", stars " + stars);
    }

    public static void Delete()
    {
        foreach (string key in AllKeys) PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
        taken.Clear();
    }

    private static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    private static string S(float f) => f.ToString("R", CultureInfo.InvariantCulture);
}
