using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PausePanelInstaller
{
    [MenuItem("Tools/Chemysteria/Install Pause Panel")]
    public static void Install()
    {
        if (SceneManager.GetActiveScene().name != "Laboratory")
        {
            Debug.LogWarning("Open Laboratory before installing the pause panel.");
            return;
        }

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        LevelManager manager = Object.FindAnyObjectByType<LevelManager>();
        Transform panel = canvas != null ? canvas.transform.Find("PausePanel") : null;
        Sprite icon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Sprites/Buttons/pause.png");
        if (canvas == null || manager == null || panel == null || panel.Find("MainWindow") == null || icon == null)
        {
            Debug.LogError("Pause panel setup is incomplete. Expected Canvas/PausePanel/MainWindow and pause.png.");
            return;
        }

        PausePanelController controller = manager.GetComponent<PausePanelController>();
        if (controller == null) controller = Undo.AddComponent<PausePanelController>(manager.gameObject);
        controller.SetPauseIcon(icon);
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("Pause panel buttons and top-left pause icon are connected in Laboratory.");
    }
}
