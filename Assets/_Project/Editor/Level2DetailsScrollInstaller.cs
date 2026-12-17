using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level2DetailsScrollInstaller
{
    [MenuItem("Tools/Chemysteria/Install Level 2 Feedback Scrolling")]
    public static void Install()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Exit Play Mode before installing feedback scrolling.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.name != "Laboratory")
        {
            Debug.LogError("Open Laboratory before installing Level 2 feedback scrolling.");
            return;
        }

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        Level2SequenceController controller = Object.FindAnyObjectByType<Level2SequenceController>();
        if (canvas == null || controller == null || canvas.transform.Find("Level2Flow") == null)
        {
            Debug.LogError("Could not find Canvas/Level2Flow and its Level2SequenceController.");
            return;
        }

        controller.EnsureLevel2DetailsScrolling(canvas.transform);
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Level 2 good/bad feedback columns now scroll inside their existing panel bounds.");
    }
}
