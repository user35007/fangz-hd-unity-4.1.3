# Fangz HD — wishlist / work queue

Priority order is top to bottom. Items marked **in progress** are being worked
on now; **wishlist** items are agreed but not started.

## Story & presentation

- [x] **Restore the intro and outro movies.**
  The original `intro.m4v` / `end.m4v` only play through
  `Handheld.PlayFullScreenMovie`, which is mobile-only. Both were transcoded
  to Ogg Theora (`intro.ogv`, `end.ogv`) and a desktop `MovieTexture` player
  (`DesktopMoviePlayer`) now plays them full-screen with audio, letterboxing,
  and skip-on-input for the intro. The intro plays on a fresh save and the
  outro after the final boss. Both were verified visually in the built player:
  the intro on a fresh save, and the outro after beating Mortok in level 9.
- [x] **Desktop options screen.**
  A DESKTOP page one step in from CONTROLS, on the same wall and with the same
  title treatment: FULLSCREEN, RESOLUTION, VSYNC and FRAME CAP. Up/down picks a
  row; Enter, the pad's A or a click changes it; right opens AUDIO and left or
  Esc goes back to the bindings. The choices live in player prefs (`fz.video.*`)
  through `DesktopVideo`, which applies the saved mode, vsync and cap at launch
  and owns the frame rate that used to be hard-coded to 60 in three scripts.
  Verified in the built player: every row cycles from the keyboard and mouse,
  the page redraws after a resize, and a windowed 1024x768 choice came back
  windowed on the next launch.
- [x] ~~**Controller glyphs.**~~ Dropped: the touch wheel and buttons are hidden
  on desktop now, so there is nothing to replace with A/X/LB/RB prompts. The pad
  is fully usable without on-screen prompts.
- [x] **Hide the mouse cursor during gameplay.**
  `InGameGUIViewController` now sets `Screen.showCursor` every frame: the
  pointer is hidden while a level is being played and brought back for the
  pause menu (including the automatic focus-loss pause), an open dialog box
  and the death screen. `OnDestroy` restores it as the level unloads, so the
  title, map, warehouse and options keep their pointer. Verified in the
  rebuilt player: the pointer was visible over the level's opening objective
  card and disappeared as soon as the card was dismissed.

## UI & text

- [x] **Hide the on-screen touch controls on desktop.**
  The direction wheel and the attack and jump buttons are tinted to zero alpha
  and their colliders disabled when a level loads, so they no longer cover the
  artwork; the weapon selector stays. The objects stay active, so the tags, the
  keyboard/pad bridges and the level-0 tutorial's boing animations keep working.
  Verified in the built player: the wheel and buttons are gone in a normal level
  and during the tutorial, walking/attacking still works, and there are no
  exceptions.
- [x] **On-screen controls toggle.**
  The DESKTOP page has a fifth row, **TOUCH CONTROLS** (ON/OFF), which brings
  the direction wheel and the attack/jump buttons back or hides them again.
  `HudControls.SetShown` stores the choice in player prefs (`fz.touchcontrols`),
  calls `Apply()` at once and reloads it at every level start, so the setting
  survives a restart. The original colours and colliders are still remembered
  per level, so the controls can be toggled freely without losing them.
- [x] **Hidden touch controls came back and stayed clickable after a dialog.**
  The game re-enables every collider under the in-game GUI when a dialog or
  cinematic ends and when the pause menu resumes, which undid the hidden state;
  a click on the invisible wheel could then make its glow draw again. The
  in-game GUI now re-asserts the hidden state every frame (`HudControls.Enforce`)
  and immediately after `ActivateControls`, and `Apply()` also runs from the
  GUI's `Start`, so a level whose HUD is inactive during its opening dialog is
  still hidden when the HUD appears. Verified by clicking the wheel spot after a
  resume and after a level transition (controls stayed gone) and with TOUCH
  CONTROLS ON (controls still appear and survive a resume).
