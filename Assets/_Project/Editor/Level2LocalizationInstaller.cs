using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;

public static class Level2LocalizationInstaller
{
    private const string AssistantPath = "Assets/_Project/Sprites/Common/doctor.png";
    private const string WaterPath = "Assets/_Project/Sprites/Level2/su.png";
    private const string SulfurTrioxidePath = "Assets/_Project/Sprites/Level2/so3.png";
    private const string BeakerPath = "Assets/_Project/Sprites/Level2/anabeher.png";
    private const string LabBackgroundPath = "Assets/_Project/Sprites/Common/gameplay bg.png";
    private const string CommonResultsPath = "Assets/_Project/Prefabs/UI/CommonResultsPanel.prefab";

    [MenuItem("Tools/Chemysteria/Install Level 2 Lab")]
    public static void Install()
    {
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection("GameUI");
        if (collection == null)
        {
            Debug.LogError("Could not find the GameUI String Table Collection.");
            return;
        }

        foreach (Level2LocalizedEntry entry in Level2Content.Entries)
        {
            SharedTableData.SharedTableEntry sharedEntry = collection.SharedData.GetEntry(entry.Key);
            if (sharedEntry == null)
                sharedEntry = collection.SharedData.AddKey(entry.Key);
            foreach (StringTable table in collection.StringTables)
            {
                string locale = table.LocaleIdentifier.Code;
                if (locale == "tr")
                    table.AddEntry(sharedEntry.Id, entry.Turkish);
                else if (locale == "en-US")
                    table.AddEntry(sharedEntry.Id, entry.English);
                else
                    continue;
                EditorUtility.SetDirty(table);
            }
        }
        EditorUtility.SetDirty(collection.SharedData);

        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid() || activeScene.name != "Laboratory")
        {
            Debug.LogWarning("Level 2 text was added. Open Laboratory and run this installer to build its scene UI.");
            AssetDatabase.SaveAssets();
            return;
        }

        LevelManager manager = Object.FindAnyObjectByType<LevelManager>();
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (manager == null || canvas == null)
        {
            Debug.LogError("Could not find the Laboratory LevelManager or Canvas.");
            return;
        }

        Sprite assistant = AssetDatabase.LoadAssetAtPath<Sprite>(AssistantPath);
        Sprite water = AssetDatabase.LoadAssetAtPath<Sprite>(WaterPath);
        Sprite so3 = AssetDatabase.LoadAssetAtPath<Sprite>(SulfurTrioxidePath);
        Sprite beaker = AssetDatabase.LoadAssetAtPath<Sprite>(BeakerPath);
        Sprite background = AssetDatabase.LoadAssetAtPath<Sprite>(LabBackgroundPath);
        CommonResultsPanel results = AssetDatabase.LoadAssetAtPath<CommonResultsPanel>(CommonResultsPath);
        if (assistant == null || water == null || so3 == null || beaker == null || background == null || results == null)
        {
            Debug.LogError("Level 2 is missing an art asset or the shared CommonResultsPanel prefab.");
            return;
        }

        Level2SequenceController controller = manager.GetComponent<Level2SequenceController>();
        if (controller == null)
            controller = Undo.AddComponent<Level2SequenceController>(manager.gameObject);
        controller.BuildEditableInterface(canvas.transform, assistant, water, so3, beaker, background, results);

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        Debug.Log("Level 2 SO3 + water simulation UI and localized content were installed in Laboratory. Level 1 objects were kept in the scene.");
    }
}
