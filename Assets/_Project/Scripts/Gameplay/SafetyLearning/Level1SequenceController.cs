using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class Level1SequenceController : MonoBehaviour
{
    private const float QuizLimitSeconds = 120f;
    private const float AccuracyWeight = 0.8f;
    private const float SpeedWeight = 0.2f;

    private static readonly Color Ink = new Color32(31, 45, 64, 255);
    private static readonly Color MutedInk = new Color32(92, 105, 123, 255);
    private static readonly Color Accent = new Color32(111, 85, 214, 255);
    private static readonly Color CorrectColor = new Color32(47, 142, 98, 255);
    private static readonly Color WrongColor = new Color32(195, 75, 70, 255);

    private Sprite _assistantSprite;
    private Sprite[] _lessonIcons;
    private Sprite _whiteSprite;
    private GameObject _flowRoot;
    private GameObject _tutorialView;
    private GameObject _quizView;
    private GameObject _resultsView;

    private TMP_Text _tutorialHeader;
    private TMP_Text _tutorialTitle;
    private TMP_Text _tutorialBody;
    private TMP_Text _tutorialIconLabel;
    private Image _tutorialIconImage;
    private Vector2 _tutorialIconMaxSize;
    private TMP_Text _tutorialPage;
    private TMP_Text _tutorialButtonLabel;
    private Button _tutorialPreviousButton;

    private TMP_Text _quizHeader;
    private TMP_Text _quizProgress;
    private TMP_Text _quizProgressValue;
    private TMP_Text _quizTimer;
    private TMP_Text _quizTimerValue;
    private TMP_Text _quizQuestion;
    private TMP_Text _quizFeedback;
    private TMP_Text _quizExplanation;
    private TMP_Text _quizButtonLabel;
    private readonly List<Button> _answerButtons = new List<Button>();
    private readonly List<TMP_Text> _answerLabels = new List<TMP_Text>();

    private TMP_Text _resultHeader;
    private TMP_Text _resultBody;
    private TMP_Text _resultStars;
    private CommonResultsPanel _commonResultsPanel;
    private TMP_Text _resultScore;
    private TMP_Text _resultScoreValue;
    private TMP_Text _resultTime;
    private TMP_Text _resultTimeValue;
    private TMP_Text _resultMessage;
    private TMP_Text _resultButtonLabel;

    private readonly Dictionary<TMP_Text, int> _localizationVersions = new Dictionary<TMP_Text, int>();
    private readonly List<int> _questionOrder = new List<int>();
    private int _tutorialIndex;
    private int _questionIndex;
    private int _correctAnswers;
    private int _selectedAnswer = -1;
    private float _quizStartedAt;
    private float _quizElapsed;
    private bool _quizRunning;
    private bool _answerLocked;

    public void Begin(Sprite assistantSprite, Image[] lessonIconSlots)
    {
        _assistantSprite = assistantSprite;
        _lessonIcons = new Sprite[Level1Content.Cards.Length - 1];
        for (int i = 0; i < _lessonIcons.Length; i++)
        {
            if (lessonIconSlots != null && i < lessonIconSlots.Length && lessonIconSlots[i] != null)
                _lessonIcons[i] = lessonIconSlots[i].sprite;
        }
        StartCoroutine(InitializeFlow());
    }

    private IEnumerator InitializeFlow()
    {
        yield return LocalizationSettings.InitializationOperation;
        yield return null;

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Level 1 could not start because the scene has no Canvas.");
            yield break;
        }

        GameObject previousUi = GameObject.Find("SafetyLearningUI");
        if (previousUi != null)
            previousUi.SetActive(false);

        Transform existingFlow = canvas.transform.Find("Level1Flow");
        if (existingFlow != null)
        {
            BindInterface(existingFlow);
            _whiteSprite = _tutorialIconImage.sprite;
        }
        else
        {
            _whiteSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            BuildInterface(canvas.transform);
        }
        if (_tutorialIconImage != null)
            _tutorialIconMaxSize = _tutorialIconImage.rectTransform.sizeDelta;
        ShowTutorialCard(0);
    }

