using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Restores the custom Wii U boot assets and retail meta.xml after every build.
// Unity overwrites meta/ during a Wii U build, so run this as a post-build hook.
public class RetailPostBuild : IPostprocessBuild
{
    private static readonly string[] Files =
    {
        "bootSound.btsnd",
        "bootTvTex.tga",
        "bootDrcTex.tga",
        "iconTex.tga",
        "meta.xml"
    };

    public int callbackOrder
    {
        get { return 0; }
    }

    public void OnPostprocessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.WiiU)
            return;

        Restore(pathToBuiltProject);
    }

    public static void Restore(string pathToBuiltProject)
    {
        string buildRoot = FindBuildRoot(pathToBuiltProject);
        if (string.IsNullOrEmpty(buildRoot))
        {
            string mainBuild = @"C:\Users\linka\Downloads\WiiUGunsGoreCannolo";
            if (Directory.Exists(mainBuild))
                buildRoot = mainBuild;
        }

        if (string.IsNullOrEmpty(buildRoot) || !Directory.Exists(buildRoot))
        {
            Debug.LogWarning("[RetailPostBuild] Could not find the Wii U build folder. Custom meta files were not restored.");
            return;
        }

        string sourceDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../RetailMeta"));
        string metaDir = Path.Combine(buildRoot, "meta");
        Directory.CreateDirectory(metaDir);

        int copied = 0;
        foreach (string name in Files)
        {
            string source = Path.Combine(sourceDir, name);
            string destination = Path.Combine(metaDir, name);
            if (!File.Exists(source))
            {
                Debug.LogWarning("[RetailPostBuild] Missing source file: " + source);
                continue;
            }

            File.Copy(source, destination, true);
            copied++;
        }

        Debug.Log("[RetailPostBuild] Restored " + copied + " custom meta file(s) in " + metaDir);

        PatchCosXml(buildRoot);
    }

    // The code area reserves 224 MB by default. Only about 60 MB of code is loaded,
    // so a 100 MB reservation frees about 124 MB of RAM for the game heap.
    private static void PatchCosXml(string buildRoot)
    {
        string cosPath = Path.Combine(Path.Combine(buildRoot, "code"), "cos.xml");
        if (!File.Exists(cosPath))
        {
            Debug.LogWarning("[RetailPostBuild] cos.xml not found: " + cosPath);
            return;
        }

        string xml = File.ReadAllText(cosPath);
        const string oldValue = ">0e000000</max_codesize>";
        const string newValue = ">06400000</max_codesize>";
        if (xml.Contains(newValue))
        {
            Debug.Log("[RetailPostBuild] cos.xml max_codesize already 100 MB.");
            return;
        }
        if (!xml.Contains(oldValue))
        {
            Debug.LogWarning("[RetailPostBuild] cos.xml max_codesize value not found; not changed.");
            return;
        }

        File.WriteAllText(cosPath, xml.Replace(oldValue, newValue));
        Debug.Log("[RetailPostBuild] cos.xml max_codesize changed from 224 MB to 100 MB.");
    }

    private static string FindBuildRoot(string pathToBuiltProject)
    {
        if (string.IsNullOrEmpty(pathToBuiltProject))
            return null;

        string path = Path.GetFullPath(pathToBuiltProject);
        if (File.Exists(path))
            path = Path.GetDirectoryName(path);

        for (int i = 0; i < 5 && !string.IsNullOrEmpty(path); i++)
        {
            bool hasMeta = Directory.Exists(Path.Combine(path, "meta"));
            bool hasCode = Directory.Exists(Path.Combine(path, "code")) ||
                           Directory.Exists(Path.Combine(path, "content"));
            if (hasMeta || hasCode)
                return path;

            DirectoryInfo parent = Directory.GetParent(path);
            if (parent == null)
                break;
            path = parent.FullName;
        }

        return null;
    }
}