- [x] **Volume sliders for music and sound effects.**
  Shipped in v2.17 as the AUDIO page: two bars on the options wall, driven by
  `AudioLevels` (`fz.music`, `fz.sfx` in player prefs). Click or drag a bar, or
  pick a row with up/down and trim it with left/right; the MUSIC and SOUND
  checkboxes on the options screen stay as mutes over them.
- [x] **Remappable controls.**
  Shipped in v2.18 as the CONTROLS page: attack, jump and both weapon-change
  actions are rebound from the keyboard or the pad, the new binding replaces the
  old one on that side (and is stripped from any other action), and the result
  is saved in player prefs. Walk, pause and the menus stay fixed.
- [x] **The reset row on the Options screen did not match the supplied art.**
  It is now a single `UITexture` built from the keyed-out copy of the supplied
  art (`Assets\Resources\materials\ui\reset save row.png`), drawn at one art
  pixel per screen pixel so its ink is the supplied 452x88 at 1080p.
  The art's 44 px left margin and 34.5 px body offset are removed from the
  placement, putting the words at the caption column on the `TUTORIAL`
  baseline (a 49 px body, 65 px `R` and the tall swashed `A`). The wording is
  baked, so the old `"R"` + `"ESET SAVE"`/`"ESET ARMED"` font labels are gone;
  ticking the box still opens the confirmation dialog immediately. The
  confirmation box text still uses the Disgusting Behavior face, so it needs
  the same treatment only if it is ever moved onto the hand-drawn face.

## Controller

- [x] **Scroll the warehouse store with the controller.**
  Up/down on the stick/D-pad walks every store card in list order. Cards whose
  action button is hidden (locked weapons, maxed stats) are still targets, so
  the list can always be scrolled to the bottom; the card itself pops when
  focused and A does nothing there. When the next card is off screen the store
  camera steps by exactly that card's height (including the larger gap between
  the stats, ammo and weapon sections) and the focus follows once the step
  settles. A card is only focused without scrolling when its whole body is
  inside the store viewport; the button alone is not enough, so the top card
  can no longer be left showing just its button. This works in both directions,
  and up past the first card returns to the equipped-weapon header. Verified
  with the `-paddiag -padcmd` diagnostic driver: down walked all 24 cards to
  the last one (`30WeaponContainerNew`, camera at its bottom bound) and up
  walked back to the top (`00Stats container`, viewport 0.25..1.00). The
  header Back/Go arrows stay on left/right.
- [x] **Reach both buttons on a weapon card.** A weapon card shows
  EQUIP/UNEQUIP above BUY/UPGRADE, but the list only ever focused the lower
  button, so EQUIP/UNEQUIP could not be used. Entering a card from above lands
  on the upper button and entering from below on the lower one; up/down then
  steps between the two before leaving the card. User-confirmed fixed.
- [x] **Campaign map level selection.** Left/right jumped straight from the
  map to the Back/Forward page arrows, so the obvious horizontal axis could
  never reach another level pin and the pad appeared to be stuck on one level.
  `UICamera.MoveSelection` now steps through `MapViewController.LevelSelectors`
  in array order, with the arrows reached only past the first or last pin; the
  arrows keep their old left/right jump. Verified in the built player with the
  `-paddiag -padcmd` driver: from Level 10, left lit 9 then 8, right walked
  back to 9, A clicked the focused pin, and right past Level 10 reached
  Forward.
- [x] **Highlight the focused campaign level.** The first version of the fix
  stepped through the pins, but it only scaled each pin's `Level selector`
  panel, whose alpha is 0 until that level is selected, so the pad cursor was
  invisible and the name stayed on the last level. `MapViewController.PadHighlight`
  now moves the selected glow (`mPanels`) and the level-name label with the
  pad, and sets `LastLevelPlayed` for unlocked pins so Forward/Go use the
  highlighted level. Locked pins still get the focus glow but cannot become
  the level that launches. Verified in the built player: Level 10/Castle ->
  left -> Level 9/Cemetery -> left -> Level 8/Subway -> right -> Cemetery,
  with the glow and label following each move; A clicked the focused pin and
  right past Level 10 still reached Forward.
