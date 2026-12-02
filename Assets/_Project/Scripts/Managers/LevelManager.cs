using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Sprite assistantSprite;
    [SerializeField] private Image[] lessonIconSlots = new Image[6];

    private void Start()
    {
        if (!GameSession.HasSelectedLevel)
        {
            Debug.LogWarning("No level selected. Returning to Level Map.");
            SceneManager.LoadScene("LevelMap");
            return;
        }

        InitializeLevel(GameSession.SelectedLevel);
    }

    private void InitializeLevel(GameLevel level)
    {
        switch (level)
        {
            case GameLevel.SafetyLearning:
                Level1SequenceController sequence = GetComponent<Level1SequenceController>();
                if (sequence == null)
                    sequence = gameObject.AddComponent<Level1SequenceController>();
                sequence.Begin(assistantSprite, lessonIconSlots);
                break;

            case GameLevel.AquaRegiaExperiment:
                Debug.Log("Level 2: Aqua Regia Experiment initialized.");
                break;

            default:
                Debug.LogWarning("Unknown level: " + level);
                break;
        }
    }
}
