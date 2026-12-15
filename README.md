# Fangz HD â€” reconstructed Unity project (Windows x64)

This repository is a best-effort reconstruction of the Android game **Fangz HD**
(`com.gamewhizzes.fangzHD`, originally Unity 4.1.3f3), rebuilt as a Windows
Standalone Unity project.

It was produced by decompiling the shipped APK/OBB data, recovering every
serialized asset (scenes, prefabs, textures, audio, animations, meshes, fonts,
shaders, materials) and decompiling the managed assemblies back to C#. Script
GUIDs in the asset files match the `.meta` files, so MonoBehaviour references
resolve the same way they did in the original game.

![Fangz HD main menu](Screenshots/main-menu.png)

*The 64-bit Windows player at 1920x1080.*

## Branches

| Branch | Editor | State |
| --- | --- | --- |
| `main` | Unity 4.1.3f3 | Pristine reconstruction. Every asset byte-for-byte as exported; scripts verified against the real 4.1.3 assemblies. Not built (4.1.3 rejected the available license). |
| `unity-4.5` | Unity 4.5.4f1 | This branch. Project upgraded to 4.5, desktop port fixes applied, **compiles with 0 errors and builds a working 64-bit Windows player**. |

Use `main` if you want the untouched export; use `unity-4.5` if you want to
build and play.

## Requirements

* Unity **4.5.4f1** (x86 editor, ~28 MB `Unity.exe`).
  The 64-bit Windows player target requires a **Pro** license; the 32-bit
  target works with a standard Unity 4 license.
* Windows 7/8/10/11. The 32-bit editor runs on 64-bit Windows.
* ~4 GB free disk space for the project, ~2.8 GB for the build.
* A **legacy Unity 4 serial**. Unity Personal licensing only covers 2019.4+;
  Unity 4.x cannot be activated with a modern account. A valid
  `Unity_v4.x.ulf` in `C:\ProgramData\Unity\` is enough for batch mode.
  (The 4.x license file is `Unity_v4.x.ulf`, not `Unity_lic.ulf`.)

## Building

### In the editor

1. Open the folder that contains `Assets/` and `ProjectSettings/`.
2. Choose **Fangz â†’ Build Windows Player**.
   * On Unity 4.5+ this automatically selects `StandaloneWindows64`.
   * **Fangz â†’ Build Windows Player (32-bit)** forces the 32-bit target.
3. The player is written to `Build/FangzHD.exe` with `Build/FangzHD_Data/`.

### From the command line

```powershell
powershell -ExecutionPolicy Bypass -File .\Build-Windows.ps1
```

`Build-Windows.ps1` finds `Unity.exe` (or accepts `-Unity <path>`), runs a
batch-mode build and reports success/failure. `-OpenEditor` just opens the
project. `Build/` is not checked in.

### Build output

* `Build/FangzHD.exe` â€” 64-bit Windows player (~14 MB).
* `Build/FangzHD_Data/` â€” ~1.8 GB, of which `resources.assets` is ~2.1 GB.

Unity 4 writes the length of a serialized file into a **signed 32-bit** header
field. If `resources.assets` passes 2 GB the value wraps negative and the
player silently refuses the entire file: scene assets still load, but *every*
`Resources.Load` returns `null` (the main menu renders white and untextured).
The level atlases must therefore stay compressed (see item 10 below) so this
file remains under the limit. The 64-bit target is still recommended because
the loaded working set is large.

The build takes about 7 minutes on a modern machine (after the first import).

### Building the save editor

`Tools\SaveEditor` is a separate WinForms program that edits
`FangzHD_Data\FangzHD.save`. It is not part of the Unity project and does not
touch the player build:

```powershell
.\Build-SaveEditor.ps1
.\Build-SaveEditor.ps1 -Test -TestSave .\Build\FangzHD_Data\FangzHD.save
```

The first form writes `Tools\SaveEditor\bin\FangzHD.SaveEditor.exe` (ignored by
git, ~625 KB); `-Test` also compiles and runs the 19 headless save checks
against the given profile. See `Tools/SaveEditor/README.md` for what the editor
changes and how it keeps the file loadable.

### Publishing a release

Every published build is a tag on the
[Releases](https://github.com/user35007/fangz-hd-unity-4.1.3/releases) page,
for example `v2.19.4-windows`, with three assets. The two player zips unpack
into the same top-level `FangzHD/` folder, so extracting one over the other
gives a complete player:

* `FangzHD_Win64_core.zip` — `FangzHD.exe`, `FangzHD_Data/` without the big
  bundle, the level scenes, the movies, and `FangzHD/README.md` (from
  `GAME_README.md`).
* `FangzHD_Win64_resources.zip` — `FangzHD_Data/resources.assets`. This is the
  only file left out of the core zip because it is far larger than GitHub's
  per-asset limit.
* `FangzHD_SaveEditor.zip` — the standalone profile editor
  (`FangzHD_SaveEditor/FangzHD.SaveEditor.exe` and its README). It is not part
  of the player and needs no other files.

The flow used for the published builds, all in `Package-Release.ps1`:

```powershell
# build, pack, hash - no tag, no upload
.\Package-Release.ps1 -Version v2.19.7-windows

