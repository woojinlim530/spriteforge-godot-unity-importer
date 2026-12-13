#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SpriteForge.Editor
{
    [Serializable]
    public class SliceRect { public int x, y, width, height; }
    [Serializable]
    public class SlicePivot { public float x, y; }
    [Serializable]
    public class SliceEntry { public string name; public SliceRect rect; public SlicePivot pivot; }
    [Serializable]
    public class UnitySliceManifest { public string texture; public int cellSize; public int pixelsPerUnit; public SliceEntry[] sprites; }

    public static class SpriteForgeImporter
    {
        [MenuItem("Tools/SpriteForge/Slice Selected Texture From unity_slice.json")]
        public static void SliceSelected()
        {
            var tex = Selection.activeObject as Texture2D;
            if (tex == null) { Debug.LogError("Select a spritesheet.png Texture2D first."); return; }

            var texPath = AssetDatabase.GetAssetPath(tex);
            var jsonPath = Path.Combine(Path.GetDirectoryName(texPath) ?? "", "unity_slice.json");
            if (!File.Exists(jsonPath)) { Debug.LogError($"Missing {jsonPath}"); return; }

            var manifest = JsonUtility.FromJson<UnitySliceManifest>(File.ReadAllText(jsonPath));
            var importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = manifest.pixelsPerUnit > 0 ? manifest.pixelsPerUnit : 64;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            var metas = new SpriteMetaData[manifest.sprites.Length];
            for (int i = 0; i < manifest.sprites.Length; i++)
            {
                var s = manifest.sprites[i];
                metas[i] = new SpriteMetaData
                {
                    name = s.name,
                    rect = new Rect(s.rect.x, s.rect.y, s.rect.width, s.rect.height),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = new Vector2(s.pivot.x, s.pivot.y),
                };
            }
            importer.spritesheet = metas;
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            Debug.Log($"[SpriteForge] Sliced {metas.Length} foot-aligned sprites for {tex.name}.");
        }
    }
}
#endif
