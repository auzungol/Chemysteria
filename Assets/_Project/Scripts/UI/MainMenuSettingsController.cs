using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public sealed class MainMenuSettingsController : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button sfxButton;
    [SerializeField] private Button languageButton;
    [SerializeField] private Image musicImage;
    [SerializeField] private Image sfxImage;
    [SerializeField] private Image languageImage;
    [SerializeField] private TMP_Text titleLabel;
    [SerializeField] private TMP_Text musicLabel;
    [SerializeField] private TMP_Text sfxLabel;
    [SerializeField] private TMP_Text languageLabel;
    [SerializeField] private TMP_Text openLabel;
    [SerializeField] private TMP_Text playLabel;
    [SerializeField] private Sprite musicOnSprite;
    [SerializeField] private Sprite musicOffSprite;
    [SerializeField] private Sprite sfxOnSprite;
    [SerializeField] private Sprite sfxOffSprite;
    [SerializeField] private Sprite turkishFlag;
    [SerializeField] private Sprite englishFlag;

    private bool initialized;
    private bool languageChangePending;

    private void Awake()
    {
        openButton.onClick.AddListener(OpenSettings);
        closeButton.onClick.AddListener(CloseSettings);
        musicButton.onClick.AddListener(ToggleMusic);
        sfxButton.onClick.AddListener(ToggleSFX);
        languageButton.onClick.AddListener(ToggleLanguage);
        settingsPanel.SetActive(false);
    }

    private IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        while (LocalizationManager.Instance == null || !LocalizationManager.Instance.IsInitialized)
            yield return null;
        initialized = true;
        RefreshSettingsView();
    }

    private void OnDestroy()
    {
        if (openButton != null) openButton.onClick.RemoveListener(OpenSettings);
        if (closeButton != null) closeButton.onClick.RemoveListener(CloseSettings);
        if (musicButton != null) musicButton.onClick.RemoveListener(ToggleMusic);
        if (sfxButton != null) sfxButton.onClick.RemoveListener(ToggleSFX);
        if (languageButton != null) languageButton.onClick.RemoveListener(ToggleLanguage);
    }

    public bool TryHandleDeviceBack()
    {
        if (settingsPanel == null || !settingsPanel.activeSelf)
            return false;
        CloseSettings();
        return true;
    }

    private void OpenSettings() => settingsPanel.SetActive(true);
    private void CloseSettings() => settingsPanel.SetActive(false);

    private void ToggleMusic()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null) return;
        audio.SetMusicEnabled(!audio.IsMusicEnabled);
        RefreshSettingsView();
    }

    private void ToggleSFX()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null) return;
        audio.SetSFXEnabled(!audio.IsSFXEnabled);
        RefreshSettingsView();
    }

    private void ToggleLanguage()
    {
        if (!initialized || languageChangePending) return;
        StartCoroutine(ToggleLanguageWhenReady());
    }

    private IEnumerator ToggleLanguageWhenReady()
    {
        languageChangePending = true;
        yield return LocalizationSettings.InitializationOperation;
        while (LocalizationManager.Instance == null || !LocalizationManager.Instance.IsInitialized)
            yield return null;
        LocalizationManager localization = LocalizationManager.Instance;
        string nextLanguage = localization.GetCurrentLanguage() == "tr" ? "en-US" : "tr";
        localization.SetLanguage(nextLanguage);
        RefreshSettingsView();
        languageChangePending = false;
    }

    private void RefreshSettingsView()
    {
        AudioManager audio = AudioManager.Instance;
        bool musicOn = audio == null || audio.IsMusicEnabled;
        bool sfxOn = audio == null || audio.IsSFXEnabled;
        if (musicImage != null) musicImage.sprite = musicOn ? musicOnSprite : musicOffSprite;
        if (sfxImage != null) sfxImage.sprite = sfxOn ? sfxOnSprite : sfxOffSprite;

        bool turkish = LocalizationManager.Instance != null && LocalizationManager.Instance.GetCurrentLanguage() == "tr";
        if (languageImage != null) languageImage.sprite = turkish ? turkishFlag : englishFlag;
        if (titleLabel != null) titleLabel.text = turkish ? "Ayarlar" : "Settings";
        if (musicLabel != null) musicLabel.text = turkish ? (musicOn ? "Müzik Açık" : "Müzik Kapalı") : (musicOn ? "Music On" : "Music Off");
        if (sfxLabel != null) sfxLabel.text = turkish ? (sfxOn ? "Ses Efektleri Açık" : "Ses Efektleri Kapalı") : (sfxOn ? "SFX On" : "SFX Off");
        if (languageLabel != null) languageLabel.text = turkish ? "Dil" : "Language";
        if (openLabel != null) openLabel.text = turkish ? "AYARLAR" : "SETTINGS";
        if (playLabel != null) playLabel.text = turkish ? "OYNA" : "PLAY";
    }
}
