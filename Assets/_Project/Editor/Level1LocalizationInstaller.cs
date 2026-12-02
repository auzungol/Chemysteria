using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level1LocalizationInstaller
{
    private const string AssistantSpritePath = "Assets/_Project/Sprites/Common/doctor.png";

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
                Image slotImage = slotObject.GetComponent<Image>();
                slotImage.color = Color.white;
                slotImage.preserveAspect = true;
                slotImage.raycastTarget = false;
            }
            serializedSlots[i] = slot.GetComponent<Image>();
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

        Transform legacyUi = canvas.transform.Find("SafetyLearningUI");
        if (legacyUi != null)
            legacyUi.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        Debug.Log("Level 1 tutorial text was added to Turkish and English tables, and the Laboratory scene was configured.");
    }
}
