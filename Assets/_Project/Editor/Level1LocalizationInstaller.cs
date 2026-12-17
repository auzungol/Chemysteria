using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level1LocalizationInstaller
{
    private const string AssistantSpritePath = "Assets/_Project/Sprites/Common/doctor.png";
    private const string QuizButtonSpritePath = "Assets/_Project/Sprites/Buttons/optionbutton.png";
    private const string ResultsBackgroundPath = "Assets/_Project/Sprites/Common/gameplay bg.png";
    private const string ResultsWindowPath = "Assets/_Project/Sprites/Common/window.png";
    private const string ResultsButtonPath = "Assets/_Project/Sprites/Buttons/next.png";
    private const string ResultsContinueIconPath = "Assets/_Project/Sprites/Buttons/continue.png";
    private const string ResultsStarPath = "Assets/_Project/Sprites/Buttons/star.png";
    private const string ResultsPrefabPath = "Assets/_Project/Prefabs/UI/CommonResultsPanel.prefab";

    [MenuItem("Tools/Chemysteria/Install Level 1 Tutorial")]
    public static void Install()
    {
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection("GameUI");
        if (collection == null)
        {
            Debug.LogError("Could not find the GameUI String Table Collection.");
            return;
        }

        SharedTableData sharedData = collection.SharedData;
        foreach (Level1LocalizedEntry entry in Level1Content.Entries)
        {
            SharedTableData.SharedTableEntry sharedEntry = sharedData.GetEntry(entry.Key);
            if (sharedEntry == null)
                sharedEntry = sharedData.AddKey(entry.Key);

            foreach (StringTable table in collection.StringTables)
            {
                string locale = table.LocaleIdentifier.Code;
                string value;
                if (locale == "tr")
                    value = entry.Turkish;
                else if (locale == "en-US")
                    value = entry.English;
                else
                    continue;

                table.AddEntry(sharedEntry.Id, value);
                EditorUtility.SetDirty(table);
            }
        }

        EditorUtility.SetDirty(sharedData);
        AssetDatabase.SaveAssets();

        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid() || activeScene.name != "Laboratory")
        {
            Debug.LogWarning("Localization was updated. Open the Laboratory scene and run this menu item again to assign the assistant portrait.");
            return;
        }

        LevelManager manager = Object.FindAnyObjectByType<LevelManager>();
        if (manager == null)
        {
            Debug.LogError("Could not find a LevelManager in the Laboratory scene.");
            return;
        }

        Sprite assistant = AssetDatabase.LoadAssetAtPath<Sprite>(AssistantSpritePath);
        if (assistant == null)
            Debug.LogWarning("doctor.png was not imported as a Sprite; the assistant portrait will use a blank placeholder.");

        var serializedManager = new SerializedObject(manager);
        SerializedProperty portraitProperty = serializedManager.FindProperty("assistantSprite");
        if (portraitProperty == null)
        {
            Debug.LogError("LevelManager is missing its assistantSprite field. Wait for script compilation and try again.");
            return;
        }

        portraitProperty.objectReferenceValue = assistant;

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Could not find a Canvas in the Laboratory scene.");
            return;
        }

        string[] slotNames =
        {
            "RAMPIcon", "GogglesIcon", "ProtectiveEquipmentIcon",
            "HazardLabelIcon", "GlasswareIcon", "EmergencyIcon"
        };
        string[] slotSpritePaths =
        {
            "Assets/_Project/Sprites/Level1/ramp.png",
            "Assets/_Project/Sprites/Level1/googles.png",
            "Assets/_Project/Sprites/Level1/tulum.png",
            "Assets/_Project/Sprites/Level1/şişe.png",
            "Assets/_Project/Sprites/Level1/dikkat.png",
            "Assets/_Project/Sprites/Level1/gozdusu.png"
        };
        Transform slotsRoot = canvas.transform.Find("Level1AssetSlots");
        if (slotsRoot == null)
        {
            var slotsObject = new GameObject("Level1AssetSlots", typeof(RectTransform));
            slotsRoot = slotsObject.transform;
            slotsRoot.SetParent(canvas.transform, false);
            RectTransform rootRect = (RectTransform)slotsRoot;
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
        }

        slotsRoot.gameObject.SetActive(false);
        var serializedSlots = new Object[slotNames.Length];
        for (int i = 0; i < slotNames.Length; i++)
        {
            Transform slot = slotsRoot.Find(slotNames[i]);
            if (slot == null)
            {
                var slotObject = new GameObject(slotNames[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                slot = slotObject.transform;
                slot.SetParent(slotsRoot, false);
                RectTransform slotRect = (RectTransform)slot;
                slotRect.anchorMin = new Vector2(0.5f, 0.5f);
                slotRect.anchorMax = new Vector2(0.5f, 0.5f);
                slotRect.sizeDelta = new Vector2(96, 96);
                slotRect.anchoredPosition = new Vector2(-300 + i * 120, 0);
                Image newSlotImage = slotObject.GetComponent<Image>();
                newSlotImage.color = Color.white;
                newSlotImage.preserveAspect = true;
                newSlotImage.raycastTarget = false;
            }
            Image slotImage = slot.GetComponent<Image>();
            if (slotImage.sprite == null)
                slotImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(slotSpritePaths[i]);
            serializedSlots[i] = slotImage;
        }

        SerializedProperty iconSlotsProperty = serializedManager.FindProperty("lessonIconSlots");
        if (iconSlotsProperty == null)
        {
            Debug.LogError("LevelManager is missing its lessonIconSlots field. Wait for script compilation and try again.");
            return;
        }
        iconSlotsProperty.arraySize = serializedSlots.Length;
        for (int i = 0; i < serializedSlots.Length; i++)
            iconSlotsProperty.GetArrayElementAtIndex(i).objectReferenceValue = serializedSlots[i];
        serializedManager.ApplyModifiedProperties();

        Level1SequenceController sequence = manager.GetComponent<Level1SequenceController>();
        if (sequence == null)
            sequence = Undo.AddComponent<Level1SequenceController>(manager.gameObject);
        sequence.BuildEditableInterface(canvas.transform, assistant);
        ApplyLevel1ButtonArt(canvas.transform);
        ApplyResultsArtAndSavePrefab(canvas.transform);

        Transform legacyUi = canvas.transform.Find("SafetyLearningUI");
        if (legacyUi != null)
            legacyUi.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        Debug.Log("Level 1 tutorial text was added to Turkish and English tables, and the Laboratory scene was configured.");
    }

    private static void ApplyLevel1ButtonArt(Transform canvas)
    {
        Transform flow = canvas.Find("Level1Flow");
        if (flow == null)
            return;

        Sprite optionButton = AssetDatabase.LoadAssetAtPath<Sprite>(QuizButtonSpritePath);
        Button tutorialNext = flow.Find("TutorialView/TutorialCard/NextButton").GetComponent<Button>();
        SetButtonTint(tutorialNext, true, AssetDatabase.LoadAssetAtPath<Sprite>(ResultsButtonPath));

        Button quizNext = flow.Find("QuizView/QuizCard/QuizNextButton").GetComponent<Button>();
        SetButtonTint(quizNext, true, AssetDatabase.LoadAssetAtPath<Sprite>(ResultsButtonPath));

        for (int i = 1; i <= 4; i++)
        {
            Button answer = flow.Find("QuizView/QuizCard/Answer" + i).GetComponent<Button>();
            SetButtonTint(answer, true, optionButton);
        }
    }

    private static void ApplyResultsArtAndSavePrefab(Transform canvas)
    {
        Transform results = canvas.Find("Level1Flow/ResultsView");
        if (results == null)
            return;

        SetImageSprite(results.Find("ResultsBackground"), ResultsBackgroundPath, true);
        SetImageSprite(results.Find("ResultsCard"), ResultsWindowPath, true);
        SetImageSprite(results.Find("ResultsCard/ResultsNextButton"), ResultsButtonPath, true);
        Transform resultButton = results.Find("ResultsCard/ResultsNextButton");
        RectTransform resultButtonRect = resultButton != null ? resultButton.GetComponent<RectTransform>() : null;
        if (resultButtonRect != null) resultButtonRect.sizeDelta = new Vector2(100, 100);
        Transform continueIcon = resultButton != null ? resultButton.Find("ContinueIcon") : null;
        if (continueIcon != null) continueIcon.gameObject.SetActive(false);
        for (int i = 1; i <= 3; i++)
            SetImageSprite(results.Find("ResultsCard/StarsRow/Star" + i), ResultsStarPath, true);
        SetAnchors(results.Find("ResultsCard/ResultsHeader"), new Vector2(0.16f, 0.70f), new Vector2(0.84f, 0.76f));
        SetAnchors(results.Find("ResultsCard/ResultsBody"), new Vector2(0.18f, 0.61f), new Vector2(0.82f, 0.68f));
        SetAnchors(results.Find("ResultsCard/StarsLabel"), new Vector2(0.2f, 0.54f), new Vector2(0.8f, 0.60f));
        Transform starsRow = results.Find("ResultsCard/StarsRow");
        if (starsRow != null)
        {
            RectTransform rowRect = starsRow.GetComponent<RectTransform>();
            rowRect.anchoredPosition = new Vector2(0, -4);
            EditorUtility.SetDirty(rowRect);
        }
        TMP_Text continueLabel = results.Find("ResultsCard/ResultsNextButton/ResultsNextButtonLabel")?.GetComponent<TMP_Text>();
        if (continueLabel != null)
        {
            continueLabel.gameObject.SetActive(false);
            EditorUtility.SetDirty(continueLabel);
        }

        CommonResultsPanel common = results.GetComponent<CommonResultsPanel>();
        if (common == null)
            common = Undo.AddComponent<CommonResultsPanel>(results.gameObject);
        EditorUtility.SetDirty(common);

        System.IO.Directory.CreateDirectory("Assets/_Project/Prefabs/UI");
        GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ResultsPrefabPath);
        if (existingPrefab == null)
            PrefabUtility.SaveAsPrefabAssetAndConnect(results.gameObject, ResultsPrefabPath, InteractionMode.AutomatedAction);
        else if (PrefabUtility.IsPartOfPrefabInstance(results.gameObject))
            PrefabUtility.ApplyPrefabInstance(results.gameObject, InteractionMode.AutomatedAction);
    }

    private static void SetImageSprite(Transform target, string spritePath, bool preserveAspect)
    {
        if (target == null)
            return;
        Image image = target.GetComponent<Image>();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (image == null || sprite == null)
        {
            Debug.LogWarning("Could not assign result screen sprite at " + spritePath);
            return;
        }
        image.sprite = sprite;
        image.color = Color.white;
        image.type = Image.Type.Simple;
        image.preserveAspect = preserveAspect;
        image.raycastTarget = target.GetComponent<Button>() != null;
        EditorUtility.SetDirty(image);
    }

    private static void SetAnchors(Transform target, Vector2 min, Vector2 max)
    {
        if (target == null)
            return;
        RectTransform rect = target.GetComponent<RectTransform>();
        if (rect == null)
            return;
        rect.anchorMin = min;
        rect.anchorMax = max;
        EditorUtility.SetDirty(rect);
    }

    private static void SetButtonTint(Button button, bool setQuizSprite, Sprite quizSprite)
    {
        Image image = button.targetGraphic as Image;
        if (image == null)
            image = button.GetComponent<Image>();
        if (image == null)
            return;

        if (setQuizSprite && quizSprite != null)
            image.sprite = quizSprite;
        image.color = Color.white;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = Color.white;
        colors.pressedColor = Color.white;
        colors.selectedColor = Color.white;
        colors.disabledColor = Color.white;
        colors.colorMultiplier = 1f;
        button.colors = colors;
        EditorUtility.SetDirty(button);
        EditorUtility.SetDirty(image);
    }
}
