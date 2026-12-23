using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level2QuantityDialogInstaller
{
    private const string ScenePath = "Assets/_Project/Scenes/Laboratory.unity";
    private const string TrackPath = "Assets/_Project/Sprites/Level2/track.png";
    private const string FillPath = "Assets/_Project/Sprites/Level2/fill.png";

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
            AssetDatabase.ImportAsset(TrackPath, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FillPath, ImportAssetOptions.ForceSynchronousImport);
            Sprite track = LoadSprite(TrackPath);
            Sprite fill = LoadSprite(FillPath);
            if (track == null || fill == null) { Debug.LogError("The Level 2 slider sprites could not be imported as Sprites."); return; }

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
            serialized.ApplyModifiedPropertiesWithoutUndo();
            controller.EnsureQuantityModalVisuals(canvas.transform);
            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(target);
            EditorSceneManager.SaveScene(target);
            AssetDatabase.SaveAssets();
            Debug.Log("Level 2 amount slider art connected without changing the dialog layout.");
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

    private static Sprite LoadSprite(string path)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (Object asset in assets)
            if (asset is Sprite sprite)
                return sprite;
        return null;
    }

}
