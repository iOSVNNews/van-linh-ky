using System;
using System.Collections.Generic;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    public sealed partial class PrototypeBootstrap
    {
        private VlkOfflineCraft.Recipe offlineSelectedRecipe;
        private string offlineCraftNotice;

        private long OfflineCraftOwned(string id)
        {
            long total = 0;
            foreach (var stack in offlineProgress.items)
                if (stack?.id == id && stack.quantity > 0) total += stack.quantity;
            return total;
        }

        private string OfflineCraftName(string id) => FindOfflineItem(id)?.name ?? id;

        private bool OfflineCraftCatalogReady(VlkOfflineCraft.Recipe recipe)
        {
            if (FindOfflineItem(recipe.Output) == null) return false;
            foreach (var mat in recipe.Materials)
                if (FindOfflineItem(mat.Id)?.kind != "mat") return false;
            return true;
        }

        private void CraftOfflineItem(VlkOfflineCraft.Recipe recipe)
        {
            if (!offlinePreview || offlineBattleRoot != null || offlineActionRunning) return;
            if (!OfflineCraftCatalogReady(recipe)) { Toast("Thiếu dữ liệu công thức trong bản cài.",true); return; }
            if (!VlkOfflineCraft.TryPlan(recipe,offlineProgress.realmIndex,offlineProgress.stones,OfflineCraftOwned,out var amounts,out var why))
            {
                Toast(why,true);
                return;
            }

            // Build the whole replacement before changing the active save. No intermediate deductions.
            var updated = new List<OfflineInventoryStack>(offlineProgress.items.Count+1);
            foreach (var stack in offlineProgress.items)
                if (stack?.id == null || !amounts.ContainsKey(stack.id)) updated.Add(stack);
            foreach (var entry in amounts)
                if (entry.Value > 0) updated.Add(new OfflineInventoryStack { id=entry.Key, quantity=entry.Value });
            offlineProgress.items = updated;
            offlineProgress.stones -= recipe.Stones;
            SaveOfflineProgress();
            if (hub["player"].IsObject) hub["player"].Set("stones",offlineProgress.stones);
            if (offlinePreviewState?.player != null) offlinePreviewState.player.stones = offlineProgress.stones;
            offlineCraftNotice = $"Đã chế tạo {recipe.Quantity} {OfflineCraftName(recipe.Output)}.";
            OpenOfflineCraft();
        }

        private void OpenOfflineCraft()
        {
            if (!offlinePreview || offlineBattleRoot != null) return;
            var body = OpenScreen("Luyện chế ngoại tuyến",$"{offlineProgress.stones:N0} linh thạch","dan_duoc",BackTarget());
            var (left,right) = Split(body,.50f);
            var list = ScrollColumn(left,8f,8);
            SectionLabel(list,"Công thức đầu game");
            foreach (var recipe in VlkOfflineCraft.Recipes)
            {
                var selected = recipe;
                var locked = VlkOfflineCraft.Check(recipe,offlineProgress.realmIndex,offlineProgress.stones,OfflineCraftOwned);
                Row(list,LoadPixelIcon("PixelArt/Items/"+recipe.Output),locked == null ? Gold : Muted,
                    OfflineCraftName(recipe.Output),$"Nhận {recipe.Quantity} · {recipe.Stones} LT",null,locked,offlineSelectedRecipe == recipe,
                    () => { offlineSelectedRecipe=selected; offlineCraftNotice=null; OpenOfflineCraft(); },86f);
            }
            var details = ScrollColumn(right,8f,8);
            if (offlineSelectedRecipe == null) { Paragraph(details,"Chọn một công thức để xem chi phí."); return; }
            var current = offlineSelectedRecipe;
            SectionLabel(details,OfflineCraftName(current.Output));
            if (!string.IsNullOrEmpty(offlineCraftNotice)) Paragraph(details,offlineCraftNotice,20,Gold);
            foreach (var mat in current.Materials)
                StatLine(details,OfflineCraftName(mat.Id),$"{OfflineCraftOwned(mat.Id)} / {mat.Count}");
            StatLine(details,"Linh thạch",$"{offlineProgress.stones:N0} / {current.Stones:N0}");
            StatLine(details,"Cảnh giới",OfflineRealmName(current.Realm));
            StatLine(details,"Thành phẩm",$"{current.Quantity} × {OfflineCraftName(current.Output)}");
            var reason = OfflineCraftCatalogReady(current)
                ? VlkOfflineCraft.Check(current,offlineProgress.realmIndex,offlineProgress.stones,OfflineCraftOwned)
                : "Thiếu dữ liệu công thức trong bản cài.";
            if (reason != null) Paragraph(details,reason);
            Row(details,UiPixelIcon("dan_duoc"),Gold,"Chế tạo","Đủ nguyên liệu là thành công",null,null,false,
                reason == null ? (Action)(() => CraftOfflineItem(current)) : null,82f,reason != null);
        }
    }
}
