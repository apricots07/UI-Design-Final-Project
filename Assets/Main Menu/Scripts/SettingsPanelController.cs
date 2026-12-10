
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [Header("Main Settings Panel")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Settings Tabs")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject gameplayPanel;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private void Awake()
    {
        if (settingsPanel == null)
        {
            Debug.LogError("Settings Panel is not assigned!");
            return;
        }

        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (settingsPanel == null) return;

        settingsPanel.SetActive(true);
        settingsPanel.transform.SetAsLastSibling();

        OpenAudioTab();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void ToggleSettings()
    {
        if (settingsPanel == null) return;

        if (settingsPanel.activeSelf)
            CloseSettings();
        else
            OpenSettings();
    }

    public void OpenAudioTab()
    {
        ShowTab(audioPanel);
    }

    public void OpenVideoTab()
    {
        ShowTab(videoPanel);
    }

    public void OpenGameplayTab()
    {
        ShowTab(gameplayPanel);
    }

    private void ShowTab(GameObject selectedPanel)
    {
        if (audioPanel != null)
            audioPanel.SetActive(false);

        if (videoPanel != null)
            videoPanel.SetActive(false);

        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);

        if (selectedPanel != null)
            selectedPanel.SetActive(true);
    }

    public void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
    }

    public void SetMusicVolume(float value)
    {
        if (musicSource != null)
            musicSource.volume = value;
    }

    public void SetSFXVolume(float value)
    {
        if (sfxSource != null)
            sfxSource.volume = value;
    }

    private void Update()
    {
        if (settingsPanel != null &&
            settingsPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseSettings();
        }
    }
}
