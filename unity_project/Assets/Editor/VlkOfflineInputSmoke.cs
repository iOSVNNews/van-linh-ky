#if UNITY_EDITOR
using System;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;

namespace IOSVN.TuTien.Editor
{
    public static class VlkOfflineInputSmoke
    {
        [MenuItem("iOSVN/QA/Check offline battle input")]
        public static void Run()
        {
            var type = typeof(PrototypeBootstrap).Assembly.GetType("IOSVN.TuTien.Core.VlkOfflineBattleInput", true);
            var input = Activator.CreateInstance(type, true);
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            object Invoke(string name, params object[] args) =>
                (type.GetMethod(name, flags) ?? throw new MissingMethodException(name)).Invoke(input, args);
            bool Auto(float now) => (bool)Invoke("CanAutomate", now);
            bool Held() => (bool)type.GetProperty("HasHeld", flags).GetValue(input);
            Vector2 Direction() => (Vector2)type.GetProperty("Direction", flags).GetValue(input);
            void Check(bool passes, string step)
            {
                if (!passes) throw new InvalidOperationException("Offline input: " + step);
            }

            Invoke("Reset");
            Check(!Auto(2f) && Direction() == Vector2.zero, "manual by default");
            Invoke("ToggleAuto");
            Check(Auto(2f), "auto opt-in");
            Invoke("Press", 7, Vector2.left, 3f);
            Invoke("Press", 8, Vector2.up, 3.01f);
            Check(Held() && !Auto(3.5f) && Direction().x < 0f && Direction().y > 0f, "two-finger diagonal");
            Invoke("Release", 7, Vector2.left, 3.52f);
            Check(Held() && Direction() == Vector2.up && !Auto(4f), "other finger remains held");
            Invoke("Release", 8, Vector2.left, 4f);
            Check(Held(), "stale release cannot clear a different direction");
            Invoke("Release", 8, Vector2.up, 4.1f);
            Check(!Held() && !Auto(4.7f) && Auto(5f), "grace window then resume");
            Invoke("Press", 9, Vector2.right, 5.1f);
            Invoke("ClearDirections", 5.2f);
            Check(!Held() && Direction() == Vector2.zero && !Auto(5.6f), "pause clears directions");
            Invoke("Reset");
            Check(!Auto(100f), "new battle starts manual again");
            Debug.Log("VLK_OFFLINE_INPUT_SMOKE_PASS");
        }
    }
}
#endif
