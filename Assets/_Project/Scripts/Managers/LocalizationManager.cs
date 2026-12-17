using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LocalizationManager : MonoBehaviour
{
    private const string LanguagePreferenceKey = "SelectedLanguage";
    private const string DefaultLanguage = "en-US";

    public static LocalizationManager Instance { get; private set; }
    public bool IsInitialized => isInitialized;

    private bool isInitialized;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        isInitialized = true;

        string savedLanguage = PlayerPrefs.GetString(
            LanguagePreferenceKey,
            DefaultLanguage
        );

        SetLanguage(savedLanguage);
    }

    public void SetLanguage(string localeCode)
    {
        if (!isInitialized)
            return;

        Locale selectedLocale = null;

        foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.Identifier.Code == localeCode)
            {
                selectedLocale = locale;
                break;
            }
        }

        if (selectedLocale == null)
        {
            Debug.LogWarning("Locale not found: " + localeCode);
            return;
        }

        LocalizationSettings.SelectedLocale = selectedLocale;

        PlayerPrefs.SetString(LanguagePreferenceKey, localeCode);
        PlayerPrefs.Save();
    }

    public string GetCurrentLanguage()
    {
        return LocalizationSettings.SelectedLocale
            ?.Identifier.Code ?? DefaultLanguage;
    }
}