#if UNITY_EDITOR
    public void BuildEditableInterface(Transform canvas, Sprite assistantSprite)
    {
        _assistantSprite = assistantSprite;
        _whiteSprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        Transform existingFlow = canvas.Find("Level1Flow");
        if (existingFlow != null)
        {
            Transform existingResults = existingFlow.Find("ResultsView");
            if (existingResults != null && existingResults.Find("ResultsCard/StarsRow") == null)
            {
                _flowRoot = existingFlow.gameObject;
                _resultsView = existingResults.gameObject;
                for (int i = _resultsView.transform.childCount - 1; i >= 0; i--)
                    UnityEditor.Undo.DestroyObjectImmediate(_resultsView.transform.GetChild(i).gameObject);
                BuildResultsView();
                _resultHeader.text = "Great work!";
                _resultBody.text = "You completed the laboratory safety quiz.";
                _resultStars.text = "STARS";
                _resultScore.text = "SCORE";
                _resultScoreValue.text = "100 / 100";
                _resultTime.text = "QUIZ TIME";
                _resultTimeValue.text = "01:12";
                _resultMessage.text = "Excellent! You are ready to work safely.";
                _resultButtonLabel.text = "Continue";
                _commonResultsPanel.SetStarCount(3);
                _resultsView.SetActive(false);
            }
            return;
        }
        BuildInterface(canvas);

        SetEditorPreviewText();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    private void SetEditorPreviewText()
    {
        _tutorialHeader.text = "LEVEL 1 · LAB SAFETY";
        _tutorialPage.text = "CARD 1 / 7";
        _tutorialTitle.text = "Welcome to the lab";
        _tutorialBody.text = "Learn how to protect yourself and work safely before the experiment begins.";
        _tutorialIconLabel.text = "Your assistant";
        _tutorialButtonLabel.text = "Next";
        _quizHeader.text = "Safety quiz";
        _quizProgress.text = "QUESTION";
        _quizProgressValue.text = "1 / 8";
        _quizTimer.text = "TIME";
        _quizTimerValue.text = "02:00";
        _quizQuestion.text = "Sample question text appears here.";
        if (_quizFeedback != null)
            _quizFeedback.text = "Choose an answer to continue.";
        _quizExplanation.text = "An explanation appears after you choose.";
        _quizButtonLabel.text = "Next question";
        for (int i = 0; i < _answerLabels.Count; i++)
            _answerLabels[i].text = "Answer option " + (i + 1);
        _resultHeader.text = "Great work!";
        _resultBody.text = "You completed the laboratory safety quiz.";
        _resultStars.text = "STARS";
        if (_commonResultsPanel != null)
            _commonResultsPanel.SetStarCount(3);
        _resultScore.text = "SCORE";
        _resultScoreValue.text = "100 / 100";
        _resultTime.text = "QUIZ TIME";
        _resultTimeValue.text = "01:12";
        _resultMessage.text = "Excellent! You are ready to work safely.";
        _resultButtonLabel.text = "Continue";
    }
#endif

    private void BindInterface(Transform root)
    {
        _flowRoot = root.gameObject;
        _tutorialView = root.Find("TutorialView").gameObject;
        _quizView = root.Find("QuizView").gameObject;
        _resultsView = root.Find("ResultsView").gameObject;
        _commonResultsPanel = _resultsView.GetComponent<CommonResultsPanel>();

        Transform tutorialCard = root.Find("TutorialView/TutorialCard");
        _tutorialHeader = FindText(tutorialCard, "Header");
        _tutorialPage = FindText(tutorialCard, "Page");
        _tutorialTitle = FindText(tutorialCard, "CardTitle");
        _tutorialBody = FindText(tutorialCard, "CardBody");
        _tutorialIconImage = tutorialCard.Find("EquipmentPlaceholder").GetComponent<Image>();
        _tutorialIconLabel = FindText(tutorialCard, "EquipmentPlaceholder/EquipmentIconLabel");
        Button tutorialNext = tutorialCard.Find("NextButton").GetComponent<Button>();
        tutorialNext.onClick.AddListener(AdvanceTutorial);
        _tutorialPreviousButton = tutorialCard.Find("PreviousButton").GetComponent<Button>();
        _tutorialPreviousButton.onClick.AddListener(() => ShowTutorialCard(_tutorialIndex - 1));
        _tutorialButtonLabel = FindText(tutorialCard, "NextButton/NextButtonLabel");

        Transform quizCard = root.Find("QuizView/QuizCard");
        _quizHeader = FindText(quizCard, "QuizHeader");
        _quizProgress = FindText(quizCard, "QuizProgress");
        _quizProgressValue = FindText(quizCard, "QuizProgressValue");
        _quizTimer = FindText(quizCard, "QuizTimerLabel");
        _quizTimerValue = FindText(quizCard, "QuizTimerValue");
        _quizQuestion = FindText(quizCard, "Question");
        _quizFeedback = FindText(quizCard, "Feedback");
        _quizExplanation = FindText(quizCard, "Explanation");
        _answerButtons.Clear();
        _answerLabels.Clear();
        for (int i = 0; i < 4; i++)
        {
            Button answer = quizCard.Find("Answer" + (i + 1)).GetComponent<Button>();
            int answerIndex = i;
            answer.onClick.AddListener(() => ChooseAnswer(answerIndex));
            _answerButtons.Add(answer);
            _answerLabels.Add(FindText(quizCard, "Answer" + (i + 1) + "/Answer" + (i + 1) + "Label"));
        }
        Button quizNext = quizCard.Find("QuizNextButton").GetComponent<Button>();
        quizNext.onClick.AddListener(AdvanceQuestion);
        _quizButtonLabel = FindText(quizCard, "QuizNextButton/QuizNextButtonLabel");

        Transform resultsCard = root.Find("ResultsView/ResultsCard");
        _resultHeader = FindText(resultsCard, "ResultsHeader");
        _resultBody = FindText(resultsCard, "ResultsBody");
        _resultStars = FindText(resultsCard, "StarsLabel");
        _resultScore = FindText(resultsCard, "ScoreLabel");
        _resultScoreValue = FindText(resultsCard, "ScoreValue");
        _resultTime = FindText(resultsCard, "TimeLabel");
        _resultTimeValue = FindText(resultsCard, "TimeValue");
        _resultMessage = FindText(resultsCard, "ResultsMessage");
        Button resultNext = resultsCard.Find("ResultsNextButton").GetComponent<Button>();
        if (_commonResultsPanel != null)
            _commonResultsPanel.SetContinueAction(() => SceneManager.LoadScene("LevelMap"));
        else
            resultNext.onClick.AddListener(() => SceneManager.LoadScene("LevelMap"));
        _resultButtonLabel = FindText(resultsCard, "ResultsNextButton/ResultsNextButtonLabel");
    }

    private static TMP_Text FindText(Transform parent, string path)
    {
        if (parent == null)
            return null;

        Transform textTransform = parent.Find(path);
        return textTransform != null ? textTransform.GetComponent<TMP_Text>() : null;
    }

    private void BuildInterface(Transform parent)
    {
        _flowRoot = new GameObject("Level1Flow", typeof(RectTransform));
        _flowRoot.layer = 5;
        RectTransform rootRect = _flowRoot.GetComponent<RectTransform>();
        rootRect.SetParent(parent, false);
        Stretch(rootRect);

        CreateImage("Backdrop", _flowRoot.transform, new Color(0.055f, 0.09f, 0.15f, 0.92f),
            new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);

        _tutorialView = CreateView("TutorialView");
        _quizView = CreateView("QuizView");
        _resultsView = CreateView("ResultsView");

        BuildTutorialView();
        BuildQuizView();
        BuildResultsView();
        _commonResultsPanel = _resultsView.GetComponent<CommonResultsPanel>();

        _quizView.SetActive(false);
        _resultsView.SetActive(false);
    }

    private GameObject CreateView(string name)
    {
        var view = new GameObject(name, typeof(RectTransform));
        view.layer = 5;
        RectTransform rect = view.GetComponent<RectTransform>();
        rect.SetParent(_flowRoot.transform, false);
        Stretch(rect);
        return view;
    }

    private void BuildTutorialView()
    {
        RectTransform card = CreateCard(_tutorialView.transform, "TutorialCard", new Vector2(1180, 760));
        _tutorialHeader = CreateText("Header", card, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, -28), new Vector2(-64, 54), 24, Accent, TextAlignmentOptions.Center);
        _tutorialPage = CreateText("Page", card, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, -84), new Vector2(-64, 30), 16, MutedInk, TextAlignmentOptions.Center);

        Image portrait = CreateImage("AssistantPortrait", card, Color.white,
            new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(180, -12), new Vector2(270, 510));
        portrait.sprite = _assistantSprite;
        portrait.preserveAspect = true;
        portrait.raycastTarget = false;

        _tutorialTitle = CreateText("CardTitle", card, new Vector2(0.43f, 0.73f), new Vector2(0.94f, 0.73f),
            new Vector2(0, 0), new Vector2(0, 80), 34, Ink, TextAlignmentOptions.Left);
        _tutorialBody = CreateText("CardBody", card, new Vector2(0.30f, 0.30f), new Vector2(0.94f, 0.68f),
            Vector2.zero, Vector2.zero, 22, Ink, TextAlignmentOptions.TopLeft);
        _tutorialBody.textWrappingMode = TextWrappingModes.Normal;

        _tutorialIconImage = CreateImage("EquipmentPlaceholder", card, new Color32(235, 238, 246, 255),
            new Vector2(0.30f, 0.73f), new Vector2(0.30f, 0.73f), new Vector2(70, 0), new Vector2(90, 80));
        _tutorialIconImage.raycastTarget = false;
        _tutorialIconImage.preserveAspect = true;
        _tutorialIconLabel = CreateText("EquipmentIconLabel", _tutorialIconImage.rectTransform, Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero, 13, MutedInk, TextAlignmentOptions.Center);

        Button previous = CreateButton("PreviousButton", card, "", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(68, 70), new Vector2(82, 82), Color.white);
        _tutorialPreviousButton = previous;
        previous.onClick.AddListener(() => ShowTutorialCard(_tutorialIndex - 1));
        Button next = CreateButton("NextButton", card, "", new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-68, 70), new Vector2(82, 82), Color.white);
        _tutorialButtonLabel = next.GetComponentInChildren<TMP_Text>();
        next.onClick.AddListener(AdvanceTutorial);
    }

    private void BuildQuizView()
    {
        RectTransform card = CreateCard(_quizView.transform, "QuizCard", new Vector2(1180, 760));
        _quizHeader = CreateText("QuizHeader", card, new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, -34), new Vector2(-64, 48), 28, Accent, TextAlignmentOptions.Center);
        _quizProgress = CreateText("QuizProgress", card, new Vector2(0.07f, 1), new Vector2(0.37f, 1),
            new Vector2(0, -104), new Vector2(0, 34), 17, MutedInk, TextAlignmentOptions.Left);
        _quizProgressValue = CreateText("QuizProgressValue", card, new Vector2(0.37f, 1), new Vector2(0.48f, 1),
            new Vector2(0, -104), new Vector2(0, 34), 17, MutedInk, TextAlignmentOptions.Left);
        _quizTimer = CreateText("QuizTimerLabel", card, new Vector2(0.55f, 1), new Vector2(0.82f, 1),
            new Vector2(0, -104), new Vector2(0, 34), 17, MutedInk, TextAlignmentOptions.Right);
        _quizTimerValue = CreateText("QuizTimerValue", card, new Vector2(0.82f, 1), new Vector2(0.93f, 1),
            new Vector2(0, -104), new Vector2(0, 34), 17, MutedInk, TextAlignmentOptions.Right);
        _quizQuestion = CreateText("Question", card, new Vector2(0.07f, 0.70f), new Vector2(0.93f, 0.88f),
            Vector2.zero, Vector2.zero, 27, Ink, TextAlignmentOptions.Center);
        _quizQuestion.textWrappingMode = TextWrappingModes.Normal;

        float[] rowY = { 0.57f, 0.46f, 0.35f, 0.24f };
        for (int i = 0; i < 4; i++)
        {
            int answerIndex = i;
            Button answer = CreateButton("Answer" + (i + 1), card, "",
                new Vector2(0.5f, rowY[i]), new Vector2(0.5f, rowY[i]), Vector2.zero,
                new Vector2(900, 62), Color.white, Ink);
            answer.onClick.AddListener(() => ChooseAnswer(answerIndex));
            _answerButtons.Add(answer);
            _answerLabels.Add(answer.GetComponentInChildren<TMP_Text>());
        }

        _quizFeedback = CreateText("Feedback", card, new Vector2(0.07f, 0.13f), new Vector2(0.57f, 0.20f),
            Vector2.zero, Vector2.zero, 18, Ink, TextAlignmentOptions.Left);
        _quizExplanation = CreateText("Explanation", card, new Vector2(0.07f, 0.08f), new Vector2(0.72f, 0.14f),
            Vector2.zero, Vector2.zero, 15, MutedInk, TextAlignmentOptions.Left);
        _quizExplanation.textWrappingMode = TextWrappingModes.Normal;

        Button next = CreateButton("QuizNextButton", card, "",
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-132, 45), new Vector2(220, 58), Accent);
        _quizButtonLabel = next.GetComponentInChildren<TMP_Text>();
        next.onClick.AddListener(AdvanceQuestion);
    }

    private void BuildResultsView()
    {
        Image sceneBackground = CreateImage("ResultsBackground", _resultsView.transform, Color.white,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(sceneBackground.rectTransform);
        sceneBackground.preserveAspect = true;
        sceneBackground.raycastTarget = false;
        Image shade = CreateImage("ResultsShade", _resultsView.transform, new Color(0.08f, 0.04f, 0.15f, 0.26f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(shade.rectTransform);
        shade.raycastTarget = false;

        RectTransform card = CreateCard(_resultsView.transform, "ResultsCard", new Vector2(1160, 840));
        Image frame = card.GetComponent<Image>();
        frame.type = Image.Type.Simple;
        frame.preserveAspect = true;
        _resultHeader = CreateText("ResultsHeader", card, new Vector2(0.16f, 0.70f), new Vector2(0.84f, 0.76f),
            Vector2.zero, Vector2.zero, 40, new Color32(255, 224, 145, 255), TextAlignmentOptions.Center);
        _resultBody = CreateText("ResultsBody", card, new Vector2(0.18f, 0.61f), new Vector2(0.82f, 0.68f),
            Vector2.zero, Vector2.zero, 20, new Color32(250, 237, 220, 255), TextAlignmentOptions.Center);
        _resultStars = CreateText("StarsLabel", card, new Vector2(0.2f, 0.54f), new Vector2(0.8f, 0.60f),
            Vector2.zero, Vector2.zero, 14, new Color32(233, 208, 255, 255), TextAlignmentOptions.Center);
        Image starsRow = CreateImage("StarsRow", card, new Color(1f, 1f, 1f, 0f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -4), new Vector2(330, 94));
        starsRow.raycastTarget = false;
        for (int i = 0; i < 3; i++)
        {
            Image star = CreateImage("Star" + (i + 1), starsRow.transform, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 108, 0), new Vector2(86, 86));
            star.type = Image.Type.Simple;
            star.preserveAspect = true;
            star.raycastTarget = false;
        }
        _resultScore = CreateText("ScoreLabel", card, new Vector2(0.18f, 0.39f), new Vector2(0.48f, 0.47f),
            Vector2.zero, Vector2.zero, 22, new Color32(255, 224, 145, 255), TextAlignmentOptions.Center);
        _resultScoreValue = CreateText("ScoreValue", card, new Vector2(0.49f, 0.39f), new Vector2(0.82f, 0.47f),
            Vector2.zero, Vector2.zero, 22, new Color32(250, 237, 220, 255), TextAlignmentOptions.Center);
        _resultTime = CreateText("TimeLabel", card, new Vector2(0.18f, 0.31f), new Vector2(0.48f, 0.39f),
            Vector2.zero, Vector2.zero, 20, new Color32(255, 224, 145, 255), TextAlignmentOptions.Center);
        _resultTimeValue = CreateText("TimeValue", card, new Vector2(0.49f, 0.31f), new Vector2(0.82f, 0.39f),
            Vector2.zero, Vector2.zero, 20, new Color32(250, 237, 220, 255), TextAlignmentOptions.Center);
        _resultMessage = CreateText("ResultsMessage", card, new Vector2(0.17f, 0.22f), new Vector2(0.83f, 0.30f),
            Vector2.zero, Vector2.zero, 18, new Color32(233, 208, 255, 255), TextAlignmentOptions.Center);
        Button next = CreateButton("ResultsNextButton", card, "",
            new Vector2(0.5f, 0.10f), new Vector2(0.5f, 0.10f), Vector2.zero, new Vector2(390, 90), Color.white,
            new Color32(61, 28, 92, 255));
        _resultButtonLabel = next.GetComponentInChildren<TMP_Text>();
        _resultButtonLabel.fontSize = 25;
        _resultButtonLabel.rectTransform.anchoredPosition = new Vector2(-24, 0);
        Image continueIcon = CreateImage("ContinueIcon", next.transform, Color.white,
            new Vector2(0.82f, 0.5f), new Vector2(0.82f, 0.5f), Vector2.zero, new Vector2(62, 62));
        continueIcon.type = Image.Type.Simple;
        continueIcon.preserveAspect = true;
        continueIcon.raycastTarget = false;
        _commonResultsPanel = _resultsView.AddComponent<CommonResultsPanel>();
        _commonResultsPanel.SetContinueAction(() => SceneManager.LoadScene("LevelMap"));
    }

    private void AdvanceTutorial()
    {
        if (_tutorialIndex + 1 < Level1Content.Cards.Length)
        {
            ShowTutorialCard(_tutorialIndex + 1);
            return;
        }

        StartQuiz();
    }

    private void ShowTutorialCard(int index)
    {
        _tutorialIndex = Mathf.Clamp(index, 0, Level1Content.Cards.Length - 1);
        Level1LessonCard card = Level1Content.Cards[_tutorialIndex];
        _tutorialView.SetActive(true);
        _quizView.SetActive(false);
        _resultsView.SetActive(false);
        if (_tutorialPreviousButton != null)
            _tutorialPreviousButton.gameObject.SetActive(_tutorialIndex > 0);
        SetLocalized(_tutorialHeader, "level1.header");
        SetLocalized(_tutorialTitle, card.TitleKey);
        SetLocalized(_tutorialBody, card.BodyKey);
        SetLocalized(_tutorialIconLabel, card.IconLabelKey);
        Sprite lessonIcon = _tutorialIndex > 0 ? _lessonIcons[_tutorialIndex - 1] : null;
        bool hasLessonIcon = lessonIcon != null;
        _tutorialIconImage.gameObject.SetActive(hasLessonIcon);
        _tutorialIconLabel.gameObject.SetActive(!hasLessonIcon);
        if (hasLessonIcon)
        {
            _tutorialIconImage.sprite = lessonIcon;
            _tutorialIconImage.color = Color.white;
            _tutorialIconImage.type = Image.Type.Simple;
            _tutorialIconImage.preserveAspect = true;
            FitTutorialIconToAsset(lessonIcon);
        }
        SetLocalized(_tutorialPage, "level1.cardIndicator", _tutorialIndex + 1, Level1Content.Cards.Length);
        SetLocalized(_tutorialButtonLabel, _tutorialIndex == Level1Content.Cards.Length - 1 ? "level1.startQuiz" : "level1.next");
    }

    private void FitTutorialIconToAsset(Sprite sprite)
    {
        RectTransform iconRect = _tutorialIconImage.rectTransform;
        if (iconRect == null || sprite == null || _tutorialIconMaxSize.x <= 0f || _tutorialIconMaxSize.y <= 0f)
            return;

        float aspect = sprite.rect.width / Mathf.Max(sprite.rect.height, 0.01f);
        Vector2 fittedSize = _tutorialIconMaxSize;
        if (fittedSize.x / fittedSize.y > aspect)
            fittedSize.x = fittedSize.y * aspect;
        else
            fittedSize.y = fittedSize.x / aspect;
        iconRect.sizeDelta = fittedSize;
    }

    private void StartQuiz()
    {
        _questionOrder.Clear();
        for (int i = 0; i < Level1Content.Questions.Length; i++)
            _questionOrder.Add(i);
        for (int i = _questionOrder.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            int value = _questionOrder[i];
            _questionOrder[i] = _questionOrder[swapIndex];
            _questionOrder[swapIndex] = value;
        }

        _questionIndex = 0;
        _correctAnswers = 0;
        _quizElapsed = 0f;
        _quizStartedAt = PausePanelController.GameTime;
        _quizRunning = true;
        _tutorialView.SetActive(false);
        _quizView.SetActive(true);
        _resultsView.SetActive(false);
        SetLocalized(_quizHeader, "level1.quiz.title");
        SetLocalized(_quizProgress, "level1.quiz.questionLabel");
        SetLocalized(_quizTimer, "level1.quiz.time");
        RenderQuestion();
    }

    private void Update()
    {
        if (!_quizRunning)
            return;

        _quizElapsed = PausePanelController.GameTime - _quizStartedAt;
        float remaining = Mathf.Max(0f, QuizLimitSeconds - _quizElapsed);
        int seconds = Mathf.CeilToInt(remaining);
        _quizTimerValue.text = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        if (remaining <= 0f)
            FinishQuiz();
    }

    private void RenderQuestion()
    {
        if (_questionIndex >= _questionOrder.Count)
        {
            FinishQuiz();
            return;
        }

        _answerLocked = false;
        _selectedAnswer = -1;
        Level1QuizQuestion question = Level1Content.Questions[_questionOrder[_questionIndex]];
        SetLocalized(_quizProgressValue, "level1.quiz.questionNumber", _questionIndex + 1, Level1Content.Questions.Length);
        SetLocalized(_quizQuestion, question.QuestionKey);
        SetLocalized(_quizFeedback, "level1.quiz.check");
        _quizExplanation.text = string.Empty;
        SetLocalized(_quizButtonLabel, "level1.quiz.nextQuestion");
        for (int i = 0; i < _answerButtons.Count; i++)
        {
            _answerButtons[i].interactable = true;
            SetLocalized(_answerLabels[i], question.AnswerKeys[i]);
        }
    }

    private void ChooseAnswer(int answerIndex)
    {
        if (_answerLocked || !_quizRunning)
            return;

        _answerLocked = true;
        _selectedAnswer = answerIndex;
        Level1QuizQuestion question = Level1Content.Questions[_questionOrder[_questionIndex]];
        bool correct = answerIndex == question.CorrectAnswer;
        if (AudioManager.Instance != null)
        {
            if (correct) AudioManager.Instance.PlayCorrect();
            else AudioManager.Instance.PlayWrong();
        }
        if (correct)
            _correctAnswers++;

        for (int i = 0; i < _answerButtons.Count; i++)
        {
            _answerButtons[i].interactable = false;
        }

        SetLocalized(_quizFeedback, correct ? "level1.quiz.correct" : "level1.quiz.incorrect");
        SetLocalized(_quizExplanation, question.ExplanationKey);
    }

    private void AdvanceQuestion()
    {
        if (!_answerLocked || !_quizRunning)
            return;
        _questionIndex++;
        RenderQuestion();
    }

    private void FinishQuiz()
    {
        if (!_quizRunning)
            return;

        _quizRunning = false;
        _quizElapsed = Mathf.Clamp(PausePanelController.GameTime - _quizStartedAt, 0f, QuizLimitSeconds);
        float accuracy = (float)_correctAnswers / Level1Content.Questions.Length;
        float speed = 1f - (_quizElapsed / QuizLimitSeconds);
        int score = Mathf.RoundToInt((accuracy * AccuracyWeight + speed * SpeedWeight) * 100f);
        int stars = score >= 90 ? 3 : score >= 75 ? 2 : score >= 50 ? 1 : 0;
        int bestStars = Mathf.Max(PlayerPrefs.GetInt("Level1.BestStars", 0), stars);
        PlayerPrefs.SetInt("Level1.Completed", 1);
        PlayerPrefs.SetInt("Level1.BestStars", bestStars);
        PlayerPrefs.SetInt("Level1.BestScore", Mathf.Max(PlayerPrefs.GetInt("Level1.BestScore", 0), score));
        PlayerPrefs.Save();

        _tutorialView.SetActive(false);
        _quizView.SetActive(false);
        _resultsView.SetActive(true);
        SetLocalized(_resultHeader, "level1.results.title");
        SetLocalized(_resultBody, "level1.results.body");
        SetLocalized(_resultStars, "level1.results.starsLabel");
        if (_commonResultsPanel != null)
            _commonResultsPanel.SetStarCount(stars);
        SetLocalized(_resultScore, "level1.results.score");
        _resultScoreValue.text = score + " / 100  ·  " + _correctAnswers + " / " + Level1Content.Questions.Length;
        SetLocalized(_resultTime, "level1.results.time");
        _resultTimeValue.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(_quizElapsed / 60f), Mathf.FloorToInt(_quizElapsed % 60f));
        SetLocalized(_resultMessage, stars == 3 ? "level1.results.three" : stars == 2 ? "level1.results.two" : stars == 1 ? "level1.results.one" : "level1.results.zero");
        SetLocalized(_resultButtonLabel, "level1.results.toMap");
    }

    private void SetLocalized(TMP_Text target, string key, params object[] arguments)
    {
        if (target == null)
            return;

        int version;
        _localizationVersions.TryGetValue(target, out version);
        version++;
        _localizationVersions[target] = version;

        var localized = new LocalizedString("GameUI", key);
        localized.LocaleOverride = LocalizationSettings.SelectedLocale;
        var operation = localized.GetLocalizedStringAsync(arguments);
        operation.Completed += handle =>
        {
            int current;
            if (target != null && _localizationVersions.TryGetValue(target, out current) && current == version)
                target.text = handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded ? handle.Result : key;
        };
    }

    private RectTransform CreateCard(Transform parent, string name, Vector2 size)
    {
        Image image = CreateImage(name, parent, new Color32(250, 251, 254, 255),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
        return image.rectTransform;
    }

    private Image CreateImage(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.sprite = _whiteSprite;
        image.color = color;
        image.type = Image.Type.Sliced;
        return image;
    }

    private TMP_Text CreateText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, Color color, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TMP_Text text = go.GetComponent<TMP_Text>();
        text.fontSize = fontSize;
        text.color = color;
        TMPOutlineColorSync.Bind(text);
        text.alignment = alignment;
        text.text = string.Empty;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        return text;
    }

    private Button CreateButton(string name, Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Color background, Color textColor = default(Color))
    {
        Image image = CreateImage(name, parent, background, anchorMin, anchorMax, position, size);
        image.type = Image.Type.Simple;
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = background,
            highlightedColor = background,
            pressedColor = background,
            selectedColor = background,
            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.6f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };

        TMP_Text text = CreateText(name + "Label", image.transform, Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero, 20, textColor == default(Color) ? Color.white : textColor, TextAlignmentOptions.Center);
        text.text = label;
        return button;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
