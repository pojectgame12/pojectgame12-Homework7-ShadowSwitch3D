using NUnit.Framework;
using UnityEngine;

namespace ShadowSwitch3D.Tests
{
    /// <summary>Regression tests for extracted gameplay services.</summary>
    public sealed class ShadowComponentTests
    {
        [TestCase(true, true, 5f)]
        [TestCase(true, false, -4f)]
        [TestCase(false, true, 1f)]
        public void VerticalMotionUsesGroundAndGravity(bool grounded, bool jumpPressed, float expected)
        {
            Assert.That(ShadowPlayer.VerticalVelocity(3f, grounded, jumpPressed, 20f, 7f, -2f, .1f), Is.EqualTo(expected).Within(.0001f));
        }

        [TestCase(false, 1, 30f)]
        [TestCase(true, 1, 39f)]
        [TestCase(true, -1, 21f)]
        public void LampOnlyTurnsWithinRange(bool nearby, int turn, float expected)
        {
            Assert.That(ShadowLamp.NextAngle(30f, nearby, turn, 90f, .1f), Is.EqualTo(expected).Within(.0001f));
        }

        [TestCase(36f, true)]
        [TestCase(35f, false)]
        [TestCase(50f, false)]
        public void WardenStateDependsOnBankAndRange(float x, bool chase)
        {
            var state = ShadowWarden.SelectState(new Vector3(x, 1, 20), new Vector3(38, 1, 20), new RectInt(35, 2, 27, 44), 7f);
            Assert.That(state, Is.EqualTo(chase ? ShadowWarden.WardenState.Chase : ShadowWarden.WardenState.Patrol));
        }

        [Test]
        public void CameraPreservesConfiguredOffset()
        {
            var player = new GameObject("Test player");
            var camera = new GameObject("Test camera");
            try
            {
                player.transform.position = new Vector3(12, 2, 20);
                var offset = new Vector3(0, 11, -15);
                ShadowCamera.Follow(camera.transform, player.transform, offset, 2.5f, 1f);
                Assert.That(camera.transform.position, Is.EqualTo(player.transform.position + offset));
                var direction = (player.transform.position + Vector3.up + Vector3.right * 2.5f - camera.transform.position).normalized;
                Assert.That(Vector3.Dot(camera.transform.forward, direction), Is.GreaterThan(.999f));
            }
            finally
            {
                Object.DestroyImmediate(camera);
                Object.DestroyImmediate(player);
            }
        }
    }
}
