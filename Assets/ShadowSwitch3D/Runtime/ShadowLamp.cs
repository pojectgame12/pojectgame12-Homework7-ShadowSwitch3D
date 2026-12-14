using UnityEngine;
using UnityEngine.InputSystem;

namespace ShadowSwitch3D
{
    /// <summary>Updates lamp orientation and bridge activation.</summary>
    public static class ShadowLamp
    {
        /// <summary>Only nearby players may change the lamp angle.</summary>
        public static float NextAngle(float angle, bool nearLamp, int turn, float turnSpeed, float deltaTime)
        {
            return nearLamp ? angle + turn * turnSpeed * deltaTime : angle;
        }

        internal static void Aim(Transform lamp, Transform bridge, Keyboard k, bool nearLamp, float turnSpeed, float targetAngle, float aimTolerance, ref float angle)
        {
            if (nearLamp)
            {
                angle = NextAngle(angle, nearLamp, (k.eKey.isPressed ? 1 : 0) - (k.qKey.isPressed ? 1 : 0), turnSpeed, Time.deltaTime);
                lamp.rotation = Quaternion.Euler(0, angle, 0);
            }
            bridge.gameObject.SetActive(ShadowRules.IsAligned(angle, targetAngle, aimTolerance));
        }
    }
}
