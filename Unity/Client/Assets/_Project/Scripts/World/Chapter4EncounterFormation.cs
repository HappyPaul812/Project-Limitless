using ProjectLimitless.Monster;
using UnityEngine;

namespace ProjectLimitless.World
{
    /// <summary>승인 지정 조우의 주 개체와 동반 개체를 일반 필드 스폰과 분리합니다.</summary>
    internal static class Chapter4EncounterFormation
    {
        internal static MonsterDefinition FindPrimary(string id) => Load(id switch
        {
            "ch4_rabbit_lynx" => "ch4_armored_rabbit",
            "ch4_spider_fusion" or "ch4_side_spider_fusion" => "ch4_current_spider",
            "ch4_watcher_soldier" => "ch4_mana_watcher",
            _ => id
        });

        internal static MonsterDefinition FindSecondary(string id) => Load(id switch
        {
            "ch4_rabbit_lynx" => "ch4_current_lynx",
            "ch4_spider_fusion" or "ch4_side_spider_fusion" => "ch4_fusion_guard",
            "ch4_watcher_soldier" => "ch4_clockwork_soldier",
            _ => null
        });

        private static MonsterDefinition Load(string id) => id == null ? null :
            Resources.Load<MonsterDefinition>("MonsterDefinitions/" + id);
    }
}
