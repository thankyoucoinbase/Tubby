#if UNITY_EDITOR
// Not in the shipped game. Undoes Unity's build-time static batching in place.
//
// In the build, every static-batched renderer points at a shared "Combined Mesh (root: scene) N" whose vertices are in
// world space, and m_StaticBatchInfo selects the renderer's submesh range. Static batching also bakes each renderer's
// lightmap scale/offset into the combined UV2. Bakery's ftLightmapsStorage keeps that scale/offset per renderer and
// re-applies it at load.
//
// For each batched renderer this writes one mesh holding just its submeshes, in the renderer's local space, with UV2
// mapped back through the stored scale/offset. It then assigns that mesh to the same MeshFilter and clears
// m_StaticBatchInfo. The GameObjects, colliders, LODGroups and Bakery storage entries stay as they are. Meshes that
// are identical after this (instances of one prop) are saved once and shared.
//
// Menu: Tools/Recovery/Decombine Static Batches (Open Scenes)
// Batchmode: Unity.exe -batchmode -projectPath LAR -executeMethod StaticBatchDecombiner.RunAll -quit
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class StaticBatchDecombiner
{
    const string OutRoot = "Assets/Meshes/Decombined";

    [MenuItem("Tools/Recovery/Decombine Static Batches (Open Scenes)")]
    static void Menu()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded)
                Debug.Log(Decombine(scene));
        }
    }

    public static void RunAll()
    {
        // -decombineScene <name> limits the run to one scene (one process per scene keeps memory low).
        var args = System.Environment.GetCommandLineArgs();
        int ai = System.Array.IndexOf(args, "-decombineScene");
        string only = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : null;
        foreach (var path in EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path)
                     .Where(p => only == null || System.IO.Path.GetFileNameWithoutExtension(p) == only))
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Debug.Log(Decombine(scene));
        }
    }

    public static string Decombine(Scene scene)
    {
        var scaleOffsets = new Dictionary<Renderer, Vector4>();
        foreach (var root in scene.GetRootGameObjects())
        foreach (var storage in root.GetComponentsInChildren<ftLightmapsStorage>(true))
            for (int i = 0; i < storage.bakedRenderers.Count && i < storage.bakedScaleOffset.Count; i++)
                if (storage.bakedRenderers[i] != null)
                    scaleOffsets[storage.bakedRenderers[i]] = storage.bakedScaleOffset[i];

        var renderers = scene.GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<MeshRenderer>(true))
            .Where(r => r.isPartOfStaticBatch && r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null)
            .ToList();
        if (renderers.Count == 0)
            return $"{scene.name}: no static-batched renderers";

        string dir = $"{OutRoot}/{scene.name}";
        Directory.CreateDirectory(dir);
        var byHash = new Dictionary<string, Mesh>();
        var combined = new HashSet<Mesh>();
        int written = 0, shared = 0;

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var r in renderers)
            {
                var filter = r.GetComponent<MeshFilter>();
                var source = filter.sharedMesh;
                combined.Add(source);
                var so = new SerializedObject(r);
                int first = so.FindProperty("m_StaticBatchInfo.firstSubMesh").intValue;
                int count = so.FindProperty("m_StaticBatchInfo.subMeshCount").intValue;

                Vector4 st = new Vector4(1f, 1f, 0f, 0f);
                bool lightmapped = r.lightmapIndex >= 0 && r.lightmapIndex < 0xFFFE;
                if (lightmapped && !scaleOffsets.TryGetValue(r, out st))
                    st = r.lightmapScaleOffset;

                var mesh = Extract(source, first, count, r.transform.localToWorldMatrix, st);
                string hash = Hash(mesh);
                if (byHash.TryGetValue(hash, out var existing))
                {
                    Object.DestroyImmediate(mesh);
                    mesh = existing;
                    shared++;
                }
                else
                {
                    mesh.name = $"{Sanitize(r.name)}_{written}";
                    AssetDatabase.CreateAsset(mesh, $"{dir}/{mesh.name}.asset");
                    byHash[hash] = mesh;
                    written++;
                }

                Undo.RecordObject(filter, "Decombine");
                filter.sharedMesh = mesh;
                so.FindProperty("m_StaticBatchInfo.firstSubMesh").intValue = 0;
                so.FindProperty("m_StaticBatchInfo.subMeshCount").intValue = 0;
                var root = so.FindProperty("m_StaticBatchRoot");
                if (root != null)
                    root.objectReferenceValue = null;
                so.ApplyModifiedPropertiesWithoutUndo();
                if (lightmapped)
                    r.lightmapScaleOffset = st;
                foreach (var collider in r.GetComponents<MeshCollider>())
                    if (collider.sharedMesh == source)
                        collider.sharedMesh = mesh;
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        int cleared = ClearCombinedUvMeshes(scene, combined);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return $"{scene.name}: {renderers.Count} renderers decombined from {combined.Count} combined meshes; " +
               $"{written} meshes written to {dir}, {shared} renderers share an identical mesh; " +
               $"{cleared} LightingData uvMesh streams cleared";
    }

    // The scene's LightingData keeps one uvMesh per lightmapped renderer, which Unity attaches at load as the
    // renderer's enlightenVertexStream. In a build with static batching that mesh is the combined mesh: world-space
    // data in combined-mesh vertex order. Left on a decombined renderer it overrides the new mesh's vertex data on
    // the GPU (spiked, stretched geometry) even though the mesh itself is correct. The decombined mesh already
    // carries its own UV2, so the stream is cleared. With no combined set (scenes decombined earlier), every uvMesh
    // that is one of Unity's static-batch meshes ("Combined Mesh (root: ...") is cleared.
    public static int ClearCombinedUvMeshes(Scene scene, ICollection<Mesh> combined)
    {
        if (SceneManager.GetActiveScene() != scene)
            SceneManager.SetActiveScene(scene);
        var data = Lightmapping.lightingDataAsset;
        string path = data != null ? AssetDatabase.GetAssetPath(data) : null;
        if (string.IsNullOrEmpty(path) || !File.ReadAllText(path).StartsWith("%YAML"))
            return 0; // LightingDataAsset hides m_LightmappedRendererData from SerializedObject, so the text is edited
        var combinedPaths = combined != null && combined.Count > 0
            ? new HashSet<string>(combined.Select(AssetDatabase.GetAssetPath))
            : null;
        int cleared = 0;
        string text = System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path),
            @"uvMesh: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}", match =>
            {
                string meshPath = AssetDatabase.GUIDToAssetPath(match.Groups[1].Value);
                bool isCombined = combinedPaths != null
                    ? combinedPaths.Contains(meshPath)
                    : AssetDatabase.LoadAssetAtPath<Mesh>(meshPath) is Mesh m && m.name.StartsWith("Combined Mesh (root:");
                if (!isCombined)
                    return match.Value;
                cleared++;
                return "uvMesh: {fileID: 0}";
            });
        if (cleared > 0)
        {
            File.WriteAllText(path, text);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        return cleared;
    }

    // -executeMethod StaticBatchDecombiner.ClearUvMeshesAll [-decombineScene <name>]: the uvMesh fix alone, for
    // scenes decombined before it existed.
    public static void ClearUvMeshesAll()
    {
        var args = System.Environment.GetCommandLineArgs();
        int ai = System.Array.IndexOf(args, "-decombineScene");
        string only = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : null;
        foreach (var path in EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path)
                     .Where(p => only == null || System.IO.Path.GetFileNameWithoutExtension(p) == only))
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            int n = ClearCombinedUvMeshes(scene, null);
            AssetDatabase.SaveAssets();
            Debug.Log($"UVMESH {scene.name}: {n} LightingData uvMesh streams cleared");
        }
    }

    static Mesh Extract(Mesh source, int first, int count, Matrix4x4 localToWorld, Vector4 st)
    {
        var worldToLocal = localToWorld.inverse;
        var normalMatrix = localToWorld.transpose; // inverse-transpose of worldToLocal
        float handedness = localToWorld.determinant < 0f ? -1f : 1f;

        var remap = new Dictionary<int, int>();
        var order = new List<int>();
        var subIndices = new List<int[]>();
        var topologies = new List<MeshTopology>();
        for (int s = first; s < first + count; s++)
        {
            var idx = source.GetIndices(s);
            for (int i = 0; i < idx.Length; i++)
            {
                if (!remap.TryGetValue(idx[i], out int n))
                {
                    n = order.Count;
                    remap[idx[i]] = n;
                    order.Add(idx[i]);
                }
                idx[i] = n;
            }
            subIndices.Add(idx);
            topologies.Add(source.GetTopology(s));
        }

        var mesh = new Mesh { indexFormat = order.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        var srcV = source.vertices;
        mesh.SetVertices(order.Select(i => worldToLocal.MultiplyPoint3x4(srcV[i])).ToList());
        if (source.HasVertexAttribute(VertexAttribute.Normal))
        {
            var n = source.normals;
            mesh.SetNormals(order.Select(i => normalMatrix.MultiplyVector(n[i]).normalized).ToList());
        }
        if (source.HasVertexAttribute(VertexAttribute.Tangent))
        {
            var t = source.tangents;
            mesh.SetTangents(order.Select(i =>
            {
                var v = worldToLocal.MultiplyVector(new Vector3(t[i].x, t[i].y, t[i].z)).normalized;
                return new Vector4(v.x, v.y, v.z, t[i].w * handedness);
            }).ToList());
        }
        if (source.HasVertexAttribute(VertexAttribute.Color))
        {
            var c = source.colors32;
            mesh.SetColors(order.Select(i => c[i]).ToList());
        }
        for (int ch = 0; ch < 8; ch++)
        {
            var attr = VertexAttribute.TexCoord0 + ch;
            if (!source.HasVertexAttribute(attr))
                continue;
            int dim = source.GetVertexAttributeDimension(attr);
            var uv = new List<Vector4>();
            source.GetUVs(ch, uv);
            var outUv = order.Select(i => uv[i]).ToList();
            if (ch == 1)
                for (int i = 0; i < outUv.Count; i++)
                {
                    var u = outUv[i];
                    outUv[i] = new Vector4((u.x - st.z) / st.x, (u.y - st.w) / st.y, u.z, u.w);
                }
            if (dim == 2) mesh.SetUVs(ch, outUv.Select(u => new Vector2(u.x, u.y)).ToList());
            else if (dim == 3) mesh.SetUVs(ch, outUv.Select(u => new Vector3(u.x, u.y, u.z)).ToList());
            else mesh.SetUVs(ch, outUv);
        }
        // Static batching reverses the triangle winding of mirrored renderers (negative determinant) so the
        // world-space batch faces outward; in local space Unity mirrors again at draw time, so undo that flip.
        if (handedness < 0f)
            for (int s = 0; s < subIndices.Count; s++)
                if (topologies[s] == MeshTopology.Triangles)
                    ReverseTriangles(subIndices[s]);
        mesh.subMeshCount = subIndices.Count;
        for (int s = 0; s < subIndices.Count; s++)
            mesh.SetIndices(subIndices[s], topologies[s], s, false);
        mesh.RecalculateBounds();
        return mesh;
    }

    public static void ReverseTriangles(int[] idx)
    {
        for (int i = 0; i + 2 < idx.Length; i += 3)
            (idx[i + 1], idx[i + 2]) = (idx[i + 2], idx[i + 1]);
    }

    // Identical-after-decombine check, quantized so instances whose transforms round differently still match.
    static string Hash(Mesh m)
    {
        var sb = new StringBuilder();
        void Q(float f) => sb.Append(Mathf.RoundToInt(f * 10000f)).Append(',');
        foreach (var v in m.vertices) { Q(v.x); Q(v.y); Q(v.z); }
        sb.Append('|');
        foreach (var v in m.normals) { Q(v.x); Q(v.y); Q(v.z); }
        sb.Append('|');
        for (int ch = 0; ch < 8; ch++)
        {
            var uv = new List<Vector4>();
            m.GetUVs(ch, uv);
            foreach (var u in uv) { Q(u.x); Q(u.y); }
            sb.Append('|');
        }
        for (int s = 0; s < m.subMeshCount; s++)
            sb.Append(string.Join(",", m.GetIndices(s))).Append('|');
        using (var sha = System.Security.Cryptography.SHA1.Create())
            return System.Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString())));
    }

    static string Sanitize(string name)
    {
        var sb = new StringBuilder();
        foreach (char c in name)
            sb.Append(char.IsLetterOrDigit(c) && c < 128 ? c : '_');
        return sb.Length > 0 ? sb.ToString().Trim('_') : "mesh";
    }
}
#endif
