using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private Sprite levelMapStarSprite;
    [SerializeField] private Sprite levelMapProfessorSprite;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name != "LevelMap")
            return;

        LevelMapProgressController progress = GetComponent<LevelMapProgressController>();
        if (progress == null)
            progress = gameObject.AddComponent<LevelMapProgressController>();
        progress.Initialize(levelMapStarSprite, levelMapProfessorSprite);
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

        GameSession.SelectLevel(level);
        SceneManager.LoadScene("Laboratory");
    }

    public void StartSafetyLearning()
    {
        StartLevel(GameLevel.SafetyLearning);
    }

    public void StartAquaRegiaExperiment()
    {
        if (!LevelMapProgressController.IsLevel1Complete())
            return;

        StartLevel(GameLevel.AquaRegiaExperiment);
    }
}
