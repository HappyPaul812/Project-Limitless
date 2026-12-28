using System;
using System.Linq;
using System.Reflection;
using ProjectLimitless.Battle;
using ProjectLimitless.Monster;
using UnityEditor;
using UnityEngine;

namespace ProjectLimitless.Editor
{
    // 신규 Chapter4 자료의 Unity 실제 Import 및 전투 상태 계산만 검증합니다.
    public static class Chapter4IntegrationSmoke
    {
        public static void Run()
        {
            int passed = 0;
            void Check(bool condition, string name)
            {
                if (!condition) throw new InvalidOperationException("CH4 FAIL " + name);
                Debug.Log("CH4 PASS " + name);
                passed++;
            }

            try
            {
                var encounters = Resources.LoadAll<FieldMonsterSpawnDefinition>("Chapter4Encounters");
                Check(encounters.Length == 11, "지정 조우 11");
                Check(encounters.Select(x => x.SpawnId).Distinct().Count() == 11, "조우 ID 고유");
                foreach (var encounter in encounters)
                {
                    Check(encounter.Monster != null && encounter.Monster.FieldSprite != null &&
                        encounter.Monster.ExplicitIdleFrames.All(x => x != null) &&
                        encounter.Monster.ExplicitAttackFrames.Length > 0, "몬스터 원화 " + encounter.SpawnId);
                    Check(BattleBackgroundCatalog.FindChapter4(encounter.SceneName, encounter.SpawnId) != null,
                        "배경 " + encounter.SpawnId);
                }
                Check(encounters.SelectMany(x => new[] { x.Monster, x.FormationCompanion })
                    .Where(x => x != null).Select(x => x.MonsterId).Distinct().Count() == 8, "몬스터 8종");
                Check(Resources.LoadAll<AudioClip>("Audio/FollowupSkillSfx").Length == 23, "후속 효과음 23");
                foreach (string icon in new[] { BattleUiIconCatalog.CurrentDisruption,
                    BattleUiIconCatalog.ManaShortCircuit, BattleUiIconCatalog.ConductiveMark })
                    Check(BattleUiIconCatalog.Load(icon) != null, "상태 아이콘 " + icon);
                foreach (string clip in new[] { "Current_Disruption", "Mana_Short_Circuit" })
                    Check(Resources.LoadAll<Sprite>("BattleStatusEffects/Chapter4/" + clip).Length == 8, "상태 VFX " + clip);
                foreach (string id in new[] { "cyber_rabbit", "current_wildcat", "lightning_spider" })
                    Check(BeastCompanionCatalog.Get(id).Monster != null, "펫 " + id);
                var combatant = new Combatant("qa_ch4", "검수", BattleSide.Enemies, new FormationSlot(FormationRow.Front, 0),
                    100, 10, 10, 0, TargetRangeType.MeleePhysical, false);
                var state = new BattleStatusEffectRuntime();
                state.ApplyOrRefreshShock(combatant);
                Check(state.ApplyElectricStatus(combatant, Chapter4ElectricStatus.CurrentDisruption) &&
                    !state.HasShock(combatant) && state.ModifyOutgoingDamage(combatant, 100) == 70, "상위 교체 교란");
                Check(state.ApplyElectricStatus(combatant, Chapter4ElectricStatus.ManaShortCircuit) &&
                    !state.ApplyElectricStatus(combatant, Chapter4ElectricStatus.CurrentDisruption) &&
                    state.ModifyOutgoingDamage(combatant, 100) == 50, "단락 강등 방지");
                var tick = typeof(BattleStatusEffectRuntime).GetMethod("TickElectricStatus", BindingFlags.Instance | BindingFlags.NonPublic);
                Check((int)tick.Invoke(state, new object[] { combatant }) == 20 && state.GetElectricRemaining(combatant) == 1, "단락 1틱");
                Check((int)tick.Invoke(state, new object[] { combatant }) == 20 && state.GetElectricRemaining(combatant) == 0, "단락 2틱 및 만료");
                Debug.Log("CH4 SMOKE PASS " + passed);
                EditorApplication.Exit(0);
            }
            catch (Exception error)
            {
                Debug.LogError(error);
                EditorApplication.Exit(1);
            }
        }
    }
}
