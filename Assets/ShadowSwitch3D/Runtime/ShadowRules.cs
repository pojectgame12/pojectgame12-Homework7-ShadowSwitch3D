using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShadowSwitch3D
{
    /// <summary>Pure game rules and a four-neighbour search on the traversable right bank.</summary>
    public static class ShadowRules
    {
        public static bool IsAligned(float angle, float target, float tolerance) =>
            Mathf.Abs(Mathf.DeltaAngle(angle, target)) <= tolerance;

        public static bool CanExit(int collected, int total, Vector3 player, Vector3 gate, float radius)
        {
            Vector2 delta = new Vector2(player.x - gate.x, player.z - gate.z);
            return collected >= total && delta.sqrMagnitude <= radius * radius;
        }

        public static List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal,
            RectInt bounds, Func<Vector2Int, bool> blocked)
        {
            var result = new List<Vector2Int>();
            if (!bounds.Contains(start) || !bounds.Contains(goal) || blocked(goal)) return result;
            var parents = new Dictionary<Vector2Int, Vector2Int> { [start] = start };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            Vector2Int[] directions = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                if (current == goal)
                {
                    while (current != start)
                    {
                        result.Add(current);
                        current = parents[current];
                    }
                    result.Reverse();
                    return result;
                }
                foreach (Vector2Int direction in directions)
                {
                    Vector2Int next = current + direction;
                    if (!bounds.Contains(next) || blocked(next) || parents.ContainsKey(next)) continue;
                    parents[next] = current;
                    queue.Enqueue(next);
                }
            }
            return result;
        }

        /// <summary>Seeded obstacle layout. Separate strips preserve the bridge, patrol route and exit access.</summary>
        public static Vector3[] ObstaclePositions(int seed)
        {
            var rng = new System.Random(seed ^ 0x31A2);
            return new[] { new Vector3(40, .8f, rng.Next(6, 15)),
                new Vector3(46, .8f, rng.Next(6, 15)),
                new Vector3(55, .8f, rng.Next(20, 28)),
                new Vector3(41, .8f, rng.Next(36, 43)),
                new Vector3(58, .8f, rng.Next(36, 43)),
                new Vector3(55, .8f, rng.Next(7, 14)) };
        }

        /// <summary>Seeded placement: each crystal occupies a separate safe strip on the far bank.</summary>
        public static Vector3[] CrystalPositions(int seed)
        {
            var rng = new System.Random(seed);
            return new[] { new Vector3(37, 1, rng.Next(19, 29)),
                new Vector3(43, 1, rng.Next(12, 23)), new Vector3(48, 1, rng.Next(24, 32)) };
        }
    }
}
