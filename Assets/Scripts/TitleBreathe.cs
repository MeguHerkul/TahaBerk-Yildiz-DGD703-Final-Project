using DG.Tweening;
using UnityEngine;

/// <summary>
/// Slowly scales the object up and down forever, like it is breathing.
/// Put it on the game title text/logo in the Main Menu.
/// </summary>
public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.06f;
    [SerializeField] private float duration = 1.4f;

    private Vector3 startScale;

    private void Awake()
    {
        startScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = startScale;
        transform.DOScale(startScale * scaleMultiplier, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = startScale;
    }
}
