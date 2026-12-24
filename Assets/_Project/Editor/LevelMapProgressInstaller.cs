#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public static class LevelMapProgressInstaller
{
    [MenuItem("Tools/Chemysteria/Refresh LevelMap Asset References")]
    public static void RefreshAssetReferences()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before refreshing LevelMap assets.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "LevelMap")
        {
            Debug.LogError("Open the LevelMap scene before refreshing its assets.");
            return;
        }

        SceneLoader loader = Object.FindAnyObjectByType<SceneLoader>();
        Sprite star = FindSprite("Assets/_Project/Sprites/Buttons/star.png", "star_0");
        Sprite professor = FindSprite("Assets/_Project/Sprites/Common/doctor2.png", "doctor2_0");
        if (loader == null || star == null || professor == null)
        {
            Debug.LogError("The LevelMap scene, star sprite, or standing professor sprite could not be found.");
            return;
        }

        SerializedObject serialized = new SerializedObject(loader);
        serialized.FindProperty("levelMapStarSprite").objectReferenceValue = star;
        serialized.FindProperty("levelMapProfessorSprite").objectReferenceValue = professor;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(loader);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("Tools/Chemysteria/Create Editable LevelMap Professor")]
    public static void CreateEditableProfessor()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before creating the editable professor.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "LevelMap")
        {
            Debug.LogError("Open the LevelMap scene before creating the editable professor.");
            return;
        }

        Transform level1 = GameObject.Find("Level1Button")?.transform;
        if (level1 == null || level1.parent == null)
        {
            Debug.LogError("Level1Button could not be found in the LevelMap scene.");
            return;
        }

        Transform mapContent = level1.parent;
        Transform existing = mapContent.Find("LevelMapProfessor");
        if (existing != null)
        {
            Selection.activeGameObject = existing.gameObject;
            Debug.Log("LevelMapProfessor already exists. Adjust its RectTransform in the Canvas hierarchy.");
            return;
        }

        SceneLoader loader = Object.FindAnyObjectByType<SceneLoader>();
        Sprite professorSprite = loader != null
            ? new SerializedObject(loader).FindProperty("levelMapProfessorSprite").objectReferenceValue as Sprite
            : null;
        if (professorSprite == null)
            professorSprite = FindSprite("Assets/_Project/Sprites/Common/doctor2.png", "doctor2_0");
        if (professorSprite == null)
        {
            Debug.LogError("The standing professor sprite could not be found.");
            return;
        }

        GameObject professor = new GameObject("LevelMapProfessor", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(professor, "Create editable LevelMap professor");
        professor.layer = mapContent.gameObject.layer;
        professor.transform.SetParent(mapContent, false);
        RectTransform professorRect = professor.GetComponent<RectTransform>();
        professorRect.anchorMin = professorRect.anchorMax = new Vector2(0.5f, 0.5f);
        professorRect.pivot = new Vector2(0.5f, 0.5f);
        professorRect.sizeDelta = new Vector2(230f, 330f);
        professorRect.anchoredPosition = ((RectTransform)level1).anchoredPosition + new Vector2(145f, -40f);
        Image professorImage = professor.GetComponent<Image>();
        professorImage.sprite = professorSprite;
        professorImage.preserveAspect = true;
        professorImage.raycastTarget = false;
        professor.transform.SetAsLastSibling();

        EditorUtility.SetDirty(professor);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = professor;
    }
    private static Sprite FindSprite(string assetPath, string spriteName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        foreach (Object asset in assets)
            if (asset is Sprite sprite && sprite.name == spriteName)
                return sprite;

        Sprite mainSprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        return mainSprite != null ? mainSprite : null;
    }
}
#endif
