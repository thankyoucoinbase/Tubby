#if UNITY_EDITOR
// Not in the shipped game. Rewrites native assets (e.g. lightmap .texture2D files) in Unity's binary format, keeping
// their path and .meta (GUID), so files whose text form is over GitHub's 100 MB limit fit in plain git.
// Unity.exe -batchmode -projectPath Tubby -executeMethod BinaryAssetWriter.Run -binaryAssets "<path>;<path>" -quit
// Switches EditorSettings.serializationMode to Mixed for the run (no reserialize); restore
// ProjectSettings/EditorSettings.asset from git afterwards.
using System.IO;
using UnityEditor;
using UnityEngine;

public static class BinaryAssetWriter
{
    public static void Run()
    {
        var args = System.Environment.GetCommandLineArgs();
        int ai = System.Array.IndexOf(args, "-binaryAssets");
        if (ai < 0 || ai + 1 >= args.Length) throw new System.ArgumentException("-binaryAssets \"<path>;<path>\" missing");
        EditorSettings.serializationMode = SerializationMode.Mixed;
        const string tmp = "Assets/__binary_asset_tmp.asset";
        foreach (var path in args[ai + 1].Split(';'))
        {
            var src = AssetDatabase.LoadMainAssetAtPath(path);
            if (src == null) throw new FileNotFoundException(path);
            var copy = Object.Instantiate(src);
            copy.name = src.name;
            AssetDatabase.CreateAsset(copy, tmp);
            AssetDatabase.SaveAssets();
            File.Copy(tmp, path, true);
            AssetDatabase.DeleteAsset(tmp);
            Debug.Log($"BINARY {path}: {new FileInfo(path).Length} bytes");
        }
        AssetDatabase.Refresh();
    }
}
#endif
