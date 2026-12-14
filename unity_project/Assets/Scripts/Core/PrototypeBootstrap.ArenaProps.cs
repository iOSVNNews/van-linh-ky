using System.Collections;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    public sealed partial class PrototypeBootstrap
    {
        private readonly VlkBreakableProp[] offlineArenaProps = new VlkBreakableProp[2];
        private VlkBreakableProp offlinePropTarget;

        private void PlaceOfflineArenaProps(RectTransform arena, string province, bool cave)
        {
            for (int i = 0; i < offlineArenaProps.Length; i++) offlineArenaProps[i] = null;
            offlinePropTarget = null;
            if (!offlinePreview || cave || province != "map_3") return;
            AddProp(0, new Vector2(.385f, .455f), "Mạch Lam Tinh", "hoi_linh_dan", new Color32(62, 162, 171, 255));
            AddProp(1, new Vector2(.62f, .405f), "Đá Hổ Phách", "hoi_xuan_dan", new Color32(169, 106, 55, 255));

            void AddProp(int slot, Vector2 at, string title, string item, Color32 color)
            {
                if ((offlineProgress.waterfallPropLootMask & (1 << slot)) != 0 || FindOfflineItem(item) == null) return;
                offlineArenaProps[slot] = VlkBreakableProp.Place(arena, at, slot, title, item, LoadPixelIcon("PixelArt/Items/" + item),
                    color, SelectOfflineProp);
            }
        }

        private void SelectOfflineProp(VlkBreakableProp prop)
        {
            if (offlineBattleOver || offlineActionRunning || prop == null || !prop.Intact) return;
            bool selecting = offlinePropTarget != prop;
            offlinePropTarget?.Aim(false);
            offlinePropTarget = selecting ? prop : null;
            offlinePropTarget?.Aim(true);
            offlineBattleMessage.text = selecting ? prop.Title + " · dùng chiêu tấn công để phá." : "Đã bỏ chọn vật.";
        }

        private void UpdateOfflineArenaProps(Vector2 feet, float now)
        {
            foreach (var prop in offlineArenaProps)
            {
                if (prop == null) continue;
                prop.Touch(feet, now);
                if (prop.CanTake(feet, now)) TakeOfflinePropLoot(prop, true);
            }
        }

        private void TakeOfflinePropLoot(VlkBreakableProp prop, bool showNotice)
        {
            if (!offlinePreview || prop == null || !prop.HasDrop) return;
            int bit = 1 << prop.Slot;
            if ((offlineProgress.waterfallPropLootMask & bit) != 0 || !prop.Take()) return;
            AddOfflineInventory(prop.Item, 1);
            offlineProgress.waterfallPropLootMask |= bit;
            SaveOfflineProgress();
            if (showNotice)
            {
                offlineBattleMessage.text = "Đã nhặt " + (FindOfflineItem(prop.Item)?.name ?? prop.Item) + ".";
                UpdateOfflineSkillPresentation();
            }
        }

        // Return true when the selected prop owns this cast, including a rejected cast.
        private bool TryCastOfflinePropSkill(OfflineSkillData skill)
        {
            if (skill == null || (skill.kind != "atk" && skill.kind != "multi" && skill.kind != "dot" && skill.kind != "stun"))
                return false;
            var prop = offlinePropTarget;
            if (!prop.InSkillRange(offlinePlayerBattlePosition))
            {
                offlineBattleMessage.text = "Ngoài tầm đánh. Tiến lại gần " + prop.Title + ".";
                return true;
            }
            if (Time.time < offlineNextPlayerAttackTime) return true;
            offlineActionRunning = true;
            offlineNextPlayerAttackTime = Time.time + 1.25f;
            offlineSkillReadyAt[skill.id] = Time.time + Mathf.Max(1, skill.cd);
            offlineBattleEnergy--;
            offlinePlayerFighter.GetComponent<PixelCreatureAnimator>()?.Attack();
            UpdateOfflineSkillPresentation();
            StartCoroutine(ResolveOfflinePropHit(prop));
            return true;
        }

        private IEnumerator ResolveOfflinePropHit(VlkBreakableProp prop)
        {
            yield return AnimateOfflineSwordEffect(true, prop.Center);
            if (prop != null && prop.Shatter(Time.time))
                offlineBattleMessage.text = prop.Title + " đã vỡ. Lại gần để nhặt đồ.";
            offlinePropTarget = null;
            offlineActionRunning = false;
        }
    }
}
