using System;
using System.Collections.Generic;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    public sealed partial class PrototypeBootstrap
    {
        private VlkOfflineEquipment offlineGearCatalog;
        private int offlineGearAttack, offlineGearDefense, offlineGearHp;
        private bool offlineGearTab;

        private int OfflineOwned(string id)
        {
            foreach (var stack in offlineProgress.items)
                if (stack != null && stack.id == id) return Mathf.Max(0, stack.quantity);
            return 0;
        }

        private bool IsOfflineWearing(string id)
        {
            foreach (var row in offlineProgress.worn)
                if (row?.id == id) return true;
            return false;
        }

        private int OfflineGearAttack() => Mathf.Min(offlineGearAttack, 8 + 3 * offlineProgress.realmIndex);
        private int OfflineGearDefense() => Mathf.Min(offlineGearDefense, 3 + offlineProgress.realmIndex / 3);
        private int OfflineGearHp() => Mathf.Min(offlineGearHp, 35 + 12 * offlineProgress.realmIndex);

        private void RefreshOfflineGear()
        {
            offlineGearCatalog ??= VlkOfflineEquipment.Load();
            offlineProgress.worn ??= new List<VlkWornItem>();
            if (!offlineGearCatalog.Available)
            {
                offlineGearAttack = offlineGearDefense = offlineGearHp = 0;
                return;
            }
            offlineGearCatalog.Repair(offlineProgress.worn, offlineProgress.realmIndex, OfflineOwned);
            long attack = 0, defense = 0, hp = 0;
            foreach (var row in offlineProgress.worn)
            {
                var item = offlineGearCatalog.Get(row.id);
                attack += Math.Max(0,item.attack);
                defense += Math.Max(0,item.defense);
                hp += Math.Max(0,item.hp);
            }
            offlineGearAttack = (int)Math.Min(attack,int.MaxValue);
            offlineGearDefense = (int)Math.Min(defense,int.MaxValue);
            offlineGearHp = (int)Math.Min(hp,int.MaxValue);
        }

        private static string OfflineSlotName(string slot)
        {
            switch (slot)
            {
                case "weapon": return "Vũ khí";
                case "armor": return "Áo giáp";
                case "acc": return "Phụ kiện";
                case "nhan_tru_do": return "Nhẫn trữ đồ";
                case "vong": return "Vòng";
                case "lo_dinh": return "Lô đỉnh";
                case "phi_kiem": return "Phi kiếm";
                default: return "Trang bị";
            }
        }

        private void ToggleOfflineEquipment(string id)
        {
            if (!offlinePreview || offlineBattleRoot != null || offlineGearCatalog == null) return;
            if (!offlineGearCatalog.Toggle(offlineProgress.worn,id,offlineProgress.realmIndex,OfflineOwned)) return;
            RefreshOfflineGear();
            // Increasing maximum HP never refills it. Taking gear off only clamps it.
            offlineProgress.hp = Mathf.Clamp(offlineProgress.hp, 1, OfflinePlayerMaxHp());
            if (hub["player"].IsObject)
            {
                hub["player"].Set("hp",offlineProgress.hp);
                hub["player"].Set("maxHp",OfflinePlayerMaxHp());
            }
            if (offlinePreviewState?.player != null)
            {
                offlinePreviewState.player.hp = offlineProgress.hp;
                offlinePreviewState.player.maxHp = OfflinePlayerMaxHp();
            }
            SaveOfflineProgress();
            RebuildOfflineInventory(offlineGearTab);
        }

        private void CloseOfflineInventory()
        {
            if (offlineInventoryRoot != null)
            {
                offlineInventoryRoot.SetActive(false);
                Destroy(offlineInventoryRoot);
            }
            offlineInventoryRoot = null;
        }

        private void ShowOfflineInventory()
        {
            if (offlineInventoryRoot != null) { CloseOfflineInventory(); return; }
            RebuildOfflineInventory(false);
        }

        private void RebuildOfflineInventory(bool wearing)
        {
            if (!offlinePreview || offlineBattleRoot != null) return;
            CloseOfflineInventory();
            offlineGearTab = wearing;
            offlineInventoryRoot = PanelObject("OfflineInventoryOverlay",content.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,new Color(0,0,0,.76f));
            var card = PanelObject("InventoryCard",offlineInventoryRoot.transform,new Vector2(.15f,.09f),new Vector2(.85f,.91f),Vector2.zero,Vector2.zero,Panel);
            ChildText(card.transform,"InventoryTitle",26,Gold,TextAnchor.MiddleLeft,new Vector2(.05f,.88f),new Vector2(.77f,.99f)).text = "Hành trang ngoại tuyến";
            Button("Đóng",new Vector2(.81f,.89f),new Vector2(.96f,.97f),Panel,CloseOfflineInventory,card.transform);
            Button("Túi đồ",new Vector2(.05f,.77f),new Vector2(.25f,.87f),wearing ? Panel : Gold,() => RebuildOfflineInventory(false),card.transform);
            Button("Đang mặc",new Vector2(.27f,.77f),new Vector2(.49f,.87f),wearing ? Gold : Panel,() => RebuildOfflineInventory(true),card.transform);
            ChildText(card.transform,"EquipmentStats",17,Cream,TextAnchor.MiddleRight,new Vector2(.51f,.77f),new Vector2(.96f,.87f)).text =
                $"+{OfflineGearAttack()} công · +{OfflineGearDefense()} thủ · +{OfflineGearHp()} khí huyết";
            var panel = Anchored("ScrollableInventory",card.transform,new Vector2(.035f,.035f),new Vector2(.965f,.75f),Vector2.zero,Vector2.zero);
            var list = ScrollColumn(panel,8f,8);
            if (wearing)
            {
                if (offlineGearCatalog == null || !offlineGearCatalog.Available)
                { Paragraph(list,"Chưa đọc được danh mục trang bị. Đồ đã lưu vẫn được giữ."); return; }
                foreach (var slot in VlkOfflineEquipment.Slots)
                {
                    var id = VlkOfflineEquipment.InSlot(offlineProgress.worn,slot);
                    if (id == null)
                    {
                        Row(list,null,Muted,OfflineSlotName(slot),"Chưa trang bị",height:84f);
                        continue;
                    }
                    var item = FindOfflineItem(id);
                    Row(list,LoadPixelIcon("PixelArt/Items/"+id),Gold,item?.name ?? id,OfflineSlotName(slot),"Tháo",null,true,
                        () => ToggleOfflineEquipment(id),84f);
                }
                return;
            }

            foreach (var stack in offlineProgress.items)
            {
                if (stack == null || stack.quantity <= 0) continue;
                var id = stack.id;
                var item = FindOfflineItem(id);
                var gear = offlineGearCatalog?.Get(id);
                bool worn = IsOfflineWearing(id);
                bool usable = gear != null && (worn || gear.realmMin <= offlineProgress.realmIndex);
                var detail = gear == null ? item?.desc ?? "Vật phẩm" : OfflineSlotName(gear.slot) + (usable ? "" : " · Cần " + OfflineRealmName(gear.realmMin));
                var action = usable ? (worn ? "Tháo" : "Trang bị") : null;
                Row(list,LoadPixelIcon("PixelArt/Items/"+id),worn ? Gold : Cream,item?.name ?? id,detail,
                    "× "+stack.quantity,action,worn,usable ? (Action)(() => ToggleOfflineEquipment(id)) : null,84f);
            }
            if (OfflineInventoryCount() == 0) Paragraph(list,"Túi đồ đang trống.");
        }
    }
}
