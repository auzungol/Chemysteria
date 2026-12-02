using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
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
        StartLevel(GameLevel.AquaRegiaExperiment);
    }
}