# reuse the current Build\ folder (no 7-minute rebuild)
.\Package-Release.ps1 -Version v2.19.7-windows -SkipBuild

# build, pack, hash, tag, push, create the release as latest, verify it
.\Package-Release.ps1 -Version v2.19.7-windows -NotesFile ..\_work\release\notes2197.md -Publish
```

`Package-Release.ps1` runs four steps:

1. **Build** with `Build-Windows.ps1` (skipped with `-SkipBuild`), then always
   rebuild the save editor with `Build-SaveEditor.ps1` so a release can never
   carry a stale tool.
2. **Pack** the three zips from `Build/` into `dist\`. The core zip skips
   `resources.assets`, `FangzHD.save` and `FangzHD.save.bak` and counts the
   remaining entries (a half-populated `Build/` folder fails instead of
   producing a tiny release). Both player zips use the `FangzHD/` prefix so
   they merge on extraction; the editor zip uses `FangzHD_SaveEditor/`. All
   are written under a temporary name and renamed only when complete, so a
   failed run cannot leave a truncated zip where the release assets are
   expected. The entries carry a fixed 1980-01-01 timestamp, so re-packing the
   same inputs produces byte-identical zips and the same SHA-256 every time.
3. **Hash** all three zips into `dist\SHA256SUMS.txt` and print the sizes. It
   refuses to continue if `resources.assets` has reached 2^31 bytes (see
   **Build output**).
4. **Publish** (`-Publish` only): warn on a dirty tree, refuse if the tag
   already exists, tag `v2.x.y-windows` (a bare `-Version v2.19.7` is accepted
   and gets that suffix), push the branch and the tag, run
   `gh release create ... --title "Fangz HD v2.x.y - Windows 64-bit"
   --notes-file <file> --latest`, then check that the repository reports the new
   tag as latest and that all three uploaded assets match the local sizes.

The tag is created on the current branch tip after the zips are packed, so
commit first; a dirty tree only produces a warning, and anything uncommitted
will not be in the tag. The tag name is what the download section and the
release notes refer to. `git` and `gh` are looked up on `PATH` and in their
usual install folders, or pass `-Git` / `-Gh <path to the .exe>`.

Manual fallback, if the script cannot run: pack the two zips as described above,
print a SHA-256 for each, `git tag` the build, push the branch and tag, then

```powershell
gh release create v2.x.y-windows core.zip resources.zip editor.zip `
  --title "Fangz HD v2.x.y - Windows 64-bit" `
  --notes-file notes.md --latest
```

`--latest` marks it as the release the Releases page opens on, so the download
links in this README always match the newest build. Verify with
`gh api repos/user35007/fangz-hd-unity-4.1.3/releases/latest --jq .tag_name`
and compare both asset sizes with the local zips.

## Download a pre-built player

A compiled 64-bit Windows player is available on the
**[Releases](https://github.com/user35007/fangz-hd-unity-4.1.3/releases)** page.
Download the latest release's two player zips and extract them into the same
folder; both contain the top-level `FangzHD/` directory. Then run
`FangzHD\FangzHD.exe` (Windows SmartScreen may warn about the unsigned
executable).

* `FangzHD_Win64_core.zip` â€“ executable, engine data, managed assemblies,
  level scenes, the intro/ending movies and the player's guide
  (`FangzHD\README.md`, from `GAME_README.md`).
* `FangzHD_Win64_resources.zip` â€“ the ~2 GB `resources.assets` bundle.
* `FangzHD_SaveEditor.zip` â€“ optional standalone profile editor. It works with
  the profile in `FangzHD\FangzHD_Data\FangzHD.save`; see its own README.

## What was changed for the Windows port

The Unity upgrade itself (opening the project in 4.5.4f1) re-serialized 918
assets, almost all animation clips, and upgraded `ProjectSettings/`. On top of
that, the following source changes were needed. Most only make the decompiled
code compile with Unity 4.5's older C# compiler and the desktop player's
smaller `UnityEngine.dll`; items 11-14 restore desktop input, gameplay and
the story movies.

1. **`UnityScript.Lang.Array` removal** â€” `QuickEdit_VertHandleScript.cs` used
   the UnityScript runtime array, which does not exist once everything is C#.
   Replaced with an equivalent `List<int>` implementation.
2. **`Random` ambiguity** â€” Unity 4.5's `mcs` treats `Random.Range` as
   ambiguous between `System.Random` and `UnityEngine.Random` when a file
   imports both `System` and `UnityEngine`. All 273 unqualified `Random.*`
   accesses in 43 files are now `UnityEngine.Random.*`.
3. **Enum arithmetic** â€” `UIButtonPlayAnimation.cs` had `0 - playDirection`;
   the compiler rejects subtracting an enum. Changed to
   `-(int)playDirection` (identical result).
4. **Mobile-only APIs on desktop** â€” the desktop player reference assembly
   omits `AndroidJavaClass`/`AndroidJNI`, `TouchScreenKeyboard` and `Handheld`.
   The Android implementations are kept under `#if UNITY_ANDROID` /
   `#if UNITY_ANDROID || UNITY_IPHONE`, with desktop fallbacks:
   * `GooglePlayDownloader.cs` â€” desktop stubs return `null`/`false`/no-op;
     the game's `DownloadObb` check already skipped this path.
   * `ParamsGetter.cs` â€” desktop uses `SystemInfo.maxTextureSize`.
   * `UIInput.cs` â€” touch keyboard code is mobile-only; desktop typing uses
     the existing `OnInput` path.
   * `SplashScreen.cs`, `Mortok.cs` â€” `Handheld.PlayFullScreenMovie` is
     mobile-only, so the desktop build plays the transcoded Ogg Theora movies
     through `DesktopMoviePlayer` instead (see item 14).
