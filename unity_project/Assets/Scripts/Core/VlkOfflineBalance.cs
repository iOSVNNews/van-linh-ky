using UnityEngine;

namespace IOSVN.TuTien.Core
{
    // Numbers here belong to the local hunt mode only. Server combat is authoritative for online.
    internal static class VlkOfflineBalance
    {
        internal const int BaseStrike = 51;
        internal const int StrikePerRealm = 9;
        internal const int RegularHealthBudget = 7;
        internal const int BossHealthBudget = 13;
        internal const float HealthScale = .42f;
        internal const float ArmorBudget = .20f;
        internal const int MinHealth = 110;
        internal const int LegacyMaxHealth = 18000;
        internal const int LegacyMaxArmor = 180;
        internal const int DefenseDivisor = 12;
        internal const int BaseStones = 300;
        internal const int StonesPerRealm = 45;

        private static int Tier(int realm) => Mathf.Clamp(realm, 0, 65);
        internal static int Strike(int realm) => BaseStrike + StrikePerRealm * Tier(realm);

        internal static int MonsterHealth(int realm, int catalogHp, bool boss)
        {
            var scaled = Mathf.Max(MinHealth, catalogHp * HealthScale) * (boss ? 2f : 1f);
            // Cap by the enemy's tier, not the player's: getting stronger still matters.
            var ceiling = Mathf.Min(LegacyMaxHealth, Strike(realm) * (boss ? BossHealthBudget : RegularHealthBudget));
            return Mathf.Clamp(Mathf.RoundToInt(scaled), MinHealth, ceiling);
        }

        internal static int MonsterArmor(int realm, int defense)
        {
            var ceiling = Mathf.Min(LegacyMaxArmor, Mathf.FloorToInt(Strike(realm) * ArmorBudget));
            return Mathf.Clamp(defense / DefenseDivisor, 0, ceiling);
        }

        internal static int RewardStones(int realm) => BaseStones + StonesPerRealm * Tier(realm);
    }
}
