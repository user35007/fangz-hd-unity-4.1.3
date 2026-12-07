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
///        Fangz -> Build Windows Player
///        Fangz -> Build Windows Player (32-bit)
/// Batch: Unity.exe -batchmode -quit -projectPath "<project>" -executeMethod BuildWindows.Build -logFile build.log
///
/// Written for Unity 4.1.3f3. On Unity 4.5+ (which has a 64-bit Windows
/// target) Build() automatically picks the 64-bit player; on 4.1.3 it falls
/// back to the 32-bit target. The #if blocks keep it compiling in Unity 5+.
/// </summary>
public static class BuildWindows
{
    const string OutputDir = "Build";
    const string OutputExe = "Build/FangzHD.exe";

    // Unity 4.5+ added StandaloneWindows64 as enum value 19.
    const int StandaloneWindows64Value = 19;

    [MenuItem("Fangz/Configure Windows Player")]
    public static void Configure()
    {
        PlayerSettings.companyName = "GameWhizzes";
        PlayerSettings.productName = "Fangz HD";

        // Desktop defaults: fullscreen 16:9, mouse driven.
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.runInBackground = true;

        // Skip the standalone resolution selector: double-click the exe to play.
#if !UNITY_2019_1_OR_NEWER
        PlayerSettings.displayResolutionDialog = ResolutionDialogSetting.Disabled;
#endif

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

    /// <summary>Builds a 64-bit player when the editor supports it, else 32-bit.</summary>
    [MenuItem("Fangz/Build Windows Player")]
    public static void Build()
    {
        if (Supports64Bit())
        {
            BuildPlayer(true);
        }
        else
        {
            BuildPlayer(false);
        }
    }

    [MenuItem("Fangz/Build Windows Player (32-bit)")]
    public static void Build32()
    {
        BuildPlayer(false);
    }

    static bool Supports64Bit()
    {
        // Enum.IsDefined(Type, string) works on .NET 2.0 / Unity 4.x.
        return Enum.IsDefined(typeof(BuildTarget), "StandaloneWindows64");
    }

    static void BuildPlayer(bool sixtyFourBit)
    {
        Configure();

        string[] scenes = GetEnabledScenes();
        if (scenes.Length == 0)
        {
            throw new Exception("[BuildWindows] No enabled scenes in Build Settings.");
        }

        Debug.Log("[BuildWindows] Building " + scenes.Length + " scene(s) for "
            + (sixtyFourBit ? "Windows x64" : "Windows x86") + ":");
        for (int i = 0; i < scenes.Length; i++)
        {
            Debug.Log("  [" + i + "] " + scenes[i]);
        }

        if (!Directory.Exists(OutputDir))
        {
            Directory.CreateDirectory(OutputDir);
        }

        BuildTarget target = sixtyFourBit
            ? (BuildTarget)StandaloneWindows64Value
            : BuildTarget.StandaloneWindows;

#if UNITY_5_0_OR_NEWER
        UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(
            scenes,
            OutputExe,
            target,
            BuildOptions.None);
        Debug.Log("[BuildWindows] BuildPlayer result: " + report.summary.result);
#else
        string report = BuildPipeline.BuildPlayer(
            scenes,
            OutputExe,
            target,
            BuildOptions.None);
        Debug.Log("[BuildWindows] BuildPlayer returned: " + report);
        if (report != null && report.StartsWith("Error"))
        {
            throw new Exception("[BuildWindows] " + report);
        }
#endif

        if (!File.Exists(OutputExe))
        {
            throw new Exception("[BuildWindows] Build failed, player executable was not produced.");
        }
        string dataDir = Path.Combine(OutputDir, "FangzHD_Data");
        if (!Directory.Exists(dataDir) || !File.Exists(Path.Combine(dataDir, "mainData")))
        {
            throw new Exception("[BuildWindows] Build failed, player data folder is incomplete: " + Path.GetFullPath(dataDir));
        }

        // Unity 4.5 cannot set a player icon, so the exe keeps its stock Unity
        // icon unless the generated .ico is written into the resources here.
        try
        {
            PlayerIcon.Apply("Tools/Icon/FangzHD.ico", OutputExe);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[BuildWindows] Player icon not applied: " + e.Message);
        }

        // Hide the 320x240 startup window: the player loads FangzBootFix.dll
        // from its entry point, long before any engine or managed code runs.
        try
        {
            BootFix.Apply(OutputExe);
        }
        catch (Exception e)
        {
            Debug.LogError("[BuildWindows] Boot fix not applied: " + e.Message);
            throw;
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
