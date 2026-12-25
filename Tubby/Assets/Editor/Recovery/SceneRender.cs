#if UNITY_EDITOR
// Not in the shipped game. Batchmode helper (adapted from LethalApeRedux_2.1.13_UnityProject):
// opens each scene, applies Bakery's baked lighting the way ftLightmapsStorage does at runtime, logs renderers whose
// material shader is missing or still an AssetRipper placeholder, and renders a few views to Docs/Reports/Visuals/Renders/<scene>_<view>.png.
// cam.Render() from an editor script ignores reflection probes (metals come out black or dark), so for each view the
// cubemap of the probe holding the camera is set as the environment reflection while rendering; the scene is not saved.
// Unity.exe -batchmode -projectPath Tubby -executeMethod SceneRender.Run -quit -logFile <log>
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneRender
{
    static readonly string[] Scenes =
    {
        "Assets/TUBBY_PROJECT/Scenes/Loading.unity",
        "Assets/TUBBY_PROJECT/Scenes/Main Scene.unity",
        "Assets/TUBBY_PROJECT/Scenes/BTM.unity",
        "Assets/TUBBY_PROJECT/Scenes/SandBox.unity",
    };

    static string S(Vector3 v) => System.FormattableString.Invariant($"{v.x:R},{v.y:R},{v.z:R}");
    static Vector3 V(string s) { var p = s.Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); return new Vector3(p[0], p[1], p[2]); }

    // shortcut: cached per shader; reading each shader file per material ran out of memory on big scenes.
    static readonly System.Collections.Generic.Dictionary<Shader, bool> placeholderCache = new System.Collections.Generic.Dictionary<Shader, bool>();
    static bool IsPlaceholder(Shader s)
    {
        if (placeholderCache.TryGetValue(s, out var v)) return v;
        var p = AssetDatabase.GetAssetPath(s);
        v = p.Length > 0 && File.Exists(p) && File.ReadLines(p).Take(40).Any(l => l.Contains("DummyShaderTextExporter"));
        placeholderCache[s] = v;
        return v;
    }

    public static void Run()
    {
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Docs", "Reports", "Visuals", "Renders"));
        Directory.CreateDirectory(outDir);
        // -renderScene <name> limits the run to one scene (each scene in its own process keeps memory low).
        var args = System.Environment.GetCommandLineArgs();
        // -mipLimit <n> drops the top n texture mips so big scenes render under a 4 GB memory cap (renders get softer).
        int mipArg = System.Array.IndexOf(args, "-mipLimit");
        if (mipArg >= 0 && mipArg + 1 < args.Length) QualitySettings.globalTextureMipmapLimit = int.Parse(args[mipArg + 1]);
        int ai = System.Array.IndexOf(args, "-renderScene");
        var scenes = ai >= 0 && ai + 1 < args.Length ? Scenes.Where(s => Path.GetFileNameWithoutExtension(s) == args[ai + 1]).ToArray() : Scenes;
        foreach (var path in scenes)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            foreach (var storage in Object.FindObjectsByType<ftLightmapsStorage>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                ftLightmaps.RefreshScene(scene, storage, false, false);
                ftLightmaps.RefreshScene2(scene, storage);
            }
            foreach (var volume in Object.FindObjectsByType<BakeryVolume>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                volume.SendMessage("OnEnable", SendMessageOptions.DontRequireReceiver);

            var renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(r => r.enabled && !(r is ParticleSystemRenderer)).ToArray();
            bool Broken(Material m) => m == null || m.shader == null || !m.shader.isSupported ||
                                       m.shader.name == "Hidden/InternalErrorShader";
            int broken = renderers.Count(r => r.sharedMaterials.Any(Broken));
            foreach (var g in renderers.SelectMany(r => r.sharedMaterials).Where(Broken)
                         .GroupBy(m => m == null ? "<null material>" : m.shader == null ? "<null shader>" : m.shader.name))
                Debug.Log($"RENDER   broken {g.Key}: {g.Count()} material slots");
            int placeholder = renderers.Count(r => r.sharedMaterials.Any(m => m != null && m.shader != null &&
                IsPlaceholder(m.shader)));
            Debug.Log($"RENDER {scene.name}: {renderers.Length} renderers, {broken} with a missing/unsupported shader, " +
                      $"{placeholder} with a placeholder shader, lightmaps {LightmapSettings.lightmaps.Length}, " +
                      $"lightmapped {renderers.Count(r => r.lightmapIndex >= 0 && r.lightmapIndex < 0xFFFE)}");
            foreach (var g in renderers.SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader != null)
                         .GroupBy(m => m.shader.name).OrderByDescending(g => g.Count()).Take(25))
                Debug.Log($"RENDER   shader {g.Key}: {g.Count()} material slots");

            var level = renderers.Where(r => r.lightmapIndex >= 0 && r.lightmapIndex < 0xFFFE && r.bounds.size.magnitude < 300f).ToArray();
            if (level.Length == 0)
                level = renderers.Where(r => r.bounds.size.magnitude < 300f).ToArray();
            var centers = level.Select(r => r.bounds.center).OrderBy(c => c.x).ToArray();
            var median = new Vector3(centers[centers.Length / 2].x,
                centers.Select(c => c.y).OrderBy(y => y).ElementAt(centers.Length / 2),
                centers.Select(c => c.z).OrderBy(z => z).ElementAt(centers.Length / 2));
            var bounds = new Bounds(median, Vector3.one);
            foreach (var r in level.Where(r => (r.bounds.center - median).magnitude < 250f))
                bounds.Encapsulate(r.bounds);

            // -hideShaders a,b: disable renderers whose material shader name contains any of these (render A/B tests).
            int hi = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hideShaders");
            if (hi >= 0)
            {
                var keys = System.Environment.GetCommandLineArgs()[hi + 1].Split(',');
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                    if (r.sharedMaterials.Any(m => m != null && keys.Any(k => m.shader.name.Contains(k)))) r.enabled = false;
            }
            // -hideMeshPath key: disable renderers whose mesh asset path contains key (or, prefixed "!", does not).
            int mi = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hideMeshPath");
            if (mi >= 0)
            {
                string key = System.Environment.GetCommandLineArgs()[mi + 1];
                bool invert = key.StartsWith("!"); if (invert) key = key.Substring(1);
                int hidden = 0;
                foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                {
                    var f = r.GetComponent<MeshFilter>();
                    string ap = f != null && f.sharedMesh != null ? AssetDatabase.GetAssetPath(f.sharedMesh) + "/" + f.sharedMesh.name : "";
                    if (ap.Contains(key) != invert) { r.enabled = false; hidden++; }
                }
                Debug.Log($"RENDER hidden {hidden} renderers by mesh path {(invert ? "not " : "")}containing {key}");
            }
            var go = new GameObject("RenderCam");
            var cam = go.AddComponent<Camera>();
            cam.farClipPlane = 5000f;
            cam.fieldOfView = 70f;
            var views = new (string, Vector3, Vector3)[]
            {
                ("overview", bounds.center + new Vector3(-0.35f * bounds.size.x, 0.35f * bounds.size.y + 30f, -0.35f * bounds.size.z), bounds.center),
                ("inside", bounds.center + new Vector3(0f, 1.6f, 0f), bounds.center + new Vector3(10f, 1.6f, 10f)),
            };
            var spawn = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(t => t.name.ToLowerInvariant().Contains("spawn"));
            if (spawn != null)
                views = views.Append(("spawn", spawn.position + Vector3.up * 1.6f, spawn.position + Vector3.up * 1.6f + spawn.forward * 10f)).ToArray();

            // Camera poses are saved on the first run and reused, so before/after renders of a scene line up even when
            // its bounds or object order change (decombining, re-saving).
            string posePath = Path.Combine(outDir, "poses", scene.name + ".txt");
            if (File.Exists(posePath))
                views = File.ReadAllLines(posePath).Select(l => l.Split('|')).Select(p => (p[0], V(p[1]), V(p[2]))).ToArray();
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(posePath));
                File.WriteAllLines(posePath, views.Select(v => $"{v.Item1}|{S(v.Item2)}|{S(v.Item3)}"));
            }

            var reflMode = RenderSettings.defaultReflectionMode;
            var reflTex = RenderSettings.customReflectionTexture;
            float reflIntensity = RenderSettings.reflectionIntensity;
            foreach (var (name, pos, target) in views)
            {
                go.transform.position = pos;
                go.transform.LookAt(target);
                ApplyProbeFallback(pos, reflMode, reflTex, reflIntensity);
                var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                for (int i = 0; i < 2; i++)
                    cam.Render(); // the first render after load comes out unlit
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(outDir, $"{scene.name}_{name}.png"), tex.EncodeToPNG());
                RenderTexture.active = null;
                cam.targetTexture = null;
                Object.DestroyImmediate(rt);
            }
            Object.DestroyImmediate(go);
            RenderSettings.defaultReflectionMode = reflMode;
            RenderSettings.customReflectionTexture = reflTex;
            RenderSettings.reflectionIntensity = reflIntensity;
        }
    }

    // Stand-in for reflection probes, which cam.Render() from an editor script does not apply: the smallest probe whose
    // box holds the camera, else the nearest, becomes the environment reflection. A scene without probes keeps its own.
    static void ApplyProbeFallback(Vector3 pos, UnityEngine.Rendering.DefaultReflectionMode mode, Texture tex, float intensity)
    {
        var probes = Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None).Where(p => p.texture != null).ToArray();
        var probe = probes.Where(p => p.bounds.Contains(pos)).OrderBy(p => p.bounds.size.sqrMagnitude).FirstOrDefault()
                    ?? probes.OrderBy(p => (p.bounds.center - pos).sqrMagnitude).FirstOrDefault();
        if (probe == null)
        {
            RenderSettings.defaultReflectionMode = mode;
            RenderSettings.customReflectionTexture = tex;
            RenderSettings.reflectionIntensity = intensity;
            return;
        }
        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflectionTexture = probe.texture;
        RenderSettings.reflectionIntensity = probe.intensity;
        Debug.Log($"RENDER reflection from probe {probe.name} ({probe.mode})");
    }
}
#endif
