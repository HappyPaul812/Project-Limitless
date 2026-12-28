using System;
using System.Linq;
using ProjectLimitless.UI;
using UnityEngine;

namespace ProjectLimitless.World
{
    // 승인 대본 순서와 Runtime ID는 별도의 원장으로 관리합니다.
    internal static class Chapter4StoryVoice
    {
        [Serializable] private sealed class Line { public string id, speaker, name, text; }
        [Serializable] private sealed class Segment { public string key; public Line[] lines; }
        [Serializable] private sealed class Catalog { public Segment[] segments; }
        private static Catalog catalog;

        internal static bool TryShow(string key, Action completed = null, int skip = 0, int count = int.MaxValue)
        {
            if (DialoguePresenter.Instance == null) return false;
            if (catalog == null)
            {
                var asset = Resources.Load<TextAsset>("Audio/Voice/Chapter4Dialogue");
                if (asset == null) return false;
                catalog = JsonUtility.FromJson<Catalog>(asset.text);
            }
            if (catalog?.segments == null) return false;
            // 동일 목표에 속한 연속 장면(엘디온의 결론과 작별)은 원래 순서대로 한 대화에 포함합니다.
            var lines = key.Split('|').SelectMany(segmentKey =>
                    catalog.segments.FirstOrDefault(item => item.key == segmentKey)?.lines ?? Array.Empty<Line>())
                .Skip(skip).Take(count)
                .Select(line => new DialogueLine(line.speaker, line.name, line.text, line.id)).ToArray();
            if (lines.Length == 0) return false;
            DialoguePresenter.Instance.ShowSequence(lines, completed);
            return true;
        }
    }
}
