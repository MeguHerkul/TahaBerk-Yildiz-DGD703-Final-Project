using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The rules of a run: lives, coins and stars.
/// Start with 3 lives. Falling or a trap = -1 life. Every 10 coins = +1 life. 0 lives = game over.
/// The goal flag opens with at least 2 of the 3 stars.
/// The HUD listens to the events below.
/// </summary>
public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }

    public event Action Changed;          // any number changed (HUD refresh)
    public event Action LifeLost;
    public event Action LifeGained;       // from collecting coins
    public event Action StarsEnoughNow;   // the goal flag opens
    public event Action GameOver;
    public event Action Won;

    [SerializeField] private int startLives = 3;
    [SerializeField] private int coinsPerLife = 10;
    [SerializeField] private int starsToWin = 2;
    [SerializeField] private int totalStars = 3;

    public int Lives { get; private set; }
    public int Coins { get; private set; }
    public int CoinsTowardLife => coinsTowardLife;
    public int CoinsPerLife => coinsPerLife;
    public int Stars { get; private set; }
    public int StarsToWin => starsToWin;
    public int TotalStars => totalStars;
    public bool HasEnoughStars => Stars >= starsToWin;
    public bool IsOver { get; private set; }

    private int coinsTowardLife;

    /// <summary>True when the run was continued from a save; the player starts at LoadedCheckpoint.</summary>
    public bool Continued { get; private set; }
    public Vector3 LoadedCheckpoint { get; private set; }

    private void Awake()
    {
        Instance = this;
        Lives = startLives;
        if (SaveGame.Load(out Vector3 checkpoint, out int lives, out int coins, out int stars, out int toward))
        {
            Continued = true;
            LoadedCheckpoint = checkpoint;
            Lives = Mathf.Max(1, lives);
            Coins = coins;
            Stars = stars;
            coinsTowardLife = toward;
        }
    }

    /// <summary>Checkpoints and the pause menu call this.</summary>
    public void SaveProgress(Vector3 checkpoint)
    {
        if (IsOver) return;
        SaveGame.Save(checkpoint, Lives, Coins, Stars, coinsTowardLife);
    }

    private void OnEnable()
    {
        Collectible.Collected += OnCollected;
    }

    private void OnDisable()
    {
        Collectible.Collected -= OnCollected;
    }

    private void OnCollected(Collectible.Kind kind)
    {
        if (IsOver) return;
        if (kind == Collectible.Kind.Coin)
        {
            Coins++;
            coinsTowardLife++;
            if (coinsTowardLife >= coinsPerLife)
            {
                coinsTowardLife = 0;
                Lives++;
                LifeGained?.Invoke();
                AudioManager.Play(AudioManager.Sound.LifeUp);
            }
        }
        else
        {
            Stars++;
            if (Stars == starsToWin) StarsEnoughNow?.Invoke();
        }
        Changed?.Invoke();
    }

    /// <summary>Called by the player when hurt. Returns false when that was the last life.</summary>
    public bool LoseLife()
    {
        if (IsOver) return false;
        Lives = Mathf.Max(0, Lives - 1);
        LifeLost?.Invoke();
        Changed?.Invoke();
        if (Lives > 0) return true;

        IsOver = true;
        SaveGame.Delete();   // the run is over, Continue goes away
        Debug.Log("[GameState] game over");
        GameOver?.Invoke();
        if (GameOver == null) Invoke(nameof(Restart), 2f);   // until the Game Over screen exists
        return false;
    }

    public void Win()
    {
        if (IsOver) return;
        IsOver = true;
        SaveGame.Delete();
        Debug.Log("[GameState] win with " + Stars + " stars and " + Coins + " coins");
        Won?.Invoke();
        if (Won == null) Invoke(nameof(BackToMenu), 3f);       // until the Win screen exists
    }

    public void Restart()
    {
        Go(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Go("MainMenu");
    }

    private static void Go(string scene)
    {
        if (TransitionScreen.Instance != null) TransitionScreen.Instance.LoadScene(scene);
        else SceneManager.LoadScene(scene);
    }
}
