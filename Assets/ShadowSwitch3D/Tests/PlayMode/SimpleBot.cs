using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ShadowSwitch3D.Tests
{
    internal interface IMissionBot
    {
        Key[] Decide(ShadowWorld world);
    }

    // Shared key mapping only. Both policies drive the actual keyboard movement.
    internal static class BotControls
    {
        internal const float Arrival = .28f;
        internal const float BridgeApproachOffset = 3f;
        internal const float FarBankOffset = 1.5f;
        internal const float ExitApproachOffset = 1.9f;
        internal static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        internal static Key[] Move(Vector2 delta)
        {
            var keys = new List<Key>();
            if (delta.x > Arrival) keys.Add(Key.D);
            if (delta.x < -Arrival) keys.Add(Key.A);
            if (delta.y > Arrival) keys.Add(Key.W);
            if (delta.y < -Arrival) keys.Add(Key.S);
            return keys.ToArray();
        }
        internal static Key[] Aim(ShadowWorld world)
        {
            float error = Mathf.DeltaAngle(world.LampAngle, world.TargetAngle);
            return new[] { error > 0f ? Key.E : Key.Q };
        }
        internal static Vector2 Approach(ShadowWorld w) => new Vector2(w.Lamp.position.x - BridgeApproachOffset, w.Bridge.position.z);
        internal static Vector2 Landing(ShadowWorld w) => new Vector2(w.Bridge.position.x + w.Bridge.localScale.x * .5f + FarBankOffset, w.Bridge.position.z);
        internal static Vector2 Exit(ShadowWorld w) => Flat(w.ExitGate.position) - Vector2.right * ExitApproachOffset;
        internal static bool OnFarBank(ShadowWorld w) => w.Player.transform.position.x >= Landing(w).x - Arrival;
    }

    internal sealed class SimpleBot : IMissionBot
    {
        bool crossed;
        int recoveries;
        public Key[] Decide(ShadowWorld w)
        {
            if (recoveries != w.Mission.Recoveries) { recoveries = w.Mission.Recoveries; crossed = false; }
            if (BotControls.OnFarBank(w)) crossed = true;
            Vector2 p = BotControls.Flat(w.Player.transform.position);
            if (!crossed)
            {
                if (!w.Bridge.gameObject.activeSelf)
                    return w.NearLamp() ? BotControls.Aim(w) : BotControls.Move(BotControls.Approach(w) - p);
                if (Mathf.Abs(p.y - w.Bridge.position.z) > BotControls.Arrival)
                    return BotControls.Move(new Vector2(0f, w.Bridge.position.z - p.y));
                return BotControls.Move(BotControls.Landing(w) - p);
            }
            foreach (var crystal in w.Crystals)
                if (crystal.gameObject.activeSelf) return BotControls.Move(BotControls.Flat(crystal.position) - p);
            return BotControls.Move(BotControls.Exit(w) - p);
        }
    }
}