- [x] **One press from a chosen level to Forward.** Pressing A on an unlocked
  pin used to leave the pad on the pin, so reaching the green arrow meant
  walking through every later pin. `UICamera.PadClick` now jumps the highlight
  to the map's Forward button after a playable pin is clicked, while the pin's
  glow and the level name stay put. Left from Forward returns to the chosen pin
  (the inward step from either arrow now returns to `LastLevelPlayed`), so the
  choice can be changed. Verified in the built player: A on Level 10 left the
  Castle glow in place and lit Forward; left came back to Level 10; A then A
  on Forward opened the warehouse. Locked pins still only shake.
- [x] **Verify the D-pad vertical direction** on the physical pad (axis invert
  was changed from 1 to 0). User confirmed D-pad and left stick move the
  highlight correctly in every menu and in gameplay.
- [x] **B resumes from the pause menu.** B stays attack / dialog-skip in
  gameplay and is not a general menu-back button; the pause menu is the one
  exception, where `PadMenuButton.PressedToResume()` lets B resume the level
  (Escape/Back/Start keep working everywhere).
- [x] **Fit the price inside the warehouse scroll box.** A focused card scales
  its contents up by 5%, which pushed the right-hand price column against the
  scroll frame; five-digit prices lost their last digit. Every weapon price
  column (coin and required-stat icons move with it) is now nudged 18 UI units
  left, so the focused row keeps its full price inside the frame at 16:9 and
  4:3. Verified in the pad-driven store capture at 1920x1080 and in the
  equivalent 1440x1080 crop.
- [x] **Menu navigation polish.**
  `UICamera.MoveSelection` now wraps to the far side when a direction has no
  candidate ahead (the level map's Back/Forward arrows keep their own
  left/right rule and do not wrap). Holding a direction moves after a 0.35 s
  first pause, then every 0.12 s instead of every 0.25 s; discrete taps are
  still always taken. `PadScreenKey` identifies a menu by its sorted button
  names, and `mPadMemory` puts the highlight back on the button that was last
  used when the same screen returns.
- [x] **One press to the options arrows.**
  On the options screen left/right still used the generic geometry walk, so
  right stepped through the checkboxes before the forward arrow lit up (and
  left did the same on the way back). `UICamera.MoveSelection` now treats the
  options page like the map and warehouse: left highlights the back arrow,
  right the forward/Controls arrow, whichever row was selected. Up/down still
  walks the checkboxes and the difficulty triangles, and Enter/A confirms the
  highlighted arrow. Verified in the built player at 1920x1080: one right
  press lit the forward arrow (a second kept it), Enter opened CONTROLS, Esc
  returned, one left press lit the back arrow, and Enter went back to the
  settings menu.
- [x] **Difficulty row on the options screen.**
  The two triangles sit above the checkbox columns but far to their right, so
  up/down never found them: from a top-row checkbox up went to a header arrow,
  and after v2.19.8 sent left/right straight to the page arrows the row was
  effectively unreachable. `MoveSelection` now uses a short explicit route:
  down from the back arrow lands on the less triangle, down from a triangle
  goes to the checkbox below it, up from MUSIC/PLAY INTRO returns to the
  matching triangle, and up from either triangle goes to the header arrow on
  its own side. Left/right on a triangle steps between the pair instead of
  jumping to the page arrows. `PadClick` also keeps the pad's highlight on a
  difficulty triangle after **A**, so the level can be stepped in one visit
  rather than dropping back to the page default. Verified in the built player
  with the `-paddiag -padcmd` driver and the player's own screenshots: Down
  from Back lit the less triangle, Down reached MUSIC, Up came back; Right
  crossed to the more triangle and **A** twice changed NORMAL -> HARD ->
  INSANE; Left crossed back and **A** made HARD; Up reached the back arrow,
  Right the forward arrow, and **A** opened CONTROLS.
