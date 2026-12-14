#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IOSVN.TuTien.Editor
{
    // Run this only in an isolated checkout with productName "Vlk Creator QA".
    [InitializeOnLoad]
    public static class VlkCreatorPlayModeSmoke
    {
        private const string Armed = "vlk.qa.creator.armed";
        private const string Outcome = "vlk.qa.creator.outcome";
        private const string Progress = "tutien.offline.progress.v1";
        private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static IEnumerator scenario;
        private static double deadline;

        static VlkCreatorPlayModeSmoke() => EditorApplication.playModeStateChanged += ModeChanged;

        public static void Run()
        {
            var cfg = Resources.Load<GameServerConfig>("GameServerConfig");
            Require(PlayerSettings.productName == "Vlk Creator QA" && cfg != null &&
                cfg.apiBaseUrl == "http://127.0.0.1:1/ipa/api" && string.IsNullOrEmpty(cfg.assetCdnBaseUrl) &&
                cfg.useBundledContentForEditorQa, "isolated PlayerPrefs and closed local endpoints only");
            EditorSceneManager.OpenScene("Assets/Scenes/OnlinePrototype.unity");
            SessionState.SetInt(Outcome, 1);
            SessionState.SetBool(Armed, true);
            EditorApplication.EnterPlaymode();
        }

        private static void ModeChanged(PlayModeStateChange state)
        {
            if (!SessionState.GetBool(Armed, false)) return;
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                scenario = Scenario();
                deadline = EditorApplication.timeSinceStartup + 90;
                EditorApplication.update += Tick;
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.SetBool(Armed, false);
                EditorApplication.Exit(SessionState.GetInt(Outcome, 1));
            }
        }

        private static void Tick()
        {
            try
            {
                Require(EditorApplication.timeSinceStartup < deadline, "creator scenario timed out");
                if (scenario.MoveNext()) return;
                Debug.Log("VLK_CREATOR_PLAYMODE_SMOKE_PASS");
                SessionState.SetInt(Outcome, 0);
            }
            catch (Exception ex) { Debug.LogError("VLK_CREATOR_PLAYMODE_SMOKE_FAIL: " + ex); }
            EditorApplication.update -= Tick;
            EditorApplication.ExitPlaymode();
        }

        private static IEnumerator Scenario()
        {
            PlayerPrefs.DeleteKey("tutien_offline_character_demo");
            PlayerPrefs.DeleteKey("tutien_offline_look");
            PlayerPrefs.DeleteKey(Progress);
            PlayerPrefs.Save();
            var app = UnityEngine.Object.FindAnyObjectByType<PrototypeBootstrap>();
            Require(app != null, "real scene bootstrap");
            while (ByText("Chơi ngoại tuyến") == null) yield return null;
            Click(ByText("Chơi ngoại tuyến"));
            while (WorldRig(app) == null || ByName("Disc") == null) yield return null;
            Click(ByName("Disc"));
            while (ByName("DichDungBtn") == null) yield return null;
            Click(ByName("DichDungBtn"));
            while (ByName("Chip_Gương mặt") == null) yield return null;
            Require(ByName("Chip_Trang phục") != null, "wardrobe is independent of the hair category");
            Canvas.ForceUpdateCanvases();

            var categories = Read<RectTransform>(app, "creatorCategoryList");
            var top = new[] { "Phong cách", "Gương mặt", "Tóc", "Trang phục", "Binh khí · Khí tức" };
            float previous = float.NegativeInfinity;
            foreach (var label in top)
            {
                var chip = categories.Find("Chip_" + label) as RectTransform;
                Require(chip != null && chip.rect.width > 92f && chip.rect.height > 48f, "category has its own hit area: " + label);
                var corners = new Vector3[4];
                chip.GetWorldCorners(corners);
                var left = categories.InverseTransformPoint(corners[0]).x;
                var right = categories.InverseTransformPoint(corners[2]).x;
                Require(left >= categories.rect.xMin - .1f && right <= categories.rect.xMax + .1f && left > previous,
                    "category is visible without intersecting neighbours: " + label);
                previous = right;
            }

            var look = Read<LookSpec>(app, "creatorLook");
            var figure = Read<CultivatorFigure2D>(app, "creatorFigure");
            var beforeSkin = Layer(figure, "face").color;
            var beforeHair = Layer(figure, "hairF").color;
            var beforeEyes = Painted(figure, "eyePI_L").color;
            var beforeFace = look.Int("fa");
            Click(ByName("Option" + (beforeFace + 1) % 4));
            Require(look.Int("fa") != beforeFace, "face geometry button changes only the selected part");
            Swatch(app, 0, look.Get("sk") == AvatarComposer.SkinColors[5] ? 0 : 5);
            Require(Layer(figure, "face").color != beforeSkin, "skin tint changes in the rendered rig");
            Click(ByName("Chip_Đôi mắt"));
            Swatch(app, 0, look.Get("ec") == AvatarComposer.EyeColors[3] ? 5 : 3);
            Require(Painted(figure, "eyePI_L").color != beforeEyes, "iris tint changes in the rendered rig");
            var eyes = Read<RectTransform>(app, "creatorControls");
            eyes.GetComponentInChildren<Slider>().value = 17;
            Require(look.Int("ez") == 17, "eye size updates live");
            Click(ByName("Chip_Tóc"));
            Swatch(app, 0, look.Get("hc") == AvatarComposer.HairColors[5] ? 6 : 5);
            Require(Layer(figure, "hairF").color != beforeHair, "hair tint changes in the rendered rig");

            var keep = new[] { "fa", "sk", "ec", "hc", "ey", "ha", "ez" }.Select(k => (k, look.Get(k))).ToArray();
            Click(ByName("Chip_Trang phục"));
            Click(ByName("Chip_Màu áo"));
            var torso = Painted(figure, "torso");
            var oldTorso = torso.color;
            var lacquer = torso.transform.Find("VanLinhLacquer").GetComponent<Graphic>();
            var oldTrim = Read<Color>(lacquer, "trim");
            Swatch(app, 0, look.Get("oc") == AvatarComposer.ClothColors[15] ? 14 : 15);
            Swatch(app, 1, look.Get("tc") == AvatarComposer.ClothColors[9] ? 10 : 9);
            Require(torso.color != oldTorso, "body fabric changes in the painted torso");
            Require(lacquer.isActiveAndEnabled && Read<Color>(lacquer, "trim") != oldTrim,
                "trim is applied to the actual lacquer ornament");
            Click(ByName("Chip_Mũ & quan"));
            Click(ByName("Option1"));
            var hat = Painted(figure, "hat");
            var oldHat = hat.color;
            Swatch(app, 0, 7);
            Require(hat.color != oldHat, "coloured headwear changes in the painted hat sprite");
            var outfit = new[] { "oc", "tc", "hat", "hac" }.Select(k => (k, look.Get(k))).ToArray();
            var oldTorsoSprite = Layer(figure, "torso").sprite;
            Click(ByName("Chip_Kiểu áo"));
            Click(ByName("Option" + (look.Int("to") == 3 ? 2 : 3)));
            Require(Layer(figure, "torso").sprite != oldTorsoSprite, "outfit choice switches the live torso sprite");
            foreach (var field in keep.Concat(outfit)) Require(look.Get(field.k) == field.Item2, "outfit respects " + field.k);
            var serialized = look.ToString();

            Click(ByText("Lưu diện mạo"));
            Require(PlayerPrefs.GetString("tutien_offline_look") == serialized, "offline edit saves exact look");
            Require(FindLiveRigWith(serialized) != null, "profile renders freshly saved look");
            Call(app, "ShowLogin", new object[] { null });  // Return to the regular entry point and re-read the saved model.
            while (ByText("Chơi ngoại tuyến") == null) yield return null;
            Click(ByText("Chơi ngoại tuyến"));
            while (WorldRig(app) == null || Read<LookSpec>(WorldRig(app), "look").Get("oc") != look.Get("oc")) yield return null;
            var reloaded = Read<LookSpec>(WorldRig(app), "look");
            foreach (var field in keep.Concat(outfit)) Require(reloaded.Get(field.k) == field.Item2, "world reload preserves " + field.k);
            Require(reloaded.Int("to") == look.Int("to"), "world reload preserves outfit style");
            Debug.Log("VLK_CREATOR_OFFLINE_EDIT_PASS: painted layers, saved look and reloaded world rig verified");

            // Enter the built-in offline creation preview handler, then use the normal UI buttons.
            // No production login or signup is involved here.
            Call(app, "EnterOfflineCharacterCreationPreview");
            while (ByText("Tiếp: Căn cơ") == null) yield return null;
            Require(ByName("Chip_Trang phục") != null && ByName("Chip_Gương mặt") != null &&
                ByName("Chip_Tóc") != null, "new-character mode shows the same independent categories");
            Click(ByName("PortraitFemale") ?? ByText("Nữ"));
            Read<InputField>(app, "nameInput").text = "Trà Mi QA";
            Click(ByName("Chip_Trang phục"));
            Click(ByName("Option3"));
            Click(ByName("Chip_Màu áo"));
            Swatch(app, 0, 15);
            Click(ByName("Chip_Gương mặt"));
            Swatch(app, 0, 4);
            var chosen = Read<LookSpec>(app, "creatorLook").ToString();
            Click(ByText("Tiếp: Căn cơ"));
            var talents = Read<RectTransform>(app, "creatorTalentArea").GetComponentsInChildren<Button>()
                .Take(3).Select(b => b.name).ToArray();
            Require(talents.Length == 3, "three talents available");
            foreach (var talent in talents) Click(ByName(talent));
            Click(ByText("Bắt đầu tu luyện"));
            while (WorldRig(app) == null || Read<LookSpec>(WorldRig(app), "look").Get("g") != "f") yield return null;
            Require(PlayerPrefs.GetString("tutien_offline_look") == chosen, "new character write stores exact look");
            var newLook = Read<LookSpec>(WorldRig(app), "look");
            Require(newLook.Int("to") == 3 && newLook.Get("oc") == AvatarComposer.ClothColors[15] &&
                newLook.Get("sk") == AvatarComposer.SkinColors[4], "fresh character enters world with selected face and costume");
            Debug.Log("VLK_CREATOR_OFFLINE_NEW_PASS: new female hero preserves skin and costume");
        }

        private static CultivatorFigure2D WorldRig(PrototypeBootstrap app) =>
            Read<ProvinceWorld>(app, "worldView")?.Player?.Rect?.GetComponentInChildren<CultivatorFigure2D>();

        private static CultivatorFigure2D FindLiveRigWith(string text) =>
            UnityEngine.Object.FindObjectsByType<CultivatorFigure2D>().FirstOrDefault(r => Read<LookSpec>(r, "look")?.ToString() == text);

        private static Image Layer(CultivatorFigure2D rig, string id) => rig.transform.Find("Layers/" + id).GetComponent<Image>();
        private static Image Painted(CultivatorFigure2D rig, string id)
        {
            var image = Layer(rig, id);
            Require(image.isActiveAndEnabled && image.sprite != null && image.sprite.rect.width > 2f &&
                image.sprite.rect.height > 2f, "visible painted layer: " + id);
            return image;
        }

        private static void Swatch(PrototypeBootstrap app, int row, int i)
        {
            var controls = Read<RectTransform>(app, "creatorControls");
            var button = controls.GetComponentsInChildren<Button>().FirstOrDefault(b => b.gameObject.activeInHierarchy &&
                b.name == "Swatch" + i && b.transform.parent.parent.name == "Colors" + row);
            Click(button);
        }
        private static Button ByName(string name) => UnityEngine.Object.FindObjectsByType<Button>()
            .FirstOrDefault(b => b.gameObject.activeInHierarchy && b.name == name);
        private static Button ByText(string value) => UnityEngine.Object.FindObjectsByType<Button>()
            .FirstOrDefault(b => b.gameObject.activeInHierarchy && b.GetComponentsInChildren<Text>().Any(t => t.text == value));
        private static void Click(Button button)
        {
            Require(button != null && button.IsInteractable(), "expected active action button");
            Require(ExecuteEvents.Execute(button.gameObject, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left },
                ExecuteEvents.pointerClickHandler), "pointer click dispatched: " + button.name);
        }
        private static T Read<T>(object o, string field) => (T)o.GetType().GetField(field, Fields).GetValue(o);
        private static void Call(object o, string name, params object[] args) => o.GetType().GetMethod(name, Fields).Invoke(o, args);
        private static void Require(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }
    }
}
#endif
