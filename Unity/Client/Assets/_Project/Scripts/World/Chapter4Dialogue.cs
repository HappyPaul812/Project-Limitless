using System;
using System.Collections.Generic;
using ProjectLimitless.UI;
using UnityEngine;

namespace ProjectLimitless.World
{
    /// <summary>승인 대본의 장면별 페이지를 제품 대화 UI에 전달합니다.</summary>
    internal static class Chapter4Dialogue
    {
        [Serializable]
        private sealed class Page
        {
            public string runtimeId;
            public string speakerId;
            public string speakerName;
            public string text;
        }

        [Serializable]
        private sealed class Scene
        {
            public string id;
            public Page[] pages;
        }

        [Serializable]
        private sealed class Script
        {
            public Scene[] scenes;
        }

        private static Dictionary<string, Page[]> scenes;

        internal static bool TryShow(string sceneId, Action onCompleted, string followingScene = null)
        {
            var presenter = DialoguePresenter.Instance;
            if (presenter == null || presenter.IsOpen || !TryGetLines(sceneId, out var lines)) return false;
            if (followingScene != null)
            {
                if (!TryGetLines(followingScene, out var following)) return false;
                int count = lines.Length;
                Array.Resize(ref lines, count + following.Length);
                Array.Copy(following, 0, lines, count, following.Length);
            }
            presenter.ShowSequence(lines, onCompleted);
            return presenter.IsOpen;
        }

        internal static bool TryGetLines(string sceneId, out DialogueLine[] lines)
        {
            if (scenes == null)
            {
                var asset = Resources.Load<TextAsset>("Story/Chapter4Dialogue");
                var script = asset == null ? null : JsonUtility.FromJson<Script>(asset.text);
                scenes = new Dictionary<string, Page[]>(StringComparer.Ordinal);
                if (script?.scenes != null)
                    foreach (var scene in script.scenes)
                        scenes.Add(scene.id, scene.pages);
            }

            lines = Array.Empty<DialogueLine>();
            if (!scenes.TryGetValue(sceneId, out var pages) || pages.Length == 0) return false;
            // 대본 순서대로 페이지를 만들며, Catalog가 동일한 Runtime ID와 화자를 확인합니다.
            lines = Array.ConvertAll(pages, page => new DialogueLine(page.speakerId, page.speakerName, page.text, page.runtimeId));
            return true;
        }
    }
}
