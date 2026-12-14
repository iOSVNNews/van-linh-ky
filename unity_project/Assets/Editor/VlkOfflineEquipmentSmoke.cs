#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;

namespace IOSVN.TuTien.Editor
{
    public static class VlkOfflineEquipmentSmoke
    {
        [MenuItem("iOSVN/QA/Check offline equipment save")]
        public static void Run()
        {
            const BindingFlags instance = BindingFlags.NonPublic | BindingFlags.Instance;
            const BindingFlags statics = BindingFlags.NonPublic | BindingFlags.Static;
            var game = typeof(PrototypeBootstrap);
            var service = game.Assembly.GetType("IOSVN.TuTien.Core.VlkOfflineEquipment",true);
            var save = game.GetNestedType("OfflineProgressSave",BindingFlags.NonPublic);
            var wornField = save.GetField("worn");
            var bagField = save.GetField("items");
            var table = service.GetMethod("Load",statics).Invoke(null,null);
            var current = JsonUtility.FromJson(
                "{\"realmIndex\":0,\"stones\":1234,\"items\":[{\"id\":\"moc_kiem\",\"quantity\":1},{\"id\":\"moc_bua\",\"quantity\":2}]}",
                save);
            if (wornField.GetValue(current) == null)
                wornField.SetValue(current,Activator.CreateInstance(wornField.FieldType));
            var worn = wornField.GetValue(current);
            var inventory = (IList)bagField.GetValue(current);
            Func<string,int> owned = id =>
            {
                foreach (var stack in inventory)
                {
                    var type = stack.GetType();
                    if ((string)type.GetField("id").GetValue(stack) == id)
                        return (int)type.GetField("quantity").GetValue(stack);
                }
                return 0;
            };
            bool Toggle(string id) => (bool)service.GetMethod("Toggle",instance).Invoke(table,new object[] {worn,id,0,owned});
            string Weapon() => (string)service.GetMethod("InSlot",statics).Invoke(null,new object[] {worn,"weapon"});
            void Check(bool ok, string step)
            {
                if (!ok) throw new InvalidOperationException("Offline equipment: " + step);
            }

            Check(Weapon() == null,"legacy save has no phantom gear");
            Check(!Toggle("bo_y"),"unowned cannot equip");
            Check(Toggle("moc_kiem") && Weapon() == "moc_kiem" && owned("moc_kiem") == 1,"equip without consuming");
            Check(Toggle("moc_bua") && Weapon() == "moc_bua" && ((IList)worn).Count == 1,"swap within slot");
            var reopened = JsonUtility.FromJson(JsonUtility.ToJson(current),save);
            worn = wornField.GetValue(reopened);
            inventory = (IList)bagField.GetValue(reopened);
            service.GetMethod("Repair",instance).Invoke(table,new object[] {worn,0,owned});
            Check(Weapon() == "moc_bua" && owned("moc_bua") == 2 && owned("moc_kiem") == 1,"save/reopen counts");
            Check(Toggle("moc_bua") && Weapon() == null && owned("moc_bua") == 2,"unequip without duplicating");
            Debug.Log("VLK_OFFLINE_EQUIPMENT_SMOKE_PASS");
        }
    }
}
#endif
