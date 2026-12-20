
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverDarken : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Hover Background")]
    [SerializeField] private Image backgroundImage;

    [Header("Effect Settings")]
    [SerializeField, Range(0f, 1f)]
    private float darkenAmount = 0.55f;

    [SerializeField]
    private float transitionSpeed = 8f;

    private Color originalColor;
    private Color targetColor;

    private void Awake()
    {
        if (backgroundImage == null)
            backgroundImage = GetComponent<Image>();

        if (backgroundImage == null)
        {
            Debug.LogError("Background Image is missing!");
            return;
        }

        originalColor = backgroundImage.color;
        targetColor = originalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetColor = new Color(
            originalColor.r * darkenAmount,
            originalColor.g * darkenAmount,
            originalColor.b * darkenAmount,
            originalColor.a
        );
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetColor = originalColor;
    }

    private void Update()
    {
        if (backgroundImage == null) return;

        backgroundImage.color = Color.Lerp(
            backgroundImage.color,
            targetColor,
            Time.unscaledDeltaTime * transitionSpeed
        );
    }
}
