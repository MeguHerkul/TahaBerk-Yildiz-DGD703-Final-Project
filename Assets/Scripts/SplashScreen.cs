using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Studio splash: the letters of the studio name fade in one by one while rising slightly,
/// and the letter spacing slowly closes. At the same time the loading bar fills up.
/// When the bar is full, the bar and the logo punch, then the screen fades out and the Main Menu opens.
/// The Main Menu scene loads in the background while the animation plays.
/// </summary>
public class SplashScreen : MonoBehaviour
{
    [Header("Logo")]
    [SerializeField] private TMP_Text logo;
    [SerializeField] private float riseDistance = 40f;
    [SerializeField] private float letterDuration = 0.8f;
    [SerializeField] private float letterDelay = 0.15f;
    [SerializeField] private float startSpacing = 70f;
    [SerializeField] private float endSpacing = 25f;

    [Header("Loading bar")]
    [SerializeField] private CanvasGroup loadingBar;   // the whole bar (track + fill)
    [SerializeField] private Image loadingBarFill;     // Image Type = Filled, Fill Method = Horizontal
    [SerializeField] private float barStart = 0.4f;
    [SerializeField] private float barFillTime = 2.5f;

    [Header("End")]
    [SerializeField] private CanvasGroup screen;       // fades the whole screen out
    [SerializeField] private float holdTime = 0.5f;
    [SerializeField] private float fadeOutTime = 0.6f;
    [SerializeField] private string nextScene = "MainMenu";
    [SerializeField] private AudioClip doneSound;      // soft swell + chime when the bar fills up

    private float[] offsets;   // how far below its place each letter is
    private float[] alphas;    // how visible each letter is (0..1)
    private float spacing;
    private TMP_MeshInfo[] originalMesh;
    private AsyncOperation loading;
    private Sequence intro;

    private void Start()
    {
        // Load the next scene in the background, but don't show it yet.
        loading = SceneManager.LoadSceneAsync(nextScene);
        loading.allowSceneActivation = false;

        spacing = startSpacing;
        ApplySpacing();
        int count = logo.textInfo.characterCount;
        offsets = new float[count];
        alphas = new float[count];

        loadingBar.alpha = 0f;
        loadingBarFill.fillAmount = 0f;

        intro = DOTween.Sequence();

        // 1) Logo: letters fade in and rise, spacing closes.
        float revealTime = (count - 1) * letterDelay + letterDuration;
        intro.Insert(0f, DOTween.To(() => spacing, v => spacing = v, endSpacing, revealTime + 0.4f).SetEase(Ease.OutCubic));
        for (int i = 0; i < count; i++)
        {
            int index = i;
            offsets[index] = riseDistance;
            float start = i * letterDelay;
            intro.Insert(start, DOTween.To(() => offsets[index], v => offsets[index] = v, 0f, letterDuration).SetEase(Ease.OutCubic));
            intro.Insert(start, DOTween.To(() => alphas[index], v => alphas[index] = v, 1f, letterDuration).SetEase(Ease.OutQuad));
        }

        // 2) Loading bar: appears, then fills from empty to full.
        intro.Insert(barStart, loadingBar.DOFade(1f, 0.4f));
        intro.Insert(barStart, loadingBarFill.DOFillAmount(1f, barFillTime).SetEase(Ease.InOutSine));

        // 3) "Done": when the bar is full, the bar and the logo punch.
        float done = barStart + barFillTime;
        // The sound starts with a short swell, so it begins a little before the punch.
        if (doneSound != null) intro.InsertCallback(Mathf.Max(0f, done - 0.22f), PlayDoneSound);
        intro.Insert(done, loadingBar.transform.DOPunchScale(new Vector3(0.06f, 0.6f, 0f), 0.4f, 6, 0.5f));
        intro.Insert(done, logo.transform.DOPunchScale(Vector3.one * 0.08f, 0.4f, 6, 0.5f));

        // 4) Hold, fade the whole screen out, then open the Main Menu.
        intro.AppendInterval(holdTime);
        intro.Append(screen.DOFade(0f, fadeOutTime).SetEase(Ease.InQuad));
        intro.OnComplete(() => loading.allowSceneActivation = true);
    }

    private void PlayDoneSound()
    {
        AudioListener.volume = GameSettings.MasterVolume;
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.PlayOneShot(doneSound, GameSettings.SfxVolume * 0.8f);
    }

    private void ApplySpacing()
    {
        // Changing the spacing moves the letters, so rebuild the mesh and remember the new positions.
        logo.characterSpacing = spacing;
        logo.ForceMeshUpdate();
        originalMesh = logo.textInfo.CopyMeshInfoVertexData();
    }

    private void LateUpdate()
    {
        if (offsets == null) return;
        ApplySpacing();

        TMP_TextInfo info = logo.textInfo;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            if (!ch.isVisible) continue;

            int mat = ch.materialReferenceIndex;
            int v = ch.vertexIndex;
            Vector3[] source = originalMesh[mat].vertices;
            Vector3[] target = info.meshInfo[mat].vertices;
            Color32[] colors = info.meshInfo[mat].colors32;
            byte a = (byte)(alphas[i] * 255f);

            for (int j = 0; j < 4; j++)
            {
                target[v + j] = source[v + j] + Vector3.down * offsets[i];
                colors[v + j].a = a;
            }
        }
        logo.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
    }

    private void OnDestroy()
    {
        // The logo may already be destroyed here, so kill the sequence itself instead of using the logo.
        if (intro != null && intro.IsActive()) intro.Kill();
    }
}
