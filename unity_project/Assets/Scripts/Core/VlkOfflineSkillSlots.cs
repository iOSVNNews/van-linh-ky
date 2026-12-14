using System;
using System.Collections.Generic;

namespace IOSVN.TuTien.Core
{
    [Serializable]
    internal sealed class VlkOfflineSkillPreset
    {
        public string mon;
        public string[] slots;
    }

    internal static class VlkOfflineSkillSlots
    {
        internal const int Count = 5;

        internal static List<OfflineSkillData> Available(OfflineSkillData[] catalog, string mon, int realm)
        {
            var items = new List<OfflineSkillData>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in catalog ?? Array.Empty<OfflineSkillData>())
                if (item != null && !string.IsNullOrEmpty(item.id) && item.mon == mon &&
                    item.realm >= 0 && item.realm <= realm && item.kind != "escape" && item.kind != "mana" && ids.Add(item.id))
                    items.Add(item);
            items.Sort((a,b) => a.realm.CompareTo(b.realm));
            return items;
        }

        internal static OfflineSkillData[] Resolve(List<OfflineSkillData> available, VlkOfflineSkillPreset preset)
        {
            var result = new OfflineSkillData[Count];
            if (preset == null)
            {
                var first = Math.Max(0,available.Count-Count);
                for (int i=first; i<available.Count; i++) result[i-first]=available[i];
                return result;
            }
            var used = new HashSet<string>(StringComparer.Ordinal);
            var slots = preset.slots ?? Array.Empty<string>();
            for (int i=0; i<Count && i<slots.Length; i++)
                if (!string.IsNullOrEmpty(slots[i]) && used.Add(slots[i]))
                    result[i] = available.Find(item=>item.id==slots[i]);
            return result;
        }

        internal static bool Assign(List<OfflineSkillData> available, VlkOfflineSkillPreset preset, int index, string id)
        {
            if (preset == null || index<0 || index>=Count || (!string.IsNullOrEmpty(id) && !available.Exists(item=>item.id==id)))
                return false;
            // Normalize legacy or malformed arrays before editing. Explicit empty slots stay empty.
            var current = Resolve(available,preset);
            var ids = new string[Count];
            for (int i=0; i<Count; i++)
                if (i != index && current[i]?.id != id) ids[i] = current[i]?.id;
            ids[index] = string.IsNullOrEmpty(id) ? null : id;
            preset.slots = ids;
            return true;
        }
    }
}