- [x] **Campaign map after the last area.**
  `MaxLevelUnlocked` is one past the last level once Castle is cleared, and
  `MapViewController.OnEnable` used it directly as a level-name and array
  index. The resulting `IndexOutOfRangeException` aborted OnEnable before the
  Back/Forward arrow handlers were attached, so the finished campaign screen
  could not be left. The map now clamps that value at every index and at the
  level-name lookup; when no lock is left it skips the lock-open animation but
  still selects and shows the last level. Verified with a profile saved at
  MLU=10 on the `-paddiag -padcmd` driver: the map opened on Castle with all
  locks gone and no exception, Left lit Back and **A** returned to the main
  menu, Right lit Forward and **A** opened the warehouse. MLU=2 and MLU=9
  profiles still opened on their next level and reached the warehouse.
- [x] **Rumble.** `PadRumble` calls XInput's `XInputSetState` (loaded at
  runtime from `xinput1_3.dll`, `xinput1_4.dll` or `xinput9_1_0.dll`, since
  Unity 4.5 has no vibration API). Every hit Frank actually takes pulses both
  motors for about a quarter of a second, a little stronger and longer for
  bigger bites. Invincibility absorbs the hit before it lands, so no rumble.
- [x] ~~**Hot-plug / reconnect.**~~ Not needed: the keyboard and mouse path is
  unconditional and the pad is additive, so there was never anything to fall
  back to. `KeyBindings.IsHeld/IsDown` test the key table and the pad table
  independently, and `Player.Update` only lets the stick take over when
  `|axis| > 0.3`, so a missing or resting pad (axes read 0) leaves the keyboard
  driving. Rumble is the one pad-only path and cannot stick: every pulse ends
  with `Apply(0)` across all four XInput slots, and a disconnected slot just
  returns `ERROR_DEVICE_NOT_CONNECTED`.

## Cheats

- [x] **Typed cheat codes.** Type these with the keyboard while a level is
  running. Matching is case-insensitive and ignores stray keys; the codes are
  not listed ingame. Each code shows a fading confirmation label at the top of
  the screen. Unlock codes last for the rest of the session (and, for weapons
  and levels, are written to the save); toggle codes switch off when retyped;
  money and health stay topped up.
  - `steaktotheheart` - unlock every weapon
  - `silverbullet` - unlimited ammo (toggle)
  - `garlic` - invincible, no damage taken (toggle)
  - `givemegold` - unlimited money
  - `givemeblood` - unlimited health (toggle)
  - `flybynight` - skip to the next level
  - `teamjacob` - unlock all levels
  - `bunnyhop` - jump stays fully charged (toggle)
- [x] **More typed cheat codes.** Six more codes, matching the tone of the
  original set:
  - `onestake` - one-hit kills, any hit finishes an enemy (toggle)
  - `brainfood` - jump/special and health gauges stay full (toggle)
  - `sunlight` - kill every enemy currently on screen; the spawner keeps
    running because the cheat uses the normal melee-hit path
  - `alphawolf` - max Strength, Stamina, Firepower and Speed; saved
  - `armedtotheteeth` - max-upgrade every owned weapon and refill its
    magazine; saved
  - `bloodrush` - 1.8x run and jump speed, animation timing unchanged
    (toggle)
- [x] ~~**Hidden cheats menu (wishlist).**~~ Not needed: the typed cheat codes
  above already cover cheats without adding a hidden UI screen.

## Weapons

