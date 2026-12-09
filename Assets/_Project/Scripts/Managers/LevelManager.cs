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
                SetLevelFlowActive("Level2Flow", false);
                SetLevelFlowActive("Level1Flow", true);
                Level1SequenceController sequence = GetComponent<Level1SequenceController>();
                if (sequence == null)
                    sequence = gameObject.AddComponent<Level1SequenceController>();
                sequence.Begin(assistantSprite, lessonIconSlots);
                break;

            case GameLevel.AquaRegiaExperiment:
                SetLevelFlowActive("Level1Flow", false);
                SetLevelFlowActive("Level2Flow", true);
                Level2SequenceController experiment = GetComponent<Level2SequenceController>();
                if (experiment == null)
                    experiment = gameObject.AddComponent<Level2SequenceController>();
                experiment.Begin();
                break;

            default:
                Debug.LogWarning("Unknown level: " + level);
                break;
        }
    }

    private void SetLevelFlowActive(string flowName, bool isActive)
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return;
        Transform flow = canvas.transform.Find(flowName);
        if (flow != null)
            flow.gameObject.SetActive(isActive);
    }
}