5. **Desktop startup** â€” the first build-settings scene, `androidLoader`,
   contains only `DownloadObb`, which returned immediately off-Android and
   left a black screen. On non-Android platforms it now loads `Intro`, the
   same scene the Android flow loads once the OBB is present. The chain is
   `Intro â†’ Intro2 â†’ MainMenu`.
6. **Build helper** â€” `Assets/Editor/BuildWindows.cs` selects
   `StandaloneWindows64` when the editor provides it, disables the standalone
   resolution dialog, and keeps the 32-bit menu item as a fallback.
7. **GLES-only shaders** â€” three shaders were exported with GLES program
   subshaders only, which Unity 4.5 reports as *Shader Unsupported* on desktop
   (everything using them rendered flat white). They were rewritten as
   equivalent Cg shaders, keeping the original shader names, properties and
   `.meta` GUIDs so every material reference still resolves:
   * `Assets/Resources/shaders/AlphaGreenShader.shader` (`==/Alpha Green`)
   * `Assets/Resources/shaders/BlendVertexColor.shader` (`tk2d/BlendVertexColor`)
   * `Assets/Resources/shaders/ParticleAdditive.shader` (`AngryBots/Particle/Additive`)

   All 15 project shaders now live under `Assets/Resources/shaders/`, so the
   player always ships their compiled code even when the material that uses
   them is only loaded at runtime through `Resources.Load`.
8. **Material shader links** â€” 83 of 201 materials had been re-serialized by
   the 4.5 import while their shader GUID was unresolvable, so they stored
   `Hidden/InternalErrorShader`. They were re-pointed at the corrected shaders
   (the `.mat` files on disk already carried the right GUIDs; only the cached
   object link was stale). All 15 shaders are also listed in
   `ProjectSettings/GraphicsSettings.asset` under *Always Included Shaders* so
   the build cannot strip them.
9. **Duplicate `Resources` names** â€” the export keeps several assets that share
   one `Resources` path, e.g. `Main menu atlas UHD.mat`, `.png` and `.prefab`
   in the same folder. Unity's resource index stores one object per path, so
   `Resources.Load(path, typeof(Texture))` returned the material and the atlas
   prefab came back `null`; `AtlasSwitch` then threw and the whole UI stayed
   untextured. 104 colliding textures were renamed to `<name> texture.png` and
   87 colliding materials to `<name> material.mat` (GUIDs and `.meta` files
   preserved, so all references stay valid). `AtlasSwitch` also gained a small
   `LoadRes<T>` helper that tries the serialized path, its lowercase form, the
   `" texture"` variant and finally `Resources.LoadAll(folder)`, picking the
   object of the requested type.
10. **The 2 GB `resources.assets` limit** â€” with the level atlases as RGBA32 the
   file was 2.52 GB. Unity 4 stores the serialized-file length in a signed
   32-bit field, so it wrapped to a negative number and the player ignored the
   whole file: `Resources.Load` returned `null` for every path (menu white,
   fonts and atlases missing), while scene-referenced assets still rendered.
   The 168 atlases under `Assets/Resources/materials/levels` are now imported
   as **DXT1** (150 opaque) or **DXT5** (18 with alpha) at the same 4096/2048
   resolution. That keeps the native art resolution and brings
   `resources.assets` to ~2.10 GB, still below the 2^31-byte (2.147 GB) limit
   with about 48 MB of headroom.
11. **Desktop input** â€” on Android the character is driven by the on-screen
   `DirectionWheel` (`jMobileJoystick` + `DragSpin`). On desktop the joystick
   used to deactivate itself in `Start()`, so the wheel never received input
   and the character could not move. It now stays active (NGUI's `UICamera`
   turns mouse drags into touches), and `Player.Update` bridges held arrow keys
   or WASD into the same `DirectionWheel(true)` call the touch handler uses,
   which is what starts `Moving()`. `DragSpin.Update` aims the wheel at 0Â° (up),
   90Â° (left), 180Â° (down) and 270Â° (right); diagonal combinations give the
   intermediate angles, so the street can be walked in 8 directions.
   `Player.Update` also maps the pad's jump/attack/shift buttons to the
   keyboard and mouse: `<` (comma) attacks, `>` (period) jumps, `?` (slash)
   cycles weapon, left mouse attacks and right mouse jumps.
