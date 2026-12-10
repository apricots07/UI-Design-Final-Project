
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class UIButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Hover Effect")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float animationSpeed = 12f;

    [Header("Click Effect")]
    [SerializeField] private float pressedScale = 0.94f;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private Button button;
    private bool isHovered;

    private void Awake()
    {
        button = GetComponent<Button>();

        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime)
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;

        isHovered = true;
        targetScale = originalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
       

        targetScale = originalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;

        
        targetScale = originalScale * pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        

        targetScale = isHovered
            ? originalScale * hoverScale
            : originalScale;
    }

    private void OnDisable()
    {
        

        transform.localScale = originalScale;
        targetScale = originalScale;
    }
}
