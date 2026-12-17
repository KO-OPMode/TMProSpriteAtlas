using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TMPro
{
    /// <summary>
    /// Editor class that monitors saved sprite atlases
    /// and automatically updates any <see cref="TMPSpriteAtlas"/> that references them
    /// </summary>
    public class TMPSpriteAtlasMonitor : AssetPostprocessor
    {
        private const string SpriteAtlasExtension = ".spriteatlasv2";
        private static readonly List<string> _atlasPathsUpdated = new();
        
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            // Don't bother performing any auto-updates options in batch mode
            if (!UnityEditorInternal.InternalEditorUtility.isHumanControllingUs) return;
            
            foreach (var importedAsset in importedAssets)
            {
                // We have already marked this object as ready for conversion
                if (_atlasPathsUpdated.Contains(importedAsset)) continue;
                
                if (importedAsset.EndsWith(SpriteAtlasExtension))
                {
                    _atlasPathsUpdated.Add(importedAsset);
                    EditorApplication.delayCall -= ProcessUpdatedAtlases;
                    EditorApplication.delayCall += ProcessUpdatedAtlases;
                }
            }    
        }
        
        private static void ProcessUpdatedAtlases()
        {
            try
            {
                var tmpAtlasGuids = AssetDatabase.FindAssets($"t:{nameof(TMPSpriteAtlas)}");
                foreach (var guid in tmpAtlasGuids)
                {
                    var tmpAtlasPath = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(tmpAtlasPath))
                    {
                        continue;
                    }

                    var atlasDependencies = AssetDatabase.GetDependencies(tmpAtlasPath)
                        .Where(p => p.EndsWith(SpriteAtlasExtension));
                    if (atlasDependencies.Any(p => _atlasPathsUpdated.Contains(p)))
                    {
                        var atlas = AssetDatabase.LoadAssetAtPath<TMPSpriteAtlas>(tmpAtlasPath);
                        atlas?.UpdateSpriteData();
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            _atlasPathsUpdated.Clear();
        }
    }
}