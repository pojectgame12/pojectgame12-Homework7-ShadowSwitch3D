using UnityEngine;

namespace ShadowSwitch3D
{
    /// <summary>Applies the configured camera follow offset.</summary>
    public static class ShadowCamera
    {
        public static void Follow(Transform cameraRig, Transform player, Vector3 cameraOffset, float cameraLookAhead, float lookHeight)
        {
            cameraRig.position = player.position + cameraOffset;
            cameraRig.LookAt(player.position + Vector3.up * lookHeight + Vector3.right * cameraLookAhead);
        }
    }
}
