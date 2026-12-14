using NUnit.Framework;

namespace ShadowSwitch3D.Tests
{
    public sealed class ShadowDifficultyTests
    {
        [TestCase(ShadowDifficulty.Tutorial, 1, 0, false)]
        [TestCase(ShadowDifficulty.Easy, 2, 2, true)]
        [TestCase(ShadowDifficulty.Medium, 3, 4, true)]
        [TestCase(ShadowDifficulty.Hard, 3, 6, true)]
        public void ProfilesConfigureDistinctMissions(ShadowDifficulty level, int crystals, int obstacles, bool enemy)
        {
            var settings = ShadowMissionSettings.For(level);
            Assert.That(settings.crystalCount, Is.EqualTo(crystals));
            Assert.That(settings.obstacleCount, Is.EqualTo(obstacles));
            Assert.That(settings.enemyEnabled, Is.EqualTo(enemy));
        }
        [Test]
        public void HardIsMoreDemandingThanMedium()
        {
            var medium = ShadowMissionSettings.For(ShadowDifficulty.Medium);
            var hard = ShadowMissionSettings.For(ShadowDifficulty.Hard);
            Assert.That(hard.enemySpeed, Is.GreaterThan(medium.enemySpeed));
            Assert.That(hard.detection, Is.GreaterThan(medium.detection));
            Assert.That(hard.aimTolerance, Is.LessThan(medium.aimTolerance));
        }
        [Test]
        public void CandidateSettingsDoNotMutateDefaults()
        {
            var original = ShadowMissionSettings.For(ShadowDifficulty.Medium);
            var candidate = original.Copy();
            candidate.obstacleCount = 0;
            Assert.That(original.obstacleCount, Is.EqualTo(4));
            Assert.That(ShadowMissionSettings.For(ShadowDifficulty.Medium).obstacleCount, Is.EqualTo(4));
        }
    }
}
