using UnityEditor;
using UnityEngine;

namespace PokeIsekai.Editor.ProjectBootstrap
{
    public static class SpriteImporterSetup
    {
        public static void ConfigureAllSpritesAndAudio()
        {
            string[] spriteGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Sprites" });
            int updated = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string guid in spriteGuids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (AssetImporter.GetAtPath(path) is TextureImporter ti)
                    {
                        bool needsReimport = false;
                        if (ti.textureType != TextureImporterType.Sprite)
                        {
                            ti.textureType = TextureImporterType.Sprite;
                            needsReimport = true;
                        }
                        if (ti.spriteImportMode != SpriteImportMode.Single)
                        {
                            ti.spriteImportMode = SpriteImportMode.Single;
                            needsReimport = true;
                        }
                        if (ti.mipmapEnabled)
                        {
                            ti.mipmapEnabled = false;
                            needsReimport = true;
                        }
                        if (ti.npotScale != TextureImporterNPOTScale.None)
                        {
                            ti.npotScale = TextureImporterNPOTScale.None;
                            needsReimport = true;
                        }
                        if (needsReimport)
                        {
                            ti.SaveAndReimport();
                            updated++;
                        }
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.Refresh();
            Debug.Log($"[SpriteImporterSetup] Configured {spriteGuids.Length} sprites ({updated} updated).");
        }
    }
}
