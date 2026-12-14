using System;
using System.Collections.Generic;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    [Serializable]
    internal sealed class VlkWornItem
    {
        public string slot;
        public string id;
    }

    [Serializable]
    internal sealed class VlkOfflineGearItem
    {
        public string id;
        public string slot;
        public int realmMin, attack, defense, hp;
    }

    internal sealed class VlkOfflineEquipment
    {
        [Serializable] private sealed class Catalog { public VlkOfflineGearItem[] items; }
        internal static readonly string[] Slots = { "weapon", "armor", "acc", "nhan_tru_do", "vong", "lo_dinh", "phi_kiem" };
        private readonly Dictionary<string,VlkOfflineGearItem> catalog = new Dictionary<string,VlkOfflineGearItem>(StringComparer.Ordinal);

        internal bool Available => catalog.Count > 0;

        internal static VlkOfflineEquipment Load()
        {
            var result = new VlkOfflineEquipment();
            var source = Resources.Load<TextAsset>("OfflineEquipment");
            if (source == null) return result;
            Catalog data;
            try { data = JsonUtility.FromJson<Catalog>(source.text); }
            catch (ArgumentException) { return result; }
            foreach (var item in data?.items ?? Array.Empty<VlkOfflineGearItem>())
                if (item != null && !string.IsNullOrEmpty(item.id) && Array.IndexOf(Slots,item.slot) >= 0)
                    result.catalog[item.id] = item;
            return result;
        }

        internal VlkOfflineGearItem Get(string id)
        {
            return id != null && catalog.TryGetValue(id,out var item) ? item : null;
        }

        internal bool Valid(VlkOfflineGearItem item, int realm, Func<string,int> owned)
        {
            return item != null && realm >= item.realmMin && owned(item.id) > 0;
        }

        internal static string InSlot(List<VlkWornItem> worn, string slot)
        {
            foreach (var row in worn)
                if (row?.slot == slot) return row.id;
            return null;
        }

        internal bool Toggle(List<VlkWornItem> worn, string id, int realm, Func<string,int> owned)
        {
            var item = Get(id);
            if (item == null) return false;
            var previous = InSlot(worn,item.slot);
            if (previous != id && !Valid(item,realm,owned)) return false;
            worn.RemoveAll(row => row?.slot == item.slot);
            if (previous != id) worn.Add(new VlkWornItem { slot = item.slot, id = id });
            return true;
        }

        internal void Repair(List<VlkWornItem> worn, int realm, Func<string,int> owned)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            worn.RemoveAll(row =>
            {
                var item = Get(row?.id);
                return !Valid(item,realm,owned) || row.slot != item.slot || !seen.Add(row.slot);
            });
        }
    }
}
