using TMPro;
using UnityEngine;

/// <summary>
/// Game logo, chunky cartoon style: every letter has its own fixed tilt, size and height so the word looks
/// hand-placed, and a second copy of the text behind it (the "back" layer, thick plate + 3D depth)
/// gets the exact same letter layout. One letter (the O) is replaced by a game coin that spins now and then.
/// The whole logo bobs slowly and the letters wobble very slightly.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LogoFloat : MonoBehaviour
{
    [SerializeField] private TMP_Text back;   // plate layer, same text, drawn behind
    [SerializeField] private float[] tilt = { -7f, 4f, -3f, 6f, -5f, 5f, -4f, 3f, -6f };
    [SerializeField] private float[] size = { 1.12f, 0.94f, 1.05f, 0.96f, 1.08f, 1.0f, 1.07f, 0.94f, 1.06f };
    [SerializeField] private float[] lift = { 6f, -6f, 8f, -3f, 4f, -4f, 6f, -6f, 2f };
    [SerializeField] private float bob = 5f;       // whole logo float distance
    [SerializeField] private float wobble = 1.5f;  // degrees each letter rocks

    [SerializeField] private float speed = 1.4f;

    [Header("Letter swap")]
    [SerializeField] private RectTransform swap;     // drawn instead of one letter (the coin)
    [SerializeField] private int swapLetter = 2;     // index of the visible letter it replaces (O)
    [SerializeField] private float swapSize = 1.25f; // size compared to the letter height
    [SerializeField] private float spinEvery = 3.5f; // seconds between pops
    [SerializeField] private float spinTime = 0.45f;

    private TMP_Text text;
    private RectTransform rt, backRt;
    private Vector2 start, backStart;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        rt = text.rectTransform; start = rt.anchoredPosition;
        if (back != null) { backRt = back.rectTransform; backStart = backRt.anchoredPosition; back.text = text.text; }
    }

    private void LateUpdate()
    {
        if (text == null) Awake();   // after a script reload during play mode
        float time = Time.unscaledTime * speed;
        Vector2 up = Vector2.up * Mathf.Sin(time * 0.6f) * bob;
        rt.anchoredPosition = start + up;
        if (back != null) backRt.anchoredPosition = backStart + up;

        Shape(text, time, true);
        if (back != null) Shape(back, time, false);
    }

    private void Shape(TMP_Text t, float time, bool front)
    {
        t.ForceMeshUpdate();
        TMP_TextInfo info = t.textInfo;
        int k = 0;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            if (!ch.isVisible) continue;
            Vector3[] v = info.meshInfo[ch.materialReferenceIndex].vertices;
            int vi = ch.vertexIndex;
            Vector3 center = (v[vi] + v[vi + 2]) * 0.5f;
            float angle = Pick(tilt, k) + Mathf.Sin(time + k * 0.9f) * wobble;
            float scale = Pick(size, k, 1f);
            Vector3 offset = new Vector3(0f, Pick(lift, k), 0f);
            Matrix4x4 m = Matrix4x4.TRS(offset, Quaternion.Euler(0, 0, angle), Vector3.one * scale);
            for (int j = 0; j < 4; j++)
                v[vi + j] = m.MultiplyPoint3x4(v[vi + j] - center) + center;

            if (swap != null && k == swapLetter)
            {
                // hide the letter on both layers; the swap object has its own plate
                Color32[] c = info.meshInfo[ch.materialReferenceIndex].colors32;
                for (int j = 0; j < 4; j++) c[vi + j].a = 0;
            }
            if (front && swap != null && k == swapLetter)
            {
                float h = (ch.topRight.y - ch.bottomLeft.y) * scale * swapSize;
                Vector3 glyphCenter = new Vector3((ch.bottomLeft.x + ch.topRight.x) * 0.5f, (ch.bottomLeft.y + ch.topRight.y) * 0.5f, 0f);
                swap.localPosition = glyphCenter + offset;
                swap.localRotation = Quaternion.Euler(0, 0, angle);
                swap.sizeDelta = new Vector2(h, h);
                float cycle = Mathf.Repeat(Time.unscaledTime, spinEvery);
                // every few seconds: a quick pop and a little twist
                float p = cycle < spinTime ? Mathf.Sin(cycle / spinTime * Mathf.PI) : 0f;
                swap.localScale = Vector3.one * (1f + p * 0.16f);
                swap.localRotation = Quaternion.Euler(0, 0, angle + p * 14f);
            }
            k++;
        }
        t.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
    }

    private static float Pick(float[] a, int i, float fallback = 0f) => a != null && a.Length > 0 ? a[i % a.Length] : fallback;
}
