using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ShadowSwitch3D
{
    /// <summary>Non-destructive, repeatable decoration of the existing ShadowValley scene.</summary>
    public static class CompleteVisualUpgrade
    {
        const string ScenePath = "Assets/ShadowSwitch3D/ShadowValley.unity";
        const string AssetFolder = "Assets/ShadowSwitch3D/VisualUpgrade";
        const string GeneratedName = "HW6 Visuals";
        static Material metal, armor, cyan, softCyan, violet, gold, red, green, dark, glass;

        [MenuItem("Homework 6/Complete 3D Visual Upgrade")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            { Debug.LogWarning("Stop Play mode before applying the visual upgrade."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            string[] required = { "Player", "Rotating Lamp", "Obelisk", "Shadow Bridge", "Warden", "Crystal 1", "Crystal 2", "Crystal 3", "Exit Gate", "Main Camera", "Sun", "Game Controller" };
            foreach (string name in required)
                if (!roots.Any(g => g.name == name)) { Debug.LogError("Visual upgrade stopped: missing scene object " + name); return; }
            var world = Root(roots, "Game Controller").GetComponent<ShadowWorld>();
            var terrain = roots.Select(g => g.GetComponent<Terrain>()).FirstOrDefault(t => t != null);
            if (world == null || terrain == null) { Debug.LogError("Missing ShadowWorld or Terrain; no changes made."); return; }
            string backupDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "ShadowUpgradeBackups");
            Directory.CreateDirectory(backupDir);
            File.Copy(ScenePath, Path.Combine(backupDir, "ShadowValley_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".unity"));
            if (!AssetDatabase.IsValidFolder(AssetFolder)) AssetDatabase.CreateFolder("Assets/ShadowSwitch3D", "VisualUpgrade");
            metal = MaterialAsset("Lab Metal", "24384F", .35f, .65f);
            armor = MaterialAsset("Armor", "435C75", .25f, .7f);
            dark = MaterialAsset("Dark Panels", "111E32", .25f, .5f);
            cyan = MaterialAsset("Cyan Energy", "139FBC", .1f, .7f, "00E5FF", 1.7f);
            softCyan = MaterialAsset("Ambient Cyan", "10394F", .25f, .65f, "00A9D9", .25f);
            violet = MaterialAsset("Violet Energy", "5D38A0", .1f, .7f, "AF68FF", 1.4f);
            gold = MaterialAsset("Gold Energy", "C19026", .1f, .55f, "FFCB46", 1.1f);
            red = MaterialAsset("Warden Energy", "B82A3C", .1f, .65f, "FF3344", 1.7f);
            green = MaterialAsset("Exit Energy", "087650", .1f, .7f, "00FFAA", 1.5f);
            glass = MaterialAsset("Visor", "081523", .3f, .85f);

            var player = Root(roots, "Player").transform;
            var warden = Root(roots, "Warden").transform;
            var lamp = Root(roots, "Rotating Lamp").transform;
            var obelisk = Root(roots, "Obelisk").transform;
            var bridge = Root(roots, "Shadow Bridge").transform;
            var gate = Root(roots, "Exit Gate").transform;
            BuildRobot(player, false);
            BuildRobot(warden, true);
            BuildLamp(lamp);
            BuildObelisk(obelisk);
            BuildBridge(bridge);
            BuildGate(gate);
            for (int i = 1; i <= 3; i++) BuildCrystal(Root(roots, "Crystal " + i).transform);
            BuildEnvironment(scene, terrain);
            SetLighting(Root(roots, "Sun").GetComponent<Light>(), Root(roots, "Main Camera").GetComponent<Camera>(), scene);
            world.ConfigureVisualUpgrade(gate, armor, softCyan);
            EditorUtility.SetDirty(world);
            // Preserve all other build settings and include the current level if missing.
            var scenes = EditorBuildSettings.scenes.ToList();
            int index = scenes.FindIndex(s => s.path == ScenePath);
            if (index < 0) scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            else if (!scenes[index].enabled) scenes[index] = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = scenes.ToArray();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player.gameObject;
            Debug.Log("Shadow Switch 3D visual upgrade completed and scene saved. Press Play. Backup: " + backupDir);
            EditorUtility.DisplayDialog("Shadow Switch 3D", "Visual upgrade complete. The existing level has been saved. Press Play and select START MISSION.", "OK");
        }
        static GameObject Root(GameObject[] roots, string name) => roots.First(g => g.name == name);
        static Color C(string hex)
        { ColorUtility.TryParseHtmlString("#" + hex, out Color color); return color; }
        static Material MaterialAsset(string name, string baseHex, float metallic, float smooth, string emission = null, float intensity = 0)
        {
            string path = AssetFolder + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new InvalidOperationException("URP Lit shader not found.");
                mat = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", C(baseHex));
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smooth);
            if (emission != null)
            { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", C(emission) * intensity); mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
            else { mat.DisableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", Color.black); }
            EditorUtility.SetDirty(mat);
            return mat;
        }
        static Transform Group(Transform root)
        {
            Transform previous = root.Find(GeneratedName);
            if (previous != null) Object.DestroyImmediate(previous.gameObject);
            var group = new GameObject(GeneratedName).transform;
            group.SetParent(root, false);
            return group;
        }
        static Transform Part(Transform parent, string name, PrimitiveType shape, Vector3 position, Vector3 scale, Material mat, Vector3 rotation = default)
        {
            var g = GameObject.CreatePrimitive(shape);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = position;
            g.transform.localRotation = Quaternion.Euler(rotation);
            g.transform.localScale = scale;
            var collider = g.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
            g.GetComponent<Renderer>().sharedMaterial = mat;
            return g.transform;
        }
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static void HideOriginalGraphics(Transform root, params string[] children)
        {
            var renderer = root.GetComponent<Renderer>();
            if (renderer != null) renderer.enabled = false;
            foreach (Transform child in root)
            {
                if (!children.Any(name => child.name.StartsWith(name, StringComparison.Ordinal))) continue;
                foreach (var r in child.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
                foreach (var c in child.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            }
        }
        static void BuildRobot(Transform root, bool hostile)
        {
            HideOriginalGraphics(root, hostile ? "WardenHead" : "Helmet", hostile ? "WardenEyes" : "PlayerVisual");
            Transform group = Group(root);
            Material energy = hostile ? red : cyan;
            Part(group, "Torso", PrimitiveType.Cube, V(0, .04f, 0), V(.65f, .78f, .48f), metal);
            Part(group, "Chest Plate", PrimitiveType.Cube, V(0, .12f, .26f), V(.50f, .44f, .09f), armor);
            Part(group, "Core", PrimitiveType.Cube, V(0, .13f, .32f), V(.22f, .22f, .06f), energy, V(0, 0, 45));
            Part(group, "Back Core", PrimitiveType.Cube, V(0, .13f, -.30f), V(.26f, .26f, .07f), energy, V(0, 0, 45));
            Part(group, "Helmet", PrimitiveType.Sphere, V(0, .68f, 0), V(.73f, .60f, .66f), armor);
            Part(group, "Visor", PrimitiveType.Cube, V(0, .70f, .30f), V(.53f, .20f, .12f), glass);
            Part(group, "Visor Light", PrimitiveType.Cube, V(0, .71f, .37f), V(.43f, .065f, .045f), energy);
            Part(group, "Rear Status", PrimitiveType.Cube, V(0, .70f, -.33f), V(.29f, .065f, .05f), energy);
            foreach (float side in new[] { -1f, 1f })
            {
                Part(group, "Shoulder", PrimitiveType.Sphere, V(side * .40f, .28f, 0), V(.28f, .32f, .30f), armor);
                Part(group, "Arm", PrimitiveType.Cube, V(side * .43f, -.05f, 0), V(.19f, .54f, .23f), metal);
                Part(group, "Arm Stripe", PrimitiveType.Cube, V(side * .43f, -.03f, -.13f), V(.12f, .07f, .035f), energy);
                Part(group, "Leg", PrimitiveType.Cube, V(side * .17f, -.59f, 0), V(.25f, .52f, .28f), metal);
                Part(group, "Boot", PrimitiveType.Cube, V(side * .17f, -.88f, .05f), V(.29f, .17f, .40f), armor);
            }
        }
        static void BuildLamp(Transform root)
        {
            HideOriginalGraphics(root, "LampHead");
            var body = root.GetComponent<Renderer>(); body.enabled = true; body.sharedMaterial = metal;
            Transform group = Group(root);
            Part(group, "Base", PrimitiveType.Cylinder, V(0, -.88f, 0), V(1.8f, .12f, 1.8f), armor);
            Part(group, "Ring", PrimitiveType.Cylinder, V(0, .34f, 0), V(1.12f, .055f, 1.12f), gold);
            Part(group, "Emitter Housing", PrimitiveType.Cube, V(0, .90f, 0), V(1.3f, .52f, .95f), armor);
            Part(group, "Emitter Lens", PrimitiveType.Sphere, V(0, .90f, .57f), V(.75f, .43f, .24f), gold);
            var beam = root.Find("Beam");
            if (beam != null)
            {
                var spot = beam.GetComponent<Light>();
                if (spot != null) { spot.color = C("FFD77B"); spot.intensity = 7; spot.range = 14; spot.spotAngle = 42; }
                beam.localRotation = Quaternion.Euler(12, 0, 0);
            }
            var aim = new GameObject("Aim guide").transform; aim.SetParent(group, false);
            var line = aim.gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false; line.positionCount = 2;
            line.SetPosition(0, V(0, .90f, .70f)); line.SetPosition(1, V(0, .38f, 6.0f));
            line.startWidth = .11f; line.endWidth = .035f; line.numCapVertices = 4;
            line.sharedMaterial = gold; line.shadowCastingMode = ShadowCastingMode.Off;
        }
        static void BuildObelisk(Transform root)
        {
            HideOriginalGraphics(root, "ObeliskCore");
            var body = root.GetComponent<Renderer>(); body.enabled = true; body.sharedMaterial = metal;
            Transform group = Group(root);
            Part(group, "Pedestal", PrimitiveType.Cube, V(0, -.44f, 0), V(1.8f, .12f, 1.8f), armor);
            Part(group, "Energy Band", PrimitiveType.Cube, V(0, .21f, 0), V(1.08f, .035f, 1.08f), violet);
            Part(group, "Energy Band Lower", PrimitiveType.Cube, V(0, -.20f, 0), V(1.08f, .035f, 1.08f), violet);
            Part(group, "Energy Crystal", PrimitiveType.Cube, V(0, .66f, 0), V(.95f, .20f, .95f), violet, V(0, 45, 45));
            Part(group, "Receiver", PrimitiveType.Cube, V(-.54f, .15f, 0), V(.15f, .16f, .58f), violet);
        }
        static void BuildBridge(Transform root)
        {
            HideOriginalGraphics(root, "BridgeEdge");
            var body = root.GetComponent<Renderer>(); body.enabled = true; body.sharedMaterial = dark;
            Transform group = Group(root);
            foreach (float side in new[] { -.46f, .46f })
                Part(group, "Energy Rail", PrimitiveType.Cube, V(0, .56f, side), V(1, .12f, .035f), cyan);
            for (int i = 0; i < 10; i++)
            {
                float x = -.45f + i * .10f;
                Part(group, "Bridge Tile", PrimitiveType.Cube, V(x, .53f, 0), V(.092f, .08f, .85f), softCyan);
                Part(group, "Tile Edge", PrimitiveType.Cube, V(x, .59f, 0), V(.007f, .05f, .82f), cyan);
            }
        }
        static Mesh CrystalMesh()
        {
            string path = AssetFolder + "/Crystal Mesh.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            // Octahedral gem, with independent face vertices for flat normals.
            Vector3[] points = { V(0, 1, 0), V(0, -1, 0), V(.55f, 0, 0), V(0, 0, .55f), V(-.55f, 0, 0), V(0, 0, -.55f) };
            int[] faces = { 0, 3, 2, 0, 4, 3, 0, 5, 4, 0, 2, 5, 1, 2, 3, 1, 3, 4, 1, 4, 5, 1, 5, 2 };
            var vertices = faces.Select(i => points[i]).ToArray();
            mesh = new Mesh { name = "Faceted Crystal" }; mesh.vertices = vertices;
            mesh.triangles = Enumerable.Range(0, vertices.Length).ToArray();
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }
        static void BuildCrystal(Transform root)
        {
            HideOriginalGraphics(root);
            Transform group = Group(root);
            // Keep gameplay position; normalize the visual group against manually edited root scale.
            root.localRotation = Quaternion.identity;
            group.localScale = V(1 / root.localScale.x, 1 / root.localScale.y, 1 / root.localScale.z);
            Transform gem = new GameObject("Faceted Gem").transform;
            gem.SetParent(group, false);
            gem.localScale = V(.65f, .65f, .65f);
            gem.gameObject.AddComponent<MeshFilter>().sharedMesh = CrystalMesh();
            gem.gameObject.AddComponent<MeshRenderer>().sharedMaterial = cyan;
            gem.gameObject.AddComponent<ShadowVisualMotion>().Configure(50, .16f, 2.4f, true);
            Part(group, "Pickup Ring", PrimitiveType.Cylinder, V(0, -.88f, 0), V(1.25f, .035f, 1.25f), softCyan);
        }
        static void BuildGate(Transform root)
        {
            HideOriginalGraphics(root, "GateFrame");
            Transform group = Group(root);
            // Gate is scaled (1,3,3), opening faces the X axis; retain its original gameplay collider.
            Part(group, "Portal Surface", PrimitiveType.Cube, V(0, 0, 0), V(.10f, .90f, .88f), softCyan);
            foreach (float side in new[] { -.50f, .50f })
            {
                Part(group, "Portal Frame", PrimitiveType.Cube, V(0, 0, side), V(1.18f, 1.08f, .12f), metal);
                Part(group, "Portal Light", PrimitiveType.Cube, V(-.62f, 0, side), V(.045f, .94f, .045f), green);
                Part(group, "Portal Light Rear", PrimitiveType.Cube, V(.62f, 0, side), V(.045f, .94f, .045f), green);
            }
            Part(group, "Lintel", PrimitiveType.Cube, V(0, .51f, 0), V(1.18f, .12f, 1.12f), armor);
            Part(group, "Portal Sign", PrimitiveType.Cube, V(-.61f, .51f, 0), V(.05f, .065f, .50f), green);
            for (int i = 0; i < 5; i++)
            {
                var stripe = Part(group, "Energy Scan", PrimitiveType.Cube, V(-.065f, -.30f + i * .15f, 0), V(.035f, .012f, .84f), green);
                stripe.gameObject.AddComponent<ShadowVisualMotion>().Configure(0, .035f, 2f + i * .2f, false);
            }
        }
        static void BuildEnvironment(Scene scene, Terrain terrain)
        {
            string name = "HW6 Lab Environment";
            var old = scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(name).transform;
            Vector3 p = terrain.transform.position;
            Vector3 size = terrain.terrainData.size;
            float x0 = p.x + .7f, x1 = p.x + size.x - .7f;
            float z0 = p.z + .7f, z1 = p.z + size.z - .7f;
            // Keep decorations on the outer perimeter, outside the original playable corridor.
            foreach (float x in new[] { x0, x1 })
            {
                Part(root, "Side Bulkhead", PrimitiveType.Cube, V(x, 1.5f, (z0 + z1) * .5f), V(.55f, 3, z1 - z0), metal);
                Part(root, "Side Energy Strip", PrimitiveType.Cube, V(x, 2.4f, (z0 + z1) * .5f), V(.62f, .10f, z1 - z0), softCyan);
                for (float z = z0 + 4; z < z1; z += 7)
                {
                    Part(root, "Side Pillar", PrimitiveType.Cube, V(x, 1.65f, z), V(.95f, 3.3f, 1.1f), armor);
                    Part(root, "Pillar Status", PrimitiveType.Cube, V(x, 2.15f, z), V(1.01f, .62f, .16f), cyan);
                }
            }
            foreach (float z in new[] { z0, z1 })
            {
                // Do not fill the central channel with a walkable wall; decoration is collider-free.
                foreach (Vector2 range in new[] { new Vector2(x0, 24.5f), new Vector2(34.5f, x1) })
                {
                    float width = range.y - range.x;
                    Part(root, "End Bulkhead", PrimitiveType.Cube, V((range.x + range.y) / 2, 1.5f, z), V(width, 3, .55f), metal);
                    Part(root, "End Energy Strip", PrimitiveType.Cube, V((range.x + range.y) / 2, 2.4f, z), V(width, .10f, .62f), softCyan);
                    for (float x = range.x + 3; x < range.y; x += 6)
                    {
                        Part(root, "Bulkhead Pillar", PrimitiveType.Cube, V(x, 1.65f, z), V(1.1f, 3.3f, .95f), armor);
                        Part(root, "Pillar Status", PrimitiveType.Cube, V(x, 2.15f, z), V(.16f, .62f, 1.01f), cyan);
                    }
                }
            }
            foreach (float x in new[] { 24.35f, 34.65f })
            {
                foreach (float z in new[] { 6f, 14f, 30f, 38f, 44f })
                    Part(root, "Channel Warning", PrimitiveType.Cube, V(x, .06f, z), V(.24f, .12f, 3.0f), gold);
            }
            // A floor panel and small visual markers guide the player to the bridge without changing physics.
            for (int i = 0; i < 5; i++)
            {
                float x = 14f + i * 1.6f;
                Part(root, "Route Marker", PrimitiveType.Cube, V(x, .035f, 20), V(.48f, .055f, .48f), softCyan, V(0, 45, 0));
            }
        }
        static void SetLighting(Light sun, Camera camera, Scene scene)
        {
            sun.color = C("8FAEFF"); sun.intensity = .95f;
            sun.transform.rotation = Quaternion.Euler(50, -30, 0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = C("63778E");
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = C("080F20"); camera.fieldOfView = 50;
            var additional = camera.GetUniversalAdditionalCameraData(); additional.renderPostProcessing = true;
            var old = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "HW6 Post Processing");
            if (old != null) Object.DestroyImmediate(old);
            string path = AssetFolder + "/Lab Volume.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null) { profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, path); }
            if (!profile.TryGet<Bloom>(out var bloom))
            { bloom = profile.Add<Bloom>(true); AssetDatabase.AddObjectToAsset(bloom, profile); }
            bloom.threshold.Override(1f); bloom.intensity.Override(.55f); bloom.scatter.Override(.65f);
            if (!profile.TryGet<Tonemapping>(out var tone))
            { tone = profile.Add<Tonemapping>(true); AssetDatabase.AddObjectToAsset(tone, profile); }
            tone.mode.Override(TonemappingMode.ACES);
            EditorUtility.SetDirty(bloom); EditorUtility.SetDirty(tone); EditorUtility.SetDirty(profile);
            var volume = new GameObject("HW6 Post Processing").AddComponent<Volume>();
            volume.isGlobal = true; volume.priority = 10; volume.sharedProfile = profile;
        }
    }
}
