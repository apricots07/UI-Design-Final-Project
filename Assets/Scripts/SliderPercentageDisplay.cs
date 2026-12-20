
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderPercentageDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text percentageText;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();

        if (slider == null || percentageText == null)
        {
            Debug.LogError("Slider or Percentage Text is missing!");
            enabled = false;
            return;
        }

        slider.onValueChanged.AddListener(UpdatePercentage);
        UpdatePercentage(slider.value);
    }

    private void UpdatePercentage(float value)
    {
        float normalizedValue = Mathf.InverseLerp(
            slider.minValue,
            slider.maxValue,
            value
        );

        int percentage = Mathf.RoundToInt(normalizedValue * 100f);
        percentageText.text = percentage + "%";
    }

    private void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(UpdatePercentage);
    }
}
