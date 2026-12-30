using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectLimitless.Battle.Editor
{
    // 공식 필드 Sprite와 별도인 전투 PNG만 Unity Sprite/클립으로 변환합니다.
    public static class PlayerCombatMotionImport
    {
        private const string Root = "Assets/_Project/Resources/PlayerCombatMotions";
        private static readonly string[] Motions = { "Attack", "Skill", "Hit", "KO" };
        private static readonly int[] FrameCounts = { 4, 4, 2, 3 };
        private static readonly int[] FrameTicks = { 12, 12, 12, 25 };

        public static void Run()
        {
            string[] directories = AssetDatabase.GetSubFolders(Root);
            if (directories.Length != 50) throw new InvalidOperationException("Expected 50 player motion folders.");
            foreach (string directory in directories)
            {
                for (int motion = 0; motion < Motions.Length; motion++)
                {
                    string name = Motions[motion];
                    int count = FrameCounts[motion];
                    var keys = new ObjectReferenceKeyframe[count + 1];
                    for (int frame = 0; frame < count; frame++)
                    {
                        string path = $"{directory}/{name}_{frame + 1:00}.png";
                        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                        if (importer.textureType != TextureImporterType.Sprite ||
                            importer.spriteImportMode != SpriteImportMode.Single ||
                            importer.filterMode != FilterMode.Point ||
                            importer.textureCompression != TextureImporterCompression.Uncompressed ||
                            importer.mipmapEnabled || importer.spritePixelsPerUnit != 100f)
                        {
                            importer.textureType = TextureImporterType.Sprite;
                            importer.spriteImportMode = SpriteImportMode.Single;

                            importer.spritePixelsPerUnit = 100f;
                            importer.alphaIsTransparency = true;
                            importer.mipmapEnabled = false;
                            importer.filterMode = FilterMode.Point;
                            importer.textureCompression = TextureImporterCompression.Uncompressed;
                            var settings = new TextureImporterSettings();
                            importer.ReadTextureSettings(settings);
                            settings.spriteMeshType = SpriteMeshType.FullRect;
                            importer.SetTextureSettings(settings);
                            importer.SaveAndReimport();
                        }

                        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                        if (sprite == null || sprite.rect.size != new Vector2(128, 128) || sprite.pivot != new Vector2(64, 64))
                            throw new InvalidOperationException($"Invalid motion sprite {path}");
                        keys[frame] = new ObjectReferenceKeyframe { time = frame * FrameTicks[motion] / 100f, value = sprite };
                    }

                    // Unity는 마지막 키 뒤에 샘플 한 틱을 더하므로 목표 재생 시간 직전 틱에 키를 놓습니다.
                    float duration = count * FrameTicks[motion] / 100f;
                    keys[count] = new ObjectReferenceKeyframe { time = duration - .01f, value = keys[count - 1].value };
                    string clipPath = $"{directory}/{name}.anim";
                    var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                    if (clip == null)
                    {
                        clip = new AnimationClip { name = name };
                        AssetDatabase.CreateAsset(clip, clipPath);
                    }

                    clip.frameRate = 100f;
                    var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(Image), "m_Sprite");
                    AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
                    if (!Mathf.Approximately(clip.length, duration) ||
                        !AnimationUtility.GetObjectReferenceCurve(clip, binding).Select(key => key.value).SequenceEqual(keys.Select(key => key.value)))
                        throw new InvalidOperationException($"Invalid motion clip {clipPath}");
                    EditorUtility.SetDirty(clip);
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log("PLAYER_COMBAT_MOTION_IMPORT_PASS 50 characters, 650 sprites, 200 clips.");
        }
    }
}
