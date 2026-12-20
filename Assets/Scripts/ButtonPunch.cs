using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Juice: every click punches the button (DOPunchScale) and plays the click sound.
/// Add it to any Button. Works while the game is paused (SetUpdate(true)).
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private Vector3 punch = new Vector3(0.18f, 0.18f, 0f);
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private int vibrato = 8;

    private Button button;
    private Vector3 baseScale;

    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
        button.onClick.AddListener(Punch);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(Punch);
        transform.DOKill();
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
    }

    public void Punch()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOPunchScale(punch, duration, vibrato, 0.6f).SetUpdate(true);
        AudioManager.PlayClick();
    }
}
