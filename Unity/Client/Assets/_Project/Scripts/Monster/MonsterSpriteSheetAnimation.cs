using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectLimitless.Monster
{
    /// <summary>
    /// MonsterDefinition에 저장된 원본 SpriteSheet를 실행 중에 프레임으로 나누어 반복 재생합니다.
    /// 원본 PNG를 잘라 새 이미지로 만들지 않으며, Field의 SpriteRenderer와 Battle의 UI Image가
    /// 같은 프레임 구조를 공유할 수 있게 합니다.
    /// </summary>
    public sealed class MonsterSpriteSheetAnimation : MonoBehaviour
    {
        private MonsterDefinition definition;
        private SpriteRenderer fieldRenderer;
        private Image battleImage;
        private Sprite[] idleFrames = Array.Empty<Sprite>();
        private Sprite[] attackFrames = Array.Empty<Sprite>();
        private Sprite[] walkFrames = Array.Empty<Sprite>();
        private Sprite[] shootFrames = Array.Empty<Sprite>();
        private Sprite[] hitFrames = Array.Empty<Sprite>();
        private Sprite[] defeatFrames = Array.Empty<Sprite>();
        private float elapsed;
        private bool attacking;
        // 기본값은 기존 비배속 재생입니다. 전투 타이밍과 동기화가 필요한 호출만 명시적으로 선택합니다.
        private bool attackUsesBattleTime;
        private bool shooting;
        private bool usingSkill;
        private bool fieldMoving;
        private bool reacting;
        private bool defeated;
        // Overlay는 이 프레임을 따라가며 독립 시간축을 만들지 않습니다.
        public Sprite CurrentFrame { get; private set; }
        // 같은 그림을 유지하는 슬롯도 구분할 수 있는 표시 프레임 번호입니다.
        public int CurrentFrameIndex { get; private set; }

        // 비활성화/파괴·피격/사망으로 공격이 끝나면 연출 완료 대기도 즉시 풀립니다.
        // 승인 연결 대상만 대기하여 다른 몬스터의 기존 시간을 보존합니다.
        // 승인된 맹독뱀 4프레임도 0.5초를 끝까지 재생한 뒤 Idle로 복귀합니다.
        // 피해·독 부여 시점은 기존 Presenter가 유지하며, 다른 몬스터의 재생 계약은 바꾸지 않습니다.
        public bool IsTimedHitPlaying => reacting && !defeated && definition?.HitFrameSeconds?.Length > 0;

        public float MeleeImpactSeconds => definition?.MeleeImpactSeconds ?? 0f;

        public bool UsesApprovedAttackTiming => definition != null && (definition.MeleeImpactSeconds > 0f || definition.MonsterId == "venom_bee" || definition.MonsterId == "forest_spider" || definition.MonsterId == "venom_snake");

        public bool IsAttackPlaying => isActiveAndEnabled && attacking && !defeated;

        public void Configure(SpriteRenderer target, MonsterDefinition monster)
        {
            fieldRenderer = target;
            Configure(monster);
        }

        public void Configure(Image target, MonsterDefinition monster)
        {
            battleImage = target;
            Configure(monster);
        }

        private void Configure(MonsterDefinition monster)
        {
            definition = monster;
            idleFrames = CreateFrames(monster?.IdleSpriteSheet, monster?.IdleFrameSize ?? Vector2Int.zero,
                monster?.IdleColumns ?? 1, monster?.IdleFrameCount ?? 0, $"{monster?.MonsterId}_Idle");
            attackFrames = CreateFrames(monster?.AttackSpriteSheet, monster?.AttackFrameSize ?? Vector2Int.zero,
                monster?.AttackColumns ?? 1, monster?.AttackFrameCount ?? 0, $"{monster?.MonsterId}_Attack");
            if (monster != null && !string.IsNullOrWhiteSpace(monster.IdleFrameResourcePath))
                idleFrames = LoadFrames(monster.IdleFrameResourcePath);
            if (monster != null) walkFrames = LoadFrames(monster.WalkFrameResourcePath);
            if (monster != null && !string.IsNullOrWhiteSpace(monster.AttackFrameResourcePath))
                attackFrames = LoadFrames(monster.AttackFrameResourcePath);
            if (monster != null) shootFrames = LoadFrames(monster.ShootFrameResourcePath);
            if (monster != null && monster.ExplicitIdleFrames.Length > 0) idleFrames = monster.ExplicitIdleFrames;
            if (monster != null && monster.ExplicitWalkFrames.Length > 0) walkFrames = monster.ExplicitWalkFrames;
            if (monster != null && monster.ExplicitAttackFrames.Length > 0) attackFrames = monster.ExplicitAttackFrames;
            if (monster != null) hitFrames = monster.ExplicitHitFrames;
            if (monster != null) defeatFrames = monster.ExplicitDefeatFrames;
            if (monster?.HitSpriteSheet != null && hitFrames.Length == 0)
                hitFrames = CreateFrames(monster.HitSpriteSheet, monster.IdleFrameSize, monster.IdleColumns, monster.IdleFrameCount, $"{monster.MonsterId}_Hit");
            if (monster?.DefeatSpriteSheet != null && defeatFrames.Length == 0)
                defeatFrames = CreateFrames(monster.DefeatSpriteSheet, monster.IdleFrameSize, monster.IdleColumns, monster.IdleFrameCount, $"{monster.MonsterId}_Defeat");
            ShowFrame(idleFrames, 0);
        }

        public void SetFieldMoving(bool moving) => fieldMoving = moving;

        /// <summary>
        /// Battle 기본 공격이 시작될 때 Attack 프레임으로 전환합니다. 공격 연출이 끝나면
        /// StopAttackAndReturnToIdle이 호출되어 같은 Image가 다시 Idle 반복으로 돌아갑니다.
        /// </summary>
        public void PlayAttack(bool useBattleTime = false)
        {
            approvedPatternFrames = null;
            if (defeated || attackFrames.Length == 0) return;
            // 피격 직후 자기 턴이 시작되면 Hit 상태를 끝내고 공격 프레임이 우선하게 합니다.
            // 이미 쓰러진 몬스터는 뒤늦은 공격 호출로 마지막 사망 자세가 바뀌지 않도록 위에서 차단합니다.
            reacting = false;
            attacking = true;
            attackUsesBattleTime = useBattleTime;
            shooting = false;
            usingSkill = false;
            elapsed = 0f;
            ShowFrame(attackFrames, 0);
        }

        private Sprite[] approvedPatternFrames;

        // 지정 공격마다 승인된 독립 모션을 선택합니다. 기존 시트의 공격 배열은 변경하지 않습니다.
        public void PlayApprovedPattern(Sprite[] frames)
        {
            if (defeated || frames == null || frames.Length == 0) return;
            approvedPatternFrames = frames;
            reacting = false; shooting = false; usingSkill = false; attacking = true;
            attackUsesBattleTime = true;
            elapsed = 0f;
            ShowFrame(frames, 0);
        }

        public void SetApprovedPhase(Sprite[] idle, Sprite[] defeat)
        {
            if (idle != null && idle.Length > 0) idleFrames = idle;
            if (defeat != null && defeat.Length > 0) defeatFrames = defeat;
        }

        /// <summary>4×4 시트의 세 번째 행을 강한 행동과 피격이 공유합니다. 원본에 없는 Walk 프레임은 만들지 않습니다.</summary>
        public void PlaySkill()
        {
            if (defeated) return;
            if (definition?.UseAttackForSkillAnimation == true || hitFrames.Length == 0) { PlayAttack(); return; }
            usingSkill = true; attacking = false; shooting = false; reacting = false; elapsed = 0f;
            ShowFrame(hitFrames, 0);
        }

        public void PlayHit()
        {
            if (defeated || hitFrames.Length == 0) return;
            reacting = true; attacking = false; shooting = false; usingSkill = false; elapsed = 0f; ShowFrame(hitFrames, 0);
        }

        public void PlayDefeat()
        {
            defeated = true; reacting = false; attacking = false; shooting = false; usingSkill = false; elapsed = 0f;
            // Defeat는 첫 프레임부터 한 번만 재생하고 Update에서 마지막 프레임을 계속 유지합니다.
            ShowFrame(defeatFrames.Length > 0 ? defeatFrames : idleFrames, 0);
        }

        public void PlayShoot()
        {
            // Shoot8 승인 전 숲거미는 Definition의 빈 Shoot 경로를 통해 승인 Attack8을 공유합니다.
            // 광역 피해·효과는 BattleSceneController가 그대로 처리합니다.
            if (defeated) return;
            if (shootFrames.Length == 0) { PlayAttack(); return; }
            reacting = false;
            usingSkill = false;
            shooting = true;
            attacking = false;
            elapsed = 0f;
            ShowFrame(shootFrames, 0);
        }

        public void StopAttackAndReturnToIdle()
        {
            // 치명타나 유지 시간이 지정된 피격 중의 늦은 공격 완료 콜백은 현재 모션을 덮을 수 없습니다.
            if (defeated || IsTimedHitPlaying) return;
            attacking = false;
            approvedPatternFrames = null;
            shooting = false;
            usingSkill = false;
            elapsed = 0f;
            ShowFrame(idleFrames, 0);
        }

        private void Update()
        {
            if (definition == null) return;
            Sprite[] frames = defeated ? defeatFrames : reacting || usingSkill ? hitFrames : attacking ? approvedPatternFrames ?? attackFrames : shooting ? shootFrames
                : fieldMoving && walkFrames.Length > 0 ? walkFrames : idleFrames;
            if (frames.Length == 0) return;

            // 독침벌 기본 공격은 Presenter의 이동·피해 대기와 같은 Clock을 씁니다.
            // 일시정지 중 공격만 먼저 끝나거나 배속에서 Sting과 피해가 어긋나지 않게 합니다.
            // 다른 몬스터/Idle/피격/스킬의 기존 Clock은 그대로 유지합니다.
            elapsed += attacking && attackUsesBattleTime ? Time.deltaTime : Time.unscaledDeltaTime;
            float[] timing = defeated ? definition.DefeatFrameSeconds : reacting ? definition.HitFrameSeconds
                : attacking ? definition.AttackFrameSeconds : frames == idleFrames ? definition.IdleFrameSeconds : null;
            int frameIndex = timing != null && timing.Length == frames.Length
                ? ResolveTimedFrame(timing, elapsed, frames == idleFrames)
                : Mathf.FloorToInt(elapsed * definition.AnimationFramesPerSecond);
            if ((attacking || shooting || reacting || usingSkill) && frameIndex >= frames.Length)
            {
                reacting = false;
                StopAttackAndReturnToIdle();
                return;
            }
            ShowFrame(frames, defeated ? Mathf.Min(frameIndex, frames.Length - 1) : frameIndex % frames.Length);
        }

        // 비반복 모션은 배열 끝에서 완료를 알립니다. KO 표시만 호출부에서 마지막 셀에 고정합니다.
        private static int ResolveTimedFrame(float[] seconds, float time, bool repeat)
        {
            float total = 0f;
            foreach (float hold in seconds) total += hold;
            if (total <= 0f) return 0;
            if (repeat) time %= total;
            for (int i = 0; i < seconds.Length; i++)
            {
                time -= seconds[i];
                if (time < 0f) return i;
            }
            return seconds.Length;
        }

        private static Sprite[] LoadFrames(string resourcePath)
        {
            if (string.IsNullOrWhiteSpace(resourcePath)) return Array.Empty<Sprite>();
            Sprite[] frames = Resources.LoadAll<Sprite>(resourcePath);
            Array.Sort(frames, (left, right) => string.CompareOrdinal(left.name, right.name));
            return frames;
        }

        private void ShowFrame(Sprite[] frames, int index)
        {
            if (frames == null || frames.Length == 0) return;
            CurrentFrameIndex = index;
            CurrentFrame = frames[index];
            if (fieldRenderer != null) fieldRenderer.sprite = frames[index];
            if (battleImage != null) battleImage.sprite = frames[index];
        }

        private Sprite[] CreateFrames(Texture2D sheet, Vector2Int frameSize, int columns,
            int frameCount, string prefix)
        {
            if (sheet == null || frameSize.x <= 0 || frameSize.y <= 0 || columns <= 0 || frameCount <= 0)
                return Array.Empty<Sprite>();

            Sprite[] frames = new Sprite[frameCount];
            for (int index = 0; index < frameCount; index++)
            {
                int column = index % columns;
                int rowFromTop = index / columns;
                float y = sheet.height - ((rowFromTop + 1) * frameSize.y);
                // 셀 너비를 PPU로 사용하면 Field에서 한 프레임 폭이 1월드 단위가 됩니다.
                // 여기에 Definition의 0.85 Scale을 적용해 검증 Scene에서 확정한 상대 크기를 유지합니다.
                frames[index] = Sprite.Create(sheet,
                    new Rect(column * frameSize.x, y, frameSize.x, frameSize.y), definition.SheetFramePivot,
                    frameSize.x, 0, SpriteMeshType.FullRect);
                frames[index].name = $"{prefix}_{index:00}";
            }
            return frames;
        }
    }
}
