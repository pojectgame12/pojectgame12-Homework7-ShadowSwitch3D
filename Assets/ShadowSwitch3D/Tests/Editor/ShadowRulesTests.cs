using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace ShadowSwitch3D.Tests
{
    public class ShadowRulesTests
    {
        [TestCase(90, 90, 12, true)]
        [TestCase(102, 90, 12, true)]
        [TestCase(103, 90, 12, false)]
        [TestCase(359, 1, 3, true)]
        public void AlignmentHandlesToleranceAndWrap(float angle, float target, float tolerance, bool expected)
        { Assert.That(ShadowRules.IsAligned(angle, target, tolerance), Is.EqualTo(expected)); }

        [Test]
        public void ExitRequiresAllCrystalsAndProximity()
        {
            Vector3 gate = new Vector3(51, 1.5f, 34);
            Assert.False(ShadowRules.CanExit(2, 3, gate, gate, 2.7f));
            Assert.False(ShadowRules.CanExit(3, 3, new Vector3(49, 1, 31), gate, 2.7f));
            Assert.True(ShadowRules.CanExit(3, 3, new Vector3(49, 1, 34), gate, 2.7f));
        }
        [Test]
        public void PathAvoidsBlockedCellAndReachesGoal()
        {
            var start = new Vector2Int(0, 1); var goal = new Vector2Int(2, 1); var blocked = new Vector2Int(1, 1);
            var path = ShadowRules.FindPath(start, goal, new RectInt(0, 0, 3, 3), p => p == blocked);
            Assert.That(path.Count, Is.EqualTo(4)); Assert.That(path.Last(), Is.EqualTo(goal));
            Assert.That(path, Has.No.Member(blocked));
            Vector2Int previous = start;
            foreach (var cell in path)
            { Assert.That(Mathf.Abs(cell.x - previous.x) + Mathf.Abs(cell.y - previous.y), Is.EqualTo(1)); previous = cell; }
        }
        [Test]
        public void UnreachableGoalReturnsEmptyPath()
        { Assert.That(ShadowRules.FindPath(Vector2Int.zero, new Vector2Int(2, 0), new RectInt(0, 0, 3, 1), p => p.x == 1), Is.Empty); }
        [Test]
        public void SeededCrystalPositionsAreRepeatableAndOnFarBank()
        {
            var a = ShadowRules.CrystalPositions(62); var b = ShadowRules.CrystalPositions(62);
            Assert.That(a, Is.EqualTo(b)); Assert.That(a.Distinct().Count(), Is.EqualTo(3));
            foreach (var p in a) { Assert.That(p.x, Is.InRange(35f, 61f)); Assert.That(p.z, Is.InRange(2f, 45f)); }
        }
        [Test]
        public void ProceduralObstaclesAreRepeatableAndOutsideMainPatrolAndBridge()
        {
            var a = ShadowRules.ObstaclePositions(62);
            Assert.That(a, Is.EqualTo(ShadowRules.ObstaclePositions(62)));
            Assert.That(a.Distinct().Count(), Is.EqualTo(6));
            foreach (var p in a)
            {
                Assert.That(p.x, Is.GreaterThan(36));
                Assert.False(p.x >= 38 && p.x <= 47 && p.z >= 23 && p.z <= 31);
                Assert.That(Vector3.Distance(p, new Vector3(51, .8f, 34)), Is.GreaterThan(4));
            }
        }
    }
}
