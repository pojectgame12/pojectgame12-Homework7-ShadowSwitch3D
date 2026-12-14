using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ShadowSwitch3D.Tests
{
    /// <summary>Follows a stable target, takes clear shortcuts and plans around crates when necessary.</summary>
    internal sealed class AdvancedBot : IMissionBot
    {
        const float ObstacleClearance = .65f;
        const float DestinationChange = .5f;
        const float RetrySeconds = .6f;
        const float DangerLookAhead = 1.6f;
        const float DangerMargin = .35f;
        const float NearEnemyDistance = 3.2f;
        const float DodgeSeconds = .28f;
        const float MinimumProgress = .15f;
        const float StuckSeconds = .8f;
        List<Vector2Int> path;
        int index, observedRecoveries;
        float nextPlan, dodgeUntil, lastProgressAt;
        Vector2 lastTarget, dodge, lastProgressPosition;
        bool crossed;

        static Vector2Int Cell(Vector2 p) => new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));

        static bool Blocked(ShadowWorld w, Vector3[] obstacles, Vector2 p)
        {
            foreach (var obstacle in obstacles)
                if (Mathf.Abs(p.x - obstacle.x) <= w.ObstacleSize.x * .5f + ObstacleClearance &&
                    Mathf.Abs(p.y - obstacle.z) <= w.ObstacleSize.z * .5f + ObstacleClearance) return true;
            return false;
        }

        // Slab intersection: check the entire segment, including corners, against expanded crates.
        static bool Slab(float origin, float delta, float min, float max, ref float enter, ref float leave)
        {
            if (Mathf.Approximately(delta, 0f)) return origin >= min && origin <= max;
            float a = (min - origin) / delta, b = (max - origin) / delta;
            enter = Mathf.Max(enter, Mathf.Min(a, b));
            leave = Mathf.Min(leave, Mathf.Max(a, b));
            return enter <= leave;
        }

        static bool Clear(ShadowWorld w, Vector3[] obstacles, Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            foreach (var obstacle in obstacles)
            {
                float x = w.ObstacleSize.x * .5f + ObstacleClearance;
                float z = w.ObstacleSize.z * .5f + ObstacleClearance;
                float enter = 0f, leave = 1f;
                if (Slab(from.x, delta.x, obstacle.x - x, obstacle.x + x, ref enter, ref leave) &&
                    Slab(from.y, delta.y, obstacle.z - z, obstacle.z + z, ref enter, ref leave)) return false;
            }
            return true;
        }

        static Vector2 Target(ShadowWorld w)
        {
            // Stable authored order prevents target switching while chased.
            foreach (var crystal in w.Crystals)
                if (crystal.gameObject.activeSelf) return BotControls.Flat(crystal.position);
            return BotControls.Exit(w);
        }

        void ResetRoute()
        {
            path = null;
            index = 0;
            dodgeUntil = 0f;
            lastProgressAt = Time.time;
        }

        Vector2 Waypoint(ShadowWorld w, Vector3[] obstacles, Vector2 p, Vector2 target)
        {
            if (Vector2.Distance(target, lastTarget) > DestinationChange)
            {
                ResetRoute();
                lastTarget = target;
            }
            if (Clear(w, obstacles, p, target)) { path = null; return target; }

            if (Vector2.Distance(p, lastProgressPosition) >= MinimumProgress)
            {
                lastProgressPosition = p;
                lastProgressAt = Time.time;
            }
            bool stuck = Time.time - lastProgressAt > StuckSeconds;
            if (path == null || (stuck && Time.time >= nextPlan))
            {
                Vector2Int start = Cell(p), goal = Cell(target);
                path = ShadowRules.FindPath(start, goal, w.NavigationBounds, c => Blocked(w, obstacles, c));
                index = 0;
                nextPlan = Time.time + RetrySeconds;
                lastProgressAt = Time.time;
            }
            while (index < path.Count && Vector2.Distance(p, path[index]) <= BotControls.Arrival) index++;
            // Skip unnecessary intermediate grid cells, without cutting through crates.
            for (int i = path.Count - 1; i > index; i--)
                if (Clear(w, obstacles, p, path[i])) { index = i; break; }
            return index < path.Count ? (Vector2)path[index] : target;
        }

        static Vector2 KeyDirection(Vector2 delta)
        {
            float x = Mathf.Abs(delta.x) > BotControls.Arrival ? Mathf.Sign(delta.x) : 0f;
            float z = Mathf.Abs(delta.y) > BotControls.Arrival ? Mathf.Sign(delta.y) : 0f;
            return new Vector2(x, z).normalized;
        }

        static float ClosestDistance(Vector2 p, Vector2 end, Vector2 enemy)
        {
            Vector2 d = end - p;
            float t = d.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(enemy - p, d) / d.sqrMagnitude) : 0f;
            return Vector2.Distance(p + d * t, enemy);
        }

        Vector2 Steer(ShadowWorld w, Vector3[] obstacles, Vector2 p, Vector2 waypoint)
        {
            Vector2 desired = waypoint - p;
            if (!w.Enemy.gameObject.activeSelf) return desired;
            Vector2 enemy = BotControls.Flat(w.Enemy.position);
            if (Vector2.Distance(p, enemy) > NearEnemyDistance) { dodgeUntil = 0f; return desired; }
            Vector2 direct = KeyDirection(desired);
            if (direct == Vector2.zero) return desired;
            // Do not detour simply because the enemy is nearby: keep moving if the next stretch is safe.
            float danger = w.HitRadius + DangerMargin;
            if (Time.time < dodgeUntil && Clear(w, obstacles, p, p + dodge * DangerLookAhead))
                return dodge;
            if (ClosestDistance(p, p + direct * DangerLookAhead, enemy) >= danger) return desired;

            Vector2 best = direct;
            float bestScore = float.NegativeInfinity;
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    if (x == 0 && z == 0) continue;
                    Vector2 direction = new Vector2(x, z).normalized;
                    Vector2 end = p + direction * DangerLookAhead;
                    if (end.x < w.NavigationBounds.xMin || end.x >= w.NavigationBounds.xMax ||
                        end.y < w.NavigationBounds.yMin || end.y >= w.NavigationBounds.yMax ||
                        !Clear(w, obstacles, p, end)) continue;
                    float score = ClosestDistance(p, end, enemy) + Vector2.Dot(direct, direction);
                    if (score > bestScore) { bestScore = score; best = direction; }
                }
            dodge = best;
            dodgeUntil = Time.time + DodgeSeconds;
            return best;
        }

        public Key[] Decide(ShadowWorld w)
        {
            Vector2 p = BotControls.Flat(w.Player.transform.position);
            if (observedRecoveries != w.Mission.Recoveries)
            {
                observedRecoveries = w.Mission.Recoveries;
                crossed = false;
                ResetRoute();
            }
            if (BotControls.OnFarBank(w)) crossed = true;
            if (!crossed)
            {
                if (!w.Bridge.gameObject.activeSelf)
                    return w.NearLamp() ? BotControls.Aim(w) : BotControls.Move(BotControls.Approach(w) - p);
                if (Mathf.Abs(p.y - w.Bridge.position.z) > BotControls.Arrival)
                    return BotControls.Move(new Vector2(0f, w.Bridge.position.z - p.y));
                return BotControls.Move(BotControls.Landing(w) - p);
            }
            Vector3[] obstacles = w.Obstacles;
            Vector2 target = Target(w);
            Vector2 waypoint = Waypoint(w, obstacles, p, target);
            return BotControls.Move(Steer(w, obstacles, p, waypoint));
        }
    }
}
