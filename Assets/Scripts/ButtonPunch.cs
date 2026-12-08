using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Makes a UI Button "punch" (quick bouncy scale) every time it is clicked.
/// Add this component to any GameObject that has a Button.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private Vector3 punchStrength = new Vector3(0.2f, 0.2f, 0f);
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private int vibrato = 8;
    [SerializeField] private float elasticity = 0.8f;

    private Button button;
    private Vector3 startScale;

    private void Awake()
    {
        button = GetComponent<Button>();
        startScale = transform.localScale;
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Punch);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Punch);
        transform.DOKill();
        transform.localScale = startScale;
    }

    private void Punch()
    {
        // Stop any running punch and reset, so fast clicks don't make the button grow.
        transform.DOKill();
        transform.localScale = startScale;

        transform.DOPunchScale(punchStrength, duration, vibrato, elasticity)
            .SetUpdate(true); // keeps working while the game is paused (timeScale = 0)
    }
}
