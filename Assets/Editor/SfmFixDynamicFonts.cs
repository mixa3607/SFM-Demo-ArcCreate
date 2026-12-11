using System;
using TMPro;
using UnityEditor;
using UnityEngine;

public static class SfmFixDynamicFonts
{
    public static void Run()
    {
        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
        int fixedCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font == null) continue;
            if (font.atlasPopulationMode != AtlasPopulationMode.Dynamic) continue;

            Texture2D[] atlases = font.atlasTextures;
            bool needsFix = atlases == null || atlases.Length == 0 || atlases[0] == null;
            if (!needsFix) continue;

            int width = font.atlasWidth > 0 ? font.atlasWidth : 1024;
            int height = font.atlasHeight > 0 ? font.atlasHeight : 1024;
            Texture2D tex = new Texture2D(width, height, TextureFormat.Alpha8, false);
            tex.name = font.name + " Atlas";
            Color32[] clear = new Color32[width * height];
            tex.SetPixels32(clear);
            tex.Apply(false, false);

            AssetDatabase.AddObjectToAsset(tex, font);

            SerializedObject so = new SerializedObject(font);
            SerializedProperty atlasTexturesProp = so.FindProperty("m_AtlasTextures");
            if (atlasTexturesProp != null)
            {
                atlasTexturesProp.arraySize = 1;
                atlasTexturesProp.GetArrayElementAtIndex(0).objectReferenceValue = tex;
            }
            SerializedProperty atlasTextureProp = so.FindProperty("m_AtlasTexture");
            if (atlasTextureProp != null)
            {
                atlasTextureProp.objectReferenceValue = tex;
            }
            SerializedProperty atlasIndexProp = so.FindProperty("m_AtlasTextureIndex");
            if (atlasIndexProp != null)
            {
                atlasIndexProp.intValue = 0;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            if (font.material != null)
            {
                font.material.SetTexture(ShaderUtilities.ID_MainTex, tex);
                EditorUtility.SetDirty(font.material);
            }

            EditorUtility.SetDirty(font);
            fixedCount++;
            Debug.Log($"[SfmFixDynamicFonts] Fixed dynamic atlas on '{path}' ({width}x{height})");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[SfmFixDynamicFonts] Done: fixed={fixedCount}");
    }
}
