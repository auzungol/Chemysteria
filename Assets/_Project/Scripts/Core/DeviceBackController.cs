using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class DeviceBackController : MonoBehaviour
{
    private const float ExitConfirmSeconds = 2.2f;
    private static DeviceBackController _instance;
    private float _lastMainMenuBack = -10f;
    private GameObject _toast;
    private float _toastHideAt;
    private string _observedScene;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateController()
    {
        if (_instance != null) return;
        GameObject controller = new GameObject("Device Back Controller");
        DontDestroyOnLoad(controller);
        _instance = controller.AddComponent<DeviceBackController>();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        _observedScene = SceneManager.GetActiveScene().name;
    }

    private void Update()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (_observedScene != currentScene)
        {
            _observedScene = currentScene;
            _lastMainMenuBack = -10f;
            if (_toast != null) Destroy(_toast);
            _toast = null;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame))
            HandleBack();

        if (_toast != null && Time.unscaledTime >= _toastHideAt)
        {
            Destroy(_toast);
            _toast = null;
        }
    }

    private void HandleBack()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "MainMenu")
        {
            MainMenuSettingsController settings = FindAnyObjectByType<MainMenuSettingsController>();
            if (settings != null && settings.TryHandleDeviceBack())
            {
                _lastMainMenuBack = -10f;
                return;
            }

            if (Time.unscaledTime - _lastMainMenuBack <= ExitConfirmSeconds)
            {
                QuitApplication();
                return;
            }

            _lastMainMenuBack = Time.unscaledTime;
            ShowExitConfirmation();
            return;
        }

        if (sceneName == "LevelMap")
        {
            SceneLoader loader = FindAnyObjectByType<SceneLoader>();
            if (loader != null) loader.LoadMainMenu();
            return;
        }

        if (sceneName == "Laboratory")
        {
            PausePanelController pause = FindAnyObjectByType<PausePanelController>();
            if (pause != null) pause.HandleDeviceBack();
        }
    }

    private static void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowExitConfirmation()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        if (_toast != null) Destroy(_toast);
        _toast = new GameObject("ExitConfirmationToast", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        _toast.transform.SetParent(canvas.transform, false);
        RectTransform rect = _toast.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 36f);
        rect.sizeDelta = new Vector2(600f, 76f);

        Image background = _toast.GetComponent<Image>();
        background.color = new Color32(55, 24, 75, 238);
        background.raycastTarget = false;
        CanvasGroup group = _toast.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        GameObject textObject = new GameObject("Message", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(_toast.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 8f);
        textRect.offsetMax = new Vector2(-18f, -8f);
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 26f;
        text.color = Color.white;
        text.text = LocalizationManager.Instance != null && LocalizationManager.Instance.GetCurrentLanguage() == "tr"
            ? "Çıkmak için tekrar geri tuşuna basın"
            : "Press back again to exit";
        TMPOutlineColorSync.Bind(text);
        _toastHideAt = Time.unscaledTime + ExitConfirmSeconds;
    }
}