using DG.Tweening;
using UnityEngine;

/// <summary>
/// Main menu background: the real level behind the menu.
/// Intro ("Press any button"): from a black screen the camera falls from the sky towards the floating islands,
/// then slowly circles the hub. When the menu opens, the camera turns a bit so the islands sit on the right
/// and the buttons (left side) stay readable.
/// Put it on the menu camera.
/// </summary>
public class MenuBackdrop : MonoBehaviour
{
    [SerializeField] private Transform focus;          // point the camera looks at (the hub)
    [SerializeField] private CanvasGroup blackScreen;  // full-screen black, fades out at the start
    [SerializeField] private float radius = 15f;
    [SerializeField] private float height = 6f;
    [SerializeField] private float orbitSpeed = 4f;    // degrees per second
    [SerializeField] private float fallHeight = 45f;
    [SerializeField] private float fallTime = 3f;
    [SerializeField] private float menuShift = 5f;     // how far the view slides when the menu opens

    private float angle = -20f;
    private float fall = 1f;    // 1 = high in the sky, 0 = on the orbit
    private float shift;
    private Tween shiftTween;

    private void Start()
    {
        if (blackScreen != null)
        {
            blackScreen.alpha = 1f;
            blackScreen.DOFade(0f, 1.2f).SetDelay(0.2f).SetEase(Ease.InQuad).SetTarget(this);
        }
        DOTween.To(() => fall, v => fall = v, 0f, fallTime).SetEase(Ease.OutCubic).SetTarget(this);
        Place();
    }

    private void OnDestroy() => DOTween.Kill(this);

    /// <summary>Called by MainMenu when the buttons appear.</summary>
    public void OnMenuOpened()
    {
        shiftTween?.Kill();
        shiftTween = DOTween.To(() => shift, v => shift = v, menuShift, 1.2f).SetEase(Ease.InOutCubic).SetTarget(this);
    }

    private void LateUpdate()
    {
        angle += orbitSpeed * Time.deltaTime;
        Place();
    }

    private void Place()
    {
        Vector3 orbit = focus.position + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, height, -radius);
        // falling: start high above (a bit closer to the centre), end on the orbit
        Vector3 sky = focus.position + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, fallHeight, -radius * 0.35f);
        transform.position = Vector3.Lerp(orbit, sky, fall);
        Vector3 look = focus.position;
        transform.rotation = Quaternion.LookRotation(look - transform.position);
        // slide the view: look a bit to the left so the islands sit on the right
        look -= transform.right * shift;
        transform.rotation = Quaternion.LookRotation(look - transform.position);
    }
}
