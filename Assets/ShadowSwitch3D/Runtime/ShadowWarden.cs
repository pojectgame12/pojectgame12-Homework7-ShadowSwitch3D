using System.Collections.Generic;
using UnityEngine;

namespace ShadowSwitch3D
{
    /// <summary>Owns patrol/chase state and navigation.</summary>
    public sealed class ShadowWarden
    {
        public enum WardenState { Patrol, Chase }
        internal WardenState State => state;
        WardenState state = WardenState.Patrol;
        float nextRepath;
        int waypoint, pathIndex;
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int Cell(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.z));
        bool Blocked(Vector2Int cell, Transform exitGate, Vector3[] obstaclePositions, Vector3 obstacleSize, Vector2 gatePadding, float obstaclePadding)
        {
            if (exitGate != null)
            {
                Vector3 gate = exitGate.position;
                if (Mathf.Abs(cell.x - gate.x) <= gatePadding.x && Mathf.Abs(cell.y - gate.z) <= gatePadding.y) return true;
            }
            foreach (var obstacle in obstaclePositions)
                if (Mathf.Abs(cell.x - obstacle.x) <= obstacleSize.x * .5f + obstaclePadding &&
                    Mathf.Abs(cell.y - obstacle.z) <= obstacleSize.z * .5f + obstaclePadding) return true;
            return false;
        }
        /// <summary>Determines the state from the player's bank and detection radius.</summary>
        public static WardenState SelectState(Vector3 player, Vector3 enemy, RectInt bounds, float detection)
        {
            return player.x > bounds.xMin && Vector3.Distance(player, enemy) < detection ? WardenState.Chase : WardenState.Patrol;
        }

        internal void UpdateEnemy(Transform player, Transform enemy, Transform exitGate, Vector3[] obstaclePositions, Vector3 obstacleSize, Vector3[] patrol, RectInt navigationBounds, float detection, float enemySpeed, float repathInterval, Vector2 gatePadding, float obstaclePadding, float repathDistance, float waypointDistance, float patrolDistance, float rotationThreshold, int blockedGoalOffset)
        {
            bool IsBlocked(Vector2Int cell) => Blocked(cell, exitGate, obstaclePositions, obstacleSize, gatePadding, obstaclePadding);
            Vector3 p = player.position;
            WardenState previous = state;
            state = SelectState(p, enemy.position, navigationBounds, detection);
            bool chase = state == WardenState.Chase;
            Vector3 target;
            if (chase)
            {
                if (previous != state || (Time.time >= nextRepath && (pathIndex >= path.Count || Vector3.Distance(enemy.position, new Vector3(path[pathIndex].x, enemy.position.y, path[pathIndex].y)) < repathDistance)))
                {
                    var goal = Cell(p);
                    // Choose the nearest open neighbouring cell when the player stands at the portal.
                    if (IsBlocked(goal)) goal.x -= blockedGoalOffset;
                    path = ShadowRules.FindPath(Cell(enemy.position), goal, navigationBounds, IsBlocked);
                    pathIndex = 0;
                    nextRepath = Time.time + repathInterval;
                }
                if (pathIndex < path.Count)
                {
                    var cell = path[pathIndex];
                    target = new Vector3(cell.x, enemy.position.y, cell.y);
                    if (Vector3.Distance(enemy.position, target) < waypointDistance) pathIndex++;
                }
                else target = Cell(enemy.position) == Cell(p) ? new Vector3(p.x, enemy.position.y, p.z) : enemy.position;
            }
            else
            {
                if (patrol == null || patrol.Length == 0) return;
                target = patrol[waypoint];
                if (Vector3.Distance(enemy.position, target) < patrolDistance)
                { waypoint = (waypoint + 1) % patrol.Length; target = patrol[waypoint]; }
            }
            Vector3 direction = target - enemy.position;
            if (direction.sqrMagnitude > rotationThreshold) enemy.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            enemy.position = Vector3.MoveTowards(enemy.position, target, enemySpeed * Time.deltaTime);
        }
    }
}
