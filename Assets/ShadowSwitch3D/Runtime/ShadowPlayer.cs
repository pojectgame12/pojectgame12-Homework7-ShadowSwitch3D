using UnityEngine;
using UnityEngine.InputSystem;

namespace ShadowSwitch3D
{
    /// <summary>Keyboard movement and vertical velocity.</summary>
    public static class ShadowPlayer
    {
        /// <summary>Integrates vertical velocity using the configured gravity and jump impulse.</summary>
        public static float VerticalVelocity(float previous, bool grounded, bool jumpPressed, float gravity, float jump, float groundedVelocity, float deltaTime)
        {
            if (grounded) previous = jumpPressed ? jump : groundedVelocity;
            return previous - gravity * deltaTime;
        }

        internal static void Move(CharacterController player, Keyboard k, float speed, float gravity, float jump, float groundedVelocity, ref float vertical)
        {
            Vector3 move = new Vector3((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0), 0,
                (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0));
            vertical = VerticalVelocity(vertical, player.isGrounded, k.spaceKey.wasPressedThisFrame, gravity, jump, groundedVelocity, Time.deltaTime);
            player.Move((move.normalized * speed + Vector3.up * vertical) * Time.deltaTime);
        }
    }
}