- [ ] **Shrink-ray weapon (wishlist).**
  A gun that shrinks whatever it hits to a quarter of its size for a while.
  The typing cheat `shrinkray` already proves the scaling itself: it shrinks
  the `Frank` visual child to 25% (`Player.ApplySizeScale`, feet planted,
  controllers and hitbox untouched), persists across level loads and restores
  on retype, so a weapon can reuse the same 0.25 factor and toast.
  What a real weapon adds:
  - `WeaponName` value appended **after `Nada` (17)** so saved empty slots
    stay valid; the enum is written to the profile.
  - A `DataManager.StaticData()` block (damage, crit, range, price, ammo,
    stat requirements, upgrades) and a matching `Player.AllWeapons` entry in
    **all 29 level scenes**, cloned from a plasma/revolver donor.
  - Enemy-side shrink: scale the enemy's visual child the way the player
    scaler works, never the root, and restore it after a timer, on death and
    on room unload, or the effect leaks into the next wave.
  - Store card and grid position in `MainMenu.unity`, plus `<Name> icon` and
    `<Name> ammo icon` sprites in the GUI atlases at every resolution.
  - A reskin is art work, not a model swap: the weapon is drawn into every
    Frank frame across its 25-46 clips, and `resources.assets` sits at
    2,100,634,184 bytes with only ~44.7 MiB under the 2 GiB ceiling.
  Open design question: whether a shrunk enemy keeps full damage/hitbox or
  loses bite along with size.

## Stability & correctness

- [x] Fix `SoundSwitch.OnEnable` NullReferenceException. `OnEnable` can run
  before `DataManager` is ready, and `AudioController.Play` can return null;
  both are now guarded, so startup no longer throws.
- [x] Disable the online/telemetry `WWW` calls on desktop (source of the
  "necessary data rewind" error and possible hitches). The device-registration
  POST now only runs on Android/iOS, which is the only platform the endpoint
  supports; the Windows player makes no network request.
- [x] Quiet or fix "No actor camera found" / "No lightning plane found". Those
  objects only exist in gameplay levels while `God` lives in the menu scene, so
  the messages were always spurious there. They are now editor-only warnings,
  and the copy-paste "lightning" text on the missing-fade branch was corrected.
  Boot log verified clean of the NullReference, `WWW` error and both messages.
- [x] Save-game backup/export and a "reset save" option. The profile is now a
  file (`FangzHD_Data\FangzHD.save`); `FangzHD.save.bak` is refreshed on exit
  and the Options screen has a **RESET SAVE** checkbox. Confirming the box
  copies the profile to `.bak`, erases the save and the legacy registry, and
  restarts the game from stock settings. `-restoresave` / `-resetsave` also
  work.
- [x] **Remove the small white box that appears at start-up.** The white square
  was not drawn by the game: it was the player's 320x240 boot window, shown by
  the engine before it resizes to the desktop and before any managed code runs.
  `LoadLibrary` cannot be injected from managed code that early, so
  `BuildWindows` now patches the exe's entry point to load `FangzBootFix.dll`
  (native, checked in under `Tools/BootFix`). It subclasses the window class,
  blocks and hides the small show, paints the client black and re-shows it only
  at the full 1920x1080 size. Cold-start captures now first show the window at
  1920x1080; no small/white frame is ever painted.
- [x] Pause when the window loses focus. `InGameGUIViewController` now handles
  `OnApplicationFocus` and opens the pause menu on desktop focus loss.
- [x] **Warehouse black screen with six equipped weapons.** A profile with more
  equipped weapons than the warehouse's five slots made
  `NewWarehouseViewController.UpdateEquippedWeapons` index
  `EquippedWeaponSlots[5]` and throw `IndexOutOfRangeException`, leaving the
  screen black after the map's forward arrow. The method now fills only the
  slots that exist and blanks the rest, so extra saved weapons are ignored
  instead of fatal. The save editor refuses to add a sixth row and will not
  save a profile that already lists more than five, so a bad profile can be
  opened and repaired but not written back unchanged. Verified in the built
  player: the six-weapon profile opened the warehouse, and Go loaded the
  level.

