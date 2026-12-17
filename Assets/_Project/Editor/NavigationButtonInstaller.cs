using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class NavigationButtonInstaller
{
    private const string BackPath = "Assets/_Project/Sprites/Buttons/back.png";
    private const string NextPath = "Assets/_Project/Sprites/Buttons/next.png";
    private const string ResultsPrefabPath = "Assets/_Project/Prefabs/UI/CommonResultsPanel.prefab";

    [MenuItem("Tools/Chemysteria/Install Previous and Next Buttons")]
    public static void Install()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Exit Play Mode before installing the level navigation buttons.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.name != "Laboratory")
            scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Laboratory.unity", OpenSceneMode.Single);

        Sprite back = AssetDatabase.LoadAssetAtPath<Sprite>(BackPath);
        Sprite next = AssetDatabase.LoadAssetAtPath<Sprite>(NextPath);
        if (back == null || next == null)
        {
            Debug.LogError("Could not load buttons/back.png and buttons/next.png as Sprites.");
            return;
        }

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        Transform level1 = canvas != null ? canvas.transform.Find("Level1Flow") : null;
        Transform level2 = canvas != null ? canvas.transform.Find("Level2Flow") : null;
        if (canvas == null || level1 == null || level2 == null)
        {
            Debug.LogError("Laboratory must contain Canvas/Level1Flow and Canvas/Level2Flow.");
            return;
        }

        Transform level1Tutorial = level1.Find("TutorialView/TutorialCard");
        Transform level1Quiz = level1.Find("QuizView/QuizCard");
        EnsureButton(level1Tutorial, "PreviousButton", back, new Vector2(0f, 0f), new Vector2(72f, 62f), new Vector2(82f, 82f));
        SetButton(level1Tutorial.Find("PreviousButton"), back, new Vector2(0f, 0f), new Vector2(72f, 62f), new Vector2(82f, 82f));
        level1Tutorial.Find("PreviousButton").gameObject.SetActive(false);
        SetButton(level1Tutorial.Find("NextButton"), next, new Vector2(1f, 0f), new Vector2(-72f, 62f), new Vector2(82f, 82f));
        SetButton(level1Quiz.Find("QuizNextButton"), next, new Vector2(1f, 0f), new Vector2(-72f, 45f), new Vector2(82f, 82f));

        Transform level2Tutorial = level2.Find("TutorialView/TutorialCard");
        EnsureButton(level2Tutorial, "PreviousButton", back, new Vector2(0.20f, 0.20f), Vector2.zero, new Vector2(88f, 88f));
        SetButton(level2Tutorial.Find("PreviousButton"), back, new Vector2(0.20f, 0.20f), Vector2.zero, new Vector2(88f, 88f));
        level2Tutorial.Find("PreviousButton").gameObject.SetActive(false);
        SetButton(level2Tutorial.Find("NextButton"), next, new Vector2(0.80f, 0.20f), Vector2.zero, new Vector2(88f, 88f));

        UpdateResultsPrefab(next);
        EditorUtility.SetDirty(level1.gameObject);
        EditorUtility.SetDirty(level2.gameObject);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Level 1/2 tutorial navigation and shared results continue button updated.");
    }

    private static void EnsureButton(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size)
    {
        if (parent == null || parent.Find(name) != null)
            return;
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(anchor.x, anchor.y);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        SetButton(go.transform, sprite, anchor, position, size);
    }

    private static void SetButton(Transform target, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size)
    {
        if (target == null)
            return;
        RectTransform rect = target.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(anchor.x, anchor.y);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
        Image image = target.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = sprite;
            image.color = Color.white;
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.raycastTarget = true;
            EditorUtility.SetDirty(image);
        }
        Button button = target.GetComponent<Button>();
        if (button != null)
        {
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            EditorUtility.SetDirty(button);
        }
        TMP_Text[] labels = target.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text label in labels)
            label.gameObject.SetActive(false);
        EditorUtility.SetDirty(target.gameObject);
    }

    private static void UpdateResultsPrefab(Sprite next)
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(ResultsPrefabPath);
        try
        {
            Transform button = contents.transform.Find("ResultsCard/ResultsNextButton");
            if (button == null)
                throw new System.InvalidOperationException("CommonResultsPanel is missing ResultsCard/ResultsNextButton.");
            SetButton(button, next, new Vector2(0.5f, 0.10f), Vector2.zero, new Vector2(100f, 100f));
            Transform continueIcon = button.Find("ContinueIcon");
            if (continueIcon != null)
                continueIcon.gameObject.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(contents, ResultsPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }
}
