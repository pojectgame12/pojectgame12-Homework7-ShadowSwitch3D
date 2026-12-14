using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ShadowSwitch3D
{
    /// <summary>Scene wiring and mission coordination; gameplay rules and state live in separate components.</summary>
    public class ShadowWorld : MonoBehaviour
    {
        [SerializeField] CharacterController player;
        [SerializeField] Transform cameraRig, lamp, bridge, enemy;
        [SerializeField] Transform[] crystals;
        [SerializeField] Vector3 spawn = new Vector3(12, 2, 20);
        [SerializeField] float speed = 6, gravity = 20, jump = 7, turnSpeed = 90;
        [SerializeField] float targetAngle = 90, interactRange = 5;
        [SerializeField] Vector3[] patrol;
        [Header("Presentation and rules")]
        [SerializeField] Transform exitGate;
        [SerializeField] Vector3 cameraOffset = new Vector3(0, 11, -15);
        [SerializeField] float cameraLookAhead = 2.5f;
        [SerializeField] float pickupRadius = 1.6f, hitRadius = 1.3f, exitRadius = 2.7f, fallHeight = -2f;
        [SerializeField] float repathInterval = .35f;
        [SerializeField] RectInt navigationBounds = new RectInt(35, 2, 27, 44);
        [SerializeField] bool randomizeCrystals = true, showOpening = true;
        [SerializeField] bool generateObstacles = true;
        [SerializeField] Material obstacleMaterial, obstacleAccentMaterial;
        [SerializeField] Vector3 obstacleSize = new Vector3(2f, 1.6f, 2f);
        [SerializeField] int fixedSeed = 62;
        [SerializeField] bool useRandomSeed = true;
        [Header("Movement and navigation tuning")]
        [SerializeField] float groundedVelocity = -2f;
        [SerializeField] float cameraLookHeight = 1f;
        [SerializeField] Vector2 gatePadding = new Vector2(1f, 2f);
        [SerializeField] float obstaclePadding = .5f, repathDistance = .12f, waypointDistance = .08f, patrolDistance = .3f, rotationThreshold = .01f;
        [SerializeField] int blockedGoalOffset = 2;
        const int MaximumSeed = 1000000;
        readonly ShadowWarden warden = new ShadowWarden();
        readonly ShadowHUD hud = new ShadowHUD();
        readonly ShadowMission mission = new ShadowMission();
        Vector3[] obstaclePositions = new Vector3[0];
        ShadowMissionSettings settings;
        float vertical, angle;
        int seed;
        bool started;

        public ShadowMission Mission => mission;
        public bool Started => started;
        public CharacterController Player => player;
        public Transform Lamp => lamp;
        public Transform Bridge => bridge;
        public Transform Enemy => enemy;
        public Transform ExitGate => exitGate;
        public Transform[] Crystals => (Transform[])crystals.Clone();
        public Vector3[] Obstacles => (Vector3[])obstaclePositions.Clone();
        public Vector3 ObstacleSize => obstacleSize;
        public RectInt NavigationBounds => navigationBounds;
        public float LampAngle => angle;
        public float TargetAngle => targetAngle;
        public float AimTolerance => settings.aimTolerance;
        public float InteractRange => interactRange;
        public float TurnSpeed => turnSpeed;
        public float PickupRadius => pickupRadius;
        public float HitRadius => hitRadius;
        public float ExitRadius => exitRadius;
        public int RequiredCrystals => settings == null ? 0 : settings.crystalCount;
        public int Seed => seed;
        public bool NearLamp() => Vector3.Distance(player.transform.position, lamp.position) < interactRange;

        public void Setup(CharacterController p, Transform cam, Transform l, Transform b, Transform e, Transform[] c, Vector3[] route)
        { player = p; cameraRig = cam; lamp = l; bridge = b; enemy = e; crystals = c; patrol = route; }
        public void ConfigureVisualUpgrade(Transform gate, Material obstacle, Material accent)
        { exitGate = gate; obstacleMaterial = obstacle; obstacleAccentMaterial = accent; }

        void Start()
        {
            angle = lamp.eulerAngles.y;
            bridge.gameObject.SetActive(false);
            if (exitGate == null) { var gate = GameObject.Find("Exit Gate"); if (gate != null) exitGate = gate.transform; }
            if (!showOpening) Choose(ShadowDifficulty.Medium);
        }
        void Choose(ShadowDifficulty level)
        {
            int layoutSeed = level == ShadowDifficulty.Tutorial || !useRandomSeed ? fixedSeed : Random.Range(1, MaximumSeed);
            StartMission(ShadowMissionSettings.For(level), layoutSeed);
        }
        public void StartMission(ShadowMissionSettings configuration, int layoutSeed)
        {
            if (started) return;
            settings = configuration.Copy();
            settings.crystalCount = Mathf.Clamp(settings.crystalCount, 1, crystals.Length);
            settings.obstacleCount = Mathf.Clamp(settings.obstacleCount, 0, ShadowRules.ObstaclePositions(layoutSeed).Length);
            if (!generateObstacles || obstacleMaterial == null) settings.obstacleCount = 0;
            seed = layoutSeed;
            var positions = ShadowRules.CrystalPositions(seed);
            for (int i = 0; i < crystals.Length; i++)
            {
                crystals[i].gameObject.SetActive(i < settings.crystalCount);
                if (randomizeCrystals && i < positions.Length) crystals[i].position = positions[i];
            }
            if (settings.obstacleCount > 0)
                obstaclePositions = ShadowLevelGenerator.GenerateObstacles(seed, obstacleSize, obstacleMaterial, obstacleAccentMaterial, settings.obstacleCount);
            enemy.gameObject.SetActive(settings.enemyEnabled);
            started = true;
            bool aligned = ShadowRules.IsAligned(angle, targetAngle, settings.aimTolerance);
            bridge.gameObject.SetActive(aligned);
            mission.Bridge(aligned);
        }
        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.rKey.wasPressedThisFrame) { Replay(); return; }
            if (!started) { if (k != null && k.enterKey.wasPressedThisFrame) Choose(ShadowDifficulty.Medium); return; }
            if (mission.Won || k == null) return;
            ShadowPlayer.Move(player, k, speed, gravity, jump, groundedVelocity, ref vertical);
            ShadowLamp.Aim(lamp, bridge, k, NearLamp(), turnSpeed, targetAngle, settings.aimTolerance, ref angle);
            mission.Bridge(bridge.gameObject.activeSelf);
            foreach (var c in crystals)
                if (c.gameObject.activeSelf && Vector3.Distance(c.position, player.transform.position) < pickupRadius)
                { c.gameObject.SetActive(false); mission.Collect(); }
            if (player.transform.position.y < fallHeight) ResetPlayer("Fall");
            else if (settings.enemyEnabled && Vector3.Distance(player.transform.position, enemy.position) < hitRadius) ResetPlayer("Warden");
            if (exitGate != null && ShadowRules.CanExit(mission.Collected, RequiredCrystals, player.transform.position, exitGate.position, exitRadius)) mission.Complete();
            if (settings.enemyEnabled && !mission.Won)
                warden.UpdateEnemy(player.transform, enemy, exitGate, obstaclePositions, obstacleSize, patrol, navigationBounds, settings.detection, settings.enemySpeed, repathInterval, gatePadding, obstaclePadding, repathDistance, waypointDistance, patrolDistance, rotationThreshold, blockedGoalOffset);
        }
        void Replay() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        void ResetPlayer(string reason)
        {
            player.enabled = false; player.transform.position = spawn; player.enabled = true;
            vertical = 0; mission.Recover(reason);
        }
        void LateUpdate() => ShadowCamera.Follow(cameraRig, player.transform, cameraOffset, cameraLookAhead, cameraLookHeight);
        void OnGUI() => hud.Draw(started, mission, settings, seed, bridge.gameObject.activeSelf, NearLamp(), warden.State, Choose, Replay);
        void OnDestroy() => hud.Dispose();
    }
}