## Build & release

- [x] **Standalone save editor.** `Tools/SaveEditor` is a separate C# WinForms
  program for `FangzHD_Data\FangzHD.save`, built by `Build-SaveEditor.ps1` with
  the in-box .NET Framework compiler. It preserves the file's per-value
  checksums and key indices, writes untouched lines back byte for byte, keeps
  its own timestamped backups and never touches the game's `.bak`. Tabs for
  player, weapons, scores, achievements, settings and read-only raw data.
  `Package-Release.ps1` builds and packs it as `FangzHD_SaveEditor.zip`, the
  third release asset. 19 headless checks pass; a Strength 0 -> 10 save was
  validated with an independent Python `hashlib` verifier. When the zips are
  extracted together it opens the player's profile automatically, warns before
  overwriting while `FangzHD.exe` is running, and commits an in-progress grid
  cell before saving so a typed ammo value is kept.

- [x] **Give the player a fitting icon.** `Tools/Icon/FangzHD.ico` is composed
  from the `fangz` wordmark in the main menu atlas (`Build/icon.png` has a
  black blob in its corner) and `Assets/Editor/PlayerIcon.cs` writes it into
  the exe's icon resources after every build, since Unity 4.5 has no player
  icon setting. Verified through `SHGetFileInfo` and the running window's
  class icon.
- [x] **Release automation.** `Package-Release.ps1` is the checked-in flow: it
  builds through `Build-Windows.ps1` (or `-SkipBuild`), rebuilds the save editor,
  packs the two player zips and the editor zip into `dist\`, writes
  `SHA256SUMS.txt`, and with `-Publish` tags the branch, pushes the branch and
  tag, creates the release as latest and checks that the repository reports
  that tag and that all three uploaded assets match the local sizes. It refuses
  to pack if `resources.assets` is at or over 2^31 bytes, and refuses to publish
  if the tag already exists. The zips are written under a
  temporary name and renamed only when both are complete, and their entries
  carry a fixed 1980 timestamp, so re-packing the same `Build/` folder produces
  byte-identical zips and the same SHA-256. Verified against the shipped v2.19.6
  build: 102 core entries (101 files plus `FangzHD/README.md`), 135,849,578 and
  528,003,658 bytes, both zips extracting into a working `FangzHD/` tree, two
  consecutive packs hashing identically, and the bad-version, missing-notes and
  half-built-folder guards all stopping with a clear message.
- [x] Add the new release assets/notes flow to the README. **Publishing a
  release** under Building documents the two zips and their top-level
  `FangzHD/` merge, the 2^31-byte check, SHA-256 sums, the tag, and the
  `gh release create ... --latest` call with its verification step.

## Smaller gameplay QoL

- [x] **Dialog auto-advance / hold-to-skip.** A box now takes the attack key:
  a press and release shows the next line, exactly like clicking the box, and
  holding it for 0.6 s ends a conversation through the same `DialogBox.OnSkip`
  the SKIP word uses. The level's objective card is a `MessageBox` with no SKIP
  of its own, so it only takes the tap, one page per press. The key is read by
  `DialogSkip.Update`, called from `Player.Update` while a box is up, so the
  normal attack code never sees it (the box makes the frame return early):
  verified on the level-4 objective card, where the dismissing tap left the
  ammo at 50/50 and the next tap fired. A press that was already down when the
  box appeared is ignored until it is released - checked by holding attack
  right through the level-4 load, which left the card up after release; the
  first fresh tap then closed it without firing. Mouse clicks, A and B keep
  their old behaviour. The subway's HipHops conversation sits at the end of
  the level and was not reached in testing, so the hold path was checked
  against `OnSkip` itself rather than a live conversation.
- [ ] Level map shows which levels are completed.
- [x] ~~"Continue" shortcut on the title screen.~~ Not needed: the campaign map
  already opens on your furthest unlocked level and keeps the current sub-level.
