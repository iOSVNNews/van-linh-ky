#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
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
    // Run with -batchmode -nographics -executeMethod IOSVN.TuTien.Editor.VlkOfflinePlayModeSmoke.Run
    // Do not pass -quit. Run in an isolated checkout with productName "Vlk Offline QA" and a localhost GameServerConfig.
    [InitializeOnLoad]
    public static class VlkOfflinePlayModeSmoke
    {
        private const string Armed = "vlk.qa.offline.armed";
        private const string Outcome = "vlk.qa.offline.outcome";
        private const string ContentQa = "vlk.qa.offline.content";
        private const string TerrainQa = "vlk.qa.offline.terrain";
        private const string BattleQa = "vlk.qa.offline.downloaded-battle";
        private const string Profile = "tutien.offline.progress.v1";
        private const string Scene = "Assets/Scenes/OnlinePrototype.unity";
        private const BindingFlags Member = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static readonly Stack<IEnumerator> Steps = new Stack<IEnumerator>();
        private static double deadline;
        private static string runtimeException;

        static VlkOfflinePlayModeSmoke()
        {
            EditorApplication.playModeStateChanged += OnMode;
        }

        public static void Run()
        {
            SessionState.SetBool(ContentQa, false);
            SessionState.SetBool(TerrainQa, false);
            SessionState.SetBool(BattleQa, false);
            VerifyIsolation();
            EditorSceneManager.OpenScene(Scene);
            SessionState.SetInt(Outcome, 1);
            SessionState.SetBool(Armed, true);
            EditorApplication.EnterPlaymode();
        }

        public static void RunContentGate()
        {
            SessionState.SetBool(ContentQa, true);
            SessionState.SetBool(TerrainQa, false);
            SessionState.SetBool(BattleQa, false);
            VerifyIsolation();
            EditorSceneManager.OpenScene(Scene);
            var folder = System.IO.Path.Combine(Application.persistentDataPath, "AssetBundles");
            System.IO.Directory.CreateDirectory(folder);
            var partial = System.IO.Path.Combine(folder, "part." +
                "44bdc7312fc06ba0bb57ce31530a2e90bfc598411c0b87f92f7815bc5d3a5758.tmp");
            System.IO.File.WriteAllText(partial, "Khe ");
            SessionState.SetInt(Outcome, 1);
            SessionState.SetBool(Armed, true);
            EditorApplication.EnterPlaymode();
        }

        public static void RunTerrainContent()
        {
            SessionState.SetBool(ContentQa, true);
            SessionState.SetBool(TerrainQa, true);
            SessionState.SetBool(BattleQa, false);
            VerifyIsolation();
            EditorSceneManager.OpenScene(Scene);
            SessionState.SetInt(Outcome, 1);
            SessionState.SetBool(Armed, true);
            EditorApplication.EnterPlaymode();
        }

        public static void RunDownloadedBattleContent()
        {
            SessionState.SetBool(ContentQa, true);
            SessionState.SetBool(TerrainQa, false);
            SessionState.SetBool(BattleQa, true);
            VerifyIsolation();
            EditorSceneManager.OpenScene(Scene);
            SessionState.SetInt(Outcome, 1);
            SessionState.SetBool(Armed, true);
            EditorApplication.EnterPlaymode();
        }

        private static void VerifyIsolation()
        {
            if (SessionState.GetBool(ContentQa, false))
            {
                var qaConfig = Resources.Load<GameServerConfig>("GameServerConfig");
                Require(PlayerSettings.productName.StartsWith("Vlk Content Gate QA ", StringComparison.Ordinal) && qaConfig != null &&
                    qaConfig.apiBaseUrl == "http://127.0.0.1:1/ipa/api" &&
                    qaConfig.assetCdnBaseUrl == "http://127.0.0.1:49751" &&
                    !qaConfig.useBundledContentForEditorQa, "use the isolated QA content host and profile");
                return;
            }
            Require(PlayerSettings.productName == "Vlk Offline QA", "use an isolated QA PlayerPrefs product");
            var config = Resources.Load<GameServerConfig>("GameServerConfig");
            Require(config != null && config.apiBaseUrl == "http://127.0.0.1:1/ipa/api" && string.IsNullOrEmpty(config.assetCdnBaseUrl) && config.useBundledContentForEditorQa,
                "use the expected closed localhost endpoint and no CDN");
        }

        private static void OnMode(PlayModeStateChange next)
        {
            if (!SessionState.GetBool(Armed, false)) return;
            if (next == PlayModeStateChange.EnteredPlayMode)
            {
                Application.logMessageReceived += WatchRuntime;
                Steps.Clear();
                Steps.Push(SessionState.GetBool(BattleQa, false) ? DownloadedBattleScenario() :
                    SessionState.GetBool(TerrainQa, false) ? TerrainContentScenario() :
                    SessionState.GetBool(ContentQa, false) ? ContentGateScenario() : Scenario());
                deadline = EditorApplication.timeSinceStartup + 120;
                EditorApplication.update += Tick;
            }
            else if (next == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.SetBool(Armed, false);
                EditorApplication.Exit(SessionState.GetInt(Outcome, 1));
            }
        }

        private static void WatchRuntime(string condition, string trace, LogType type)
        {
            // Unity's batch Editor search indexing can fail after initial import, independently of the game.
            if (trace.Contains("UnityEditor.Search.SearchInit.IndexationOnStartup", StringComparison.Ordinal)) return;
            if (type == LogType.Exception || type == LogType.Assert) runtimeException ??= condition + "\n" + trace;
        }

        private static void Tick()
        {
            try
            {
                Require(runtimeException == null, runtimeException ?? "unexpected runtime exception");
                Require(EditorApplication.timeSinceStartup < deadline, "whole scenario timeout");
                while (Steps.Count > 0)
                {
                    var current = Steps.Peek();
                    if (!current.MoveNext()) { Steps.Pop(); continue; }
                    if (current.Current is IEnumerator nested) { Steps.Push(nested); continue; }
                    return;
                }
                Debug.Log("VLK_OFFLINE_PLAYMODE_SMOKE_PASS");
                SessionState.SetInt(Outcome, 0);
                Stop();
            }
            catch (Exception ex)
            {
                Debug.LogError("VLK_OFFLINE_PLAYMODE_SMOKE_FAIL: " + ex);
                Stop();
            }
        }

        private static void Stop()
        {
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= WatchRuntime;
            EditorApplication.ExitPlaymode();
        }

        private static IEnumerator TerrainContentScenario()
        {
            VerifyIsolation();
            yield return Until(() => UnityEngine.Object.FindObjectsByType<Button>().Any(button =>
                button.GetComponentsInChildren<Text>().Any(label =>
                    label.text.IndexOf("ngoại tuyến", StringComparison.OrdinalIgnoreCase) >= 0)),
                60, "real terrain pack downloads and permits login");
            foreach (var sample in new[] { ("world_pham", 4608), ("world_tien", 6144) })
            {
                var texture = WorldMapData.LoadPainting(sample.Item1);
                Require(texture != null && texture.name == "TerrainDownloaded_" + sample.Item1 &&
                    texture.width == sample.Item2 && texture.height == 2880, "real game loader decodes CDN terrain");
                UnityEngine.Object.Destroy(texture);
            }
            Debug.Log("VLK_REAL_TERRAIN_PASS: both verified downloaded paintings decoded by game map loader");
        }

        private static IEnumerator ContentGateScenario()
        {
            VerifyIsolation();
            Button FindLabel(string value) => UnityEngine.Object.FindObjectsByType<Button>()
                .FirstOrDefault(button => button.GetComponentsInChildren<Text>().Any(
                    label => label.text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0));

            yield return Until(() => FindLabel("Thử tải lại") != null, 32, "show retry after one pack fails");
            Require(FindLabel("ngoại tuyến") == null, "no play button with only one verified pack");
            Require(FindLabel("Đăng nhập") == null, "no login with only one verified pack");
            var folder = System.IO.Path.Combine(Application.persistentDataPath, "AssetBundles");
            Require(System.IO.File.Exists(System.IO.Path.Combine(folder, "qa-stage-one")), "completed pack retained");
            Require(!System.IO.File.Exists(System.IO.Path.Combine(folder, "qa-stage-two")), "interrupted pack not installed");
            Click(FindLabel("Thử tải lại").gameObject);
            yield return Until(() => FindLabel("ngoại tuyến") != null, 24, "show login after every pack verifies");
            Require(System.IO.File.ReadAllText(System.IO.Path.Combine(folder, "qa-stage-two")) == "Khe Thac Nguoc",
                "resumed bytes were installed exactly");
            Debug.Log("VLK_CONTENT_GATE_PASS: blocked partial install; real Retry opened login after verified resumption");
        }

        private static IEnumerator DownloadedBattleScenario()
        {
            VerifyIsolation();
            Require(Resources.Load<Texture2D>("BattleMaps/VLK-Repaint-Van-Khe-Thac-Nguoc") == null
                && Resources.Load<Texture2D>("BattleMaps/VLK-Repaint-PvP-An-Thien-Dai") == null,
                "hide the embedded BattleMaps directory in this QA checkout");
            Button retry = null;
            yield return Until(() =>
            {
                retry = UnityEngine.Object.FindObjectsByType<Button>()
                    .FirstOrDefault(button => button.GetComponentsInChildren<Text>().Any(label => label.text == "Thử tải lại"));
                return retry != null;
            }, 24, "a manifest missing one required art entry is blocked");
            Require(!UnityEngine.Object.FindObjectsByType<Button>().Any(button => button.GetComponentsInChildren<Text>()
                .Any(label => label.text.IndexOf("ngoại tuyến", StringComparison.OrdinalIgnoreCase) >= 0)),
                "do not enter game with incomplete battle art");
            Click(retry.gameObject);
            yield return null;
            var app = UnityEngine.Object.FindAnyObjectByType<PrototypeBootstrap>();
            yield return Until(() => Read<bool>(app, "startupPatchFinished"), 60, "finish actual startup download");
            Require(Read<bool>(app, "startupPatchSucceeded"), "startup download: " + Read<string>(app, "startupPatchMessage"));
            yield return TerrainContentScenario();

            var manifest = Resources.Load<TextAsset>("VlkBattleArtCatalog");
            Require(manifest != null, "embedded filename-only catalog is present");
            const BindingFlags hiddenStatic = BindingFlags.NonPublic | BindingFlags.Static;
            var type = typeof(PrototypeBootstrap).Assembly.GetType("IOSVN.TuTien.Core.VlkOfflineBattleArt", true);
            var offline = type.GetMethod("Load", hiddenStatic);
            var owner = new GameObject("QA_PortraitFixtures");
            var expected = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            for (int i = 1; i <= 19; i++)
            {
                var hunt = offline.Invoke(null, new object[] { "map_" + i, false, owner }) as Texture2D;
                Require(hunt != null && expected.Add(hunt.name), "province " + i + " uses its own downloadable painting");
            }
            var cave = offline.Invoke(null, new object[] { "map_3", true, owner }) as Texture2D;
            Require(cave != null && cave.name == "VLK-Repaint-Cave-Thach-Tam", "downloaded cave backdrop");
            var versus = typeof(PixelCombatPresentation).GetMethod("PvpGround", hiddenStatic);
            string[] themes = { "highland", "forest", "coast", "stone", "cloud" };
            foreach (var theme in themes)
            {
                var map = new BattleMapInfo { id = "qa_" + theme, visualThemeId = "vlk/pvp/" + theme };
                var art = versus.Invoke(null, new object[] { map, owner }) as Texture2D;
                Require(art != null, "PvP " + theme + " downloadable backdrop");
                if (theme == "highland") Require(art.name == "VLK-Repaint-PvP-An-Thien-Dai", "correct highland PvP art");
            }
            var last = Read<Texture2D>(owner.GetComponent("VlkDownloadedBattleArt"), "painting");
            UnityEngine.Object.Destroy(owner);
            yield return null;
            yield return null;
            Require(last == null, "runtime texture released when its battle view closes");
            Debug.Log("VLK_BATTLE_CATALOG_PASS: incomplete manifest blocked; 19 provinces, cave and 5 PvP themes validated");
            yield return Scenario();
        }

        private static IEnumerator Scenario()
        {
            VerifyIsolation();
            Application.runInBackground = true;
            UnityEngine.Random.InitState(25381);
            var app = UnityEngine.Object.FindAnyObjectByType<PrototypeBootstrap>();
            Require(app != null, "production scene bootstrap");
            PlayerPrefs.DeleteKey("tt_offline_world_x");
            PlayerPrefs.DeleteKey("tt_offline_world_y");
            PlayerPrefs.DeleteKey("tt_offline_world_mapId");
            PlayerPrefs.DeleteKey("tt_world_layout");
            PlayerPrefs.DeleteKey("tutien_offline_character_demo");
            PlayerPrefs.DeleteKey("tutien_offline_look");
            PlayerPrefs.SetString(Profile, "{\"hp\":9999,\"realmIndex\":8,\"currentTownId\":\"lac_duong\",\"monClass\":\"kiem\",\"items\":[]}");
            PlayerPrefs.Save();

            Button entry = null;
            yield return Until(() =>
            {
                entry = UnityEngine.Object.FindObjectsByType<Button>()
                    .FirstOrDefault(button => button.GetComponentsInChildren<Text>().Any(
                        label => label.text.IndexOf("ngo\u1ea1i tuy\u1ebfn", StringComparison.OrdinalIgnoreCase) >= 0));
                return entry != null;
            }, 22, "find the active offline entry button");
            Click(entry.gameObject);
            yield return Until(() => Read<ProvinceWorld>(app, "worldView")?.Player != null, 12, "show real offline world");
            var world = Read<ProvinceWorld>(app, "worldView");
            Require(Read<bool>(app, "offlinePreview"), "offline mode is active");
            Require(world.Data.RegionAt(world.TileOf(world.Player.Pos).x, world.TileOf(world.Player.Pos).y)?.id == "map_3",
                "persisted Vân Châu spawn is respected");
            Debug.Log("VLK_OFFLINE_QA world entered: map_3");

            // Tap the actual roaming monster, not a direct invocation of the battle routine.
            var monster = Call<OfflineMonsterData>(app, "FindOfflineMonster", "ty_ech_doc");
            Require(monster != null, "catalog hunt fixture exists");
            var targetActor = world.Actors.FirstOrDefault(a =>
                a.Data is J info && info["mapId"].Str() == "map_3" && info["monsterId"].Str() == monster.id);
            Require(targetActor != null && targetActor.Kind == "monster", "Vân Châu spawns its own fauna");
            Require(world.Actors.Any(a => a.Data is J info && info["mapId"].Str() == "map_1") &&
                world.Actors.Count(a => a.Data is J info && info["mapId"].Str() == "map_3") <= 6,
                "Thanh Châu and Vân Châu both spawn, bounded by province");
            var targetTile = world.TileOf(targetActor.Pos);
            // Move only the QA player's initial position into view, outside combat range.
            var near = Enumerable.Range(-5, 11).SelectMany(x => Enumerable.Range(-5, 11).Select(y => targetTile + new Vector2Int(x, y)))
                .Where(c => !world.Data.IsBlocked(c.x, c.y) && Vector2.Distance(c, targetActor.Pos) >= 3f &&
                    Vector2.Distance(c, targetActor.Pos) <= 5f)
                .FirstOrDefault(c => world.Data.FindPath(c, targetTile, 500).Count > 0);
            Require(near != default, "open tile near the actual monster");
            targetActor.Roams = false;
            targetActor.Path = null;
            world.Teleport(world.Player, near);
            yield return null;
            Canvas.ForceUpdateCanvases();
            var tap = RectTransformUtility.WorldToScreenPoint(null,
                world.MapRect.TransformPoint(world.TileToLocal(targetActor.Pos) + new Vector2(0f, targetActor.Rect.sizeDelta.y * .5f)));
            TapScreen(tap, world.Viewport.gameObject, true);
            var modal = Read<RectTransform>(app, "modalRoot");
            var challenge = modal.Find("Modal/Card/Challenge") as RectTransform;
            Require(challenge != null, "real map tap opened the challenge card");
            var visible = Time.realtimeSinceStartup + .35f;
            yield return Until(() => Time.realtimeSinceStartup >= visible, 2, "challenge entrance animation finished");
            Canvas.ForceUpdateCanvases();
            TapScreen(RectTransformUtility.WorldToScreenPoint(null, challenge.TransformPoint(challenge.rect.center)), challenge.gameObject, false);
            yield return Until(() => Read<GameObject>(app, "offlineBattleRoot") != null, 12, "approach selected monster and enter its live hunt");
            Require(Read<OfflineMonsterData>(app, "activeOfflineMonster")?.id == monster.id, "battle opponent exactly matches tapped monster");
            Require(Vector2.Distance(world.Player.Pos, near) > 1f, "player walked to the selected foe");
            Debug.Log("VLK_OFFLINE_REAL_MAP_TAP_PASS: Vân Châu map raycast, challenge and approach");

            var arena = Read<GameObject>(app, "offlineBattleRoot");
            Canvas.ForceUpdateCanvases();
            var raw = arena.transform.Find("PixelArena").GetComponent<RawImage>();
            Require(raw.texture != null && raw.texture.name == "VLK-Repaint-Van-Khe-Thac-Nguoc", "new waterfall is the live painting");
            if (SessionState.GetBool(BattleQa, false))
            {
                var owner = raw.GetComponent("VlkDownloadedBattleArt");
                Require(owner != null && Read<Texture2D>(owner, "painting") == raw.texture, "actual offline battle used CDN painting");
                var layer = raw.transform.Find("WaterfallFlow");
                var flow = layer == null ? null : layer.GetComponent("VlkWaterfallFlow");
                Require(flow != null, "animated waterfall still has its own layer");
                var clock = Read<float>(flow, "time");
                yield return Until(() => Read<float>(flow, "time") > clock, 3, "downloaded waterfall actually animates");
                Require(arena.GetComponentsInChildren<RectTransform>(true).Any(r => r.name == "ContactShadow"),
                    "fighter retains its contact shadow");
                Debug.Log("VLK_REMOTE_BATTLE_ENTERED: waterfall combat, animated water and contact shadow without embedded art");
            }
            var prop = arena.transform.Find("Breakable_0");
            Require(prop != null && prop.GetComponent<Graphic>().raycastTarget, "live clickable first prop");
            var dirButtons = new Dictionary<Vector2, GameObject>();
            foreach (var entryDir in new[] {
                (Vector2.right, "\u2192"), (Vector2.left, "\u2190"),
                (Vector2.up, "\u2191"), (Vector2.down, "\u2193") })
                dirButtons.Add(entryDir.Item1, arena.transform.Find("Button_" + entryDir.Item2).gameObject);
            Vector2 Feet() => Read<Vector2>(app, "offlinePlayerBattlePosition");
            var firstFeet = Feet();
            var target = (RectTransform)prop;
            yield return MoveTo(app, target.localPosition, dirButtons);
            Require((Feet() - firstFeet).sqrMagnitude > 25f, "the real pointer-held arrow controls moved the fighter");
            Debug.Log("VLK_OFFLINE_QA walk controls moved the fighter");

            Click(prop.gameObject);
            var skill = Read<List<OfflineSkillData>>(app, "offlineBattleSkills")
                .FirstOrDefault(s => s != null && (s.kind == "atk" || s.kind == "multi" || s.kind == "dot" || s.kind == "stun"));
            Require(skill != null, "loaded equipped damage skill");
            var skillButtons = Read<Dictionary<string, Button>>(app, "offlineSkillCircleButtons");
            Require(skillButtons.TryGetValue(skill.id, out var cast), "installed equipped skill button");
            var beforePills = Call<int>(app, "OfflineInventoryCount", "hoi_linh_dan");
            var beforeEnemyHp = Read<int>(app, "offlineBattleMonsterHp");
            var beforeEnergy = Read<int>(app, "offlineBattleEnergy");
            yield return Until(() => Time.time >= Read<float>(app, "offlineNextPlayerAttackTime"), 8, "initial attack readiness");
            Click(cast.gameObject);
            yield return Until(() => !prop.GetComponent<Graphic>().raycastTarget, 5, "prop shattered on real skill impact");
            Require(Read<int>(app, "offlineBattleEnergy") == beforeEnergy - 1, "one skill cost");
            Require(Read<int>(app, "offlineBattleMonsterHp") == beforeEnemyHp, "the prop intercepted the cast");
            yield return Until(() => Call<int>(app, "OfflineInventoryCount", "hoi_linh_dan") == beforePills + 1, 4, "walk-range pickup");
            var save = JsonUtility.FromJson<QaSave>(PlayerPrefs.GetString(Profile, ""));
            Require((save.waterfallPropLootMask & 1) != 0, "pickup mask saved");
            var holdUntil = Time.time + .65f;
            yield return Until(() => Time.time >= holdUntil, 3, "standing on the pickup");
            Require(Call<int>(app, "OfflineInventoryCount", "hoi_linh_dan") == beforePills + 1, "no repeat pickup");
            Debug.Log("VLK_OFFLINE_QA skill broke prop; one pill awarded and persisted");

            var enemy = Read<RectTransform>(app, "offlineMonsterFighter");
            var attack = arena.transform.Find("AttackSword");
            Require(attack != null, "live basic attack control");
            yield return Until(() => Vector2.Distance(Feet(), enemy.localPosition) <= 240f &&
                Time.time >= Read<float>(app, "offlineNextPlayerAttackTime"), 8, "monster enters attack range");
            Click(attack.gameObject);
            yield return Until(() => Read<int>(app, "offlineBattleMonsterHp") < beforeEnemyHp, 5, "basic attack damages the real monster");
            Click(Read<Button>(app, "offlineAutoButton").gameObject);
            yield return Until(() => Read<bool>(app, "offlineBattleOver") &&
                Read<int>(app, "offlineBattleMonsterHp") == 0 &&
                !Read<bool>(app, "offlineActionRunning"), 28, "normal combat victory");
            save = JsonUtility.FromJson<QaSave>(PlayerPrefs.GetString(Profile, ""));
            Require(save.kills == 1, "victory persisted exactly once");
            Click(Read<Button>(app, "offlineLeaveButton").gameObject);
            yield return Until(() => Read<GameObject>(app, "offlineBattleRoot") == null &&
                Read<ProvinceWorld>(app, "worldView")?.gameObject.activeInHierarchy == true, 10, "return to real offline world");
            Require((JsonUtility.FromJson<QaSave>(PlayerPrefs.GetString(Profile, "")).waterfallPropLootMask & 1) != 0,
                "pickup remains saved after returning");
            Call<object>(app, "StartOfflineBattleWithMonster", monster, "Van Chau QA", "map_3", false);
            var repeatArena = Read<GameObject>(app, "offlineBattleRoot");
            Require(repeatArena != null && repeatArena.transform.Find("Breakable_0") == null &&
                repeatArena.transform.Find("Breakable_1") != null, "collected prop does not respawn on re-entry");
            Debug.Log("VLK_OFFLINE_QA victory, return and persisted prop re-entry passed");

            Click(Read<Button>(app, "offlineLeaveButton").gameObject);
            yield return null;
            Call<object>(app, "StartOfflineBattleWithMonster", monster, "Thanh Châu QA", "map_1", false);
            var thanhArena = Read<GameObject>(app, "offlineBattleRoot");
            var thanhFx = Read<VlkThanhChauFx>(app, "offlineThanhChauFx");
            Require(thanhArena != null && thanhFx != null && thanhFx.isActiveAndEnabled, "live Thanh Châu lacquer effect");
            Canvas.ForceUpdateCanvases();
            var thanhSkill = Read<List<OfflineSkillData>>(app, "offlineBattleSkills")
                .First(s => s != null && (s.kind == "atk" || s.kind == "multi" || s.kind == "dot" || s.kind == "stun"));
            var thanhEnemy = Read<RectTransform>(app, "offlineMonsterFighter");
            var thanhHp = Read<int>(app, "offlineBattleMonsterHp");
            yield return Until(() => Vector2.Distance(Feet(), thanhEnemy.localPosition) < 240f &&
                Time.time >= Read<float>(app, "offlineNextPlayerAttackTime"), 8, "Thanh Châu monster enters range");
            Click(Read<Dictionary<string, Button>>(app, "offlineSkillCircleButtons")[thanhSkill.id].gameObject);
            var pulses = Read<Array>(thanhFx, "pulses");
            Require(pulses.Cast<object>().Any(pulse => Read<bool>(pulse, "Alive")), "actual skill requested an active Thanh Châu pulse");
            Require(thanhFx.GetComponent<CanvasRenderer>() != null, "Thanh Châu effect has a CanvasRenderer");
            yield return Until(() => Read<int>(app, "offlineBattleMonsterHp") < thanhHp &&
                !Read<bool>(app, "offlineActionRunning"), 6, "Thanh Châu skill dealt damage");
            var placeBeforeReturn = Read<ProvinceWorld>(app, "worldView");
            Click(Read<Button>(app, "offlineLeaveButton").gameObject);
            yield return Until(() => !thanhFx && Read<GameObject>(app, "offlineBattleRoot") == null &&
                Read<ProvinceWorld>(app, "worldView") != placeBeforeReturn &&
                Read<ProvinceWorld>(app, "worldView")?.isActiveAndEnabled == true, 10, "Thanh Châu effect retired and world restored");
            Debug.Log("VLK_OFFLINE_QA Thanh Châu skill pulse, damage and return passed");
        }

        private static IEnumerator MoveTo(PrototypeBootstrap app, Vector2 target, Dictionary<Vector2, GameObject> buttons)
        {
            var finish = Time.realtimeSinceStartup + 8f;
            while (Vector2.Distance(Read<Vector2>(app, "offlinePlayerBattlePosition"), target) > 23f)
            {
                Require(Time.realtimeSinceStartup < finish, "move into pickup range with real controls");
                var delta = target - Read<Vector2>(app, "offlinePlayerBattlePosition");
                var axis = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                    ? (delta.x > 0 ? Vector2.right : Vector2.left) : (delta.y > 0 ? Vector2.up : Vector2.down);
                var button = buttons[axis];
                var pointer = Pointer();
                ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerDownHandler);
                var hold = Time.time + Mathf.Min(.1f, Mathf.Max(.025f, delta.magnitude / 700f));
                do { yield return null; } while (Time.time < hold);
                ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerUpHandler);
            }
        }

        private static IEnumerator Until(Func<bool> check, float seconds, string step)
        {
            var until = Time.realtimeSinceStartup + seconds;
            while (!check())
            {
                Require(Time.realtimeSinceStartup < until, step);
                yield return null;
            }
        }

        private static void TapScreen(Vector2 point, GameObject expected, bool map)
        {
            var pointer = Pointer();
            pointer.position = point;
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, hits);
            Require(hits.Count > 0, "screen coordinate hit a GraphicRaycaster");
            var hit = hits[0].gameObject;
            pointer.pointerCurrentRaycast = pointer.pointerPressRaycast = hits[0];
            var receiver = ExecuteEvents.GetEventHandler<IPointerDownHandler>(hit);
            Require(receiver == expected, "expected raycast receiver rather than overlay: " + hit.name);
            ExecuteEvents.Execute(receiver, pointer, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(receiver, pointer, ExecuteEvents.pointerUpHandler);
            if (!map) ExecuteEvents.Execute(receiver, pointer, ExecuteEvents.pointerClickHandler);
        }

        private static PointerEventData Pointer() => new PointerEventData(EventSystem.current)
        {
            pointerId = 77,
            button = PointerEventData.InputButton.Left,
        };

        private static void Click(GameObject target) => ExecuteEvents.Execute(target, Pointer(), ExecuteEvents.pointerClickHandler);

        private static T Read<T>(object obj, string field) => (T)obj.GetType().GetField(field, Member).GetValue(obj);

        private static T Call<T>(object obj, string method, params object[] args)
        {
            var exact = obj.GetType().GetMethods(Member).Single(m => m.Name == method && m.GetParameters().Length == args.Length);
            return (T)exact.Invoke(obj, args);
        }

        private static void Require(bool passes, string step)
        {
            if (!passes) throw new InvalidOperationException(step);
        }

        [Serializable] private sealed class QaSave { public int kills; public int waterfallPropLootMask; }
    }
}
#endif
