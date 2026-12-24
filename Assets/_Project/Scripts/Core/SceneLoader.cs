using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private Sprite levelMapStarSprite;
    [SerializeField] private Sprite levelMapProfessorSprite;
    [SerializeField] private Sprite quitButtonSprite;

    private void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "LevelMap")
        {
            LevelMapProgressController progress = GetComponent<LevelMapProgressController>();
            if (progress == null)
                progress = gameObject.AddComponent<LevelMapProgressController>();
            progress.Initialize(levelMapStarSprite, levelMapProfessorSprite);
            return;
        }

        if (sceneName == "MainMenu")
            ConfigureQuitButton();
    }

    private void ConfigureQuitButton()
    {
        GameObject quitObject = GameObject.Find("exit");
        if (quitObject == null) return;

        Image image = quitObject.GetComponent<Image>();
        if (image != null && quitButtonSprite != null)
        {
            image.sprite = quitButtonSprite;
            image.preserveAspect = true;
        }

        Button button = quitObject.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveListener(QuitApplication);
            button.onClick.AddListener(QuitApplication);
        }

        TMP_Text label = quitObject.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
            label.gameObject.SetActive(false);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadLevelMap()
    {
        SceneManager.LoadScene("LevelMap");
    }

    public void StartLevel(GameLevel level)
    {
        if (level == GameLevel.None)
        {
            Debug.LogWarning("Invalid level selection.");
            return;
        }

        if (level == GameLevel.AquaRegiaExperiment && !LevelMapProgressController.IsLevel2Unlocked())
            return;

        GameSession.SelectLevel(level);
        SceneManager.LoadScene("Laboratory");
    }

    public void StartSafetyLearning()
    {
        StartLevel(GameLevel.SafetyLearning);
    }

    public void StartAquaRegiaExperiment()
    {
        if (!LevelMapProgressController.IsLevel2Unlocked())
            return;

        StartLevel(GameLevel.AquaRegiaExperiment);
    }

    public void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}