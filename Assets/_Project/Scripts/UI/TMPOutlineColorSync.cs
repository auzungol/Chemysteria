using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class TMPOutlineColorSync : MonoBehaviour
{
    private TMP_Text _text;
    private Color _lastColor;
    private bool _hasColor;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (_text == null)
            _text = GetComponent<TMP_Text>();
        ApplyIfNeeded(true);
    }

    private void LateUpdate()
    {
        ApplyIfNeeded(false);
    }

    private void ApplyIfNeeded(bool force)
    {
        if (_text == null || (!force && _hasColor && _text.color == _lastColor))
            return;

        _text.outlineColor = _text.color;
        _lastColor = _text.color;
        _hasColor = true;
    }

    public static void Bind(TMP_Text text)
    {
        if (text == null)
            return;

        TMPOutlineColorSync sync = text.GetComponent<TMPOutlineColorSync>();
        if (sync == null)
            sync = text.gameObject.AddComponent<TMPOutlineColorSync>();
        sync.ApplyIfNeeded(true);
    }
}

internal sealed class TMPOutlineColorSceneBinder : MonoBehaviour
{
    private static TMPOutlineColorSceneBinder _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateBinder()
    {
        if (_instance != null)
            return;

        GameObject binderObject = new GameObject("TMP Outline Color Binder");
        DontDestroyOnLoad(binderObject);
        _instance = binderObject.AddComponent<TMPOutlineColorSceneBinder>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text text in texts)
                TMPOutlineColorSync.Bind(text);
        }
    }
}