12. **Animation clip names** â€” Unity 4.5 derives an `AnimationClip`'s name from
   its asset filename, but the export had flattened duplicate clip names to
   unique filenames (`walk` â†’ `walk_7`, etc.). Legacy `Animation[name]` lookups
   then failed: `Enemy.Initialize()` threw inside `SetDifficultyFactor` before
   the enemy colliders were enabled, so vampires walked around but could not
   fight or be hit. Each affected clip was moved into a per-clip folder named
   after its original `m_Name` (381 clips, GUIDs preserved), restoring the
   legacy names for all 1,220 clips.
13. **Desktop Xbox 360 controller support** â€” the pad's left stick and D-pad
   drive `DragSpin.TargetAngle` through four new `InputManager` axes
   (`PadHorizontal`, `PadVertical`, `PadDpadHorizontal`, `PadDpadVertical`),
   A jumps, X/B attacks and LB/RB switch weapons. `Player.Update` also bridges
   the pad into the same `DirectionWheel` / on-screen-button calls the touch
   controls use. NGUI menu navigation is handled by `UICamera.ProcessGamepad`:
   A activates the highlighted control, the stick/D-pad moves the highlight,
   and on the level map, the warehouse and the options page left/right jump
   directly to the Back/Forward arrows, so one press lights the arrow instead
   of stepping through the checkboxes. The options page's DIFFICULTY row is
   the exception: its two triangles take left/right between them, and up/down
   reach the row from the checkbox columns or the back arrow; A changes the
   level and leaves the highlight where it is. In the warehouse, up/down walks
   every store card in list order, including cards whose action button is
   hidden (locked weapons, maxed stats); the card itself highlights and
   pressing A there does nothing.
   When the next card is off screen the store camera steps by exactly that
   card's height, so the list scrolls both ways (one press per card, including
   the gap between the stats, ammo and weapon sections) and the focus follows
   every time. Text boxes advance and close with A. Each screen remembers the
   button that was last highlighted on it, so stepping out of a submenu or
   coming back from a level puts the cursor where it was; holding a direction
   walks at a steady 0.12 s per step after a short first pause, and pressing
   past the last item wraps around to the far side of the screen. Escape
   and the pad's Back/Start buttons are the same menu/back action
   (`PadMenuButton`): they open and close the pause menu and back out of the
   menus. B stays attack / dialog-skip everywhere except the pause menu,
   where it resumes the level.
14. **Desktop story movies** â€” the original `intro.m4v` / `end.m4v` only played
   through the mobile-only `Handheld.PlayFullScreenMovie`. Both were converted
   to Ogg Theora (`intro.ogv`, `end.ogv`, still in `StreamingAssets`) and
   `DesktopMoviePlayer` plays them on Windows with `MovieTexture`, audio,
   letterboxing and skip-on-input. The intro plays on a fresh save (or with
   `-playintro`) and the ending movie plays after the final boss.
15. **Save file, reset and desktop focus** â€” the profile is now a plain file
   (`FangzHD_Data\FangzHD.save`) instead of living only in the registry;
   existing registry saves are picked up as the profile loads and written into
   the file on the first save or exit. `PlayerSave` keeps `FangzHD.save.bak` up
   to date on exit, the Options screen gains a **RESET SAVE** checkbox that
   asks for confirmation and, on **YES**, copies the profile to the `.bak`,
   erases the save file and the legacy registry copy on the spot and restarts
   the game from stock settings, `-restoresave` / `-resetsave` work at launch,
   and losing window focus opens the pause menu instead of leaving the level
   running behind another window.
16. **Player icon** â€” Unity 4.5 has no player-icon setting for standalone
   builds, so `Tools/Icon/FangzHD.ico` is composed from the clean `fangz`
   wordmark in the main menu atlas and written into the exe's icon resources
   after every build (`Assets/Editor/PlayerIcon.cs`). `Build/icon.png` is not
   used: it has a black blob burnt into its bottom-right corner.
