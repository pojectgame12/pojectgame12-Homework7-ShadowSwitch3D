using System;
using UnityEngine;

namespace ShadowSwitch3D
{
    public enum ShadowDifficulty { Tutorial, Easy, Medium, Hard }

    // Normal mission configuration, shared by the menu and other callers.
    [Serializable]
    public sealed class ShadowMissionSettings
    {
        public ShadowDifficulty difficulty;
        public int crystalCount, obstacleCount;
        public float enemySpeed, detection, aimTolerance;
        public bool enemyEnabled;
        public static ShadowMissionSettings For(ShadowDifficulty level)
        {
            var s = new ShadowMissionSettings { difficulty = level, enemyEnabled = true };
            switch (level)
            {
                case ShadowDifficulty.Tutorial:
                    s.crystalCount = 1; s.obstacleCount = 0; s.enemyEnabled = false; s.aimTolerance = 20f; break;
                case ShadowDifficulty.Easy:
                    s.crystalCount = 2; s.obstacleCount = 2; s.enemySpeed = 2f; s.detection = 4f; s.aimTolerance = 16f; break;
                case ShadowDifficulty.Medium:
                    s.crystalCount = 3; s.obstacleCount = 4; s.enemySpeed = 3f; s.detection = 7f; s.aimTolerance = 12f; break;
                default:
                    s.crystalCount = 3; s.obstacleCount = 6; s.enemySpeed = 3.8f; s.detection = 9f; s.aimTolerance = 8f; break;
            }
            return s;
        }
        public ShadowMissionSettings Copy() => (ShadowMissionSettings)MemberwiseClone();
    }

    // Instance-scoped mission state; publishers do not know their listeners.
    public sealed class ShadowMission
    {
        public int Collected { get; private set; }
        public int Recoveries { get; private set; }
        public bool Won { get; private set; }
        public event Action<int> CrystalCollected;
        public event Action<bool> BridgeChanged;
        public event Action<string> PlayerRecovered;
        public event Action Completed;
        bool bridgeActive;
        internal void Collect() { Collected++; CrystalCollected?.Invoke(Collected); }
        internal void Bridge(bool active)
        {
            if (bridgeActive == active) return;
            bridgeActive = active; BridgeChanged?.Invoke(active);
        }
        internal void Recover(string reason) { Recoveries++; PlayerRecovered?.Invoke(reason); }
        internal void Complete() { if (Won) return; Won = true; Completed?.Invoke(); }
    }
}
