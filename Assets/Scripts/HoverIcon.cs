using DG.Tweening;
using UnityEngine;

/// <summary>
/// Icon inside a menu button badge, built from separate parts, that animates while the button is
/// hovered / selected (Figma hover state). Only the right part moves:
/// lever - the stick swings to the other side; flag - the cloth flutters; island - floats, the tree sways;
/// parachute - swings from the top, the box follows. Works while the game is paused.
/// </summary>
public class HoverIcon : MonoBehaviour
{
    public enum Kind { Flag, Island, Lever, Parachute }

    [SerializeField] private Kind kind;
    [SerializeField] private RectTransform part;    // lever stick / flag cloth / island group / parachute group
    [SerializeField] private RectTransform part2;   // island tree / parachute box (optional)

    private Vector2 pos1, pos2;
    private Quaternion rot1, rot2;
    private bool playing;

    private void Awake()
    {
        pos1 = part.anchoredPosition; rot1 = part.localRotation;
        if (part2 != null) { pos2 = part2.anchoredPosition; rot2 = part2.localRotation; }
    }

    private void OnDisable()
    {
        playing = false;
        Kill();
        part.anchoredPosition = pos1; part.localRotation = rot1; part.localScale = Vector3.one;
        if (part2 != null) { part2.anchoredPosition = pos2; part2.localRotation = rot2; }
    }

    private void Kill()
    {
        part.DOKill();
        if (part2 != null) part2.DOKill();
    }

    private Tweener Rot(RectTransform t, Quaternion baseRot, float z, float time) =>
        t.DOLocalRotateQuaternion(baseRot * Quaternion.Euler(0, 0, z), time).SetUpdate(true);

    public void Play(bool on)
    {
        if (on == playing) return;
        playing = on;
        Kill();
        if (!on)
        {
            Rot(part, rot1, 0f, 0.25f).SetEase(Ease.OutBack);
            part.DOAnchorPos(pos1, 0.25f).SetUpdate(true);
            part.DOScale(1f, 0.2f).SetUpdate(true);
            if (part2 != null) { Rot(part2, rot2, 0f, 0.25f); part2.DOAnchorPos(pos2, 0.25f).SetUpdate(true); }
            return;
        }
        switch (kind)
        {
            case Kind.Lever:
                // pulled over to the other side with a little overshoot
                Rot(part, rot1, 50f, 0.3f).SetEase(Ease.OutBack, 2.2f);
                break;
            case Kind.Flag:
                // cloth flutters from the pole
                DOTween.Sequence().SetTarget(part).SetUpdate(true).SetLoops(-1, LoopType.Yoyo)
                    .Append(part.DOScale(new Vector3(0.82f, 1.06f, 1f), 0.16f).SetEase(Ease.InOutSine))
                    .Join(Rot(part, rot1, -7f, 0.16f).SetEase(Ease.InOutSine));
                break;
            case Kind.Island:
                DOTween.Sequence().SetTarget(part).SetUpdate(true).SetLoops(-1, LoopType.Yoyo)
                    .Append(part.DOAnchorPosY(pos1.y + 4f, 0.45f).SetEase(Ease.InOutSine));
                part2.localRotation = rot2 * Quaternion.Euler(0, 0, 8f);
                DOTween.Sequence().SetTarget(part2).SetUpdate(true).SetLoops(-1, LoopType.Yoyo)
                    .Append(Rot(part2, rot2, -8f, 0.45f).SetEase(Ease.InOutSine));
                break;
            case Kind.Parachute:
                part.localRotation = rot1 * Quaternion.Euler(0, 0, -9f);
                DOTween.Sequence().SetTarget(part).SetUpdate(true).SetLoops(-1, LoopType.Yoyo)
                    .Append(Rot(part, rot1, 9f, 0.55f).SetEase(Ease.InOutSine))
                    .Join(part.DOAnchorPosY(pos1.y - 3f, 0.55f).SetEase(Ease.InOutSine));
                // the box lags behind like a pendulum
                part2.localRotation = rot2 * Quaternion.Euler(0, 0, 7f);
                DOTween.Sequence().SetTarget(part2).SetUpdate(true).SetLoops(-1, LoopType.Yoyo).SetDelay(0.12f)
                    .Append(Rot(part2, rot2, -7f, 0.55f).SetEase(Ease.InOutSine));
                break;
        }
    }
}
