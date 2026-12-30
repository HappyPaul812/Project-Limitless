using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace ProjectLimitless.Battle
{
    /// <summary>stable Character ID에 연결된 전투 전용 Animator를 uGUI Image에서 재생합니다.</summary>
    public sealed class BattleCharacterSpriteAnimator : MonoBehaviour
    {
        private readonly struct CharacterVisualDefinition
        {
            public CharacterVisualDefinition(string characterId, string controllerPath, string sheetPath, string spritePrefix)
            {
                CharacterId = characterId;
                ControllerPath = controllerPath;
                SheetPath = sheetPath;
                SpritePrefix = spritePrefix;
            }

            public string CharacterId { get; }
            public string ControllerPath { get; }
            public string SheetPath { get; }
            public string SpritePrefix { get; }
        }

        // 캐릭터별 차이는 Resources 경로와 Sprite 접두사 데이터로만 관리합니다.
        private static readonly CharacterVisualDefinition[] CharacterVisuals =
        {
            new CharacterVisualDefinition("companion_taeon", "BattleCharacters/Taeon/Animations/Taeon_Battle",
                "BattleCharacters/Taeon/Taeon_Battle_Final", "Taeon"),
            new CharacterVisualDefinition("companion_miel", "BattleCharacters/Miel/Animations/Miel_Battle",
                "BattleCharacters/Miel/Miel_Battle_Final", "Miel"),
            new CharacterVisualDefinition("companion_paul", "BattleCharacters/Paul/Animations/Paul_Battle",
                "BattleCharacters/Paul/Paul_Battle_Final", "Paul"),
            // 정식 세린의 외형만 연결하며 사수 스킬·능력치·투사체는 기존 시스템을 유지합니다.
            new CharacterVisualDefinition("companion_serin", "BattleCharacters/Serin/Animations/Serin_Battle",
                "BattleCharacters/Serin/Serin_Battle_6Row", "Serin")
        };

        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int GuardTrigger = Animator.StringToHash("Guard");
        private static readonly int SkillTrigger = Animator.StringToHash("Skill");
        private static readonly int HitTrigger = Animator.StringToHash("Hit");
        private static readonly int DefeatTrigger = Animator.StringToHash("Defeat");

        private Animator animator;
        private Image image;
        private Sprite idleSprite;
        private bool defeated;

        private AnimationClip playerAttack;
        private AnimationClip playerSkill;
        private AnimationClip playerHit;
        private AnimationClip playerKo;
        private AnimationClip activeClip;
        private float clipTime;
        private PlayableGraph playerGraph;
        private AnimationPlayableOutput playerOutput;
        private AnimationClipPlayable playerPlayable;

        public bool IsConfigured => image != null && (playerAttack != null ||
            (animator != null && animator.runtimeAnimatorController != null));
        public bool IsPlayerMotionPlaying => playerAttack != null && activeClip != null && !defeated;

        /// <summary>선택한 공식 외형 ID로 전투 클립만 연결하고, 필드에서 해석한 Idle을 그대로 보관합니다.</summary>
        public static bool TryAttachPlayer(string appearanceId, Image targetImage, Sprite idle,
            out BattleCharacterSpriteAnimator playback)
        {
            playback = null;
            if (string.IsNullOrEmpty(appearanceId) || targetImage == null || idle == null) return false;
            string path = $"PlayerCombatMotions/{appearanceId}";
            var attack = Resources.Load<AnimationClip>($"{path}/Attack");
            var skill = Resources.Load<AnimationClip>($"{path}/Skill");
            var hit = Resources.Load<AnimationClip>($"{path}/Hit");
            var ko = Resources.Load<AnimationClip>($"{path}/KO");
            if (attack == null || skill == null || hit == null || ko == null) return false;

            playback = targetImage.gameObject.AddComponent<BattleCharacterSpriteAnimator>();
            playback.image = targetImage;
            playback.idleSprite = idle;
            playback.playerAttack = attack;
            playback.playerSkill = skill;
            playback.playerHit = hit;
            playback.playerKo = ko;
            playback.animator = targetImage.gameObject.AddComponent<Animator>();
            playback.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            playback.playerGraph = PlayableGraph.Create("PlayerBattleMotion");
            playback.playerGraph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            playback.playerOutput = AnimationPlayableOutput.Create(playback.playerGraph, "PlayerBattleSprite", playback.animator);
            playback.playerGraph.Play();
            return true;
        }

        private void Update()
        {
            if (activeClip == null) return;
            clipTime += Time.deltaTime;
            if (clipTime < activeClip.length)
            {
                SamplePlayerClip(clipTime);
                return;
            }

            // 전투불능은 마지막 자세를 유지하고, 부활에서만 공식 Idle로 돌아갑니다.
            if (defeated)
            {
                SamplePlayerClip(activeClip.length - .001f);
                activeClip = null;
            }
            else PlayIdle();
        }

        private void PlayPlayerClip(AnimationClip clip)
        {
            ReleasePlayerClip();
            activeClip = clip;
            clipTime = 0f;
            playerPlayable = AnimationClipPlayable.Create(playerGraph, clip);
            playerOutput.SetSourcePlayable(playerPlayable);
            SamplePlayerClip(0f);
        }

        private void SamplePlayerClip(float time)
        {
            playerPlayable.SetTime(time);
            playerGraph.Evaluate(0f);
        }

        private void ReleasePlayerClip()
        {
            if (!playerPlayable.IsValid()) return;
            playerOutput.SetSourcePlayable(Playable.Null);
            playerGraph.DestroyPlayable(playerPlayable);
            playerPlayable = default;
        }

        private void OnDestroy()
        {
            if (playerGraph.IsValid()) playerGraph.Destroy();
        }

        public void PlayRevive()
        {
            if (!IsConfigured) return;
            defeated = false;
            if (playerAttack == null) animator.ResetTrigger(DefeatTrigger);
            PlayIdle();
        }
        public bool IsDefeated => defeated;

        public static bool TryAttach(string characterId, Image targetImage,
            out BattleCharacterSpriteAnimator playback, out Sprite firstIdleFrame)
        {
            playback = null;
            firstIdleFrame = null;
            if (targetImage == null) return false;

            CharacterVisualDefinition? matchedDefinition = null;
            foreach (CharacterVisualDefinition definition in CharacterVisuals)
            {
                if (!string.Equals(characterId, definition.CharacterId, StringComparison.Ordinal)) continue;
                matchedDefinition = definition;
                break;
            }
            if (!matchedDefinition.HasValue) return false;
            CharacterVisualDefinition visual = matchedDefinition.Value;

            RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(visual.ControllerPath);
            Sprite[] sprites = Resources.LoadAll<Sprite>(visual.SheetPath);
            foreach (Sprite sprite in sprites)
            {
                if (sprite != null && sprite.name == $"{visual.SpritePrefix}_Idle_00")
                {
                    firstIdleFrame = sprite;
                    break;
                }
            }

            if (controller == null || firstIdleFrame == null) return false;
            Animator targetAnimator = targetImage.GetComponent<Animator>();
            if (targetAnimator == null) targetAnimator = targetImage.gameObject.AddComponent<Animator>();
            targetAnimator.runtimeAnimatorController = controller;
            targetAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            playback = targetImage.GetComponent<BattleCharacterSpriteAnimator>();
            if (playback == null) playback = targetImage.gameObject.AddComponent<BattleCharacterSpriteAnimator>();
            playback.animator = targetAnimator;
            playback.image = targetImage;
            playback.idleSprite = firstIdleFrame;
            playback.PlayIdle();
            return true;
        }

        public void PlayIdle()
        {
            if (!IsConfigured || defeated) return;
            if (playerAttack != null)
            {
                ReleasePlayerClip();
                activeClip = null;
                image.sprite = idleSprite;
                return;
            }

            animator.ResetTrigger(AttackTrigger);
            animator.ResetTrigger(GuardTrigger);
            animator.ResetTrigger(SkillTrigger);
            animator.ResetTrigger(HitTrigger);
            animator.Play("Idle", 0, 0f);
            animator.Update(0f);
            if (image.sprite == null) image.sprite = idleSprite;
        }

        public void PlayAttack() => SetTrigger(AttackTrigger);
        public void PlayGuard() => SetTrigger(GuardTrigger);
        public void PlaySkill() => SetTrigger(SkillTrigger);
        public void PlayHit() => SetTrigger(HitTrigger);

        // 기존 동료가 모션 없이 처리하던 스킬에는 플레이어 전용 클립만 추가합니다.
        public void PlayPlayerSkill()
        {
            if (playerSkill != null && !defeated) PlayPlayerClip(playerSkill);
        }

        public void PlayDefeat()
        {
            if (!IsConfigured || defeated) return;
            defeated = true;
            if (playerKo != null) PlayPlayerClip(playerKo);
            else animator.SetTrigger(DefeatTrigger);
        }

        private void SetTrigger(int trigger)
        {
            if (!IsConfigured || defeated) return;
            if (playerAttack != null)
            {
                // 방어 원화는 별도 납품되지 않아 기존 방어 표시를 유지합니다.
                if (trigger == AttackTrigger) PlayPlayerClip(playerAttack);
                else if (trigger == SkillTrigger) PlayPlayerClip(playerSkill);
                else if (trigger == HitTrigger) PlayPlayerClip(playerHit);
                return;
            }

            animator.SetTrigger(trigger);
        }
    }
}
