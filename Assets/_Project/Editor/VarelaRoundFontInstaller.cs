#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using System;

public static class VarelaRoundFontInstaller
{
    private const string FontPath = "Assets/_Project/Fonts/VarelaRound-Regular.ttf";
    private const string FontAssetPath = "Assets/_Project/Fonts/VarelaRound SDF.asset";

    [MenuItem("Tools/Chemysteria/Apply Varela Round to All Text")]
    public static void ApplyToAllText()
    {
        Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (sourceFont == null)
        {
            Debug.LogError("Varela Round TTF was not found at " + FontPath);
            return;
        }

        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (fontAsset == null)
            fontAsset = CreateFontAsset(sourceFont);
        if (fontAsset == null)
        {
            Debug.LogError("Could not create the Varela Round TextMeshPro font asset.");
            return;
        }

        TMP_Settings.defaultFontAsset = fontAsset;
        EditorUtility.SetDirty(TMP_Settings.instance);

        int changedSceneText = UpdateScenes(fontAsset);
        int changedPrefabText = UpdatePrefabs(fontAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Varela Round applied to " + changedSceneText + " scene text objects and " + changedPrefabText + " prefab text objects. It is now the TextMeshPro default font.");
    }

    private static TMP_FontAsset CreateFontAsset(Font sourceFont)
    {
        FontEngine.InitializeFontEngine();
        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(sourceFont, 90, 9, GlyphRenderMode.SDFAA,
            1024, 1024, AtlasPopulationMode.Dynamic, true);
        if (asset == null)
            return null;

        asset.name = "VarelaRound SDF";
        AssetDatabase.CreateAsset(asset, FontAssetPath);
        foreach (Texture2D atlas in asset.atlasTextures)
        {
            if (atlas != null && !AssetDatabase.Contains(atlas))
                AssetDatabase.AddObjectToAsset(atlas, asset);
        }
        if (asset.material != null && !AssetDatabase.Contains(asset.material))
            AssetDatabase.AddObjectToAsset(asset.material, asset);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        return asset;
    }

    private static int UpdateScenes(TMP_FontAsset fontAsset)
    {
        SceneSetup[] previousSetup = EditorSceneManager.GetSceneManagerSetup();
        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" });
        int changed = 0;
        try
        {
            foreach (string guid in sceneGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
                    foreach (TMP_Text text in texts)
                        if (ApplyFont(text, fontAsset)) changed++;
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
        finally
        {
            EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
        }
        return changed;
    }

    private static int UpdatePrefabs(TMP_FontAsset fontAsset)
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" });
        int changed = 0;
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (root == null) continue;
            bool modified = false;
            try
            {
                TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
                foreach (TMP_Text text in texts)
                {
                    if (!ApplyFont(text, fontAsset)) continue;
                    changed++;
                    modified = true;
                }
                if (modified)
                    PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        return changed;
    }

    private static bool ApplyFont(TMP_Text text, TMP_FontAsset fontAsset)
    {
        if (text == null || text.font == fontAsset)
            return false;
        text.font = fontAsset;
        text.fontSharedMaterial = fontAsset.material;
        text.havePropertiesChanged = true;
        EditorUtility.SetDirty(text);
        return true;
    }
}
#endif
