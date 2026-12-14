using UnityEngine;

namespace ShadowSwitch3D
{
    /// <summary>Creates the requested prefix of a seeded obstacle layout.</summary>
    internal static class ShadowLevelGenerator
    {
        internal static Vector3[] GenerateObstacles(int seed, Vector3 obstacleSize, Material obstacleMaterial, Material obstacleAccentMaterial, int count)
        {
            var available = ShadowRules.ObstaclePositions(seed);
            var obstaclePositions = new Vector3[Mathf.Clamp(count, 0, available.Length)];
            var root = new GameObject("Procedural Lab Crates");
            for (int i = 0; i < obstaclePositions.Length; i++)
            {
                Vector3 position = available[i];
                obstaclePositions[i] = position;
                var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crate.name = "Lab Equipment";
                crate.transform.SetParent(root.transform, false);
                crate.transform.position = position;
                crate.transform.localScale = obstacleSize;
                crate.GetComponent<Renderer>().sharedMaterial = obstacleMaterial;
                var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
                trim.name = "Energy Stripe";
                trim.transform.SetParent(crate.transform, false);
                trim.transform.localPosition = new Vector3(0, .35f, 0);
                trim.transform.localScale = new Vector3(1.015f, .06f, 1.015f);
                var collider = trim.GetComponent<Collider>();
                collider.enabled = false;
                UnityEngine.Object.Destroy(collider);
                trim.GetComponent<Renderer>().sharedMaterial = obstacleAccentMaterial;
            }
            return obstaclePositions;
        }
    }
}
