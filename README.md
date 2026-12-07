# Fangz HD — reconstructed Unity 4.1.3f3 project

This folder is a best-effort reconstruction of the Android game **Fangz HD**
(`com.gamewhizzes.fangzHD`, Unity 4.1.3f3) as a buildable Windows Standalone
Unity project.

It was produced by decompiling the shipped APK/OBB data, recovering every
serialized asset (scenes, prefabs, textures, audio, animations, meshes,
fonts, shaders, materials) and decompiling the managed assemblies back to C#.
Script GUIDs in the asset files match the `.meta` files, so MonoBehaviour
references resolve the same way they did in the original game.

![Fangz HD main menu](Screenshots/main-menu.png)

## Play it

A compiled 64-bit Windows player is on the
**[Releases](https://github.com/user35007/fangz-hd-unity-4.1.3/releases)** page
(current: `v2.5-windows`). Download both zip files, extract them into the same
folder (both contain a top-level `FangzHD/` directory) and run
`FangzHD\FangzHD.exe`.

The buildable project - upgraded to Unity 4.5.4f1 with the desktop port fixes -
is on the **`unity-4.5`** branch. `main` keeps the pristine 4.1.3f3 export.

## Requirements

* Unity **4.1.3f3** (the exact editor version recorded in
  `ProjectSettings/ProjectVersion.txt`).
  Installer: `UnitySetup-4.1.3.exe` (x86, ~660 MB).
* Windows 7/8/10/11 (the 32-bit editor runs on 64-bit Windows).
* ~4 GB free disk space for the project, plus ~2 GB for a build.

### Unity 4 licensing caveat (important)

Unity Personal/NUL licensing only activates **2019.4 and newer**. Unity 4.x
requires a **legacy serial number**, which Unity no longer issues to new
accounts. An unactivated 4.1.3f3 editor refuses to run batchmode:

```
Unity has not been activated with a valid License.
You must activate Unity with a valid license before running batchmode.
```

The build script detects that message and exits with a clear prompt instead of
leaving a half-finished build. If you already own a legacy Unity 4 serial,
everything in this project is ready to build with the original editor.
Otherwise use the modern-editor fallback described below.

## Building (Unity 4.1.3f3)

1. Install Unity 4.1.3f3 and activate it with a legacy serial.
2. Open this folder (the one that contains `Assets/` and `ProjectSettings/`).
3. In the editor, choose **Fangz → Build Windows Player (32-bit)**.

   The helper also provides **Fangz → Configure Windows Player**, which applies
   desktop player settings (1920×1080 fullscreen, run-in-background,
   company/product names) without changing any assets.

Or build from the command line:

```powershell
powershell -ExecutionPolicy Bypass -File .\Build-Windows.ps1
```

`Build-Windows.ps1` locates `Unity.exe` (or accepts `-Unity <path>`), runs a
batch-mode build and reports success/failure. The player is written to
`Build/FangzHD.exe` with its `FangzHD_Data` folder next to it. `-OpenEditor`
just opens the project. `Build/` is not checked in.

**Build target:** Unity 4.1 exposes only `BuildTarget.StandaloneWindows`, which
is a **32-bit** player. It runs on 64-bit Windows; it cannot use more than
~2 GB of RAM. On Unity 5+ the same script still builds 32-bit; change
`StandaloneWindows` to `StandaloneWindows64` if you want a 64-bit player.

## What was verified

* Export: 1,768 MB / 6,715 files, 34 scenes, 170 prefabs, 575 PNG, 436 WAV,
  22 MP3, 1,220 animation clips, 12 shaders, **0 serialization layout errors**.
* Scene scripts: 23,463 MonoBehaviour blocks, **0 references to unknown script
  GUIDs**; values such as `mText: LOADING...` and colours are present.
* Asset references: every `guid:` in scenes, prefabs, materials, animations
  and `.asset` files resolves to a `.meta` in this project (0 unresolved).
* Scripts: compiled with a C# 4 compiler against the real Unity 4.1.3
  `UnityEngine.dll`, the game's `mscorlib`/`System`/`System.Core`, P31RestKit,
  SmoothMoves_Runtime, UnityScript.Lang and Boo.Lang:
  firstpass (C# + UnityScript) **0 errors**, main (C# + UnityScript)
  **0 errors**.
* Editor scripts: `Assets/Editor/*.cs` compiled against the real Unity 4.1.3
  `UnityEditor.dll` — **0 errors**.
* Not verified: an actual in-editor import/build, because that requires an
  activated Unity 4.1.3 license (see above).

Two decompiler artifacts were fixed by hand, because otherwise Unity could not
compile them:

1. `Assets/Scripts/Assembly-CSharp/NcInterpolate.cs` — two calls in the
   compiler-generated iterator classes used an ILSpy-flattened method name
   (`System_002E...GetEnumerator`). Replaced with
   `((IEnumerable<float>)this).GetEnumerator()`.
2. Removed `Properties/AssemblyInfo.cs` from `Assembly-UnityScript` and
   `Assembly-UnityScript-firstpass`. Unity merges all `.cs` files into
   `Assembly-CSharp`, so the duplicate `[assembly: AssemblyVersion]` caused
   CS0579.

Also removed two empty shim assemblies (`System.Runtime.CompilerServices.Unsafe.dll`,
`System.Runtime.InteropServices.dll`) that AssetRipper generated but nothing
references; they would have been dead weight in a .NET 3.5 project.

## Modern Unity fallback (not verified)

Unity 2019.4 LTS / 2021.3 LTS can open Unity 4 projects and upgrade them on
first import, and those versions activate with a normal Unity Personal
license. Expect to spend time on porting work:

* The decompiled C# targets Unity 4 / .NET 3.5 APIs. `Application.LoadLevel`,
  `WWW`, `GameObject.active`, `SetActiveRecursively`, `Random.RandomRange`
  and similar are obsolete or removed in newer versions.
* NGUI 3.x and tk2d code in this project targets Unity 4 APIs; most of it
  should still compile, but check the console.
* Shaders are exported from the original ShaderLab text; newer shader
  compilers are stricter than 4.1's.
* Old `.anim`, `.mat` and `.prefab` data is upgraded by Unity on import;
  watch for upgrade warnings.
* `Packages/manifest.json` exists but is ignored by Unity 4.1 and harmless in
  modern editors.

This path is a porting exercise, not a one-click build.

## What is in the project

* `Assets/scenes/…` — all 34 scenes from `EditorBuildSettings.asset`,
  enabled in the original order (androidLoader, Intro, Intro2, MainMenu,
  levelLoader, then the level scenes).
* `Assets/Resources/…` — the bulk of the game content, exactly where the
  original code loads it from: audio (`sounds/fx/22khz`, `44khz`), NGUI and
  tk2d atlases, fonts, materials, level data. 3,872 files.
* `Assets/Scripts/Assembly-CSharp/…`, `Assets/Scripts/Assembly-UnityScript/…`,
  `Assets/Plugins/Assembly-CSharp-firstpass/…`,
  `Assets/Plugins/Assembly-UnityScript-firstpass/…` — decompiled C# for all
  managed game assemblies. Method bodies are decompiled IL; do not expect the
  original source layout. The `Plugins/` copies compile first, mirroring
  Unity's firstpass assemblies.
* `Assets/Plugins/P31RestKit.dll`, `SmoothMoves_Runtime.dll` — the two
  original third-party runtime plugins, kept as DLLs (SmoothMoves components
  reference them by DLL-local script fileID, which Unity 4 supports).
* `Assets/GameObject/…` (81 prefabs), `Assets/AnimationClip`, `Assets/Mesh`,
  `Assets/Material`, `Assets/Shader`, `Assets/Texture2D`, `Assets/NavMesh` —
  recovered assets with their original GUIDs.
* `Assets/StreamingAssets/intro.m4v`, `end.m4v` — the two movies the game
  plays through `Handheld.PlayFullScreenMovie`.
* `ProjectSettings/` — reconstructed project settings, including the scene
  list, `Game Whizzes` / `Fangz HD` names and 1280×720 defaults.

### Runtime behaviour on desktop

* `Handheld.PlayFullScreenMovie("intro.m4v"/"end.m4v")` is a no-op on
  desktop platforms, so the intro/end movies do not play. Gameplay continues
  normally; the files are included in case you want to play them yourself or
  replace the calls.
* `DownloadObb` / `GooglePlayDownloader` code returns immediately when the
  platform is not Android, so the OBB check is skipped (the OBB content is
  already merged into the project).
* Online/telemetry paths degrade gracefully or fail silently without a
  network; the core game is offline.
* Saves use `EncryptedPlayerPrefs` and are stored in the standard Unity
  PlayerPrefs location.
* Input uses NGUI touch handling with mouse fallbacks; the game is playable
  with a mouse. Multi-touch gestures without a mouse equivalent may not work.

## How this was produced (for reproducibility)

* Input data: APK `assets/bin/Data` merged with the OBB `assets/*` payload
  (2,062 files, ~2.1 GB).
* Managed assemblies decompiled with `ilspycmd` 8.2; assets recovered with
  AssetRipper 2.0.0 (Unity 4.1.3f3 project target, script content level 2,
  shaders as YAML, textures as PNG, audio in native formats, prefab
  outlining disabled, assembly publicizing disabled).
* No asset values were edited by hand. The exported project is the
  unmodified reconstruction; the only additions are this README,
  `Assets/Editor/BuildWindows.cs`, `Build-Windows.ps1` and the two
  StreamingAssets movies.

### Note on "layout mismatched" errors

During reconstruction, AssetRipper's "Publicize Assemblies" option must
stay **off** for this game. Publicizing rewrites the managed assemblies in
memory, which changes the serialized-field layout AssetRipper computes for
MonoBehaviours and causes every component with `[SerializeField]` private
fields to be exported empty. The project in this folder was exported with
publicizing disabled.

Some MonoBehaviour blocks are legitimately empty: 4,384 of 23,463 blocks
correspond to components whose original serialized payload is 0 bytes
(mostly `SmoothMoves.AnimationBoneCollider` and other DLL-based components
that store no data). That is how the shipped game stores them, not data loss.

28 objects (one in each level scene) have `m_Script: {fileID: 0}`. Their
`m_Script` pointer is null in the shipped Android data as well (a script that
was removed before the build), so Unity shows them as "Missing (Mono Script)"
exactly like the original. Nothing was dropped in export.