17. **Cheat codes** - twenty codes can be typed on the keyboard during a
   level (see [Cheat codes](#cheat-codes)). They are read from a rolling
   `Input.inputString` buffer, so any wrong letter simply resets the match and
   the player's WASD/arrow movement is unaffected. The unlock codes mark the
   weapons, levels, stats or weapon upgrades in the save; the toggle codes last
   for the session and switch off when retyped. A single HUD label at the top
   of the screen confirms each code and fades out after two seconds.
18. **Pad rumble** â€” Unity 4.5 has no vibration API, so `PadRumble` loads
   `XInputSetState` from whichever XInput DLL the system has (`xinput1_3.dll`,
   `xinput1_4.dll` or `xinput9_1_0.dll`) and pulses both motors whenever Frank
   takes a hit. The pulse strength and length scale a little with the damage,
   and it fades out over about a quarter of a second. If XInput is missing the
   game runs normally without rumble.

19. **Keyboard and mouse play** â€” the desktop pad bridge in `Player.Update`
   also reads the keyboard and mouse: `,` or `Space` or left-click attacks, `.`
   or right-click jumps, `/` cycles weapons, and the arrow keys or WASD move.
   Because a finger on the touch direction wheel stays down while a click is
   gone in an instant, two details matter on desktop. The held direction is
   re-asserted every frame, so Frank keeps walking after an attack, jump or hit
   instead of stopping until the key is released and pressed again. A click
   is one press-and-release, delivered at once like a tap on the touch button:
   if Frank cannot act at that instant (mid-jump, mid-swing, or while the
   shotgun reloads) the click is dropped rather than banked and fired later.
   Clicking during a swing continues the melee combo the same way the on-screen
   button does. Clicks that dismiss a menu, a text box or the death screen are
   discarded, so unpausing cannot fire a shot. Releasing the key (or opening a
   menu) reliably stops him, including mid-swing. Mouse buttons are also read
   straight from Win32 â€” the player window's message proc for `WM_LBUTTONDOWN`
   / `WM_RBUTTONDOWN` plus `GetAsyncKeyState` while the window has focus â€” so a
   click still counts if Unity's own mouse state drops it. Some laptop
   touchpads send their buttons as synthesized clicks that Unity 4.5 and
   `GetAsyncKeyState` never see; the window messages catch those too.

   Older laptop touchpads whose driver swallows the buttons while a key is
   held are the one case nothing can fix from inside the game: those presses
   never reach Windows at all. Either turn off the driver's palm-check option,
   or attack with `Space` (or `,`), which keeps both hands on the keyboard.

20. **Campaign completion** - `MaxLevelUnlocked` counts the next level to
   play, so clearing the final area (Castle) leaves it at 10, one past the last
   selector. The map read that value straight into the level-name table and the
   selector/lock arrays, threw an `IndexOutOfRangeException` while enabling,
   and never reached the code that wires the Back/Forward arrows. It now clamps
   the value wherever it indexes those arrays or asks for a level name. A
   finished campaign opens on Castle with every lock gone; both arrows still
   work, any level can be replayed, and Forward still leads on to the warehouse.

`ProjectSettings/ProjectVersion.txt` now records `4.5.4f1`.

## Cheat codes

Type these with the keyboard **while a level is running** (not on a menu or in
a text box). Matching is case-insensitive; stray letters are ignored, and the
codes are not listed anywhere in the game UI. A label at the top of the screen
confirms the code and fades out.

| Code | Effect |
| --- | --- |
| `steaktotheheart` | Unlock every weapon in the warehouse |
| `silverbullet` | Unlimited ammo (toggle) |
| `garlic` | Invincible: no damage, no knock-out (toggle) |
| `givemegold` | Unlimited money: coins stay at 999,999 |
| `givemeblood` | Unlimited health: the health bar stays full (toggle) |
| `flybynight` | Skip straight to the next level |
| `teamjacob` | Unlock all ten campaign levels |
| `bunnyhop` | The jump gauge stays fully charged (toggle) |
| `onestake` | One-hit kills: any hit finishes an enemy (toggle) |
| `brainfood` | Unlimited special: jump and health gauges stay full (toggle) |
| `sunlight` | Kill every enemy currently on screen |
| `alphawolf` | Max every player stat (Strength, Stamina, Firepower, Speed) |
| `armedtotheteeth` | Max-upgrade every owned weapon and refill its magazine |
| `bloodrush` | Super speed: 1.8x running and jumping (toggle) |
| `supersize` | Frank is 50% bigger and does 50% more weapon damage (toggle) |
| `shrinkray` | Frank is shrunk to 25% of his size (toggle) |
| `tinyterrors` | Every enemy shrinks to 25% and hits for half damage (toggle) |
| `fullmoon` | Frank's weapon damage is doubled (toggle) |
| `midastouch` | Every kill leaves a valuable pickup (toggle) |
| `nosferatu` | Every enemy Frank hits heals him a little (toggle) |

Weapon, level, stat and weapon-upgrade cheats are written to the save. The
toggles and the money cheat last until the game exits; money is topped up
again whenever it would drop below 999,999.

## What was verified

* Reconstruction (on `main`): 1,768 MB / 6,715 files, 34 scenes, 170 prefabs,
  575 PNG, 436 WAV, 22 MP3, 1,220 animation clips, 12 shaders,
  **0 serialization layout errors**. 23,463 MonoBehaviour blocks, **0 unknown
  script GUIDs**, **0 unresolved asset GUIDs**. Values such as
  `mText: LOADING...` are present.
* Unity 4.5.4 import + script compilation: **0 errors**.
* Player build: `BuildPipeline.BuildPlayer` succeeded (exit 0), 64-bit PE
  (`machine 0x8664`), 14 MB executable, 2,779 MB build tree.
* Runtime smoke test: the player starts, initializes D3D9/Mono, loads
  `Intro â†’ Intro2 â†’ MainMenu`, and renders the main menu.
* Save/reset: the registry profile migrates into `FangzHD_Data\FangzHD.save`
  (261 values, checked against the registry) and `-restoresave` puts it back
  from `.bak`. The Options **RESET SAVE** checkbox opens an in-game
  confirmation box (**NO** selected by default); **NO** leaves the profile
  alone, while **YES** copies the pre-reset profile to `.bak`, erases the save
  file and the legacy registry data, and restarts the game from stock data.
  Verified end to end with the pad: the box appears, **NO** cancels, and
  **YES** logs `[PlayerSave] Profile erased on request`, keeps the old
  progress in `.bak` and brings up a fresh instance with the marker consumed.
* Cheat codes: all twenty typed codes have been entered in the built player
  during a level (fourteen in v2.9, `supersize` and `shrinkray` in v2.11,
  `tinyterrors`, `fullmoon`, `midastouch` and `nosferatu` in the current
  build). Each printed its toast and its `[Cheat]` log line,
  `sunlight` reported `ENEMIES CLEARED` on a live wave (and
  `NO ENEMIES ON SCREEN` on an empty street), `alphawolf` logged
  `stats=10/10/10/10`, `armedtotheteeth` logged the upgraded weapon count,
  and the toggles switched off when retyped. `supersize` scaled the model to
  1.5x, logged `damage` rising from 25 to 38 on the equipped weapon, and
  restored both when retyped. `shrinkray` scaled the model to 25%, kept the
  feet planted, survived a level change, walked and fired normally at that
  size, and restored the model when retyped. Typing either size code clears
  the other. `tinyterrors` logged `enemies=12` with the wave shrunk to 25%,
  turned every enemy hit into half damage (`enemy damage 8 -> 4`), and shrank
  the gibs, blood drops and death smoke with the bodies. `fullmoon` logged
  `damage=50` against the unmodified 25 and restored it when retyped.
  `midastouch` logged `midas drop` for each kill and left a valuable on the
  ground, and `nosferatu` logged `nosferatu heal 1` on every hit. No
  exceptions.

Two known, harmless export artifacts remain:

* 28 level-scene objects have `m_Script: {fileID: 0}`. Their script pointer is
  null in the shipped Android data too, so Unity reports "missing script"
  exactly like the original. This is the source of the 28 build warnings
  (`Script attached to 'GameDrawManager' ... is missing`).
* 4,384 of 23,463 MonoBehaviour blocks have a 0-byte payload in the original
  data (mostly DLL-based components). They are genuinely empty, not data loss.
* Save editor: the engine passes all 19 headless checks against the shipped
  261-line profile (exact round-trip, int/float/string edits, inventory
  add/delete, untouched raw text, checksum detection and repair). The window
  was driven end to end on a copy of that profile: Strength 0 -> 10 was saved,
  the timestamped backup was byte-identical to the original, and a separate
  Python `hashlib` validator confirmed all 87 values and their checksums.

## Runtime behaviour on desktop

* The intro and ending movies play from the converted `intro.ogv` / `end.ogv`
  files through `DesktopMoviePlayer` (the original `.m4v` files are still in
  `StreamingAssets` for mobile builds). The intro can be skipped with any
  button or key. Both were confirmed in the built player: the intro on a fresh
  save, the ending after the final boss in level 9.
* The OBB download/expansion check is skipped; the OBB content is already
  merged into the project.
* Online/telemetry paths degrade gracefully or fail silently without a
  network; the core game is offline.
* Saves use `EncryptedPlayerPrefs` but are now written to a plain file,
  `FangzHD_Data\FangzHD.save`, next to the executable (the editor keeps using
  the per-user folder). The old registry save
  (`HKCU\Software\GameWhizzes\Fangz HD`) is still read when no file exists yet:
  each value is copied into the file as the profile loads, so the first save or
  normal exit writes the whole profile out and existing progress carries over.
* **Save backups and reset:** on exit the game refreshes
  `FangzHD.save.bak`. The Options screen (Settings â†’ Options) has a **RESET
  SAVE** checkbox in the free bottom-right slot (Cloud Sync is hidden on
  desktop); ticking it opens an in-game **RESET SAVE? / ALL PROGRESS WILL BE
  LOST** box whose default answer is **NO**. Confirming writes a small
  `FangzHD.reset` marker, and the next launch copies the profile to the `.bak`,
  wipes the save file and the legacy registry data, and starts from stock
  settings. The reset session does not refresh the `.bak` on exit, so the
  pre-reset profile can still be recovered. Unticking an armed checkbox
  cancels it. `-restoresave` restores the `.bak` at launch and `-resetsave`
  wipes the profile at launch (after refreshing the `.bak`).
* The game pauses automatically when the window loses focus (alt-tab, clicking
  another window) and stays paused until you resume from the pause menu.
* Input uses NGUI touch handling with mouse fallbacks, so the menus and the
  weapon selector still take mouse clicks. Multi-touch gestures without a mouse
  equivalent may not work.
* **Controls page.** Options has a second page with the full keyboard, mouse and
  pad bindings, drawn on the same brick wall and frame as the options screen
  rather than over them, in the same traced lettering as the menu. A
  right-pointing green arrow at the top right of options (or right arrow / **D** /
  D-pad right / stick right) opens it - on the options screen one left/right
  press lights the arrow at that edge, then **Enter** or **A** confirms it.
  The DIFFICULTY row keeps left/right for its two triangles; up/down reach the
  row from the back arrow or the checkbox columns, and **Enter**/**A** steps the
  level while leaving the highlight on the triangle. The matching arrows on the
  page step back to options and on to the desktop page. Attack, jump and both
  weapon-change actions can be rebound there:
  pick a row with up/down or by clicking it, press
  **Enter** (or **A**) to listen, then press the key or pad button you want.
  The new key replaces the old one on that side of the table (keyboard or pad),
  and is taken away from any other action that was using it. A row saved by the
  first build with two buttons and an "OR" between them keeps the newest one on
  load, so an old tail disappears by itself. **Esc** cancels a listen, and steps
  back to options when nothing is listening; keyboard **A** is a letter the page
  lets you bind, so it never doubles as "back" there. While the page is up the
  pad's **A** and **B** are reserved for it, so **A** starts a rebind instead of
  pressing the menu button behind the page. The choices are stored in player
  prefs.
  Movement, pause and the menus stay fixed, and the mouse keeps attack and jump
  on its buttons whatever the keyboard is set to. The page fades every control
  from the options screen out of the way rather than drawing on top of them.
* **Desktop page.** One step in from CONTROLS, the DESKTOP page has five rows
  on the same wall: FULLSCREEN, RESOLUTION, VSYNC, FRAME CAP and TOUCH
  CONTROLS. Up/down picks a row and **Enter**, the pad's **A** or a click
  changes it; right opens the AUDIO page and left or **Esc** goes back to the
  bindings. TOUCH CONTROLS brings the direction wheel and the attack/jump
  buttons back on screen (ON) or hides them again (OFF); the choice is stored
  in player prefs and applied when a level loads. RESOLUTION walks
  the modes the monitor reports, smallest first, and the page rebuilds itself
  once the new size is in place so the wall and lettering stay on their marks.
  The frame cap starts at 60 and also offers 30, 120 and UNLIMITED; the old
  hard-coded 60 is now the default of this row. Every choice is stored in
  player prefs and pushed at the engine on the next launch, so a windowed size,
  a vsync choice or a cap survives a restart.
* **Audio levels page.** One step in from DESKTOP (**Esc** returns there), the
  AUDIO page has a music bar and a sound-effects bar on the same wall. The bars
  are flat quads with a knob: click or drag one, or pick a row with up/down and
  trim it with left/right. Both levels are stored in player prefs and pushed at
  the engine through `AudioLevels.Apply`, which now owns every category volume;
  the MUSIC and SOUND checkboxes on options still act as mutes over them.
* **Menu lettering.** CONTROLS, DESKTOP and AUDIO are drawn in the newest
  hand-traced face, the same lettering the options artwork uses. The source TTF lives in
  `Tools/Fonts/FangzHD Screenshot`; the NGUI atlas under
  `Assets/Resources/materials/ngui fonts/hd/fangz screenshot` was baked from it.
  The face covers printable ASCII, including its own drawn digits and the
  `,` `.` `/` `%` seen in the bindings and volume values, so the pages no longer
  borrow glyphs from the older face.
* **On-screen touch controls are hidden.** The direction wheel and the attack
  and jump buttons are tinted out and stop catching clicks at level load, so
  they no longer cover the artwork; the weapon selector on the right stays.
  They are only hidden, not removed: the objects stay in the scene, so the pad
  and keyboard bridges and the level-0 tutorial keep working. The DESKTOP
  page's TOUCH CONTROLS row brings them back; `HudControls` remembers their
  original colours and colliders (and the setting in player prefs) so ON/OFF
  can be toggled freely without losing them.
* **The mouse cursor is hidden during a level.** Frank is driven by the
  keyboard, pad or the mouse buttons, so the pointer has nothing to aim at and
  no longer sits over the artwork. It comes back while the pause menu is up
  (including the automatic pause when the window loses focus), while a dialog
  box is open and on the death screen, and it is restored when the level
  unloads for the menus.
* **Controls (keyboard / mouse):** arrow keys or WASD walk: Left/Right (A/D)
  along the street, Up/Down (W/S) between the sidewalk and the road, and
  diagonals combine. **`,`** or **Space** (or the left mouse button) attacks,
  **`.`** (or the right mouse button) jumps and **`/`** changes weapon.
  **Escape** opens and closes the pause menu. When a dialog is up, the attack
  key shows the next line on release - exactly like clicking the box - and
  holding it for about half a second skips the rest of a conversation, which is
  what the SKIP word does. A key that was already held when the box appeared is
  ignored until it is released, so attacking as a conversation starts cannot
  skip it. The level's objective card takes one tap per page.
* **Controls (Xbox 360 pad):** left stick or D-pad walks (8 directions),
  **A** jumps, **X** or **B** attacks, **LB/RB** change weapon, **Start**
  (or Back) pauses and backs out of menus; on the pause menu **B** also
  resumes. B stays attack during gameplay. In menus the left stick/D-pad
  moves the selection, **A** activates, and left/right jumps straight to the
  Back/Forward arrows on the level map, warehouse and options screens. On the
  options DIFFICULTY row left/right step between its two triangles instead,
  and up/down reach them from the back arrow or the columns; **A** changes the
  level and keeps the highlight. In the warehouse the store list scrolls one
  card per up/down press and follows the focus, in both directions; cards you
  cannot buy yet still highlight so the list can be scrolled all the way to the
  bottom. Text boxes advance with
  **A**. **X** also advances a line and holding it skips a conversation, while
  **B** skips one at once. When Frank is hit the pad rumbles, harder for
  bigger bites.
* Gamepad support was added for the desktop build: the pad is read through
  `Input.GetAxis` / `Input.GetKey` and drives the same `DirectionWheel` and
  `DragSpin` code the touch controls use. Rumble is not part of Unity 4.5, so
  `PadRumble` calls the system XInput DLL directly and pulses both motors for
  each hit the player actually takes.

## What is in the project

* `Assets/scenes/â€¦` â€” all 34 scenes from `EditorBuildSettings.asset`, enabled
  in the original order (androidLoader, Intro, Intro2, MainMenu, levelLoader,
  then the level scenes).
* `Assets/Resources/â€¦` â€” the bulk of the game content, exactly where the
  original code loads it from: audio (`sounds/fx/22khz`, `44khz`), NGUI and
  tk2d atlases, fonts, materials, level data. 3,872 files.
* `Assets/Scripts/Assembly-CSharp/â€¦`, `Assets/Scripts/Assembly-UnityScript/â€¦`,
  `Assets/Plugins/Assembly-CSharp-firstpass/â€¦`,
  `Assets/Plugins/Assembly-UnityScript-firstpass/â€¦` â€” decompiled C# for all
  managed game assemblies. Method bodies are decompiled IL; do not expect the
  original source layout. The `Plugins/` copies compile first, mirroring
  Unity's firstpass assemblies.
* `Assets/Plugins/P31RestKit.dll`, `SmoothMoves_Runtime.dll` â€” the two
  original third-party runtime plugins, kept as DLLs (SmoothMoves components
  reference them by DLL-local script fileID, which Unity 4 supports).
* `Assets/GameObject/â€¦` (81 prefabs), `Assets/AnimationClip`, `Assets/Mesh`,
  `Assets/Material`, `Assets/Shader`, `Assets/Texture2D`, `Assets/NavMesh` â€”
  recovered assets with their original GUIDs.
* `Assets/StreamingAssets/intro.m4v`, `end.m4v` â€” the original mobile movies â€”
  plus `intro.ogv`, `end.ogv`, the Ogg Theora versions the desktop player uses.
* `ProjectSettings/` â€” reconstructed project settings, including the scene
  list, `Game Whizzes` / `Fangz HD` names and the 4.5 player settings.
* `Tools/SaveEditor/` â€” the standalone `FangzHD.save` editor, with its own
  README and headless checks. `Build-SaveEditor.ps1` compiles it with the
  in-box .NET Framework compiler; `Package-Release.ps1` packs it as the third
  release asset.

## How this was produced (for reproducibility)

* Input data: APK `assets/bin/Data` merged with the OBB `assets/*` payload
  (2,062 files, ~2.1 GB).
* Managed assemblies decompiled with `ilspycmd` 8.2; assets recovered with
  AssetRipper 2.0.0 (Unity 4.1.3f3 project target, script content level 2,
  shaders as YAML, textures as PNG, audio in native formats, prefab
  outlining disabled, assembly publicizing disabled).
* No asset values were edited by hand. The reconstruction on `main` is the
  unmodified export; the only additions there are this README,
  `Assets/Editor/BuildWindows.cs`, `Build-Windows.ps1` and the two
  StreamingAssets movies.

### Note on "layout mismatched" errors

During reconstruction, AssetRipper's "Publicize Assemblies" option must stay
**off** for this game. Publicizing rewrites the managed assemblies in memory,
which changes the serialized-field layout AssetRipper computes for
MonoBehaviours and causes every component with `[SerializeField]` private
fields to be exported empty. The project was exported with publicizing
disabled.
