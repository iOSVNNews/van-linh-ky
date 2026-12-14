using System;
using System.Collections.Generic;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    public sealed partial class PrototypeBootstrap
    {
        private int offlineSelectedSkillSlot;

        private List<OfflineSkillData> AvailableOfflineSkills()
        {
            var available = VlkOfflineSkillSlots.Available(offlineHuntCatalog?.skills,offlineProgress.monClass,offlineProgress.realmIndex);
            if (available.Count == 0 && offlineProgress.monClass == "kiem")
                available.Add(new OfflineSkillData { id = "kiem_khi_tram", mon = "kiem", name = "Kiếm Khí Trảm", kind = "atk", realm = 0, mp = 14 });
            return available;
        }

        private VlkOfflineSkillPreset CurrentOfflinePreset()
        {
            return offlineProgress.skillPresets?.Find(item => item != null && item.mon == offlineProgress.monClass);
        }

        private void StoreOfflineSkill(int index, string id)
        {
            if (!offlinePreview || offlineBattleRoot != null) return;
            var available = AvailableOfflineSkills();
            var preset = CurrentOfflinePreset();
            bool created = preset == null;
            if (created)
            {
                var old = VlkOfflineSkillSlots.Resolve(available,null);
                preset = new VlkOfflineSkillPreset { mon = offlineProgress.monClass, slots = Array.ConvertAll(old,s=>s?.id) };
            }
            if (!VlkOfflineSkillSlots.Assign(available,preset,index,id)) return;
            if (created)
            {
                offlineProgress.skillPresets ??= new List<VlkOfflineSkillPreset>();
                offlineProgress.skillPresets.Add(preset);
            }
            SaveOfflineProgress();
            OpenOfflineSkills();
        }

        private void RestoreOfflineSkillDefaults()
        {
            if (!offlinePreview || offlineBattleRoot != null) return;
            offlineProgress.skillPresets?.RemoveAll(item => item != null && item.mon == offlineProgress.monClass);
            SaveOfflineProgress();
            OpenOfflineSkills();
        }

        private void OpenOfflineSkills()
        {
            if (!offlinePreview || offlineBattleRoot != null) return;
            var available = AvailableOfflineSkills();
            var preset = CurrentOfflinePreset();
            var equipped = VlkOfflineSkillSlots.Resolve(available,preset);
            offlineSelectedSkillSlot = Mathf.Clamp(offlineSelectedSkillSlot,0,VlkOfflineSkillSlots.Count-1);
            var body = OpenScreen("Công pháp ngoại tuyến",preset == null ? "Đang tự xếp kỹ năng mới mở" : "Đang dùng bộ kỹ năng đã lưu","cong_phap",BackTarget());
            var (left,right) = Split(body,.46f);
            var slots = ScrollColumn(left,6f,6);
            SectionLabel(slots,"Kỹ năng mang vào trận");
            for (int i=0; i<equipped.Length; i++)
            {
                var index = i;
                var skill = equipped[i];
                Row(slots,skill == null ? UiPixelIcon("cong_phap") : BattleSkillIcon(BodySkill(skill)),Gold,
                    $"Ô {i+1} · {skill?.name ?? "Trống"}",i == offlineSelectedSkillSlot ? "Đang chọn ô này" : "Chạm để chọn ô",
                    null,null,i == offlineSelectedSkillSlot,() => { offlineSelectedSkillSlot=index; OpenOfflineSkills(); },76f);
            }
            var selected = offlineSelectedSkillSlot;
            if (equipped[selected] != null)
                Row(slots,null,Muted,$"Để trống ô {selected+1}","Không tự lấp lại",null,null,false,() => StoreOfflineSkill(selected,null),72f);
            if (preset != null)
                Row(slots,null,Muted,"Dùng tự xếp","Chỉ áp dụng cho môn hiện tại",null,null,false,RestoreOfflineSkillDefaults,72f);
            var list = ScrollColumn(right,8f,8);
            SectionLabel(list,$"Chọn kỹ năng cho ô {selected+1}");
            foreach (var skill in available)
            {
                var id = skill.id;
                var slot = Array.FindIndex(equipped,item=>item?.id==id);
                Row(list,BattleSkillIcon(BodySkill(skill)),Gold,skill.name,
                    $"{OfflineRealmName(skill.realm)} · Hồi {Mathf.Max(1, skill.cd)} giây",
                    slot < 0 ? "Gắn" : $"Ô {slot+1}",null,slot == selected,() => StoreOfflineSkill(selected,id),86f);
            }
            if (available.Count == 0) Paragraph(list,"Chưa có kỹ năng dùng được cho môn này.");
        }

        private static J BodySkill(OfflineSkillData skill)
        {
            return new J(new Dictionary<string,object> { ["id"]=skill.id, ["name"]=skill.name, ["kind"]=skill.kind });
        }
    }
}
