using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

/// <summary>Reusable visual shell for a level completion/results screen.</summary>
public sealed class CommonResultsPanel : MonoBehaviour
{
    private UnityAction _continueAction;
    private Button _continueButton;
    private Image[] _stars;
    private bool _listenerBound;

    private void Awake()
    {
        ResolveReferences();
    }

    public void ShowResult(string title, string description, string scoreLabel, string scoreValue,
        string timeLabel, string timeValue, string message, string continueLabel, int starCount,
        UnityAction onContinue)
    {
        ResolveReferences();
        SetText("ResultsCard/ResultsHeader", title);
        SetText("ResultsCard/ResultsBody", description);
        SetText("ResultsCard/ScoreLabel", scoreLabel);
        SetText("ResultsCard/ScoreValue", scoreValue);
        SetText("ResultsCard/TimeLabel", timeLabel);
        SetText("ResultsCard/TimeValue", timeValue);
        SetText("ResultsCard/ResultsMessage", message);
        SetText("ResultsCard/ResultsNextButton/ResultsNextButtonLabel", continueLabel);
        SetStarCount(starCount);
        SetContinueAction(onContinue);
        gameObject.SetActive(true);
    }

    public void SetStarCount(int count)
    {
        ResolveReferences();
        if (_stars == null)
            return;

        count = Mathf.Clamp(count, 0, _stars.Length);
        for (int i = 0; i < _stars.Length; i++)
        {
            if (_stars[i] == null)
                continue;
            Color color = _stars[i].color;
            color.a = i < count ? 1f : 0.24f;
            _stars[i].color = color;
        }
    }

    public void SetStarLabel(string label)
    {
        SetText("ResultsCard/StarsLabel", label);
    }

    public void SetContinueAction(UnityAction action)
    {
        _continueAction = action;
        ResolveReferences();
    }

    private void HandleContinue()
    {
        _continueAction?.Invoke();
    }

    private void ResolveReferences()
    {
        if (_continueButton == null)
        {
            Transform button = transform.Find("ResultsCard/ResultsNextButton");
            if (button != null)
            {
                _continueButton = button.GetComponent<Button>();
                if (_continueButton != null && !_listenerBound)
                {
                    _continueButton.onClick.AddListener(HandleContinue);
                    _listenerBound = true;
                }
            }
        }

        if (_stars == null || _stars.Length != 3)
        {
            _stars = new Image[3];
            Transform row = transform.Find("ResultsCard/StarsRow");
            if (row != null)
                for (int i = 0; i < _stars.Length; i++)
                {
                    Transform star = row.Find("Star" + (i + 1));
                    if (star != null)
                        _stars[i] = star.GetComponent<Image>();
                }
        }
    }

    private void SetText(string path, string value)
    {
        Transform target = transform.Find(path);
        TMP_Text text = target != null ? target.GetComponent<TMP_Text>() : null;
        if (text != null)
            text.text = value ?? string.Empty;
    }
}
