# Fangz HD Save Editor

A standalone Windows program that reads and writes the game's profile,
`FangzHD_Data\FangzHD.save`. It is separate from the player: the game does not
need to be rebuilt, and the editor can be run on its own while the game is
closed. It neither installs anything nor needs the game folder; only the
profile file is read or written.

The editor is a single WinForms executable built with the .NET Framework 4.x
compiler that ships with Windows. There are no extra libraries to copy.

## Downloading / building

A release build is published as `FangzHD_SaveEditor.zip` next to the two player
zips on the Releases page. Unzip it anywhere and run
`FangzHD_SaveEditor\FangzHD.SaveEditor.exe`. When it is extracted beside the
`FangzHD\` player folder it opens that player's profile automatically; otherwise
use **File → Open** once.

To build from the repository:

```powershell
.\Build-SaveEditor.ps1
```

The executable is written to `Tools\SaveEditor\bin\FangzHD.SaveEditor.exe`
(the folder is not checked in). Add `-Test` to run the headless save checks
against a real profile first:

```powershell
.\Build-SaveEditor.ps1 -Test -TestSave .\Build\FangzHD_Data\FangzHD.save
```

## What it edits

The window is split into tabs that mirror how the game stores the profile:

* **Player** — Strength, Stamina, Firepower and Speed (0–10), unspent XP,
  coins, XP, energy, variable energy, campaign progress (`MLU`, `LLP`, `LSLP`,
  `LCHP`, current score, scene to load), the "start in the campaign map" flag,
  and the three permanent upgrades (Fat Wings, Coin Multiplier, Bunny Feet).
* **Weapons** — the owned-weapon list (slot, weapon, level 1–5, ammo), the
  equipped list used by the in-game selector, and the weapon held at level
  start. Slots can be added and removed; deleting a slot removes all of its
  lines, not just the weapon id.
* **Scores** — campaign and survival high scores for every area, plus lifetime
  points and the per-weapon kill counters.
* **Achievements** — all 18 achievement flags, with Unlock all / Clear all.
* **Settings** — sound/music mutes, difficulty, auto weapon switch, intro,
  tutorial and warehouse-dialog flags, cloud sync, GameWhizzes registration,
  and the profile version.
* **Raw data** — every stored key in file order with its type, value and
  checksum state. This is read-only and exists for looking up a key; fields
  are edited on the other tabs.

Video settings (resolution, vsync, frame cap, touch controls) live in the
game's own player preferences, not in `FangzHD.save`, so they are not here.

## Safety rules

The profile is not a list of plain values: every value has a checksum and a
per-save key index. The editor follows the game's format exactly so the save
keeps loading:

* An opened profile that is saved without changes is written back byte for
  byte. Lines that were not edited keep their original order, text and
  checksums, including float text such as `7.88571358` that would not survive
  a naive round-trip.
* Only an edited value gets a new checksum. Its existing valid `_used_key`
  index is preserved; a key that has no usable index gets one from the game's
  table.
* Before the first write to an existing file, the editor makes a timestamped
  copy next to it:
  `FangzHD.save.editor-YYYYMMDD-HHMMSS.bak`. The game's own
  `FangzHD.save.bak` is never touched, so the in-game backup keeps working.
* Values are written to a temporary file and moved into place, so a failed
  save cannot leave a half-written profile.
* The editor warns if the profile changed on disk after it was opened (for
  example, because the game is still running). If a `FangzHD.exe` process is
  running when an in-place save is requested, it asks before writing, because
  the game keeps its own copy and would overwrite the edit on its next save.
  Close the game before saving.
* Grid edits are committed before the lists are read, so typing an ammo value
  and clicking Save straight away keeps the typed value.
* The game has five equipped-weapon slots. The editor will not add a sixth,
  and a profile that already lists more equipped weapons must have the extra
  rows removed before it can be saved.
* **Repair checksums** on the Raw data tab recomputes any checksum that no
  longer matches its value. The status bar and the header show how many values
  are valid, so a hand-edited or damaged profile can be fixed and then saved.
* A `FangzHD.reset` marker at the game's data folder is called out in a banner;
  the game erases the profile on its next launch while that marker exists, and
  the banner offers to delete it.

The editor refuses to invent keys the game does not know. It edits values in
the profile; it cannot add a new gameplay feature.

## Tested behaviour

`Build-SaveEditor.ps1 -Test` exercises the save engine headlessly: 19 checks
covering an exact byte-for-byte round-trip of an untouched profile, int/float/
string edits, inventory add/delete, untouched raw text, checksum detection and
repair. The current game build and the editor were also checked end to end on
a copy of the shipped profile: changing Strength to 10 through the window wrote
the file, created the timestamped backup (byte-identical to the original), and
an independent Python `hashlib` validator confirmed all 87 stored values had
valid checksums.

## Files

| File | Purpose |
| --- | --- |
| `SaveFile.cs` | Profile parser/writer, checksum and key-table logic, backups, atomic save. |
| `SaveEditorForm.cs` | WinForms UI and the field/grid bindings. |
| `Program.cs` | Entry point and DPI awareness. |
| `Tests/SaveFileTests.cs` | Headless checks used by `-Test`. |
