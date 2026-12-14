using System.Collections.Generic;
using UnityEngine;

namespace IOSVN.TuTien.Core
{
    internal sealed class VlkOfflineBattleInput
    {
        internal const float ManualGraceSeconds = .85f;
        private readonly Dictionary<int, Vector2> held = new Dictionary<int, Vector2>();
        private float manualUntil;
        internal bool Auto { get; private set; }
        internal bool HasHeld => held.Count != 0;

        internal Vector2 Direction
        {
            get
            {
                var vector = Vector2.zero;
                foreach (var direction in held.Values) vector += direction;
                return vector.normalized;
            }
        }

        internal void Press(int pointerId, Vector2 direction, float now)
        {
            held[pointerId] = direction;
            manualUntil = now + ManualGraceSeconds;
        }

        internal void Release(int pointerId, Vector2 direction, float now)
        {
            if (!held.TryGetValue(pointerId, out var current) || current != direction) return;
            held.Remove(pointerId);
            manualUntil = now + ManualGraceSeconds;
        }

        internal void ClearDirections(float now)
        {
            held.Clear();
            manualUntil = now + ManualGraceSeconds;
        }

        internal void Reset()
        {
            held.Clear();
            manualUntil = 0f;
            Auto = false;
        }

        internal void ToggleAuto() => Auto = !Auto;
        internal bool CanAutomate(float now) => Auto && !HasHeld && now >= manualUntil;
    }
}
