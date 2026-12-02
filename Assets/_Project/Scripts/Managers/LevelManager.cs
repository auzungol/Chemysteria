using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private void Start()
    {
        if (!GameSession.HasSelectedLevel)
        {
            Debug.LogWarning("No level selected. Returning to Level Map.");
            UnityEngine.SceneManagement.SceneManager.LoadScene("LevelMap");
            return;
        }

        InitializeLevel(GameSession.SelectedLevel);
    }

    private void InitializeLevel(GameLevel level)
    {
        switch (level)
        {
            case GameLevel.SafetyLearning:
                Debug.Log("Level 1: Safety Learning initialized.");
                break;

            case GameLevel.AquaRegiaExperiment:
                Debug.Log("Level 2: Aqua Regia Experiment initialized.");
                break;

            default:
                Debug.LogWarning("Unknown level.");
                break;
        }
    }
}