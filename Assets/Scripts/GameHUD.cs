using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// In-game HUD, clean and flat: white icons and numbers with a dark outline.
/// Top-left: coin count on a plate tucked behind the life ring, and a white heart with the number of lives, inside a ring of 10 segments that fills
/// with every coin toward the next life.
/// Top-right: the 3 stars side by side (the real 3D star model rendered to a texture); missing ones are dark silhouettes.
/// Every change gets a little bounce. Hides while a dialogue, the pause menu or the result screen is open.
/// </summary>
public class GameHUD : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform lifeBadge;
    [SerializeField] private RectTransform lifeHeart;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private SegmentRing coinRing;
    [SerializeField] private RectTransform coinIcon;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private RawImage[] stars;
    [SerializeField] private Color missingStarColor = new Color(0.17f, 0.14f, 0.25f, 0.6f);

    private int shownLives = -1, shownCoins = -1, shownStars = -1;
    private bool hidden;

    private void Start()
    {
        GameState.Instance.Changed += Refresh;
        Refresh();
        DOTween.Sequence().SetTarget(this)
            .Append(lifeHeart.DOScale(1.1f, 0.12f).SetEase(Ease.OutQuad))
            .Append(lifeHeart.DOScale(1f, 0.25f).SetEase(Ease.OutBack))
            .AppendInterval(1.4f)
            .SetLoops(-1);
    }

    private void OnDestroy()
    {
        if (GameState.Instance != null) GameState.Instance.Changed -= Refresh;
        DOTween.Kill(this);
        foreach (var t in new Transform[] { lifeBadge, lifeHeart, coinIcon })
            if (t != null) t.DOKill();
        foreach (var s in stars) if (s != null) s.rectTransform.DOKill();
    }

    private void Update()
    {
        bool hide = (DialogueUI.Instance != null && DialogueUI.Instance.IsOpen) || PauseMenu.IsPaused
                    || GameState.Instance.IsOver;
        if (hide == hidden) return;
        hidden = hide;
        group.DOKill();
        group.DOFade(hide ? 0f : 1f, 0.2f).SetUpdate(true);
    }

    private static void Pop(RectTransform t, float amount)
    {
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * amount, 0.3f, 6, 0.6f);
    }

    private void Refresh()
    {
        GameState s = GameState.Instance;

        // Lives
        livesText.text = s.Lives.ToString();
        if (shownLives >= 0 && s.Lives != shownLives)
        {
            lifeBadge.DOKill(true);
            if (s.Lives > shownLives)
            {
                lifeBadge.DOPunchScale(Vector3.one * 0.25f, 0.5f, 6, 0.6f);
                lifeBadge.DOPunchRotation(new Vector3(0, 0, 15f), 0.6f, 8, 0.6f);
            }
            else lifeBadge.DOShakeAnchorPos(0.45f, 18f, 30, 90f, false, true);
        }
        shownLives = s.Lives;

        // Coins + the ring toward the next life
        coinText.text = s.Coins.ToString("000");
        if (shownCoins >= 0 && s.Coins != shownCoins)
        {
            Pop(coinIcon, 0.35f);
            Pop(coinText.rectTransform, 0.2f);
        }
        if (shownCoins >= 0 && s.Coins > shownCoins && s.CoinsTowardLife == 0)
        {
            // Just earned a life: show the ring full for a moment, then empty it.
            coinRing.Filled = coinRing.Segments;
            DOVirtual.DelayedCall(0.6f, () => coinRing.Filled = GameState.Instance.CoinsTowardLife).SetTarget(this);
        }
        else coinRing.Filled = s.CoinsTowardLife;
        shownCoins = s.Coins;

        // Stars
        for (int i = 0; i < stars.Length; i++)
        {
            RawImage star = stars[i];
            if (i >= s.Stars) { star.color = missingStarColor; continue; }
            star.color = Color.white;
            if (shownStars < 0 || i < shownStars) continue;
            RectTransform rt = star.rectTransform;
            rt.DOKill();
            rt.localScale = Vector3.zero;
            DOTween.Sequence().SetTarget(rt).SetDelay(0.35f)
                .Append(rt.DOScale(1.4f, 0.3f).SetEase(Ease.OutBack))
                .Join(rt.DOLocalRotate(new Vector3(0, 0, -360f), 0.45f, RotateMode.LocalAxisAdd).SetEase(Ease.OutCubic))
                .Append(rt.DOScale(1f, 0.15f));
        }
        shownStars = s.Stars;
    }
}
