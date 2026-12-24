using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class PausePanelController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }
    public static float GameTime { get; private set; }
    public static float DeltaTime => IsPaused ? 0f : Time.unscaledDeltaTime;

    [SerializeField] private Sprite pauseIcon;

    private GameObject _panel;
    private float _previousTimeScale = 1f;

    public void SetPauseIcon(Sprite icon) => pauseIcon = icon;

    public static IEnumerator WaitForSeconds(float seconds)
    {
        float elapsed = 0f;
        while (elapsed < seconds)
        {
            elapsed += DeltaTime;
            yield return null;
        }
    }

    private void Update()
    {
        if (!IsPaused) GameTime += Time.unscaledDeltaTime;
    }

    private void Awake()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        Transform panelTransform = canvas.transform.Find("PausePanel");
        if (panelTransform == null) return;
        _panel = panelTransform.gameObject;
        _panel.SetActive(false);

        Transform window = panelTransform.Find("MainWindow");
        if (window == null) return;
        Bind(window, "Resume", Resume);
        Bind(window, "Restart", Restart);
        Bind(window, "MainMenu", ReturnToMainMenu);
        CreatePauseButton(canvas.transform);
    }

    private IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        yield return null;
        RefreshPauseLabels();
        LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
    }

    private void OnSelectedLocaleChanged(Locale locale)
    {
        RefreshPauseLabels();
    }

    private void RefreshPauseLabels()
    {
        if (_panel == null) return;
        bool turkish = LocalizationSettings.SelectedLocale != null &&
            LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("tr");

        SetLabel(_panel.transform.Find("MainWindow/Resume"), turkish ? "Devam et" : "Resume");
        SetLabel(_panel.transform.Find("MainWindow/Restart"), turkish ? "Yeniden başlat" : "Restart");
        SetLabel(_panel.transform.Find("MainWindow/MainMenu"), turkish ? "Ana menü" : "Main menu");

        TMP_Text[] labels = _panel.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text label in labels)
            if (label.text.Trim().Equals("Pause", System.StringComparison.OrdinalIgnoreCase) ||
                label.text.Trim().Equals("Duraklat", System.StringComparison.OrdinalIgnoreCase))
                label.text = turkish ? "Duraklat" : "Pause";
    }

    private static void SetLabel(Transform button, string value)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.text = value;
    }
    private void Bind(Transform parent, string objectName, UnityEngine.Events.UnityAction action)
    {
        Transform target = parent.Find(objectName);
        if (target == null) return;
        Button button = target.GetComponent<Button>();
        if (button == null) button = target.gameObject.AddComponent<Button>();
        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private void CreatePauseButton(Transform canvas)
    {
        Transform existing = canvas.Find("PauseOpenButton");
        GameObject buttonObject = existing != null ? existing.gameObject : new GameObject("PauseOpenButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(canvas, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(28f, -28f);
        rect.sizeDelta = new Vector2(88f, 88f);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = pauseIcon;
        image.preserveAspect = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.RemoveListener(Open);
        button.onClick.AddListener(Open);
    }

    public void HandleDeviceBack()
    {
        if (_panel == null) return;
        if (_panel.activeSelf)
            Resume();
        else
            Open();
    }

    private void Open()
    {
        if (_panel == null) return;
        _previousTimeScale = Time.timeScale;
        IsPaused = true;
        Time.timeScale = 0f;
        _panel.SetActive(true);
    }

    private void Resume()
    {
        Time.timeScale = _previousTimeScale > 0f ? _previousTimeScale : 1f;
        IsPaused = false;
        if (_panel != null) _panel.SetActive(false);
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene("MainMenu");
    }
}