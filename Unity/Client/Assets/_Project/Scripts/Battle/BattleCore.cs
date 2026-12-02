using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ProjectLimitless.Battle
{
    /// <summary>전열과 후열을 구분합니다. 각 행은 왼쪽·가운데·오른쪽의 세 슬롯을 가집니다.</summary>
    public enum FormationRow { Front, Rear }

    /// <summary>기본 공격과 향후 스킬이 사용하는 공통 사거리 종류입니다.</summary>
    public enum TargetRangeType { MeleePhysical, RangedPhysical, Magic }

    /// <summary>전투 참가자가 아군인지 적인지 구분합니다.</summary>
    public enum BattleSide { Allies, Enemies }

    /// <summary>2×3 진형 안의 한 위치를 나타냅니다. Column은 왼쪽부터 0, 1, 2입니다.</summary>
    public readonly struct FormationSlot : IEquatable<FormationSlot>
    {
        public FormationSlot(FormationRow row, int column)
        {
            if (column < 0 || column > 2) throw new ArgumentOutOfRangeException(nameof(column));
            Row = row;
            Column = column;
        }

        public FormationRow Row { get; }
        public int Column { get; }
        public bool Equals(FormationSlot other) => Row == other.Row && Column == other.Column;
        public override bool Equals(object obj) => obj is FormationSlot other && Equals(other);
        public override int GetHashCode() => ((int)Row * 397) ^ Column;
        public override string ToString() => $"{Row}-{Column}";
    }

    /// <summary>
    /// 플레이어, 동료, 몬스터를 같은 턴 규칙으로 다루는 런타임 전투 데이터입니다.
    /// MonoBehaviour와 분리되어 향후 NPC나 여러 몬스터도 같은 구조를 재사용할 수 있습니다.
    /// </summary>
    public sealed class Combatant
    {
        public Combatant(string id, string displayName, BattleSide side, FormationSlot slot, int maxHp, int attack, int agility, int actionPriority, TargetRangeType basicRange, bool playerControlled, bool boss = false, int defense = 0, int healingPower = 0, int maxMp = 0, int mpRecoveryPerAction = 0)
        {
            Id = id;
            DisplayName = displayName;
            Side = side;
            Slot = slot;
            MaxHp = Math.Max(1, maxHp);
            CurrentHp = MaxHp;
            Attack = Math.Max(1, attack);
            Agility = agility;
            ActionPriority = actionPriority;
            BasicRange = basicRange;
            IsPlayerControlled = playerControlled;
            IsBoss = boss;
            Defense = Math.Max(0, defense);
            HealingPower = Math.Max(0, healingPower);
            MaxMp = Math.Max(0, maxMp);
            CurrentMp = MaxMp;
            MpRecoveryPerAction = Math.Max(0, mpRecoveryPerAction);
        }

        public string Id { get; }
        public string DisplayName { get; }
        public BattleSide Side { get; }
        public FormationSlot Slot { get; }
        public int MaxHp { get; }
        public int CurrentHp { get; private set; }
        // 피해 후 HP 경계를 즉시 관측할 콘텐츠가 구독합니다. 피해/방어/턴 계산에는 관여하지 않습니다.
        public event Action HpChanged;
        public int Attack { get; }
        public int Agility { get; }
        public int ActionPriority { get; }
        public TargetRangeType BasicRange { get; }
        public bool IsPlayerControlled { get; }
        public bool IsBoss { get; }
        public int Defense { get; }
        public int HealingPower { get; }
        public int MaxMp { get; }
        public int CurrentMp { get; private set; }
        public int MpRecoveryPerAction { get; }
        public bool UsesMp => MaxMp > 0;
        public bool IsDefending { get; private set; }
        public Combatant ForcedTarget { get; private set; }
        public int ForcedTargetActionsRemaining { get; private set; }
        public bool IsAlive => CurrentHp > 0;

        /// <summary>
        /// 생성자의 최대치 초기화 뒤 전투 밖에 보존된 HP/MP를 적용합니다. Battle Runtime의 상태이상은
        /// 새로 만들어진 다른 객체에 남아 있지 않으며, 현재 자원만 유효 범위로 제한해 이어받습니다.
        /// </summary>
        public void RestoreCurrentResources(int currentHp, int currentMp)
        {
            CurrentHp = Math.Max(1, Math.Min(MaxHp, currentHp));
            CurrentMp = Math.Max(0, Math.Min(MaxMp, currentMp));
        }

        /// <summary>방어는 선택한 시점부터 이 참가자의 다음 행동 차례가 시작될 때까지 유지됩니다.</summary>
        public void Defend() => IsDefending = true;

        /// <summary>자신의 새 행동 차례가 시작되면 이전 차례에 사용한 방어를 종료합니다.</summary>
        public void BeginTurn() => IsDefending = false;

        /// <summary>
        /// 피해를 적용합니다. 기본값에서는 방어 중 피해를 절반으로 줄입니다. 가이아 웰처럼 더 강한
        /// 전용 보호 효과가 이미 최종 피해를 계산한 경우에만 applyDefending=false로 기존 방어 단계를
        /// 건너뜁니다. 이 선택값을 두어 두 방어 효과가 실수로 중첩되는 것을 계산 경계에서 막습니다.
        /// </summary>
        public int TakeDamage(int rawDamage, bool applyDefending = true)
        {
            int damage = Math.Max(1, rawDamage);
            if (applyDefending && IsDefending) damage = Math.Max(1, (int)Math.Ceiling(damage * .5f));
            CurrentHp = Math.Max(0, CurrentHp - damage);
            HpChanged?.Invoke();
            return damage;
        }

        /// <summary>
        /// 살아 있는 참가자의 HP를 회복하고 실제로 증가한 양을 돌려줍니다.
        /// 최대 HP보다 커지지 않도록 Math.Min으로 상한을 막으며, HP 0인 참가자는 부활 대상이 아니므로
        /// 0을 반환합니다. 피해·방어 계산은 TakeDamage에 그대로 남겨 회복 규칙과 서로 섞이지 않습니다.
        /// </summary>
        internal bool Revive(float ratio)
        {
            if (IsAlive || ratio <= 0) return false;
            CurrentHp = Math.Max(1, (int)Math.Ceiling(MaxHp * (double)ratio));
            IsDefending = false;
            ApplyTaunt(null, 0);
            HpChanged?.Invoke();
            return true;
        }

        public int RecoverHp(int requestedAmount)
        {
            if (!IsAlive || requestedAmount <= 0) return 0;
            int previousHp = CurrentHp;
            CurrentHp = Math.Min(MaxHp, CurrentHp + requestedAmount);
            return CurrentHp - previousHp;
        }

        /// <summary>공용 소비 아이템이 실제로 회복한 MP만 확인하도록 최대치에서 제한합니다.</summary>
        public int RecoverMp(int requestedAmount)
        {
            if (!IsAlive || !UsesMp || requestedAmount <= 0) return 0;
            int previousMp = CurrentMp;
            CurrentMp = Math.Min(MaxMp, CurrentMp + requestedAmount);
            return CurrentMp - previousMp;
        }

        /// <summary>단일 적대 행동을 지정 대상에게 강제하는 도발 상태를 기록합니다.</summary>
        public void ApplyTaunt(Combatant forcedTarget, int affectedActions = 2)
        {
            ForcedTarget = forcedTarget;
            ForcedTargetActionsRemaining = Math.Max(0, affectedActions);
        }

        /// <summary>도발에 걸린 참가자가 행동을 마칠 때 남은 행동 횟수를 줄입니다.</summary>
        public void CompleteAction()
        {
            // MP는 초당 회복하지 않고 이 참가자가 정상적으로 행동을 끝낸 경계에서만 회복합니다.
            if (UsesMp) CurrentMp = Math.Min(MaxMp, CurrentMp + MpRecoveryPerAction);
            if (ForcedTargetActionsRemaining <= 0) return;
            ForcedTargetActionsRemaining--;
            if (ForcedTargetActionsRemaining == 0) ForcedTarget = null;
        }

        public bool CanSpendMp(int amount) => amount <= 0 || (UsesMp && CurrentMp >= amount);
        public bool SpendMp(int amount)
        {
            if (!CanSpendMp(amount)) return false;
            CurrentMp -= Math.Max(0, amount);
            return true;
        }
    }

    /// <summary>
    /// 전투 상태 Dictionary와 Set이 표시 이름, 참가자 ID, MonsterDefinition이 아니라 실제 참가자 객체를
    /// 기준으로 구분하게 합니다. 같은 독침벌 정의를 공유해도 A와 B는 서로 다른 전투 참가자이므로
    /// 감전·독·화상·독침 대기시간을 각각 따로 가져야 합니다.
    /// </summary>
    public sealed class CombatantReferenceComparer : IEqualityComparer<Combatant>
    {
        public static readonly CombatantReferenceComparer Instance = new CombatantReferenceComparer();
        private CombatantReferenceComparer() { }

        public bool Equals(Combatant left, Combatant right) => ReferenceEquals(left, right);
        public int GetHashCode(Combatant combatant) => combatant == null ? 0 : RuntimeHelpers.GetHashCode(combatant);
    }

    /// <summary>한 진영의 전열 3칸과 후열 3칸을 관리합니다.</summary>
    public sealed class Formation
    {
        private readonly Dictionary<FormationSlot, Combatant> slots = new Dictionary<FormationSlot, Combatant>();
        public Formation(BattleSide side) => Side = side;
        public BattleSide Side { get; }
        public IEnumerable<Combatant> Members => slots.Values;
        public IEnumerable<Combatant> LivingMembers => slots.Values.Where(item => item.IsAlive);
        public bool IsDefeated => !LivingMembers.Any();

        public void Place(Combatant combatant)
        {
            if (combatant == null) throw new ArgumentNullException(nameof(combatant));
            if (combatant.Side != Side) throw new InvalidOperationException("다른 진영의 전투 참가자를 배치할 수 없습니다.");
            if (slots.ContainsKey(combatant.Slot)) throw new InvalidOperationException($"이미 사용 중인 진형 슬롯입니다: {combatant.Slot}");
            slots.Add(combatant.Slot, combatant);
        }

        public Combatant Get(FormationRow row, int column)
        {
            slots.TryGetValue(new FormationSlot(row, column), out Combatant combatant);
            return combatant;
        }

        public bool Contains(Combatant combatant) => combatant != null && slots.Values.Contains(combatant);
    }

    /// <summary>도발과 근거리·원거리·마법 규칙을 한 곳에서 판정합니다.</summary>
    public static class TargetResolver
    {
        public static IReadOnlyList<Combatant> ResolveHostileTargets(Combatant actor, Formation opponents, TargetRangeType range, bool areaAttack = false)
        {
            if (actor == null || opponents == null || !actor.IsAlive) return Array.Empty<Combatant>();

            // 광역이 아닌 행동은 도발 대상을 가장 먼저 확인하며 일반 사거리보다 우선합니다.
            if (!areaAttack && actor.ForcedTargetActionsRemaining > 0 && actor.ForcedTarget != null && actor.ForcedTarget.IsAlive && opponents.Contains(actor.ForcedTarget))
                return new[] { actor.ForcedTarget };

            List<Combatant> front = Enumerable.Range(0, 3).Select(column => opponents.Get(FormationRow.Front, column)).Where(item => item != null && item.IsAlive).ToList();
            List<Combatant> rear = Enumerable.Range(0, 3).Select(column => opponents.Get(FormationRow.Rear, column)).Where(item => item != null && item.IsAlive).ToList();

            if (range == TargetRangeType.Magic) return front.Concat(rear).ToArray();
            if (range == TargetRangeType.RangedPhysical) return rear.Count > 0 ? rear : front;

            List<Combatant> melee = new List<Combatant>(front);
            for (int column = 0; column < 3; column++)
            {
                Combatant rearTarget = opponents.Get(FormationRow.Rear, column);
                Combatant protector = opponents.Get(FormationRow.Front, column);
                if (rearTarget != null && rearTarget.IsAlive && (protector == null || !protector.IsAlive)) melee.Add(rearTarget);
            }
            return melee;
        }
    }

    /// <summary>민첩과 행동 우선도로 한 라운드의 순서를 만들고 UI 타임라인에 남은 순서를 제공합니다.</summary>
    public sealed class TurnOrderQueue
    {
        private readonly List<Combatant> order = new List<Combatant>();
        private readonly Dictionary<Combatant, int> tieBreaks = new Dictionary<Combatant, int>(CombatantReferenceComparer.Instance);
        private readonly Random random = new Random();
        private int nextIndex;
        public IReadOnlyList<Combatant> Upcoming => order.Skip(nextIndex).Where(item => item.IsAlive).ToArray();
        public bool HasAgilityTie { get; private set; }
        public int GetTieBreak(Combatant combatant) => combatant != null && tieBreaks.TryGetValue(combatant, out int value) ? value : 0;

        public void InitializeBattle(IEnumerable<Combatant> combatants)
        {
            Combatant[] instances = combatants.Where(item => item != null).ToArray();
            HasAgilityTie = instances.GroupBy(item => item.Agility).Any(group => group.Count() > 1);
            tieBreaks.Clear();
            HashSet<int> used = new HashSet<int>();
            foreach (Combatant combatant in instances)
            {
                int value;
                do value = random.Next(1, int.MaxValue); while (!used.Add(value));
                tieBreaks.Add(combatant, value);
            }
        }

        public void Build(IEnumerable<Combatant> combatants)
        {
            order.Clear();
            order.AddRange(combatants.Where(item => item.IsAlive)
                .OrderByDescending(item => item.ActionPriority)
                .ThenByDescending(item => item.Agility)
                .ThenByDescending(GetTieBreak)
                .ThenBy(item => item.Id, StringComparer.Ordinal));
            nextIndex = 0;
        }

        public Combatant TakeNext(IEnumerable<Combatant> allCombatants)
        {
            while (true)
            {
                while (nextIndex < order.Count)
                {
                    Combatant candidate = order[nextIndex++];
                    if (candidate.IsAlive) return candidate;
                }
                Build(allCombatants);
                if (order.Count == 0) return null;
            }
        }
    }
}
