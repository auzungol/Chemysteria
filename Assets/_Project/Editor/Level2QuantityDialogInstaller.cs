using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level2QuantityDialogInstaller
{
    private const string ScenePath = "Assets/_Project/Scenes/Laboratory.unity";
    private const string TrackPath = "Assets/_Project/Sprites/Level2/quantity-slider-track.png";
    private const string FillPath = "Assets/_Project/Sprites/Level2/quantity-slider-fill.png";
    private const string HandlePath = "Assets/_Project/Sprites/Level2/quantity-slider-handle.png";

    [MenuItem("Tools/Chemysteria/Polish Level 2 Amount Dialog")]
    public static void Install()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("Exit Play Mode before styling the Level 2 amount dialog."); return; }
        Scene previousActive = SceneManager.GetActiveScene();
        Scene target = SceneManager.GetSceneByPath(ScenePath);
        bool openedHere = !target.IsValid() || !target.isLoaded;
        if (openedHere) target = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        if (!target.IsValid()) { Debug.LogError("Could not open the Laboratory scene additively."); return; }

        try
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            PrepareSprite(TrackPath, new Vector4(280f, 0f, 280f, 0f));
            PrepareSprite(FillPath, new Vector4(150f, 0f, 0f, 0f));
            PrepareSprite(HandlePath, Vector4.zero);
            Sprite track = AssetDatabase.LoadAssetAtPath<Sprite>(TrackPath);
            Sprite fill = AssetDatabase.LoadAssetAtPath<Sprite>(FillPath);
            Sprite handle = AssetDatabase.LoadAssetAtPath<Sprite>(HandlePath);
            if (track == null || fill == null || handle == null) { Debug.LogError("The Level 2 slider sprites could not be imported as Sprites."); return; }

            Level2SequenceController controller = null;
            Canvas canvas = null;
            foreach (GameObject root in target.GetRootGameObjects())
            {
                if (controller == null) controller = root.GetComponentInChildren<Level2SequenceController>(true);
                if (canvas == null) canvas = root.GetComponentInChildren<Canvas>(true);
            }
            if (controller == null || canvas == null) { Debug.LogError("The Laboratory scene is missing its Level2SequenceController or Canvas."); return; }

            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("quantitySliderTrackSprite").objectReferenceValue = track;
            serialized.FindProperty("quantitySliderFillSprite").objectReferenceValue = fill;
            serialized.FindProperty("quantitySliderHandleSprite").objectReferenceValue = handle;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            controller.EnsureQuantityModalVisuals(canvas.transform);
            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(target);
            EditorSceneManager.SaveScene(target);
            AssetDatabase.SaveAssets();
            Debug.Log("Level 2 amount dialog styled with Chemysteria slider art and responsive layout.");
        }
        finally
        {
            if (openedHere)
            {
                if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive);
                EditorSceneManager.CloseScene(target, true);
            }
        }
    }

    private static void PrepareSprite(string path, Vector4 border)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = 100f;
        importer.spriteBorder = border;
        importer.SaveAndReimport();
    }
}
