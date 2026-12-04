using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Windows Standalone build helper for the reconstructed Fangz HD project.
/// Place this file in Assets/Editor/BuildWindows.cs.
///
/// Menu:  Fangz -> Configure Windows Player
///        Fangz -> Build Windows Player (32-bit)
/// Batch: Unity.exe -batchmode -quit -projectPath "<project>" -executeMethod BuildWindows.Build -logFile build.log
///
/// Written for Unity 4.1.3f3. The #if blocks keep it compiling (and useful)
/// when the project is opened in a newer Unity editor as well.
/// </summary>
public static class BuildWindows
{
    const string OutputDir = "Build";
    const string OutputExe = "Build/FangzHD.exe";

    [MenuItem("Fangz/Configure Windows Player")]
    public static void Configure()
    {
        PlayerSettings.companyName = "GameWhizzes";
        PlayerSettings.productName = "Fangz HD";

        // Desktop defaults: fullscreen 16:9, mouse driven.
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.runInBackground = true;

#if UNITY_5_0_OR_NEWER
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
#else
        PlayerSettings.defaultIsFullScreen = true;
#endif

        // Keep the original bundle version; the Android bundle id is Android-only.
        PlayerSettings.bundleVersion = "1.0";

        AssetDatabase.SaveAssets();
        Debug.Log("[BuildWindows] Player settings configured for Windows.");
    }

    [MenuItem("Fangz/Build Windows Player (32-bit)")]
    public static void Build()
    {
        Configure();

        string[] scenes = GetEnabledScenes();
        if (scenes.Length == 0)
        {
            throw new Exception("[BuildWindows] No enabled scenes in Build Settings.");
        }

        Debug.Log("[BuildWindows] Building " + scenes.Length + " scene(s):");
        for (int i = 0; i < scenes.Length; i++)
        {
            Debug.Log("  [" + i + "] " + scenes[i]);
        }

        if (!Directory.Exists(OutputDir))
        {
            Directory.CreateDirectory(OutputDir);
        }

        // Unity 4.1 exposes the 32-bit Windows target as StandaloneWindows.
#if UNITY_5_0_OR_NEWER
        UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(
            scenes,
            OutputExe,
            BuildTarget.StandaloneWindows,
            BuildOptions.None);
        Debug.Log("[BuildWindows] BuildPlayer result: " + report.summary.result);
#else
        string report = BuildPipeline.BuildPlayer(
            scenes,
            OutputExe,
            BuildTarget.StandaloneWindows,
            BuildOptions.None);
        Debug.Log("[BuildWindows] BuildPlayer returned: " + report);
#endif

        if (!File.Exists(OutputExe))
        {
            throw new Exception("[BuildWindows] Build failed, player executable was not produced.");
        }

        Debug.Log("[BuildWindows] OK -> " + Path.GetFullPath(OutputExe));
    }

    static string[] GetEnabledScenes()
    {
        List<string> result = new List<string>();
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        if (scenes != null)
        {
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].enabled && !string.IsNullOrEmpty(scenes[i].path))
                {
                    result.Add(scenes[i].path);
                }
            }
        }
        return result.ToArray();
    }
}
