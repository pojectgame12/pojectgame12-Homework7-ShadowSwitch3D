using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ShadowSwitch3D
{
    public static class BuildShadowWorld
    {
        static Material Mat(Color c) { var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"); var m = new Material(shader); m.color = c; return m; }
        static GameObject Shape(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color) { var g = GameObject.CreatePrimitive(type); g.name = name; g.transform.position = pos; g.transform.localScale = scale; g.GetComponent<Renderer>().sharedMaterial = Mat(color); return g; }
        [MenuItem("Homework 6/Build Shadow Switch 3D")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var rng = new System.Random(62);
            var data = new TerrainData { heightmapResolution = 129, size = new Vector3(64, 10, 48) }; var h = new float[129, 129]; for (int z = 0; z < 129; z++) for (int x = 0; x < 129; x++) { float wx = x * .5f; h[z, x] = (wx > 25 && wx < 34) ? 0 : 0.4f; }
            data.SetHeights(0, 0, h); // lower the entire terrain, with a deep channel
            var terrain = Terrain.CreateTerrainGameObject(data); terrain.name = "Terrain - Shadow Valley"; terrain.transform.position = new Vector3(0, -4, 0);
            AssetDatabase.CreateAsset(data, AssetDatabase.GenerateUniqueAssetPath("Assets/ShadowSwitch3D/Terrain.asset"));
            var light = new GameObject("Sun").AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.3f; light.transform.rotation = Quaternion.Euler(45, -30, 0);
            var p = Shape("Player", PrimitiveType.Capsule, new Vector3(12, 2, 20), Vector3.one, new Color(.2f, .85f, 1)); Object.DestroyImmediate(p.GetComponent<Collider>()); var cc = p.AddComponent<CharacterController>(); cc.height = 2; cc.radius = .5f;
            var cam = new GameObject("Main Camera"); cam.tag = "MainCamera"; cam.AddComponent<Camera>(); cam.AddComponent<AudioListener>();
            var lamp = Shape("Rotating Lamp", PrimitiveType.Cylinder, new Vector3(21, 1, 20), new Vector3(.7f, 1, .7f), Color.yellow); var beam = new GameObject("Beam"); beam.transform.SetParent(lamp.transform, false); beam.transform.localPosition = Vector3.up; var spot = beam.AddComponent<Light>(); spot.type = LightType.Spot; spot.range = 16; spot.spotAngle = 38; spot.intensity = 10; beam.transform.localRotation = Quaternion.Euler(12, 0, 0);
            Shape("Obelisk", PrimitiveType.Cube, new Vector3(25, 1.5f, 20), new Vector3(.7f, 3, .7f), new Color(.3f, .3f, .5f));
            var bridge = Shape("Shadow Bridge", PrimitiveType.Cube, new Vector3(29.5f, -.25f, 22), new Vector3(10, .5f, 4), new Color(.2f, .7f, .8f));
            var enemy = Shape("Warden", PrimitiveType.Sphere, new Vector3(43, 1, 25), Vector3.one, Color.red); Object.DestroyImmediate(enemy.GetComponent<Collider>());
            var crystals = new Transform[3]; for (int i = 0; i < 3; i++) { var c = Shape("Crystal " + (i + 1), PrimitiveType.Sphere, new Vector3(37 + i * 5, 1, 22 + rng.Next(0, 10)), Vector3.one, Color.cyan); Object.DestroyImmediate(c.GetComponent<Collider>()); crystals[i] = c.transform; }
            Shape("Exit Gate", PrimitiveType.Cube, new Vector3(51, 1.5f, 34), new Vector3(1, 3, 3), Color.green);
            var world = new GameObject("Game Controller").AddComponent<ShadowWorld>(); world.Setup(cc, cam.transform, lamp.transform, bridge.transform, enemy.transform, crystals, new[] { new Vector3(39, 1, 24), new Vector3(46, 1, 24), new Vector3(46, 1, 30), new Vector3(39, 1, 30) });
            // Persist generated materials so scene references survive reopening.
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) { var m = r.sharedMaterial; if (m != null && !AssetDatabase.Contains(m)) AssetDatabase.CreateAsset(m, AssetDatabase.GenerateUniqueAssetPath("Assets/ShadowSwitch3D/Material.mat")); }
            const string path = "Assets/ShadowSwitch3D/ShadowValley.unity"; EditorSceneManager.SaveScene(scene, path); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) }; AssetDatabase.SaveAssets(); Debug.Log("Shadow Valley created. Press Play.");
        }
    }
}
