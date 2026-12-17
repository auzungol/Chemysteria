using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class LevelMapBackButtonInstaller
{
    private const string BackSpritePath = "Assets/_Project/Sprites/Buttons/back.png";

    [MenuItem("Tools/Chemysteria/Install Level Map Back Button")]
    public static void Install()
    {
        if (SceneManager.GetActiveScene().name != "LevelMap")
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/LevelMap.unity", OpenSceneMode.Single);
        }

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        SceneLoader sceneLoader = Object.FindAnyObjectByType<SceneLoader>();
        Sprite backSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackSpritePath);
        if (canvas == null || sceneLoader == null || backSprite == null)
        {
            Debug.LogError("LevelMap back button setup is incomplete. Expected Canvas, SceneLoader, and back.png.");
            return;
        }

        Transform existing = canvas.transform.Find("BackButton");
        GameObject buttonObject;
        if (existing != null)
        {
            buttonObject = existing.gameObject;
        }
        else
        {
            buttonObject = new GameObject("BackButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            Undo.RegisterCreatedObjectUndo(buttonObject, "Create LevelMap Back Button");
            buttonObject.transform.SetParent(canvas.transform, false);
        }

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(32f, -32f);
        rect.sizeDelta = new Vector2(76f, 76f);
        rect.localScale = Vector3.one;

        Image image = buttonObject.GetComponent<Image>();
        image.sprite = backSprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        image.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        UnityEventTools.AddPersistentListener(button.onClick, sceneLoader.LoadMainMenu);

        EditorUtility.SetDirty(buttonObject);
        EditorUtility.SetDirty(sceneLoader);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("LevelMap back button installed and connected to MainMenu.");
    }
}




