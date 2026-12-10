using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Between places (guide teleports, retry, menu ↔ game): a black screen where the white silhouette
/// of our character runs from left to right along the bottom, then jumps off the right edge
/// while the screen opens up again.
/// The runner is the real 3D model (white unlit material) filmed by a small camera into a RenderTexture.
/// Survives scene loads while it is playing.
/// </summary>
public class TransitionScreen : MonoBehaviour
{
    public static TransitionScreen Instance { get; private set; }

    [SerializeField] private GameObject screen;            // the canvas
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform runner;         // RawImage showing the runner camera
    [SerializeField] private Camera runnerCamera;
    [SerializeField] private Animator runnerAnimator;
    [SerializeField] private float coverTime = 0.15f;
    [SerializeField] private float runTime = 0.8f;
    [SerializeField] private float jumpTime = 0.4f;
    [SerializeField] private float startX = -180f;
    [SerializeField] private float jumpFromX = 1450f;
    [SerializeField] private float groundY = 30f;

    public bool Busy { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        screen.SetActive(false);
        runnerCamera.enabled = false;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        DOTween.Kill(this);
    }

    /// <summary>Cover the screen, run <paramref name="middle"/> while hidden, then reveal and call <paramref name="done"/>.</summary>
    public void Play(Action middle, Action done)
    {
        if (Busy) return;
        StartCoroutine(Run(middle, null, done));
    }

    public void LoadScene(string sceneName)
    {
        if (Busy) return;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        StartCoroutine(Run(null, sceneName, null));
    }

    private IEnumerator Run(Action middle, string sceneName, Action done)
    {
        Busy = true;
        screen.SetActive(true);
        runnerCamera.enabled = true;
        runnerAnimator.Play("Run", 0, 0f);
        runner.anchoredPosition = new Vector2(startX, groundY);
        group.alpha = 0f;
        AudioManager.Play(AudioManager.Sound.Teleport);

        yield return group.DOFade(1f, coverTime).SetUpdate(true).SetTarget(this).WaitForCompletion();
        middle?.Invoke();
        AsyncOperation load = sceneName != null ? SceneManager.LoadSceneAsync(sceneName) : null;

        // Run across; if the scene is still loading, keep running on the spot before the jump.
        float t = 0f;
        while (t < runTime || (load != null && !load.isDone))
        {
            t += Time.unscaledDeltaTime;
            float x = Mathf.Lerp(startX, jumpFromX, Mathf.Clamp01(t / runTime));
            float hop = Mathf.Abs(Mathf.Sin(t * 16f)) * 6f;     // a tiny bounce with the steps
            runner.anchoredPosition = new Vector2(x, groundY + hop);
            yield return null;
        }

        // Jump off the right edge; the screen opens while it is in the air.
        runnerAnimator.Play("Jump", 0, 0f);
        AudioManager.Play(AudioManager.Sound.Jump);
        Sequence leave = DOTween.Sequence().SetUpdate(true).SetTarget(this)
            .Append(runner.DOJumpAnchorPos(new Vector2(2200f, groundY + 120f), 260f, 1, jumpTime).SetEase(Ease.Linear))
            .Insert(jumpTime * 0.35f, group.DOFade(0f, jumpTime * 0.75f));
        yield return leave.WaitForCompletion();

        screen.SetActive(false);
        runnerCamera.enabled = false;
        Busy = false;
        done?.Invoke();
    }
}
