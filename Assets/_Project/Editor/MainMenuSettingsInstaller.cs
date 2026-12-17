#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class MainMenuSettingsInstaller
{
    private const string Root = "Assets/_Project/";

    [MenuItem("Tools/Chemysteria/Install Main Menu Settings")]
    public static void Install()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "MainMenu")
        {
            Debug.LogError("Open MainMenu before installing its Settings panel.");
            return;
        }

        Transform canvas = GameObject.Find("Canvas")?.transform;
        Transform panel = canvas != null ? canvas.Find("SettingsPanel") : null;
        Transform window = panel != null ? panel.Find("MainWindow") : null;
        Transform menuButtons = canvas != null ? canvas.Find("MenuButtons") : null;
        if (canvas == null || panel == null || window == null || menuButtons == null)
        {
            Debug.LogError("Settings install stopped: expected Canvas/SettingsPanel/MainWindow and Canvas/MenuButtons objects.");
            return;
        }

        Button open = FindButton(menuButtons, "SettingsButton");
        Button close = FindButton(window, "exit");
        Button music = FindButton(window, "Resume");
        Button sfx = FindButton(window, "Restart");
        Button language = FindButton(window, "MainMenu");
        if (open == null || close == null || music == null || sfx == null || language == null)
        {
            Debug.LogError("Settings install stopped: one or more expected buttons are missing.");
            return;
        }

        MainMenuSettingsController controller = canvas.GetComponent<MainMenuSettingsController>();
        if (controller == null) controller = Undo.AddComponent<MainMenuSettingsController>(canvas.gameObject);
        SerializedObject serialized = new SerializedObject(controller);
        SetObject(serialized, "settingsPanel", panel.gameObject);
        SetObject(serialized, "openButton", open);
        SetObject(serialized, "closeButton", close);
        SetObject(serialized, "musicButton", music);
        SetObject(serialized, "sfxButton", sfx);
        SetObject(serialized, "languageButton", language);
        SetObject(serialized, "musicImage", music.GetComponent<Image>());
        SetObject(serialized, "sfxImage", sfx.GetComponent<Image>());
        SetObject(serialized, "languageImage", language.GetComponent<Image>());
        SetObject(serialized, "titleLabel", FindText(window, "Title"));
        SetObject(serialized, "musicLabel", FindText(music.transform, "Text (TMP)"));
        SetObject(serialized, "sfxLabel", FindText(sfx.transform, "Text (TMP)"));
        SetObject(serialized, "languageLabel", FindText(language.transform, "Text (TMP)"));
        SetObject(serialized, "openLabel", FindText(open.transform, "Text (TMP)"));
        Transform play = menuButtons.Find("PlayButton");
        SetObject(serialized, "playLabel", play != null ? FindText(play, "Text (TMP)") : null);
        SetSprite(serialized, "musicOnSprite", "Sprites/Settings Buttons/mon.png");
        SetSprite(serialized, "musicOffSprite", "Sprites/Settings Buttons/moff.png");
        SetSprite(serialized, "sfxOnSprite", "Sprites/Settings Buttons/von.png");
        SetSprite(serialized, "sfxOffSprite", "Sprites/Settings Buttons/vof.png");
        SetSprite(serialized, "turkishFlag", "Sprites/Settings Buttons/tr.png");
        SetSprite(serialized, "englishFlag", "Sprites/Settings Buttons/us.png");
        serialized.ApplyModifiedPropertiesWithoutUndo();
        panel.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("MainMenu Settings panel connected: music, SFX, language, open, and close buttons.");
    }

    private static Button FindButton(Transform root, string name)
    {
        Transform target = root.Find(name);
        return target != null ? target.GetComponent<Button>() : null;
    }

    private static TMP_Text FindText(Transform root, string name)
    {
        Transform target = root.Find(name);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }

    private static void SetObject(SerializedObject target, string field, Object value)
    {
        SerializedProperty property = target.FindProperty(field);
        if (property == null) throw new System.MissingFieldException(field);
        property.objectReferenceValue = value;
    }

    private static void SetSprite(SerializedObject target, string field, string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + path);
        if (sprite == null) throw new System.InvalidOperationException("Could not load sprite: " + path);
        SetObject(target, field, sprite);
    }
}
#endif
