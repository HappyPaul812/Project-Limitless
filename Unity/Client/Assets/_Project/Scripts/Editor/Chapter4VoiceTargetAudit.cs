using System;
using System.Collections.Generic;
using ProjectLimitless.Audio;
using UnityEditor;
using UnityEngine;

namespace ProjectLimitless.Editor
{
    public static class Chapter4VoiceTargetAudit
    {
        [Serializable] private sealed class Line { public string id, speaker, text; }
        [Serializable] private sealed class Segment { public string key; public Line[] lines; }
        [Serializable] private sealed class Catalog { public Segment[] segments; }

        // 이전 스모크는 반복하지 않고 이번에 추가한 음성의 실제 Unity 참조와 발화 파일만 확인합니다.
        public static void Run()
        {
            try
            {
                var text = Resources.Load<TextAsset>("Audio/Voice/Chapter4Dialogue");
                var voices = Resources.Load<VoiceClipCatalog>("Audio/Voice/Story/StoryVoiceCatalog");
                if (text == null || voices == null) throw new InvalidOperationException("Missing Chapter4 voice catalog");
                var catalog = JsonUtility.FromJson<Catalog>(text.text);
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var segment in catalog.segments)
                foreach (var line in segment.lines)
                {
                    if (!seen.Add(line.id) || string.IsNullOrWhiteSpace(line.text))
                        throw new InvalidOperationException("Invalid dialogue " + line.id);
                    var clip = voices.Find(line.id, line.speaker);
                    if (clip == null || clip.samples <= 0 || clip.channels != 1 ||
                        voices.Find(line.id, "invalid_speaker") != null)
                        throw new InvalidOperationException("Invalid voice reference " + line.id);
                }
                if (seen.Count != 234) throw new InvalidOperationException("Invalid voice count " + seen.Count);
                Debug.Log("CH4 VOICE TARGET PASS " + seen.Count + " clip/speaker references");
                EditorApplication.Exit(0);
            }
            catch (Exception error)
            {
                Debug.LogError("CH4 VOICE TARGET FAIL " + error);
                EditorApplication.Exit(1);
            }
        }
    }
}
