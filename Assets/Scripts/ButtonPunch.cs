using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Button feel (as in the Figma hover state): grows a little when the mouse is over it or when it is
/// selected with the keyboard / gamepad, shrinks back when left, and "punches" (quick bouncy scale) when clicked.
/// Add this component to any GameObject that has a Button. Works while the game is paused.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private Vector3 punchStrength = new Vector3(0.2f, 0.2f, 0f);
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private int vibrato = 8;
    [SerializeField] private float elasticity = 0.8f;

    private Button button;
    private bool hovered, selected;

    private float Current => (hovered || selected) && button.interactable ? hoverScale : 1f;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Punch);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Punch);
        hovered = selected = false;
        transform.DOKill();
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; Resize(); }

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
        selected = false;   // a mouse click also selects; don't stay big after the mouse leaves
        Resize();
    }

    public void OnSelect(BaseEventData e) { selected = true; Resize(); }
    public void OnDeselect(BaseEventData e) { selected = false; Resize(); }

    private void Resize()
    {
        transform.DOKill();
        transform.DOScale(Current, 0.15f).SetEase(Ease.OutBack).SetUpdate(true);
        bool active = (hovered || selected) && button.interactable;
        if (active && !wasActive) AudioManager.Play(AudioManager.Sound.UIHover, 0.04f);
        wasActive = active;
        HoverIcon icon = GetComponentInChildren<HoverIcon>();
        if (icon != null) icon.Play((hovered || selected) && button.interactable);
    }

    private bool wasActive;

    private void Punch()
    {
        AudioManager.Play(AudioManager.Sound.UIClick);
        // Stop any running tween and reset, so fast clicks don't make the button grow.
        transform.DOKill();
        transform.localScale = Vector3.one * Current;
        transform.DOPunchScale(punchStrength, duration, vibrato, elasticity).SetUpdate(true);
    }
}
