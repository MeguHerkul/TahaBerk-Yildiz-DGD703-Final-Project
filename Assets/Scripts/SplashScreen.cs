using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Studio splash: the letters of the studio name fade in one by one while rising slightly,
/// the letter spacing slowly closes, the logo holds, then everything fades out and the Main Menu opens.
/// The Main Menu scene loads in the background while the animation plays.
/// </summary>
public class SplashScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text logo;
    [SerializeField] private float riseDistance = 40f;
    [SerializeField] private float letterDuration = 0.8f;
    [SerializeField] private float letterDelay = 0.15f;
    [SerializeField] private float startSpacing = 70f;
    [SerializeField] private float endSpacing = 25f;
    [SerializeField] private float holdTime = 1f;
    [SerializeField] private float fadeOutTime = 0.6f;
    [SerializeField] private string nextScene = "MainMenu";

    private float[] offsets;   // how far below its place each letter is
    private float[] alphas;    // how visible each letter is (0..1)
    private float spacing;
    private float fade = 1f;   // fades the whole logo out at the end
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

        intro = DOTween.Sequence();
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
        intro.AppendInterval(holdTime);
        intro.Append(DOTween.To(() => fade, v => fade = v, 0f, fadeOutTime).SetEase(Ease.InQuad));
        intro.OnComplete(() => loading.allowSceneActivation = true);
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
            byte a = (byte)(alphas[i] * fade * 255f);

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
