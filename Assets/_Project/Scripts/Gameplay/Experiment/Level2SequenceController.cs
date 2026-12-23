using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class Level2SequenceController : MonoBehaviour
{
    private const float WaterPerSulfurTrioxideMl = 0.443f;
    private const float BeakerLimitMl = 60f;
    private const float TimeTargetSeconds = 180f;
    private const float TimeFailureSeconds = 240f;

    [SerializeField] private Sprite assistantSprite;
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite sulfurTrioxideSprite;
    [SerializeField] private Sprite beakerSprite;
    [SerializeField] private Sprite laboratoryBackgroundSprite;
    [SerializeField] private Sprite quantitySliderTrackSprite;
    [SerializeField] private Sprite quantitySliderFillSprite;
    [SerializeField] private Sprite quantitySliderHandleSprite;
    [SerializeField] private Sprite waitClockSprite;

    private GameObject _flowRoot;
    private GameObject _tutorialView;
    private GameObject _labView;
    private GameObject _quantityOverlay;
    private GameObject _waitOverlay;
    private GameObject _resultsView;
    private GameObject _hintPanel;
    private GameObject _detailsPanel;
    private GameObject _fxRoot;
    private Transform _waitMistLayer;

    private TMP_Text _tutorialHeader;
    private TMP_Text _tutorialTitle;
    private TMP_Text _tutorialBody;
    private TMP_Text _tutorialImageLabel;
    private TMP_Text _tutorialPage;
    private TMP_Text _tutorialNextLabel;
    private Image _tutorialImage;
    private TMP_Text _hintText;
    private CanvasGroup _hintCanvasGroup;
    private Coroutine _hintFadeCoroutine;
    private bool _hintVisible;
    private TMP_Text _quantityTitle;
    private TMP_Text _quantityInstruction;
    private TMP_Text _quantityMaterial;
    private TMP_Text _quantityValue;
    private TMP_Text _quantityUnit;
    private TMP_Text _quantityConfirmLabel;
    private TMP_Text _quantityCancelLabel;
    private Image _quantityMaterialIcon;
    private Button _quantityDecreaseButton;
    private Button _quantityIncreaseButton;
    private Button _quantityCloseButton;
    private TMP_Text _reactionStatus;
    private TMP_Text _temperatureValue;
    private TMP_Text _elapsedValue;
    private TMP_Text _waitValue;
    private TMP_Text _waitCaption;
    private Image _waitClockImage;
    private Vector3 _waitClockBaseScale = Vector3.one;
    private TMP_Text _finishLabel;
    private TMP_Text _detailsButtonLabel;
    private TMP_Text _detailsTitle;
    private TMP_Text _detailsGoodTitle;
    private TMP_Text _detailsBadTitle;
    private TMP_Text _detailsGoodBody;
    private TMP_Text _detailsBadBody;
    private TMP_Text _detailsCloseLabel;
    private TMP_Text _waterLabel;
    private TMP_Text _so3Label;
    private TMP_Text _beakerLabel;
    private TMP_Text _labTitle;
    private TMP_Text _formulaText;
    private TMP_Text _elapsedLabel;
    private TMP_Text _temperatureLabel;
    private Image _liquidImage;
    private Image _beakerImage;
    private Image _waterSourceImage;
    private Image _so3SourceImage;
    private Image _heatGlow;
    private Level2LiquidSurfaceGraphic _liquidSurface;
    private Level2LiquidSurfaceGraphic _waterTubeLiquid;
    private Level2LiquidSurfaceGraphic _so3TubeLiquid;
    private RectTransform _beakerAssembly;
    private Slider _quantitySlider;
    private RectTransform _cachedQuantityTrack;
    private Vector2 _quantityTrackBaseAnchorMin;
    private Vector2 _quantityTrackBaseAnchorMax;
    private CommonResultsPanel _commonResultsPanel;
    private Button _tutorialNextButton;
    private Button _tutorialPreviousButton;
    private Button _assistantHintButton;
    private Button _finishButton;
    private Button _quantityConfirmButton;
    private Button _quantityCancelButton;
    private Button _detailsButton;
    private Button _detailsCloseButton;

    private Sprite _softMistSprite;
    private Sprite _whiteSprite;
    private Level2MaterialKind _pendingMaterial;
    private int _tutorialIndex;
    private float _waterMl;
    private float _so3Ml;
    private float _lastReactedMoles;
    private float _reactionHeatKj;
    private float _temperatureC = 22f;
    private float _labStartedAt;
    private float _elapsedSeconds;
    private bool _orderCorrect = true;
    private bool _overflowed;
    private bool _isLocked;
    private bool _listenersBound;
    private bool _hasReacted;
    private readonly StringBuilder _goodDetailBuilder = new StringBuilder();
    private readonly StringBuilder _badDetailBuilder = new StringBuilder();

    public void Begin()
    {
        if (_softMistSprite == null)
            _softMistSprite = CreateSoftMistSprite();
        StartCoroutine(InitializeFlow());
    }

#if UNITY_EDITOR
    public void BuildEditableInterface(Transform canvas, Sprite assistant, Sprite water, Sprite so3,
        Sprite beaker, Sprite background, CommonResultsPanel resultsPrefab)
    {
        assistantSprite = assistant;
        waterSprite = water;
        sulfurTrioxideSprite = so3;
        beakerSprite = beaker;
        laboratoryBackgroundSprite = background;
        UnityEditor.Undo.RecordObject(this, "Assign Level 2 artwork");
        UnityEditor.EditorUtility.SetDirty(this);

        Transform existing = canvas.Find("Level2Flow");
        if (existing == null)
        {
            _whiteSprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            BuildInterface(canvas, resultsPrefab);
            EnsureGeneratedFluidVisuals(_flowRoot.transform);
            SetEditorPreviewText();
            _flowRoot.SetActive(false);
            UnityEditor.EditorUtility.SetDirty(_flowRoot);
        }
        else
        {
            SetGeneratedChildActive(existing, "LaboratoryView/BeakerAssembly");
            SetGeneratedChildActive(existing, "LaboratoryView/WaterSource");
            SetGeneratedChildActive(existing, "LaboratoryView/SO3Source");
            SetGeneratedChildActive(existing, "LaboratoryView/QuantityOverlay/QuantityPanel/AmountSlider");
            SetGeneratedChildInactive(existing, "LaboratoryView/LabTitle");
            SetGeneratedChildInactive(existing, "LaboratoryView/ReactionEquation");
            SetGeneratedChildInactive(existing, "LaboratoryView/BeakerLabel");
            SetGeneratedChildInactive(existing, "LaboratoryView/ReactionStatus");
            SetGeneratedStretch(existing, "LaboratoryView/QuantityOverlay");
            SetGeneratedStretch(existing, "LaboratoryView/WaitOverlay");
            SetGeneratedImageSprite(existing, "TutorialView/TutorialCard", UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Sprites/Common/panel.png"));
            SetGeneratedImageSprite(existing, "TutorialView/TutorialCard/LessonImage/Icon", assistant);
            EnsureTutorialPreviousButton(existing);
            SetGeneratedImageSprite(existing, "TutorialView/TutorialCard/PreviousButton", UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Sprites/Buttons/back.png"));
            SetGeneratedImageSprite(existing, "TutorialView/TutorialCard/NextButton", UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Sprites/Buttons/next.png"));
            SetGeneratedImageSprite(existing, "LaboratoryView/BeakerAssembly/MainBeaker", beaker);
            EnsureGeneratedDropTarget(existing);
            SetGeneratedImageSprite(existing, "LaboratoryView/WaterSource/MaterialIcon", water);
            SetGeneratedImageSprite(existing, "LaboratoryView/SO3Source/MaterialIcon", so3);
            SetGeneratedImageColor(existing.Find("LaboratoryView/WaitOverlay/WaitBlocker"),
                new Color(0.12f, 0.07f, 0.20f, 0.28f));
            EnsureGeneratedSliderVisibility(existing);
            EnsureGeneratedHeatGlow(existing);
            EnsureGeneratedFluidVisuals(existing);
            EnsureGeneratedDetailsColumns(existing);
            UnityEditor.EditorUtility.SetDirty(existing.gameObject);
        }
    }

    public void EnsureQuantityModalVisuals(Transform canvas)
    {
        if (canvas == null) return;
        Transform flow = canvas.Find("Level2Flow");
        Transform panel = flow != null ? flow.Find("LaboratoryView/QuantityOverlay/QuantityPanel") : null;
        if (panel == null) return;

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(1420f, 800f);
        Image panelImage = panel.GetComponent<Image>();
        Sprite frame = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Sprites/Common/panel.png");
        if (panelImage != null && frame != null) { panelImage.sprite = frame; panelImage.preserveAspect = true; panelImage.color = Color.white; }

        SetGeneratedRect(panel.Find("Title"), new Vector2(0.18f, 0.80f), new Vector2(0.82f, 0.93f));
        SetGeneratedRect(panel.Find("Instruction"), new Vector2(0.18f, 0.72f), new Vector2(0.82f, 0.80f));
        SetGeneratedRect(panel.Find("MaterialName"), new Vector2(0.30f, 0.58f), new Vector2(0.62f, 0.70f));
        SetGeneratedRect(panel.Find("AmountValue"), new Vector2(0.68f, 0.58f), new Vector2(0.80f, 0.70f));
        SetGeneratedRect(panel.Find("AmountUnit"), new Vector2(0.80f, 0.58f), new Vector2(0.87f, 0.70f));
        Transform track = panel.Find("AmountSlider/Track");
        Transform fill = panel.Find("AmountSlider/Fill");
        Transform handle = panel.Find("AmountSlider/Handle");
        Image trackImage = track != null ? track.GetComponent<Image>() : null;
        if (trackImage != null && quantitySliderTrackSprite != null) { trackImage.sprite = quantitySliderTrackSprite; trackImage.color = Color.white; trackImage.type = Image.Type.Sliced; }
        Image fillImage = fill != null ? fill.GetComponent<Image>() : null;
        if (fillImage != null && quantitySliderFillSprite != null) { fillImage.sprite = quantitySliderFillSprite; fillImage.color = Color.white; fillImage.type = Image.Type.Sliced; }

        Image handleImage = handle != null ? handle.GetComponent<Image>() : null;
        if (handleImage != null && quantitySliderHandleSprite != null) { handleImage.sprite = quantitySliderHandleSprite; handleImage.color = Color.white; handleImage.preserveAspect = true; }


        Transform icon = panel.Find("MaterialIcon");
        if (icon == null)
        {
            GameObject iconObject = new GameObject("MaterialIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconObject.layer = 5; iconObject.transform.SetParent(panel, false); icon = iconObject.transform;
        }
        SetGeneratedRect(icon, new Vector2(0.15f, 0.53f), new Vector2(0.28f, 0.72f));
        Image materialIcon = icon.GetComponent<Image>(); materialIcon.sprite = waterSprite; materialIcon.preserveAspect = true; materialIcon.raycastTarget = false;
        _quantityDecreaseButton = EnsureQuantityAdjustButton(panel, "DecreaseButton", "−", new Vector2(0.12f, 0.42f));
        _quantityIncreaseButton = EnsureQuantityAdjustButton(panel, "IncreaseButton", "+", new Vector2(0.88f, 0.42f));
        _quantityCloseButton = EnsureQuantityCloseButton(panel);
        SetCenteredQuantityButton(panel.Find("CancelButton"), new Vector2(0.36f, 0.20f), new Vector2(270f, 92f));
        SetCenteredQuantityButton(panel.Find("ConfirmButton"), new Vector2(0.64f, 0.20f), new Vector2(270f, 92f));
        TMP_Text title = FindText(panel, "Title"); if (title != null) title.fontSize = 42;
        TMP_Text instruction = FindText(panel, "Instruction"); if (instruction != null) instruction.fontSize = 24;
        TMP_Text material = FindText(panel, "MaterialName"); if (material != null) material.fontSize = 34;
        TMP_Text amount = FindText(panel, "AmountValue"); if (amount != null) amount.fontSize = 40;
        TMP_Text unit = FindText(panel, "AmountUnit"); if (unit != null) unit.fontSize = 25;
        TMP_Text cancel = FindText(panel, "CancelButton/CancelButtonLabel"); if (cancel != null) cancel.fontSize = 30;
        TMP_Text confirm = FindText(panel, "ConfirmButton/ConfirmButtonLabel"); if (confirm != null) confirm.fontSize = 30;
        UnityEditor.EditorUtility.SetDirty(panel.gameObject);
    }

    private Button EnsureQuantityAdjustButton(Transform panel, string objectName, string symbol, Vector2 anchor)
    {
        Transform existing = panel.Find(objectName);
        Button button = existing != null ? existing.GetComponent<Button>() : CreateButton(objectName, panel, Color.white,
            anchor, anchor, Vector2.zero, new Vector2(92f, 92f), Color.white, "Assets/_Project/Sprites/Level2/quantity-slider-handle.png");
        RectTransform rect = button.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero; rect.sizeDelta = new Vector2(92f, 92f);
        Image image = button.GetComponent<Image>();
        if (quantitySliderHandleSprite != null) { image.sprite = quantitySliderHandleSprite; image.preserveAspect = true; image.color = Color.white; }
        TMP_Text label = FindText(button.transform, objectName + "Label");
        if (label != null) { label.text = symbol; label.color = new Color32(255, 235, 185, 255); label.fontSize = 38; label.fontStyle = FontStyles.Bold; }
        return button;
    }

    private Button EnsureQuantityCloseButton(Transform panel)
    {
        Transform existing = panel.Find("CloseButton");
        Button button = existing != null ? existing.GetComponent<Button>() : CreateButton("CloseButton", panel, Color.white,
            new Vector2(0.90f, 0.84f), new Vector2(0.90f, 0.84f), Vector2.zero, new Vector2(82f, 82f),
            Color.white, "Assets/_Project/Sprites/Buttons/exit.png");
        RectTransform rect = button.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(0.90f, 0.84f);
        rect.anchoredPosition = Vector2.zero; rect.sizeDelta = new Vector2(82f, 82f);
        Image image = button.GetComponent<Image>();
        Sprite close = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Sprites/Buttons/exit.png");
        if (image != null && close != null) { image.sprite = close; image.preserveAspect = true; image.color = Color.white; }
        TMP_Text label = FindText(button.transform, "CloseButtonLabel"); if (label != null) label.gameObject.SetActive(false);
        return button;
    }

    private static void SetCenteredQuantityButton(Transform button, Vector2 anchor, Vector2 size)
    {
        if (button == null) return;
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
    }

    private void EnsureTutorialPreviousButton(Transform root)
    {
        Transform card = root.Find("TutorialView/TutorialCard");
        if (card == null || card.Find("PreviousButton") != null)
            return;

        Button previous = CreateButton("PreviousButton", card, Color.white,
            new Vector2(0.20f, 0.20f), new Vector2(0.20f, 0.20f), Vector2.zero,
            new Vector2(88, 88), Color.white, "Assets/_Project/Sprites/Buttons/back.png");
        TMP_Text label = FindText(previous.transform, "PreviousButtonLabel");
        if (label != null)
            label.gameObject.SetActive(false);
        previous.gameObject.SetActive(false);
    }

    private static void SetGeneratedChildActive(Transform root, string path)
    {
        Transform child = root.Find(path);
        if (child != null)
            child.gameObject.SetActive(true);
    }

    private static void SetGeneratedChildInactive(Transform root, string path)
    {
        Transform child = root.Find(path);
        if (child != null)
            child.gameObject.SetActive(false);
    }

    private static void SetGeneratedStretch(Transform root, string path)
    {
        Transform child = root.Find(path);
        if (child == null)
            return;
        RectTransform rect = child.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }

    private static void SetGeneratedImageSprite(Transform root, string path, Sprite sprite)
    {
        Transform child = root.Find(path);
        Image image = child != null ? child.GetComponent<Image>() : null;
        if (image != null && sprite != null)
            image.sprite = sprite;
    }

    private static void EnsureGeneratedHeatGlow(Transform root)
    {
        Transform assembly = root.Find("LaboratoryView/BeakerAssembly");
        if (assembly == null || assembly.Find("HeatGlow") != null)
            return;
        GameObject glowObject = new GameObject("HeatGlow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        glowObject.layer = 5;
        RectTransform rect = (RectTransform)glowObject.transform;
        rect.SetParent(assembly, false);
        rect.anchorMin = new Vector2(0.08f, 0.02f);
        rect.anchorMax = new Vector2(0.92f, 0.92f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Image glow = glowObject.GetComponent<Image>();
        glow.sprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        glow.color = new Color(1f, 0.54f, 0.12f, 0f);
        glow.raycastTarget = false;
        UnityEditor.EditorUtility.SetDirty(glowObject);
    }

    private static void EnsureGeneratedDropTarget(Transform root)
    {
        Transform beaker = root.Find("LaboratoryView/BeakerAssembly/MainBeaker");
        if (beaker == null)
            return;
        UnityEditor.GameObjectUtility.RemoveMonoBehavioursWithMissingScript(beaker.gameObject);
        Level2DropTarget[] staleTargets = beaker.GetComponents<Level2DropTarget>();
        for (int i = 0; i < staleTargets.Length; i++)
            if (staleTargets[i] != null)
                UnityEditor.Undo.DestroyObjectImmediate(staleTargets[i]);
        UnityEditor.Undo.AddComponent<Level2DropTarget>(beaker.gameObject);
        UnityEditor.EditorUtility.SetDirty(beaker.gameObject);
    }

    private void EnsureGeneratedSliderVisibility(Transform root)
    {
        Transform sliderRoot = root.Find("LaboratoryView/QuantityOverlay/QuantityPanel/AmountSlider");
        if (sliderRoot == null)
            return;
        Transform track = sliderRoot.Find("Track");
        Image trackImage = track != null ? track.GetComponent<Image>() : null;
        if (trackImage != null && quantitySliderTrackSprite != null) { trackImage.sprite = quantitySliderTrackSprite; trackImage.type = Image.Type.Sliced; }
        SetGeneratedImageColor(track, Color.white);
        Transform fill = sliderRoot.Find("Fill");
        Image fillImage = fill != null ? fill.GetComponent<Image>() : null;
        if (fillImage != null && quantitySliderFillSprite != null) { fillImage.sprite = quantitySliderFillSprite; fillImage.type = Image.Type.Sliced; }
        SetGeneratedImageColor(fill, Color.white);
        Transform handle = sliderRoot.Find("Handle");
        if (handle != null)
        {
            Image handleImage = handle.GetComponent<Image>();
            if (handleImage != null && quantitySliderHandleSprite != null) { handleImage.sprite = quantitySliderHandleSprite; handleImage.preserveAspect = true; }
            SetGeneratedImageColor(handle, Color.white);
        }
    }

    private void EnsureGeneratedFluidVisuals(Transform root)
    {
        Transform lab = root.Find("LaboratoryView");
        Transform assembly = lab.Find("BeakerAssembly");
        Image legacyLiquid = assembly.Find("Liquid").GetComponent<Image>();
        legacyLiquid.enabled = false;

        Transform mainBeaker = assembly.Find("MainBeaker");
        Transform dynamicLiquid = assembly.Find("DynamicLiquid");
        if (dynamicLiquid == null)
        {
            GameObject liquidObject = new GameObject("DynamicLiquid", typeof(RectTransform), typeof(CanvasRenderer), typeof(Level2LiquidSurfaceGraphic));
            liquidObject.layer = 5;
            RectTransform rect = (RectTransform)liquidObject.transform;
            rect.SetParent(assembly, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            dynamicLiquid = liquidObject.transform;
        }
        Level2LiquidSurfaceGraphic beakerSurface = dynamicLiquid.GetComponent<Level2LiquidSurfaceGraphic>();
        if (beakerSurface == null)
            beakerSurface = UnityEditor.Undo.AddComponent<Level2LiquidSurfaceGraphic>(dynamicLiquid.gameObject);
        beakerSurface.raycastTarget = false;
        beakerSurface.SetContainerImage(mainBeaker.GetComponent<Image>());
        // Follow the beaker's rounded floor and inner side walls so even a
        // shallow fill reaches the glass edge without visible side gaps.
        beakerSurface.Configure(0f, new Color32(48, 164, 246, 255), 0.055f, 0.79f, 0.31f, 0.37f);
        // The beaker art has a tinted, opaque glass body. Draw the clipped-to-
        // profile liquid over that interior while keeping a small inset so
        // the glass walls and rim stay visible around it.
        dynamicLiquid.SetSiblingIndex(mainBeaker.GetSiblingIndex() + 1);

        Transform heatGlow = assembly.Find("HeatGlow");
        if (heatGlow != null)
            heatGlow.SetSiblingIndex(mainBeaker.GetSiblingIndex());

        EnsureGeneratedTubeVisual(lab.Find("WaterSource/MaterialIcon"), waterSprite,
            new Color32(28, 132, 244, 255), 0.72f);
        EnsureGeneratedTubeVisual(lab.Find("SO3Source/MaterialIcon"), sulfurTrioxideSprite,
            new Color32(229, 242, 246, 220), 0.68f);
        UnityEditor.EditorUtility.SetDirty(assembly.gameObject);
        UnityEditor.EditorUtility.SetDirty(dynamicLiquid.gameObject);
    }

    private static void EnsureGeneratedTubeVisual(Transform icon, Sprite originalTube, Color liquidColor, float initialFill)
    {
        Image hitTarget = icon.GetComponent<Image>();
        hitTarget.sprite = originalTube;
        hitTarget.color = Color.white;
        hitTarget.preserveAspect = true;
        hitTarget.raycastTarget = true;
        Button sourceButton = icon.GetComponent<Button>();
        if (sourceButton != null)
            sourceButton.transition = Selectable.Transition.None;

        Transform liquid = icon.Find("TubeLiquid");
        Level2LiquidSurfaceGraphic liquidGraphic = liquid != null
            ? liquid.GetComponent<Level2LiquidSurfaceGraphic>() : null;
        if (liquidGraphic != null)
        {
            liquidGraphic.raycastTarget = false;
            liquidGraphic.Configure(initialFill, liquidColor, 0.085f, 0.73f, 0.147f, 0.147f);
            liquid.gameObject.SetActive(false);
        }

        Transform glass = icon.Find("TubeGlass");
        if (glass != null)
        {
            glass.gameObject.SetActive(false);
        }
        UnityEditor.EditorUtility.SetDirty(icon.gameObject);
    }

    private static void SetGeneratedRect(Transform target, Vector2 anchorMin, Vector2 anchorMax)
    {
        if (target == null)
            return;
        RectTransform rect = target.GetComponent<RectTransform>();
        if (rect == null)
            return;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        UnityEditor.EditorUtility.SetDirty(rect);
    }

    private static void SetGeneratedImageColor(Transform target, Color color)
    {
        Image image = target != null ? target.GetComponent<Image>() : null;
        if (image == null)
            return;
        image.color = color;
        UnityEditor.EditorUtility.SetDirty(image);
    }

    private void SetEditorPreviewText()
    {
        _tutorialHeader.text = "LEVEL 2 · SULFURIC ACID";
        _tutorialPage.text = "CARD 1 / 3";
        _tutorialTitle.text = "Meet the reaction";
        _tutorialBody.text = "In this virtual model, water and sulfur trioxide (SO₃) form sulfuric acid (H₂SO₄). The reaction releases heat.";
        _tutorialImageLabel.text = "SO₃ + H₂O → H₂SO₄";
        _tutorialNextLabel.text = "Next";
        _labTitle.text = "Sulfuric acid simulation";
        _formulaText.text = "SO₃ + H₂O → H₂SO₄ + heat";
        _elapsedLabel.text = "TIME";
        _temperatureLabel.text = "TEMP";
        _reactionStatus.text = "Place water in the beaker first.";
        _waterLabel.text = "Water · H₂O";
        _so3Label.text = "Sulfur trioxide · SO₃";
        _beakerLabel.text = "Main reaction beaker";
        _quantityTitle.text = "Add a material";
        _quantityInstruction.text = "Choose the amount for this addition.";
        _quantityConfirmLabel.text = "Add";
        _quantityCancelLabel.text = "Cancel";
        _hintText.text = "Begin with water in the beaker.";
        _finishLabel.text = "Finish experiment";
        _detailsButtonLabel.text = "View details";
        _detailsTitle.text = "Experiment feedback";
        _detailsGoodTitle.text = "Correct actions";
        _detailsBadTitle.text = "Needs improvement";
        _detailsGoodBody.text = "Correct order: water first, then add SO3 slowly.";
        _detailsBadBody.text = "Incorrect amount or overflow will be listed here.";
        _detailsCloseLabel.text = "Close";
    }
#endif

    private IEnumerator InitializeFlow()
    {
        yield return LocalizationSettings.InitializationOperation;
        yield return null;

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Level 2 cannot start because the scene has no Canvas.");
            yield break;
        }
        Transform root = canvas.transform.Find("Level2Flow");
        if (root == null)
        {
            Debug.LogError("Level2Flow was not installed in the Laboratory scene.");
            yield break;
        }

        BindInterface(root);
        SetLocalized(_labTitle, "level2.lab.title");
        SetLocalized(_formulaText, "level2.lab.equation");
        SetLocalized(_elapsedLabel, "level2.lab.elapsed");
        SetLocalized(_temperatureLabel, "level2.lab.temperature");
        SetLocalized(_finishLabel, "level2.lab.finish");
        SetLocalized(_waterLabel, "level2.material.water");
        SetLocalized(_so3Label, "level2.material.so3");
        SetLocalized(_beakerLabel, "level2.material.beaker");
        if (_softMistSprite == null)
            _softMistSprite = CreateSoftMistSprite();
        if (_heatGlow != null)
            _heatGlow.sprite = _softMistSprite;
        _tutorialIndex = 0;
        ShowTutorialCard(0);
    }

    private void BindInterface(Transform root)
    {
        _flowRoot = root.gameObject;
        _tutorialView = root.Find("TutorialView").gameObject;
        _labView = root.Find("LaboratoryView").gameObject;
        _quantityOverlay = root.Find("LaboratoryView/QuantityOverlay").gameObject;
        _waitOverlay = root.Find("LaboratoryView/WaitOverlay").gameObject;
        _resultsView = root.Find("ResultsView").gameObject;
        _hintPanel = root.Find("LaboratoryView/AssistantHintPanel").gameObject;
        _hintCanvasGroup = _hintPanel.GetComponent<CanvasGroup>();
        if (_hintCanvasGroup == null)
            _hintCanvasGroup = _hintPanel.AddComponent<CanvasGroup>();
        _hintCanvasGroup.alpha = 0f;
        _hintCanvasGroup.interactable = false;
        _hintCanvasGroup.blocksRaycasts = false;
        _hintPanel.SetActive(false);
        _detailsPanel = root.Find("ResultsView/DetailsOverlay").gameObject;
        _waitMistLayer = EnsureWaitMistLayer(_waitOverlay.transform);

        Transform tutorialCard = root.Find("TutorialView/TutorialCard");
        _tutorialHeader = FindText(tutorialCard, "Header");
        _tutorialTitle = FindText(tutorialCard, "CardTitle");
        _tutorialBody = FindText(tutorialCard, "CardBody");
        _tutorialImageLabel = FindText(tutorialCard, "LessonImage/Caption");
        _tutorialImage = tutorialCard.Find("LessonImage/Icon").GetComponent<Image>();
        _tutorialPage = FindText(tutorialCard, "Page");
        _tutorialNextButton = tutorialCard.Find("NextButton").GetComponent<Button>();
        _tutorialPreviousButton = tutorialCard.Find("PreviousButton").GetComponent<Button>();
        _tutorialNextLabel = FindText(tutorialCard, "NextButton/NextButtonLabel");

        Transform lab = root.Find("LaboratoryView");
        Transform fxRoot = lab.Find("Level2MistFX");
        if (fxRoot == null)
        {
            _fxRoot = CreateObject("Level2MistFX", lab, true);
            Stretch(_fxRoot.GetComponent<RectTransform>());
        }
        else
        {
            _fxRoot = fxRoot.gameObject;
            _fxRoot.SetActive(true);
            Stretch(_fxRoot.GetComponent<RectTransform>());
        }
        _labTitle = FindText(lab, "LabTitle");
        _formulaText = FindText(lab, "ReactionEquation");
        if (_labTitle != null)
            _labTitle.gameObject.SetActive(false);
        if (_formulaText != null)
            _formulaText.gameObject.SetActive(false);
        _reactionStatus = FindText(lab, "ReactionStatus");
        _temperatureLabel = FindText(lab, "TemperaturePanel/TemperatureLabel");
        _temperatureValue = FindText(lab, "TemperaturePanel/TemperatureValue");
        _elapsedLabel = FindText(lab, "ElapsedPanel/ElapsedLabel");
        _elapsedValue = FindText(lab, "ElapsedPanel/ElapsedValue");
        _finishButton = lab.Find("FinishButton").GetComponent<Button>();
        _finishLabel = FindText(lab, "FinishButton/FinishButtonLabel");
        _assistantHintButton = lab.Find("AssistantHintButton").GetComponent<Button>();
        _hintText = FindText(lab, "AssistantHintPanel/HintText");
        _waterLabel = FindText(lab, "WaterSource/MaterialLabel");
        _so3Label = FindText(lab, "SO3Source/MaterialLabel");
        _beakerLabel = FindText(lab, "BeakerLabel");
        if (_beakerLabel != null)
            _beakerLabel.gameObject.SetActive(false);
        _beakerImage = lab.Find("BeakerAssembly/MainBeaker").GetComponent<Image>();
        _beakerAssembly = lab.Find("BeakerAssembly").GetComponent<RectTransform>();
        _liquidImage = lab.Find("BeakerAssembly/Liquid").GetComponent<Image>();
        _liquidImage.enabled = false;
        _liquidSurface = lab.Find("BeakerAssembly/DynamicLiquid").GetComponent<Level2LiquidSurfaceGraphic>();
        _liquidSurface.SetContainerImage(_beakerImage);
        _whiteSprite = _liquidImage.sprite;
        _waterSourceImage = lab.Find("WaterSource/MaterialIcon").GetComponent<Image>();
        _so3SourceImage = lab.Find("SO3Source/MaterialIcon").GetComponent<Image>();
        _fxRoot.transform.SetSiblingIndex(lab.Find("SO3Source").GetSiblingIndex() + 1);
        _waterTubeLiquid = lab.Find("WaterSource/MaterialIcon/TubeLiquid").GetComponent<Level2LiquidSurfaceGraphic>();
        _so3TubeLiquid = lab.Find("SO3Source/MaterialIcon/TubeLiquid").GetComponent<Level2LiquidSurfaceGraphic>();
        _heatGlow = lab.Find("BeakerAssembly/HeatGlow").GetComponent<Image>();

        Transform quantity = root.Find("LaboratoryView/QuantityOverlay/QuantityPanel");
        _quantityTitle = FindText(quantity, "Title");
        _quantityInstruction = FindText(quantity, "Instruction");
        _quantityMaterial = FindText(quantity, "MaterialName");
        Transform quantityIcon = quantity.Find("MaterialIcon");
        _quantityMaterialIcon = quantityIcon != null ? quantityIcon.GetComponent<Image>() : null;
        _quantityValue = FindText(quantity, "AmountValue");
        _quantityUnit = FindText(quantity, "AmountUnit");
        _quantitySlider = quantity.Find("AmountSlider").GetComponent<Slider>();
        _quantityDecreaseButton = quantity.Find("DecreaseButton") != null ? quantity.Find("DecreaseButton").GetComponent<Button>() : null;
        _quantityIncreaseButton = quantity.Find("IncreaseButton") != null ? quantity.Find("IncreaseButton").GetComponent<Button>() : null;
        _quantityCloseButton = quantity.Find("CloseButton") != null ? quantity.Find("CloseButton").GetComponent<Button>() : null;
        _quantityConfirmButton = quantity.Find("ConfirmButton").GetComponent<Button>();
        _quantityConfirmLabel = FindText(quantity, "ConfirmButton/ConfirmButtonLabel");
        _quantityCancelButton = quantity.Find("CancelButton").GetComponent<Button>();
        _quantityCancelLabel = FindText(quantity, "CancelButton/CancelButtonLabel");
        Transform waitClock = root.Find("LaboratoryView/WaitOverlay/WaitClock");
        _waitClockImage = waitClock != null ? waitClock.GetComponent<Image>() : null;
        if (_waitClockImage != null)
        {
            if (waitClockSprite == null)
                waitClockSprite = LoadProjectSprite("Assets/_Project/Sprites/Level2/saat.png");
            if (waitClockSprite != null)
                _waitClockImage.sprite = waitClockSprite;
            _waitClockImage.preserveAspect = true;
            _waitClockImage.color = Color.white;
            _waitClockBaseScale = waitClock.localScale;
            Transform minuteHand = waitClock.Find("ClockHandMinute");
            Transform hourHand = waitClock.Find("ClockHandHour");
            if (minuteHand != null) minuteHand.gameObject.SetActive(false);
            if (hourHand != null) hourHand.gameObject.SetActive(false);
        }
        _waitValue = FindText(root.Find("LaboratoryView/WaitOverlay"), "WaitClock/Seconds");
        _waitCaption = FindText(root.Find("LaboratoryView/WaitOverlay"), "WaitCaption");

        Transform resultsInstance = root.Find("ResultsView/CommonResultsPanel");
        _commonResultsPanel = resultsInstance.GetComponent<CommonResultsPanel>();
        _detailsButton = root.Find("ResultsView/DetailsButton").GetComponent<Button>();
        _detailsButtonLabel = FindText(root.Find("ResultsView/DetailsButton"), "DetailsButtonLabel");
        Transform details = root.Find("ResultsView/DetailsOverlay/DetailsPanel");
        _detailsTitle = FindText(details, "Title");
        _detailsGoodTitle = FindText(details, "GoodColumn/Title");
        _detailsBadTitle = FindText(details, "BadColumn/Title");
        _detailsGoodBody = FindDetailsBody(details.Find("GoodColumn"));
        _detailsBadBody = FindDetailsBody(details.Find("BadColumn"));
        _detailsCloseButton = details.Find("CloseButton").GetComponent<Button>();
        _detailsCloseLabel = FindText(details, "CloseButton/CloseButtonLabel");

        if (_listenersBound)
            return;
        _tutorialNextButton.onClick.AddListener(AdvanceTutorial);
        _tutorialPreviousButton.onClick.AddListener(() => ShowTutorialCard(_tutorialIndex - 1));
        _assistantHintButton.onClick.AddListener(ShowNextHint);
        _finishButton.onClick.AddListener(FinishExperiment);
        _quantitySlider.onValueChanged.AddListener(UpdateAmountValue);
        UpdateAmountValue(_quantitySlider.value);
        if (_quantityDecreaseButton != null) _quantityDecreaseButton.onClick.AddListener(() => _quantitySlider.value = Mathf.Max(_quantitySlider.minValue, _quantitySlider.value - 0.5f));
        if (_quantityIncreaseButton != null) _quantityIncreaseButton.onClick.AddListener(() => _quantitySlider.value = Mathf.Min(_quantitySlider.maxValue, _quantitySlider.value + 0.5f));
        if (_quantityCloseButton != null) _quantityCloseButton.onClick.AddListener(CancelMaterialAddition);
        _quantityConfirmButton.onClick.AddListener(ConfirmMaterialAddition);
        _quantityCancelButton.onClick.AddListener(CancelMaterialAddition);
        _detailsButton.onClick.AddListener(() => _detailsPanel.SetActive(true));
        _detailsCloseButton.onClick.AddListener(() => _detailsPanel.SetActive(false));
        _commonResultsPanel.SetContinueAction(() => SceneManager.LoadScene("LevelMap"));
        _listenersBound = true;
    }

    private Transform EnsureWaitMistLayer(Transform waitOverlay)
    {
        Transform layer = waitOverlay.Find("ReactionMistLayer");
        if (layer == null)
        {
            GameObject layerObject = CreateObject("ReactionMistLayer", waitOverlay, true);
            layer = layerObject.transform;
            Stretch(layer.GetComponent<RectTransform>());
        }
        Transform clock = waitOverlay.Find("WaitClock");
        if (clock != null)
            layer.SetSiblingIndex(clock.GetSiblingIndex());
        return layer;
    }

    private void MoveExistingMistToWaitLayer()
    {
        if (_fxRoot == null || _waitMistLayer == null)
            return;
        for (int i = _fxRoot.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = _fxRoot.transform.GetChild(i);
            if (child.name == "MistPuff")
                child.SetParent(_waitMistLayer, true);
        }
    }

    private void BuildInterface(Transform canvas, CommonResultsPanel resultsPrefab)
    {
        _flowRoot = CreateObject("Level2Flow", canvas, true);
        Stretch(_flowRoot.GetComponent<RectTransform>());
        _tutorialView = CreateView("TutorialView", _flowRoot.transform);
        _labView = CreateView("LaboratoryView", _flowRoot.transform);
        _resultsView = CreateView("ResultsView", _flowRoot.transform);
        BuildTutorialView();
        BuildLaboratoryView();
        BuildResultsView(resultsPrefab);
        BindInterface(_flowRoot.transform);
        _tutorialView.SetActive(true);
        _labView.SetActive(false);
        _resultsView.SetActive(false);
    }

    private void BuildTutorialView()
    {
        Image background = CreateImage("TutorialBackground", _tutorialView.transform, Color.white,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(background.rectTransform);
        background.sprite = laboratoryBackgroundSprite;
        background.preserveAspect = true;
        Image shade = CreateImage("TutorialShade", _tutorialView.transform, new Color(0.12f, 0.06f, 0.19f, 0.25f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(shade.rectTransform);
        Image panel = CreateImage("TutorialCard", _tutorialView.transform, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1220, 820));
        panel.sprite = LoadProjectSprite("Assets/_Project/Sprites/Common/panel.png");
        panel.type = Image.Type.Simple;
        panel.preserveAspect = true;
        Transform card = panel.transform;
        _tutorialHeader = CreateText("Header", card, new Vector2(0.16f, 0.78f), new Vector2(0.84f, 0.89f),
            Vector2.zero, Vector2.zero, 30, new Color32(255, 224, 145, 255), TextAlignmentOptions.Center);
        _tutorialPage = CreateText("Page", card, new Vector2(0.2f, 0.72f), new Vector2(0.8f, 0.77f),
            Vector2.zero, Vector2.zero, 16, new Color32(228, 214, 250, 255), TextAlignmentOptions.Center);
        _tutorialTitle = CreateText("CardTitle", card, new Vector2(0.3f, 0.60f), new Vector2(0.88f, 0.69f),
            Vector2.zero, Vector2.zero, 34, new Color32(255, 224, 145, 255), TextAlignmentOptions.Left);
        Image lessonFrame = CreateImage("LessonImage", card, new Color(1, 1, 1, 0),
            new Vector2(0.23f, 0.5f), new Vector2(0.23f, 0.5f), new Vector2(0, 0), new Vector2(280, 350));
        _tutorialImage = CreateImage("Icon", lessonFrame.transform, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(_tutorialImage.rectTransform);
        _tutorialImage.preserveAspect = true;
        _tutorialImageLabel = CreateText("Caption", lessonFrame.transform, new Vector2(-0.35f, -0.30f), new Vector2(1.35f, 0.05f),
            new Vector2(0, -14), new Vector2(0, 34), 18, new Color32(255, 224, 145, 255), TextAlignmentOptions.Center);
        _tutorialBody = CreateText("CardBody", card, new Vector2(0.38f, 0.36f), new Vector2(0.88f, 0.58f),
            Vector2.zero, Vector2.zero, 23, new Color32(250, 237, 220, 255), TextAlignmentOptions.TopLeft);
        _tutorialBody.textWrappingMode = TextWrappingModes.Normal;
        _tutorialPreviousButton = CreateButton("PreviousButton", card, Color.white, new Vector2(0.20f, 0.20f), new Vector2(0.20f, 0.20f),
            Vector2.zero, new Vector2(88, 88), Color.white, "Assets/_Project/Sprites/Buttons/back.png");
        _tutorialNextButton = CreateButton("NextButton", card, Color.white, new Vector2(0.80f, 0.20f), new Vector2(0.80f, 0.20f),
            Vector2.zero, new Vector2(88, 88), Color.white, "Assets/_Project/Sprites/Buttons/next.png");
        _tutorialNextLabel = FindText(_tutorialNextButton.transform, "NextButtonLabel");
    }

    private void BuildLaboratoryView()
    {
        Image background = CreateImage("LaboratoryBackground", _labView.transform, Color.white,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(background.rectTransform);
        background.sprite = laboratoryBackgroundSprite;
        background.preserveAspect = true;

        _labTitle = CreateText("LabTitle", _labView.transform, new Vector2(0.28f, 0.90f), new Vector2(0.72f, 0.97f),
            Vector2.zero, Vector2.zero, 28, new Color32(69, 30, 92, 255), TextAlignmentOptions.Center);
        _formulaText = CreateText("ReactionEquation", _labView.transform, new Vector2(0.36f, 0.84f), new Vector2(0.64f, 0.89f),
            Vector2.zero, Vector2.zero, 22, new Color32(69, 30, 92, 255), TextAlignmentOptions.Center);
        _reactionStatus = CreateText("ReactionStatus", _labView.transform, new Vector2(0.28f, 0.78f), new Vector2(0.72f, 0.83f),
            Vector2.zero, Vector2.zero, 19, new Color32(69, 30, 92, 255), TextAlignmentOptions.Center);
        _reactionStatus.gameObject.SetActive(false);

        CreateClockTextPanel(_labView.transform, "ElapsedPanel", "ElapsedLabel", "ElapsedValue",
            new Vector2(0.84f, 0.91f), new Vector2(0.96f, 0.98f));
        _elapsedLabel = FindText(_labView.transform, "ElapsedPanel/ElapsedLabel");
        _elapsedValue = FindText(_labView.transform, "ElapsedPanel/ElapsedValue");
        CreateClockTextPanel(_labView.transform, "TemperaturePanel", "TemperatureLabel", "TemperatureValue",
            new Vector2(0.83f, 0.77f), new Vector2(0.96f, 0.84f));
        _temperatureLabel = FindText(_labView.transform, "TemperaturePanel/TemperatureLabel");
        _temperatureValue = FindText(_labView.transform, "TemperaturePanel/TemperatureValue");

        Transform assembly = CreateObject("BeakerAssembly", _labView.transform, true).transform;
        RectTransform assemblyRect = (RectTransform)assembly;
        assemblyRect.anchorMin = assemblyRect.anchorMax = new Vector2(0.5f, 0.52f);
        assemblyRect.sizeDelta = new Vector2(320, 430);
        _heatGlow = CreateImage("HeatGlow", assembly, new Color(1f, 0.54f, 0.12f, 0f),
            new Vector2(0.08f, 0.02f), new Vector2(0.92f, 0.92f), Vector2.zero, Vector2.zero);
        Stretch(_heatGlow.rectTransform);
        _heatGlow.sprite = _whiteSprite;
        _heatGlow.raycastTarget = false;
        _liquidImage = CreateImage("Liquid", assembly, new Color32(92, 194, 250, 215),
            new Vector2(0.22f, 0.08f), new Vector2(0.78f, 0.08f), Vector2.zero, Vector2.zero);
        _liquidImage.type = Image.Type.Simple;
        _liquidImage.raycastTarget = false;
        _liquidImage.rectTransform.pivot = new Vector2(0.5f, 0f);
        Image beaker = CreateImage("MainBeaker", assembly, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(beaker.rectTransform);
        beaker.sprite = beakerSprite;
        beaker.preserveAspect = true;
        beaker.raycastTarget = true;
        beaker.gameObject.AddComponent<Level2DropTarget>();
        _beakerImage = beaker;
        _beakerLabel = CreateText("BeakerLabel", _labView.transform, new Vector2(0.38f, 0.27f), new Vector2(0.62f, 0.32f),
            Vector2.zero, Vector2.zero, 19, new Color32(69, 30, 92, 255), TextAlignmentOptions.Center);
        _beakerLabel.gameObject.SetActive(false);
        _fxRoot = CreateObject("Level2MistFX", _labView.transform, true);
        Stretch(_fxRoot.GetComponent<RectTransform>());

        _waterSourceImage = BuildMaterialSource("WaterSource", waterSprite, Level2MaterialKind.Water,
            new Vector2(0.20f, 0.18f), new Vector2(190, 220));
        _waterLabel = FindText(_labView.transform, "WaterSource/MaterialLabel");
        _so3SourceImage = BuildMaterialSource("SO3Source", sulfurTrioxideSprite, Level2MaterialKind.SulfurTrioxide,
            new Vector2(0.80f, 0.18f), new Vector2(190, 220));
        _so3Label = FindText(_labView.transform, "SO3Source/MaterialLabel");

        GameObject hint = CreatePanel("AssistantHintPanel", _labView.transform, new Vector2(0.18f, 0.84f), new Vector2(0.18f, 0.84f),
            new Vector2(370, 160), new Color32(63, 29, 94, 242));
        _hintPanel = hint;
        _hintCanvasGroup = hint.AddComponent<CanvasGroup>();
        _hintCanvasGroup.alpha = 0f;
        _hintCanvasGroup.interactable = false;
        _hintCanvasGroup.blocksRaycasts = false;
        _hintText = CreateText("HintText", hint.transform, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f),
            Vector2.zero, Vector2.zero, 18, new Color32(255, 247, 230, 255), TextAlignmentOptions.Center);
        _hintPanel.SetActive(false);
        _assistantHintButton = CreateButton("AssistantHintButton", _labView.transform, Color.white,
            new Vector2(0.08f, 0.89f), new Vector2(0.08f, 0.89f), Vector2.zero, new Vector2(100, 100),
            Color.white, "Assets/_Project/Sprites/Buttons/empty.png");
        Image portrait = CreateImage("AssistantPortrait", _assistantHintButton.transform, Color.white,
            new Vector2(0.18f, 0.18f), new Vector2(0.82f, 0.82f), Vector2.zero, Vector2.zero);
        portrait.rectTransform.offsetMin = portrait.rectTransform.offsetMax = Vector2.zero;
        portrait.sprite = assistantSprite;
        portrait.preserveAspect = true;
        portrait.raycastTarget = false;
        _assistantHintButton.GetComponentInChildren<TMP_Text>().text = string.Empty;

        _finishButton = CreateButton("FinishButton", _labView.transform, Color.white,
            new Vector2(0.86f, 0.10f), new Vector2(0.86f, 0.10f), Vector2.zero, new Vector2(280, 72),
            new Color32(65, 30, 98, 255), "Assets/_Project/Sprites/Buttons/optionbutton.png");
        _finishLabel = FindText(_finishButton.transform, "FinishButtonLabel");
        BuildQuantityOverlay();
        BuildWaitOverlay();
    }

    private Image BuildMaterialSource(string name, Sprite sprite, Level2MaterialKind kind, Vector2 anchor, Vector2 size)
    {
        Transform source = CreateObject(name, _labView.transform, true).transform;
        RectTransform rect = (RectTransform)source;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        Image image = CreateImage("MaterialIcon", source, Color.white, new Vector2(0.1f, 0.22f), new Vector2(0.9f, 1f),
            Vector2.zero, Vector2.zero);
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = true;
        image.gameObject.AddComponent<CanvasGroup>();
        image.gameObject.AddComponent<Button>();
        Level2MaterialDrag drag = image.gameObject.AddComponent<Level2MaterialDrag>();
        drag.Configure(kind);
        CreateText("MaterialLabel", source, Vector2.zero, new Vector2(1, 0.22f), new Vector2(0, -8), Vector2.zero,
            19, new Color32(69, 30, 92, 255), TextAlignmentOptions.Center);
        return image;
    }

    private void BuildQuantityOverlay()
    {
        _quantityOverlay = CreateObject("QuantityOverlay", _labView.transform, false);
        Stretch(_quantityOverlay.GetComponent<RectTransform>());
        Image blocker = CreateImage("ModalBlocker", _quantityOverlay.transform, new Color(0.08f, 0.04f, 0.16f, 0.50f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(blocker.rectTransform);
        blocker.raycastTarget = true;
        GameObject panel = CreatePanel("QuantityPanel", _quantityOverlay.transform, new Vector2(0.79f, 0.53f),
            new Vector2(0.79f, 0.53f), new Vector2(590, 520), new Color32(255, 246, 230, 255));
        panel.GetComponent<Image>().sprite = LoadProjectSprite("Assets/_Project/Sprites/Common/panel.png");
        panel.GetComponent<Image>().preserveAspect = true;
        Transform p = panel.transform;
        _quantityTitle = CreateText("Title", p, new Vector2(0.12f, 0.80f), new Vector2(0.88f, 0.94f), Vector2.zero,
            Vector2.zero, 30, new Color32(65, 30, 98, 255), TextAlignmentOptions.Center);
        _quantityInstruction = CreateText("Instruction", p, new Vector2(0.12f, 0.71f), new Vector2(0.88f, 0.80f), Vector2.zero,
            Vector2.zero, 19, new Color32(84, 63, 99, 255), TextAlignmentOptions.Center);
        _quantityMaterialIcon = CreateImage("MaterialIcon", p, Color.white, new Vector2(0.15f, 0.53f), new Vector2(0.28f, 0.72f), Vector2.zero, Vector2.zero);
        _quantityMaterialIcon.preserveAspect = true;
        _quantityMaterialIcon.raycastTarget = false;
        _quantityMaterial = CreateText("MaterialName", p, new Vector2(0.30f, 0.58f), new Vector2(0.62f, 0.70f), Vector2.zero,
            Vector2.zero, 34, new Color32(65, 30, 98, 255), TextAlignmentOptions.Center);
        _quantityValue = CreateText("AmountValue", p, new Vector2(0.26f, 0.48f), new Vector2(0.68f, 0.58f), Vector2.zero,
            Vector2.zero, 27, new Color32(65, 30, 98, 255), TextAlignmentOptions.Center);
        _quantityUnit = CreateText("AmountUnit", p, new Vector2(0.68f, 0.48f), new Vector2(0.78f, 0.58f), Vector2.zero,
            Vector2.zero, 20, new Color32(84, 63, 99, 255), TextAlignmentOptions.Left);
        BuildAmountSlider(p);
        _quantityCancelButton = CreateButton("CancelButton", p, Color.white, new Vector2(0.30f, 0.19f), new Vector2(0.30f, 0.19f),
            Vector2.zero, new Vector2(190, 68), new Color32(65, 30, 98, 255), "Assets/_Project/Sprites/Buttons/button frame.png");
        _quantityCancelLabel = FindText(_quantityCancelButton.transform, "CancelButtonLabel");
        _quantityConfirmButton = CreateButton("ConfirmButton", p, Color.white, new Vector2(0.70f, 0.19f), new Vector2(0.70f, 0.19f),
            Vector2.zero, new Vector2(190, 68), new Color32(65, 30, 98, 255), "Assets/_Project/Sprites/Buttons/optionbutton.png");
        _quantityConfirmLabel = FindText(_quantityConfirmButton.transform, "ConfirmButtonLabel");
    }

    private void BuildAmountSlider(Transform parent)
    {
        GameObject root = CreateObject("AmountSlider", parent, true);
        RectTransform rect = (RectTransform)root.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.39f);
        rect.sizeDelta = new Vector2(420, 64);
        Image background = CreateImage("Track", root.transform, new Color32(82, 43, 112, 255),
            new Vector2(0f, 0.34f), new Vector2(1f, 0.66f), Vector2.zero, Vector2.zero);
        Stretch(background.rectTransform);
        if (quantitySliderTrackSprite != null)
        {
            background.sprite = quantitySliderTrackSprite;
            background.type = Image.Type.Sliced;
            background.color = Color.white;
        }
        Image fill = CreateImage("Fill", root.transform, Color.white,
            new Vector2(0.04f, 0f), new Vector2(0.96f, 1f), Vector2.zero, Vector2.zero);
        if (quantitySliderFillSprite != null)
        {
            fill.sprite = quantitySliderFillSprite;
            fill.type = Image.Type.Sliced;
        }
        Image handle = CreateImage("Handle", root.transform, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(62, 62));
        if (quantitySliderHandleSprite != null)
        {
            handle.sprite = quantitySliderHandleSprite;
            handle.preserveAspect = true;
        }
        Slider slider = root.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 50f;
        slider.wholeNumbers = false;
        slider.value = 0f;
        _quantitySlider = slider;
    }

    private void BuildWaitOverlay()
    {
        _waitOverlay = CreateObject("WaitOverlay", _labView.transform, false);
        Stretch(_waitOverlay.GetComponent<RectTransform>());
        Image blocker = CreateImage("WaitBlocker", _waitOverlay.transform, new Color(0.12f, 0.07f, 0.20f, 0.28f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Stretch(blocker.rectTransform);
        blocker.raycastTarget = true;
        Image clock = CreateImage("WaitClock", _waitOverlay.transform, new Color32(98, 55, 140, 255),
            new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(150, 150));
        clock.sprite = LoadProjectSprite("Assets/_Project/Sprites/Buttons/empty.png");
        clock.preserveAspect = true;
        Image handA = CreateImage("ClockHandMinute", clock.transform, Color.white, new Vector2(0.48f, 0.52f),
            new Vector2(0.54f, 0.82f), Vector2.zero, Vector2.zero);
        Image handB = CreateImage("ClockHandHour", clock.transform, new Color32(255, 220, 138, 255),
            new Vector2(0.51f, 0.48f), new Vector2(0.80f, 0.54f), Vector2.zero, Vector2.zero);
        _waitValue = CreateText("Seconds", clock.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0, -28), new Vector2(130, 42), 25, Color.white, TextAlignmentOptions.Center);
        _waitCaption = CreateText("WaitCaption", _waitOverlay.transform, new Vector2(0.30f, 0.40f),
            new Vector2(0.70f, 0.48f), Vector2.zero, Vector2.zero, 23, Color.white, TextAlignmentOptions.Center);
    }

    private void BuildResultsView(CommonResultsPanel prefab)
    {
        GameObject resultObject = null;
#if UNITY_EDITOR
        if (prefab != null)
            resultObject = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab.gameObject);
#endif
        if (resultObject == null && prefab != null)
            resultObject = Instantiate(prefab.gameObject);
        if (resultObject == null)
        {
            Debug.LogError("The shared CommonResultsPanel prefab is missing.");
            return;
        }
        resultObject.name = "CommonResultsPanel";
        resultObject.transform.SetParent(_resultsView.transform, false);
        resultObject.SetActive(false);
        RectTransform panelRect = resultObject.GetComponent<RectTransform>();
        Stretch(panelRect);
        _commonResultsPanel = resultObject.GetComponent<CommonResultsPanel>();

        _detailsButton = CreateButton("DetailsButton", _resultsView.transform, Color.white,
            new Vector2(0.34f, 0.14f), new Vector2(0.34f, 0.14f), Vector2.zero, new Vector2(300, 68),
            new Color32(65, 30, 98, 255), "Assets/_Project/Sprites/Buttons/button frame.png");
        _detailsButtonLabel = FindText(_detailsButton.transform, "DetailsButtonLabel");
        _detailsPanel = CreatePanel("DetailsOverlay", _resultsView.transform, Vector2.zero, Vector2.one, Vector2.zero,
            new Color(0.08f, 0.04f, 0.16f, 0.76f));
        Stretch(_detailsPanel.GetComponent<RectTransform>());
        _detailsPanel.GetComponent<Image>().raycastTarget = true;
        GameObject detailsCard = CreatePanel("DetailsPanel", _detailsPanel.transform, new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(1060, 680), Color.white);
        detailsCard.GetComponent<Image>().sprite = LoadProjectSprite("Assets/_Project/Sprites/Common/panel.png");
        detailsCard.GetComponent<Image>().preserveAspect = true;
        Transform details = detailsCard.transform;
        _detailsTitle = CreateText("Title", details, new Vector2(0.13f, 0.78f), new Vector2(0.87f, 0.91f), Vector2.zero,
            Vector2.zero, 32, new Color32(65, 30, 98, 255), TextAlignmentOptions.Center);
        CreateDetailsColumn(details, "GoodColumn", new Vector2(0.10f, 0.29f), new Vector2(0.48f, 0.73f));
        CreateDetailsColumn(details, "BadColumn", new Vector2(0.52f, 0.29f), new Vector2(0.90f, 0.73f));
        Image divider = CreateImage("ColumnDivider", details, new Color32(126, 90, 143, 115),
            new Vector2(0.5f, 0.31f), new Vector2(0.5f, 0.70f), Vector2.zero, new Vector2(2, 0));
        divider.raycastTarget = false;
        Button close = CreateButton("CloseButton", details, Color.white, new Vector2(0.5f, 0.15f), new Vector2(0.5f, 0.15f),
            Vector2.zero, new Vector2(240, 64), new Color32(65, 30, 98, 255), "Assets/_Project/Sprites/Buttons/optionbutton.png");
        _detailsCloseButton = close;
        _detailsCloseLabel = FindText(close.transform, "CloseButtonLabel");
        _detailsPanel.SetActive(false);
    }

    private void CreateDetailsColumn(Transform parent, string name, Vector2 min, Vector2 max)
    {
        Transform column = new GameObject(name, typeof(RectTransform)).transform;
        column.SetParent(parent, false);
        RectTransform rect = (RectTransform)column;
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        TMP_Text heading = CreateText("Title", column, new Vector2(0.02f, 0.86f), new Vector2(0.98f, 1f),
            Vector2.zero, Vector2.zero, 22, new Color32(83, 42, 112, 255), TextAlignmentOptions.Center);
        heading.fontStyle = FontStyles.Bold;
        TMP_Text body = CreateText("Body", column, new Vector2(0.04f, 0f), new Vector2(0.96f, 0.84f),
            Vector2.zero, Vector2.zero, 18, new Color32(65, 30, 98, 255), TextAlignmentOptions.TopLeft);
        body.textWrappingMode = TextWrappingModes.Normal;
        CreateDetailsScroll(column, body);
    }

    private void CreateDetailsScroll(Transform column, TMP_Text body)
    {
        if (column == null || body == null || column.Find("BodyScroll") != null)
            return;

        RectTransform sourceRect = body.rectTransform;
        int siblingIndex = body.transform.GetSiblingIndex();
        Vector2 anchorMin = sourceRect.anchorMin;
        Vector2 anchorMax = sourceRect.anchorMax;
        Vector2 pivot = sourceRect.pivot;
        Vector2 anchoredPosition = sourceRect.anchoredPosition;
        Vector2 sizeDelta = sourceRect.sizeDelta;
        Vector3 localScale = sourceRect.localScale;
        Quaternion localRotation = sourceRect.localRotation;

        GameObject scrollObject = new GameObject("BodyScroll", typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image), typeof(ScrollRect));
        RectTransform scrollRect = scrollObject.GetComponent<RectTransform>();
        scrollRect.SetParent(column, false);
        scrollRect.SetSiblingIndex(siblingIndex);
        scrollRect.anchorMin = anchorMin;
        scrollRect.anchorMax = anchorMax;
        scrollRect.pivot = pivot;
        scrollRect.anchoredPosition = anchoredPosition;
        scrollRect.sizeDelta = sizeDelta;
        scrollRect.localScale = localScale;
        scrollRect.localRotation = localRotation;

        Image hitTarget = scrollObject.GetComponent<Image>();
        hitTarget.color = new Color(1f, 1f, 1f, 0f);
        hitTarget.raycastTarget = true;
        hitTarget.maskable = true;

        GameObject viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        RectTransform viewport = viewportObject.GetComponent<RectTransform>();
        viewport.SetParent(scrollRect, false);
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = Vector2.zero;
        viewport.offsetMax = Vector2.zero;

        body.transform.SetParent(viewport, false);
        body.name = "BodyText";
        RectTransform content = body.rectTransform;
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        content.localScale = Vector3.one;
        content.localRotation = Quaternion.identity;

        ContentSizeFitter fitter = body.GetComponent<ContentSizeFitter>();
        if (fitter == null)
            fitter = body.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        body.textWrappingMode = TextWrappingModes.Normal;
        body.overflowMode = TextOverflowModes.Overflow;
        body.raycastTarget = false;

        ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.inertia = true;
        scroll.scrollSensitivity = 35f;
    }

#if UNITY_EDITOR
    private void EnsureGeneratedDetailsColumns(Transform root)
    {
        Transform details = root.Find("ResultsView/DetailsOverlay/DetailsPanel");
        if (details == null)
            return;

        if (details.Find("GoodColumn") == null)
        {
            Transform oldBody = details.Find("Body");
            if (oldBody != null) oldBody.gameObject.SetActive(false);
            CreateDetailsColumn(details, "GoodColumn", new Vector2(0.10f, 0.29f), new Vector2(0.48f, 0.73f));
            Image divider = CreateImage("ColumnDivider", details, new Color32(126, 90, 143, 115),
                new Vector2(0.5f, 0.31f), new Vector2(0.5f, 0.70f), Vector2.zero, new Vector2(2, 0));
            divider.raycastTarget = false;
        }
        if (details.Find("BadColumn") == null)
            CreateDetailsColumn(details, "BadColumn", new Vector2(0.52f, 0.29f), new Vector2(0.90f, 0.73f));

        EnsureScrollableDetailsColumn(details.Find("GoodColumn"));
        EnsureScrollableDetailsColumn(details.Find("BadColumn"));
        UnityEditor.EditorUtility.SetDirty(details.gameObject);
    }

    private void EnsureScrollableDetailsColumn(Transform column)
    {
        if (column == null || column.Find("BodyScroll") != null)
            return;
        Transform oldBody = column.Find("Body");
        TMP_Text body = oldBody != null ? oldBody.GetComponent<TMP_Text>() : null;
        if (body != null)
            CreateDetailsScroll(column, body);
    }

    public void EnsureLevel2DetailsScrolling(Transform canvas)
    {
        if (canvas == null)
            return;
        Transform root = canvas.Find("Level2Flow");
        if (root != null)
            EnsureGeneratedDetailsColumns(root);
    }
#endif

    private void AdvanceTutorial()
    {
        _tutorialIndex++;
        if (_tutorialIndex >= Level2Content.Cards.Length)
        {
            _tutorialView.SetActive(false);
            _labView.SetActive(true);
            _labStartedAt = PausePanelController.GameTime;
            _waterMl = _so3Ml = _lastReactedMoles = _reactionHeatKj = 0f;
            _orderCorrect = true;
            _overflowed = false;
            _hasReacted = false;
            _temperatureC = 22f;
            UpdateLiquid();
            SetLocalized(_reactionStatus, "level2.status.ready");
            return;
        }
        ShowTutorialCard(_tutorialIndex);
    }

    private void ShowTutorialCard(int index)
    {
        _tutorialView.SetActive(true);
        _labView.SetActive(false);
        _resultsView.SetActive(false);
        _tutorialIndex = Mathf.Clamp(index, 0, Level2Content.Cards.Length - 1);
        if (_tutorialPreviousButton != null)
            _tutorialPreviousButton.gameObject.SetActive(_tutorialIndex > 0);
        Level2TutorialCard card = Level2Content.Cards[_tutorialIndex];
        _tutorialPage.text = string.Format("{0} / {1}", _tutorialIndex + 1, Level2Content.Cards.Length);
        SetLocalized(_tutorialHeader, "level2.tutorial.header");
        SetLocalized(_tutorialTitle, card.TitleKey);
        SetLocalized(_tutorialBody, card.BodyKey);
        SetLocalized(_tutorialImageLabel, card.ImageKey);
        _tutorialImage.sprite = _tutorialIndex == 0 ? assistantSprite : _tutorialIndex == 1 ? waterSprite : sulfurTrioxideSprite;
        _tutorialNextLabel.text = "Next";
        SetLocalized(_tutorialNextLabel, "level2.tutorial.next");
    }

    public void SelectMaterial(Level2MaterialKind material)
    {
        if (_isLocked || !_labView.activeSelf)
            return;
        _pendingMaterial = material;
        Level2LiquidSurfaceGraphic stock = material == Level2MaterialKind.Water ? _waterTubeLiquid : _so3TubeLiquid;
        if (stock != null && stock.FillAmount < 0.65f)
            stock.SetFillAmount(material == Level2MaterialKind.Water ? 0.72f : 0.68f);
        _quantityOverlay.SetActive(true);
        _quantitySlider.value = 0f;
        SetLocalized(_quantityTitle, "level2.quantity.title");
        SetLocalized(_quantityInstruction, "level2.quantity.instruction");
        SetLocalized(_quantityCancelLabel, "level2.quantity.cancel");
        SetLocalized(_quantityConfirmLabel, "level2.quantity.confirm");
        SetLocalized(_quantityUnit, "level2.quantity.unit");
        bool turkish = LocalizationSettings.SelectedLocale != null &&
            LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("tr");
        if (_quantityMaterial != null)
        {
            _quantityMaterial.text = material == Level2MaterialKind.Water
                ? (turkish ? "Su · H₂O" : "Water · H₂O")
                : (turkish ? "Kükürt trioksit · SO₃" : "Sulfur trioxide · SO₃");
            _quantityMaterial.enableAutoSizing = true;
            _quantityMaterial.fontSizeMin = 18f;
            _quantityMaterial.fontSizeMax = 34f;
            SetLocalized(_quantityMaterial, material == Level2MaterialKind.Water ? "level2.material.water" : "level2.material.so3");
        }
        if (_quantityMaterialIcon != null)
        {
            _quantityMaterialIcon.sprite = material == Level2MaterialKind.Water ? waterSprite : sulfurTrioxideSprite;
            _quantityMaterialIcon.preserveAspect = true;
        }
        UpdateAmountValue(_quantitySlider.value);
    }

    private void LateUpdate()
    {
        if (_quantitySlider != null && _quantitySlider.gameObject.activeInHierarchy)
            UpdateSliderFillVisual();
    }
    private void UpdateAmountValue(float value)
    {
        if (_quantityValue != null)
            _quantityValue.text = value.ToString("0.0", LocalizationSettings.SelectedLocale != null &&
                LocalizationSettings.SelectedLocale.Identifier.Code == "tr" ? System.Globalization.CultureInfo.GetCultureInfo("tr-TR") : System.Globalization.CultureInfo.InvariantCulture);

        UpdateSliderFillVisual();
    }

    private void UpdateSliderFillVisual()
    {
        if (_quantitySlider == null || _quantitySlider.fillRect == null || _quantitySlider.handleRect == null)
            return;

        RectTransform fill = _quantitySlider.fillRect;
        RectTransform fillParent = fill.parent as RectTransform;
        RectTransform track = fillParent != null ? fillParent.Find("Track") as RectTransform : null;
        if (fillParent == null || track == null)
            return;
        Image fillImage = fill.GetComponent<Image>();

        // Measure Track in Fill's parent space so differing anchors or parents
        // cannot move the Fill away from the track.
        Vector3 trackLeftWorld = track.TransformPoint(new Vector3(track.rect.xMin, track.rect.center.y, 0f));
        Vector3 trackRightWorld = track.TransformPoint(new Vector3(track.rect.xMax, track.rect.center.y, 0f));
        Vector3 trackCenterWorld = track.TransformPoint(track.rect.center);
        float trackLeft = fillParent.InverseTransformPoint(trackLeftWorld).x;
        float trackRight = fillParent.InverseTransformPoint(trackRightWorld).x;
        float trackCenterY = fillParent.InverseTransformPoint(trackCenterWorld).y;
        float normalizedAmount = _quantitySlider.normalizedValue;
        // Match the Fill to the Track's inner content, not its decorative outer
        // frame. The bounds come from the actual sliced Track sprite, so this
        // remains fixed while the amount changes.
        float leftInset = 0f;
        float rightInset = 0f;
        Image trackImage = track.GetComponent<Image>();
        if (trackImage != null && trackImage.sprite != null)
        {
            Rect spriteRect = trackImage.sprite.rect;
            Vector4 border = trackImage.sprite.border;
            if (spriteRect.width > 0f)
            {
                float trackScaleX = track.rect.width / spriteRect.width;
                leftInset = border.x * trackScaleX;
                rightInset = border.z * trackScaleX;
            }
        }
        // The texture's serialized left border includes decorative outer pixels,
        // so it is wider than the visible inner Track edge. Keep only the small
        // inner-frame inset on the left; the right edge remains unchanged.
        leftInset = -10f;
        float fillStart = trackLeft + leftInset;
        float fillEnd = Mathf.Max(fillStart, trackRight - rightInset);
        float fillWidth = fillEnd - fillStart;

        if (fillImage != null)
        {
            // Keep the Fill RectTransform fixed and clip the sprite horizontally.
            // This prevents its visible left edge from shifting as it fills.
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = 0;
            fillImage.fillClockwise = true;
            fillImage.fillAmount = normalizedAmount;
            fillImage.preserveAspect = false;
        }

        Vector2 fillAnchorMin = fill.anchorMin;
        Vector2 fillAnchorMax = fill.anchorMax;
        fillAnchorMin.x = 0f;
        fillAnchorMax.x = 0f;
        fillAnchorMin.y = 0.5f;
        fillAnchorMax.y = 0.5f;
        fill.anchorMin = fillAnchorMin;
        fill.anchorMax = fillAnchorMax;
        Vector2 fillPivot = fill.pivot;
        fillPivot.x = 0f;
        fillPivot.y = 0.5f;
        fill.pivot = fillPivot;
        Vector2 fillSize = fill.sizeDelta;
        fillSize.x = fillWidth;
        fillSize.y = track.rect.height * 0.34f;
        fill.sizeDelta = fillSize;
        Vector2 fillPosition = fill.anchoredPosition;
        fillPosition.x = fillStart - fillParent.rect.xMin;
        fillPosition.y = trackCenterY - fillParent.rect.center.y;
        fill.anchoredPosition = fillPosition;
        // Restore the serialized thumb size, center it vertically on the track,
        // and let Slider anchors drive its horizontal movement.
        RectTransform handle = _quantitySlider.handleRect;
        Vector2 handleAnchorMin = handle.anchorMin;
        Vector2 handleAnchorMax = handle.anchorMax;
        // Keep the thumb anchored to the Canvas center. Moving its anchors and
        // its anchored position at the same time lets Slider fight this layout
        // and can make the thumb disappear at the right end.
        handleAnchorMin.x = 0.5f;
        handleAnchorMax.x = 0.5f;
        handleAnchorMin.y = 0.5f;
        handleAnchorMax.y = 0.5f;
        handle.anchorMin = handleAnchorMin;
        handle.anchorMax = handleAnchorMax;
        // The generated Canvas uses a 62x62 thumb. Restore that authored size
        // every frame so a driven Slider RectTransform can never leave a
        // negative or collapsed height behind.
        handle.sizeDelta = new Vector2(62f, 62f);
        handle.localScale = Vector3.one;
        Image handleImage = handle.GetComponent<Image>();
        if (handleImage != null)
        {
            handleImage.enabled = true;
            handleImage.color = Color.white;
            handleImage.preserveAspect = true;
            handleImage.raycastTarget = true;
        }
        handle.SetAsLastSibling();
        Vector2 handlePosition = handle.anchoredPosition;
        handlePosition.y = track.rect.center.y - fillParent.rect.center.y;
        RectTransform handleParent = handle.parent as RectTransform;
        if (handleParent != null)
        {
            float trackLeftInHandleParent = handleParent.InverseTransformPoint(trackLeftWorld).x;
            float trackRightInHandleParent = handleParent.InverseTransformPoint(trackRightWorld).x;
            float halfHandleWidth = handle.rect.width * 0.5f;
            float minHandleCenter = trackLeftInHandleParent + halfHandleWidth;
            float maxHandleCenter = trackRightInHandleParent - halfHandleWidth;
            float desiredHandleCenter = Mathf.Lerp(minHandleCenter, maxHandleCenter, normalizedAmount);
            handlePosition.x = desiredHandleCenter - handleParent.rect.center.x;
        }
        handle.anchoredPosition = handlePosition;
    }
    private void CancelMaterialAddition()
    {
        _quantityOverlay.SetActive(false);
    }

    private void ConfirmMaterialAddition()
    {
        if (_isLocked)
            return;
        Level2MaterialKind material = _pendingMaterial;
        float amount = _quantitySlider.value;
        float previousVolume = _waterMl + _so3Ml;
        if (material == Level2MaterialKind.Water)
        {
            _waterMl += amount;
            if (_so3Ml > 0f)
                _orderCorrect = false;
        }
        else
        {
            if (_waterMl <= 0f)
                _orderCorrect = false;
            _so3Ml += amount;
        }

        _quantityOverlay.SetActive(false);
        _elapsedSeconds = PausePanelController.GameTime - _labStartedAt;
        _overflowed = _waterMl + _so3Ml > BeakerLimitMl;
        _isLocked = true;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayLiquidLoop();
        StartCoroutine(PourAndReact(material, amount, previousVolume, _waterMl + _so3Ml));
    }

    private IEnumerator PourAndReact(Level2MaterialKind material, float amount, float previousVolume, float nextVolume)
    {
        yield return AnimatePour(material, amount, previousVolume, nextVolume);
        if (AudioManager.Instance != null) AudioManager.Instance.StopSFX();
        UpdateTemperature();

        if (_waterMl > 0f && _so3Ml > 0f)
        {
            _hasReacted = true;
            EmitMistBurst();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBubblingLoop();
            yield return AnimateReactionColor(new Color32(247, 250, 241, 255), 0.48f);
            SetLocalized(_reactionStatus, _orderCorrect ? "level2.status.wait" : "level2.status.order");
            yield return ReactionWait(amount);
        }
        else
        {
            _isLocked = false;
            if (_overflowed)
                SetLocalized(_reactionStatus, "level2.status.overflow");
            else
                SetLocalized(_reactionStatus, material == Level2MaterialKind.Water
                    ? "level2.status.water" : "level2.status.order");
        }
    }

    private IEnumerator AnimatePour(Level2MaterialKind material, float amount, float previousVolume, float nextVolume)
    {
        Image source = material == Level2MaterialKind.Water ? _waterSourceImage : _so3SourceImage;
        Level2LiquidSurfaceGraphic stock = material == Level2MaterialKind.Water ? _waterTubeLiquid : _so3TubeLiquid;
        if (source == null || _fxRoot == null || _beakerImage == null || _liquidSurface == null)
            yield break;

        RectTransform vessel = source.rectTransform;
        Button button = source.GetComponent<Button>();
        if (button != null) button.interactable = false;
        CanvasGroup group = source.GetComponent<CanvasGroup>();
        if (group != null) group.blocksRaycasts = false;

        Vector3 homePosition = vessel.position;
        Quaternion homeRotation = vessel.rotation;
        Vector3 rim = _beakerImage.rectTransform.TransformPoint(new Vector3(0f,
            _beakerImage.rectTransform.rect.height * 0.31f, 0f));
        float tilt = material == Level2MaterialKind.Water ? -67f : 67f;
        Quaternion pourRotation = Quaternion.Euler(0f, 0f, tilt);
        Vector3 spoutOffset = vessel.parent.TransformVector(new Vector3(0f, vessel.rect.height * 0.46f, 0f));
        Vector3 pourPosition = rim + Vector3.up * 12f - pourRotation * spoutOffset;

        yield return AnimateVesselPose(vessel, homePosition, homeRotation, pourPosition, homeRotation, 0.48f);
        yield return AnimateVesselPose(vessel, pourPosition, homeRotation, pourPosition, pourRotation, 0.36f);

        GameObject streamObject = new GameObject("PouringLiquidStream", typeof(RectTransform), typeof(CanvasRenderer), typeof(Level2PourStreamGraphic));
        streamObject.layer = 5;
        RectTransform streamRect = (RectTransform)streamObject.transform;
        streamRect.SetParent(_fxRoot.transform, false);
        Stretch(streamRect);
        Level2PourStreamGraphic stream = streamObject.GetComponent<Level2PourStreamGraphic>();
        stream.raycastTarget = false;
        streamObject.transform.SetAsLastSibling();

        Color sourceTint = material == Level2MaterialKind.Water
            ? new Color32(48, 177, 250, 245)
            : new Color32(220, 239, 244, 232);
        Color beakerColor = previousVolume > 0f ? _liquidSurface.LiquidColor
            : material == Level2MaterialKind.Water ? new Color32(48, 177, 250, 255) : new Color32(220, 239, 244, 255);
        float startingFill = Mathf.Clamp01(previousVolume / BeakerLimitMl);
        float targetFill = Mathf.Clamp01(nextVolume / BeakerLimitMl);
        float stockStart = stock.FillAmount;
        float stockEnd = Mathf.Max(0f, stockStart * (1f - Mathf.Clamp01(amount / 50f)));
        const float pourDuration = 1.65f;
        float elapsed = 0f;
        _liquidSurface.AddWobbleImpulse(0.45f);
        while (elapsed < pourDuration)
        {
            elapsed += PausePanelController.DeltaTime;
            float t = Mathf.Clamp01(elapsed / pourDuration);
            float flow = Mathf.SmoothStep(0f, 1f, t);
            Vector3 spout = vessel.TransformPoint(new Vector3(0f, vessel.rect.height * 0.46f, 0f));
            Vector3 surface = _liquidSurface.GetLiquidSurfaceWorldPos();
            stream.SetFlow(spout, surface, sourceTint, flow, 25f);
            _liquidSurface.SetLiquidColor(beakerColor);
            _liquidSurface.SetFillAmount(Mathf.Lerp(startingFill, targetFill, flow));
            if (stock != null)
                stock.SetFillAmount(Mathf.Lerp(stockStart, stockEnd, flow));
            yield return null;
        }
        stream.StopFlow();
        _liquidSurface.SetLiquidColor(beakerColor);
        _liquidSurface.SetFillAmount(targetFill);
        if (stock != null)
            stock.SetFillAmount(stockEnd);
        _liquidSurface.AddWobbleImpulse(0.7f);
        yield return PausePanelController.WaitForSeconds(0.12f);
        Destroy(streamObject);

        yield return AnimateVesselPose(vessel, pourPosition, pourRotation, homePosition, homeRotation, 0.62f);
        if (group != null) group.blocksRaycasts = true;
        if (button != null) button.interactable = true;
    }

    private static IEnumerator AnimateVesselPose(RectTransform vessel, Vector3 fromPosition, Quaternion fromRotation,
        Vector3 toPosition, Quaternion toRotation, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += PausePanelController.DeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            vessel.position = Vector3.Lerp(fromPosition, toPosition, t);
            vessel.rotation = Quaternion.Slerp(fromRotation, toRotation, t);
            yield return null;
        }
        vessel.position = toPosition;
        vessel.rotation = toRotation;
    }

    private IEnumerator AnimateLiquidFill(float fromVolume, float toVolume)
    {
        const float duration = 0.48f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += PausePanelController.DeltaTime;
            SetLiquidFill(Mathf.Lerp(fromVolume, toVolume, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        SetLiquidFill(toVolume);
    }

    private IEnumerator AnimateReactionColor(Color reactionColor, float duration)
    {
        if (_liquidSurface == null)
            yield break;
        Color start = _liquidSurface.LiquidColor;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += PausePanelController.DeltaTime;
            _liquidSurface.SetLiquidColor(Color.Lerp(start, reactionColor, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        _liquidSurface.SetLiquidColor(reactionColor);
    }

    private IEnumerator ReactionWait(float addedAmount)
    {
        _isLocked = true;
        _waitOverlay.SetActive(true);
        MoveExistingMistToWaitLayer();
        SetLocalized(_waitCaption, "level2.status.wait");
        float moles = Mathf.Min(_so3Ml * 1.97f / 80.06f, _waterMl / 18.015f);
        float newlyReacted = Mathf.Max(0f, moles - _lastReactedMoles);
        _lastReactedMoles = Mathf.Max(_lastReactedMoles, moles);
        _reactionHeatKj += newlyReacted * 227f;
        UpdateTemperature();
        Coroutine mist = StartCoroutine(ContinuousMist());
        float seconds = Mathf.Clamp(2f + addedAmount * 0.16f, 3f, 9f);
        Coroutine heat = StartCoroutine(AnimateReactionHeat(seconds));
        Coroutine clockPulse = StartCoroutine(PulseWaitClock());
        while (seconds > 0f)
        {
            _waitValue.text = Mathf.CeilToInt(seconds).ToString("00");
            seconds -= PausePanelController.DeltaTime;
            yield return null;
        }
        StopCoroutine(mist);
        StopCoroutine(heat);
        StopCoroutine(clockPulse);
        if (_waitClockImage != null)
            _waitClockImage.rectTransform.localScale = _waitClockBaseScale;
        if (_heatGlow != null)
            _heatGlow.color = new Color(1f, 0.54f, 0.12f, 0f);
        _waitOverlay.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.StopSFX();
        _isLocked = false;
        SetLocalized(_reactionStatus, _overflowed ? "level2.status.overflow" : "level2.status.complete");
    }

    private IEnumerator PulseWaitClock()
    {
        if (_waitClockImage == null)
            yield break;

        RectTransform clockRect = _waitClockImage.rectTransform;
        float elapsed = 0f;
        while (_waitOverlay.activeSelf)
        {
            elapsed += PausePanelController.DeltaTime;
            float phase = (elapsed % 1f) * Mathf.PI * 2f;
            float pulse = Mathf.Max(0f, Mathf.Sin(phase));
            float scale = 1f + pulse * 0.12f;
            clockRect.localScale = Vector3.Scale(_waitClockBaseScale, new Vector3(scale, scale, 1f));
            yield return null;
        }
        clockRect.localScale = _waitClockBaseScale;
    }

    private IEnumerator ContinuousMist()
    {
        while (true)
        {
            SpawnMistPuff();
            yield return PausePanelController.WaitForSeconds(0.12f);
        }
    }

    private void EmitMistBurst()
    {
        for (int i = 0; i < 13; i++)
            SpawnMistPuff();
    }

    private void SpawnMistPuff()
    {
        if (_fxRoot == null || !_labView.activeSelf)
            return;
        Transform parent = _waitOverlay != null && _waitOverlay.activeSelf && _waitMistLayer != null
            ? _waitMistLayer : _fxRoot.transform;
        Image puff = CreateImage("MistPuff", parent, new Color(1f, 1f, 1f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(UnityEngine.Random.Range(-145f, 145f), 170f),
            new Vector2(UnityEngine.Random.Range(220f, 310f), UnityEngine.Random.Range(185f, 250f)));
        puff.sprite = _softMistSprite;
        puff.raycastTarget = false;
        StartCoroutine(AnimateMistPuff(puff));
    }

    private IEnumerator AnimateMistPuff(Image puff)
    {
        RectTransform rect = puff.rectTransform;
        Vector2 start = rect.anchoredPosition;
        float duration = UnityEngine.Random.Range(1.8f, 2.8f);
        float elapsed = 0f;
        Color color = puff.color;
        while (elapsed < duration && puff != null)
        {
            elapsed += PausePanelController.DeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rect.anchoredPosition = start + new Vector2(Mathf.Sin(t * 4f) * 34f, 185f * t);
            rect.localScale = Vector3.one * (0.78f + t * 0.7f);
            color.a = 1f * (1f - t);
            puff.color = color;
            yield return null;
        }
        if (puff != null)
            Destroy(puff.gameObject);
    }

    private void UpdateLiquid()
    {
        float volume = _waterMl + _so3Ml;
        if (_liquidSurface == null)
            return;
        Color waterTint = new Color32(48, 177, 250, 255);
        Color productTint = new Color32(247, 250, 241, 255);
        Color so3Tint = new Color32(220, 239, 244, 255);
        _liquidSurface.SetLiquidColor(_hasReacted ? productTint : _so3Ml > 0f && _waterMl <= 0f ? so3Tint : waterTint);
        SetLiquidFill(volume);
    }

    private void SetLiquidFill(float volume)
    {
        if (_liquidSurface == null)
            return;
        _liquidSurface.SetFillAmount(Mathf.Clamp01(volume / BeakerLimitMl));
    }

    private IEnumerator AnimateReactionHeat(float duration)
    {
        if (_heatGlow == null)
            yield break;
        RectTransform shakeTarget = _beakerAssembly != null ? _beakerAssembly : _beakerImage.rectTransform;
        Vector3 originalPosition = shakeTarget.localPosition;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += PausePanelController.DeltaTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * 9f);
            _heatGlow.color = new Color(1f, 0.48f, 0.10f, 0.22f + pulse * 0.32f);
            shakeTarget.localPosition = originalPosition + new Vector3(Mathf.Sin(elapsed * 42f) * 1.8f,
                Mathf.Sin(elapsed * 47f) * 1.3f, 0f);
            yield return null;
        }
        shakeTarget.localPosition = originalPosition;
    }

    private void UpdateTemperature()
    {
        _temperatureC = 22f + Mathf.Min(100f, _reactionHeatKj * 0.60f);
        if (_temperatureValue != null)
            _temperatureValue.text = Mathf.RoundToInt(_temperatureC) + " °C";
    }

    private void ShowNextHint()
    {
        if (_hintCanvasGroup == null)
            _hintCanvasGroup = _hintPanel.GetComponent<CanvasGroup>() ?? _hintPanel.AddComponent<CanvasGroup>();

        if (_hintVisible)
        {
            if (_hintFadeCoroutine != null)
                StopCoroutine(_hintFadeCoroutine);
            _hintFadeCoroutine = StartCoroutine(FadeHintOut());
            return;
        }

        bool turkish = LocalizationSettings.SelectedLocale != null &&
            LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("tr");
        if (_isLocked)
        {
            _hintText.text = turkish
                ? "Tepkime sürüyor; işlem bitene kadar bekle."
                : "The reaction is in progress; wait for it to finish.";
        }
        else if (_waterMl <= 0f)
        {
            _hintText.text = turkish
                ? "Önce behere su ekle."
                : "Add water to the beaker first.";
        }
        else if (_so3Ml <= 0f)
        {
            _hintText.text = turkish
                ? "Şimdi SO₃’ü küçük miktarlarda ekle ve ısıyı izle."
                : "Now add SO₃ in small amounts and watch the temperature.";
        }
        else
        {
            float targetWaterMl = _so3Ml * WaterPerSulfurTrioxideMl;
            float ratioError = targetWaterMl > 0f ? Mathf.Abs(_waterMl - targetWaterMl) / targetWaterMl : 1f;
            if (_overflowed)
            {
                _hintText.text = turkish
                    ? "Beher sınırı aşıldı; başka madde ekleme ve deneyi bitir."
                    : "The beaker limit was exceeded; add nothing else and finish the experiment.";
            }
            else if (ratioError > 0.20f && _waterMl < targetWaterMl)
            {
                _hintText.text = turkish
                    ? "Karışım oranı için biraz daha su ekle; hedef yaklaşık 1 mL SO₃ başına 0,44 mL su."
                    : "Add a little more water; target about 0.44 mL water per 1 mL SO₃.";
            }
            else if (ratioError > 0.20f)
            {
                _hintText.text = turkish
                    ? "Karışım oranı için küçük miktarlarda SO₃ ekle; hedef yaklaşık 1 mL SO₃ başına 0,44 mL su."
                    : "Add SO₃ in small amounts; target about 0.44 mL water per 1 mL SO₃.";
            }
            else
            {
                _hintText.text = turkish
                    ? "Oran uygun görünüyor; tepkimenin bitmesini bekle, ardından deneyi tamamla."
                    : "The ratio looks right; wait for the reaction to finish, then complete the experiment.";
            }
        }

        if (_hintFadeCoroutine != null)
            StopCoroutine(_hintFadeCoroutine);
        _hintPanel.SetActive(true);
        _hintVisible = true;
        _hintCanvasGroup.alpha = 1f;
        _hintFadeCoroutine = StartCoroutine(FadeHintAfterDelay());
    }

    private IEnumerator FadeHintAfterDelay()
    {
        yield return new WaitForSecondsRealtime(3f);
        yield return FadeHintOut();
    }

    private IEnumerator FadeHintOut()
    {
        const float fadeDuration = 0.6f;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _hintCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        _hintCanvasGroup.alpha = 0f;
        _hintPanel.SetActive(false);
        _hintVisible = false;
        _hintFadeCoroutine = null;
    }

    private void Update()
    {
        if (_labView != null && _labView.activeSelf && !_resultsView.activeSelf)
        {
            _elapsedSeconds = PausePanelController.GameTime - _labStartedAt;
            _elapsedValue.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(_elapsedSeconds / 60f), Mathf.FloorToInt(_elapsedSeconds % 60f));
        }
    }

    private void FinishExperiment()
    {
        if (_isLocked || _resultsView.activeSelf)
            return;
        StartCoroutine(ShowResults());
    }

    private IEnumerator ShowResults()
    {
        _elapsedSeconds = PausePanelController.GameTime - _labStartedAt;
        bool hasBoth = _waterMl > 0f && _so3Ml > 0f;
        float targetWaterMl = _so3Ml * WaterPerSulfurTrioxideMl;
        float ratioError = targetWaterMl > 0f ? Mathf.Abs(_waterMl - targetWaterMl) / targetWaterMl : 1f;
        float ratioQuality = 1f - Mathf.Clamp01(ratioError / 0.5f);
        float volumeQuality = _overflowed ? 0f : 1f;
        float timeQuality = 1f - Mathf.Clamp01(_elapsedSeconds / 300f);
        int score = Mathf.RoundToInt((_orderCorrect ? 35f : 0f) + ratioQuality * 35f + volumeQuality * 15f + timeQuality * 15f);
        bool passed = hasBoth && _hasReacted && _orderCorrect && ratioError <= 0.20f && !_overflowed && _elapsedSeconds <= TimeFailureSeconds;
        if (!hasBoth)
            score = Mathf.Min(score, 35);
        int stars = score >= 90 ? 3 : score >= 75 ? 2 : score >= 50 ? 1 : 0;
        PlayerPrefs.SetInt("Level2.BestStars", Mathf.Max(PlayerPrefs.GetInt("Level2.BestStars", 0), stars));
        PlayerPrefs.SetInt("Level2.BestScore", Mathf.Max(PlayerPrefs.GetInt("Level2.BestScore", 0), score));
        PlayerPrefs.Save();

        _labView.SetActive(false);
        _resultsView.SetActive(true);
        _detailsPanel.SetActive(false);
        string title = null, body = null, summary = null, scoreLabel = null, timeLabel = null, starsLabel = null, continueLabel = null;
        yield return Localized("level2.result." + (passed ? "success" : "failure"), value => title = value);
        yield return Localized("level2.result.body", value => body = value);
        yield return Localized("level2.result.short." + (passed ? "success" : "failure"), value => summary = value);
        yield return Localized("level2.result.score", value => scoreLabel = value);
        yield return Localized("level2.result.time", value => timeLabel = value);
        yield return Localized("level2.result.stars", value => starsLabel = value);
        yield return Localized("level2.result.continue", value => continueLabel = value);
        string scoreValue = score + " / 100";
        string timeValue = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(_elapsedSeconds / 60f), Mathf.FloorToInt(_elapsedSeconds % 60f));
        _commonResultsPanel.ShowResult(title, body, scoreLabel, scoreValue,
            timeLabel, timeValue, summary, continueLabel, stars, () => SceneManager.LoadScene("LevelMap"));
        SetLocalized(_detailsButtonLabel, "level2.result.details");
        SetLocalized(_detailsTitle, "level2.details.title");
        SetLocalized(_detailsCloseLabel, "level2.details.close");
        SetDetailsColumnTitles();
        _commonResultsPanel.SetStarLabel(starsLabel);
        StartCoroutine(PopulateDetails(ratioError, targetWaterMl));
    }

    private IEnumerator PopulateDetails(float ratioError, float targetWaterMl)
    {
        _goodDetailBuilder.Clear();
        _badDetailBuilder.Clear();
        yield return AppendLocalized(_orderCorrect ? _goodDetailBuilder : _badDetailBuilder,
            _orderCorrect ? "level2.details.order.good" : "level2.details.order.bad");
        bool ratioCorrect = ratioError <= 0.20f;
        yield return AppendLocalized(ratioCorrect ? _goodDetailBuilder : _badDetailBuilder,
            ratioCorrect ? "level2.details.ratio.good" : "level2.details.ratio.bad", targetWaterMl,
            ratioCorrect ? _so3Ml : _waterMl);
        yield return AppendLocalized(_overflowed ? _badDetailBuilder : _goodDetailBuilder,
            _overflowed ? "level2.details.volume.bad" : "level2.details.volume.good");
        string elapsed = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(_elapsedSeconds / 60f), Mathf.FloorToInt(_elapsedSeconds % 60f));
        bool onTime = _elapsedSeconds <= TimeTargetSeconds;
        yield return AppendLocalized(onTime ? _goodDetailBuilder : _badDetailBuilder,
            onTime ? "level2.details.time.good" : "level2.details.time.bad",
            _elapsedSeconds <= TimeTargetSeconds ? elapsed : string.Empty);
        yield return AppendLocalized(_goodDetailBuilder, "level2.details.heat", _reactionHeatKj);
        yield return AppendLocalized(_goodDetailBuilder, "level2.details.observation");
        yield return AppendLocalized(_goodDetailBuilder, "level2.details.safety");
        _detailsGoodBody.text = _goodDetailBuilder.ToString();
        _detailsBadBody.text = _badDetailBuilder.Length > 0 ? _badDetailBuilder.ToString()
            : LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("tr")
                ? "Hata kaydedilmedi." : "No mistakes recorded.";
    }

    private void SetDetailsColumnTitles()
    {
        bool turkish = LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("tr");
        _detailsGoodTitle.text = turkish ? "Doğru yapılanlar" : "Done correctly";
        _detailsBadTitle.text = turkish ? "Düzeltilmesi gerekenler" : "Needs improvement";
    }

    private IEnumerator AppendLocalized(StringBuilder builder, string key, params object[] args)
    {
        string value = null;
        yield return Localized(key, result => value = result, args);
        if (builder.Length > 0)
            builder.AppendLine().AppendLine();
        builder.Append(value);
    }

    private IEnumerator Localized(string key, Action<string> result, params object[] args)
    {
        var localized = new LocalizedString("GameUI", key);
        localized.LocaleOverride = LocalizationSettings.SelectedLocale;
        var operation = localized.GetLocalizedStringAsync(args);
        yield return operation;
        result(operation.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded
            ? operation.Result
            : key);
    }

    private void SetLocalized(TMP_Text target, string key, params object[] args)
    {
        if (target == null)
            return;
        StartCoroutine(Localized(key, value =>
        {
            if (target != null)
                target.text = value;
        }, args));
    }

    private static TMP_Text FindDetailsBody(Transform column)
    {
        if (column == null)
            return null;
        Transform bodyText = column.Find("BodyScroll/Viewport/BodyText");
        if (bodyText == null)
            bodyText = column.Find("Body");
        return bodyText != null ? bodyText.GetComponent<TMP_Text>() : null;
    }

    private static TMP_Text FindText(Transform parent, string path)
    {
        Transform target = parent.Find(path);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }

    private GameObject CreateView(string name, Transform parent)
    {
        GameObject view = CreateObject(name, parent, false);
        Stretch(view.GetComponent<RectTransform>());
        return view;
    }

    private GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Color color)
    {
        Image image = CreateImage(name, parent, color, anchorMin, anchorMax, Vector2.zero, size);
        return image.gameObject;
    }

    private GameObject CreateObject(string name, Transform parent, bool active)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        go.SetActive(active);
        return go;
    }

    private Image CreateImage(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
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
        image.type = Image.Type.Simple;
        return image;
    }

    private TMP_Text CreateText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position,
        Vector2 size, int fontSize, Color color, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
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
        text.alignment = alignment;
        text.text = string.Empty;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        return text;
    }

    private Button CreateButton(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, Color textColor, string spritePath)
    {
        Image image = CreateImage(name, parent, color, anchorMin, anchorMax, position, size);
        image.preserveAspect = false;
#if UNITY_EDITOR
        image.sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
#endif
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = Color.white,
            pressedColor = new Color32(250, 232, 204, 255),
            selectedColor = Color.white,
            disabledColor = Color.white,
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };
        TMP_Text label = CreateText(name + "Label", image.transform, Vector2.zero, Vector2.one, Vector2.zero,
            Vector2.zero, 22, textColor, TextAlignmentOptions.Center);
        label.text = string.Empty;
        return button;
    }

    private Sprite LoadProjectSprite(string path)
    {
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
#else
        return null;
#endif
    }

    private void CreateClockTextPanel(Transform parent, string panelName, string labelName, string valueName,
        Vector2 min, Vector2 max)
    {
        GameObject panel = CreatePanel(panelName, parent, min, max, Vector2.zero, new Color32(255, 246, 230, 220));
        CreateText(labelName, panel.transform, new Vector2(0.08f, 0.52f), new Vector2(0.92f, 0.94f), Vector2.zero,
            Vector2.zero, 14, new Color32(92, 61, 117, 255), TextAlignmentOptions.Center);
        TMP_Text value = CreateText(valueName, panel.transform, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.58f), Vector2.zero,
            Vector2.zero, 20, new Color32(65, 30, 98, 255), TextAlignmentOptions.Center);
        value.text = panelName == "TemperaturePanel" ? "22 °C" : "00:00";
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Sprite CreateSoftMistSprite()
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "RuntimeSoftMist";
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x - (size - 1) * 0.5f) / (size * 0.5f);
                float dy = (y - (size - 1) * 0.5f) / (size * 0.5f);
                float falloff = Mathf.Clamp01(1f - dx * dx - dy * dy);
                pixels[y * size + x] = new Color(1, 1, 1, falloff * falloff * 0.7f);
            }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
