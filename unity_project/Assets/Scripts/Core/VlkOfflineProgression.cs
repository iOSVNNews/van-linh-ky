using System;

namespace IOSVN.TuTien.Core
{
    internal static class VlkOfflineProgression
    {
        internal const int AscensionRealm = 11;
        internal const int MaxRealm = 65;
        internal const int BaseThreshold = 300;
        internal const int ThresholdPerRealm = 55;
        internal const int BaseExperience = 120;
        internal const int ExperiencePerRealm = 45;

        internal static int ClampRealm(int realm) => Math.Max(0, Math.Min(MaxRealm, realm));
        internal static bool IsAscended(int realm) => ClampRealm(realm) >= AscensionRealm;
        internal static bool CanEnter(int realm, int required, bool immortal) =>
            ClampRealm(realm) >= Math.Max(0, required) && (!immortal || IsAscended(realm));

        internal static int NextThreshold(int realm) => BaseThreshold + ClampRealm(realm) * ThresholdPerRealm;

        internal static int Gain(ref int realm, ref int experience, int defeatedRealm)
        {
            realm = ClampRealm(realm);
            experience = Math.Max(0, experience);
            if (realm == MaxRealm) return 0; // Keep the old balance without overflowing or rolling it back.
            int gained = BaseExperience + ClampRealm(defeatedRealm) * ExperiencePerRealm;
            long bank = (long)experience + gained;
            while (realm < MaxRealm)
            {
                int threshold = NextThreshold(realm);
                if (bank < threshold) break;
                bank -= threshold;
                realm++;
            }
            experience = (int)Math.Min(int.MaxValue, bank);
            return gained;
        }
    }
}
