using UnityEngine;

public class MainMenuSettingsOpener : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject[] mainMenuElements;

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);

        foreach (GameObject element in mainMenuElements)
            element.SetActive(false);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);

        foreach (GameObject element in mainMenuElements)
            element.SetActive(true);
    }
}