#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AudioInstaller
{
    private const string Root = "Assets/_Project/";

    [MenuItem("Tools/Chemysteria/Install Audio")]
    public static void Install()
    {
        AudioClip music = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/Music/background.mp3");
        AudioClip click = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/SFX/click.wav");
        AudioClip correct = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/SFX/correct.wav");
        AudioClip wrong = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/SFX/wrong.wav");
        AudioClip liquid = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/SFX/liquid.mp3");
        AudioClip bubbling = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/SFX/bubbling.wav");
        if (music == null || click == null || correct == null || wrong == null || liquid == null || bubbling == null)
        {
            Debug.LogError("Audio install stopped: one or more expected audio clips could not be loaded.");
            return;
        }

        string[] paths = { Root + "Scenes/MainMenu.unity", Root + "Scenes/LevelMap.unity", Root + "Scenes/Laboratory.unity" };
        SceneSetup[] previousSetup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            foreach (string path in paths)
            {
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                GameObject managerObject = GameObject.Find("AudioManager");
                if (managerObject == null) managerObject = new GameObject("AudioManager");
                AudioManager manager = managerObject.GetComponent<AudioManager>();
                if (manager == null) manager = managerObject.AddComponent<AudioManager>();
                SerializedObject serialized = new SerializedObject(manager);
                SetClip(serialized, "backgroundMusic", music);
                SetClip(serialized, "clickSfx", click);
                SetClip(serialized, "correctSfx", correct);
                SetClip(serialized, "wrongSfx", wrong);
                SetClip(serialized, "liquidSfx", liquid);
                SetClip(serialized, "bubblingSfx", bubbling);

                AudioSource[] sources = managerObject.GetComponents<AudioSource>();
                while (sources.Length < 2)
                {
                    managerObject.AddComponent<AudioSource>();
                    sources = managerObject.GetComponents<AudioSource>();
                }
                for (int i = 0; i < sources.Length; i++)
                {
                    sources[i].playOnAwake = false;
                    sources[i].loop = i == 0;
                    sources[i].spatialBlend = 0f;
                }
                serialized.FindProperty("musicSource").objectReferenceValue = sources[0];
                serialized.FindProperty("sfxSource").objectReferenceValue = sources[1];
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
        finally { EditorSceneManager.RestoreSceneManagerSetup(previousSetup); }
        Debug.Log("Chemysteria audio installed in MainMenu, LevelMap, and Laboratory.");
    }

    private static void SetClip(SerializedObject serialized, string propertyName, AudioClip clip)
    {
        serialized.FindProperty(propertyName).objectReferenceValue = clip;
    }
}
#endif
