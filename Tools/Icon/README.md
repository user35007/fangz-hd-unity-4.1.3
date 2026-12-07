# Player icon

`FangzHD.ico` is the Windows icon for the player. Unity 4.5 has no player-icon
setting for standalone builds, so the build writes this file into the exe's
`RT_ICON` entries (16, 24, 32, 48, 64, 96, 128, 192, 256) and its
`RT_GROUP_ICON` 103 after `BuildPipeline.BuildPlayer` returns. See
`Assets/Editor/PlayerIcon.cs`; `Fangz/Apply Player Icon` re-applies it to an
existing `Build/FangzHD.exe`.

## Where the art comes from

The wordmark is the `fangz` sprite in
`Assets/Resources/materials/ngui atlases/hd/main menu atlas/Main menu atlas HD texture.png`.
`Build/icon.png` has the same lettering, but its bottom-right corner has a
black blob burnt into the pixels, and it is opaque, so it is not used.

The background is a dark purple gradient with the bloom the shipped icon has
behind the letters, a soft halo and drop shadow under the wordmark, and a
light vignette.

## Regenerating

Run from the project root (needs Pillow and numpy):

```
python Tools/Icon/make_icon.py
```

It rewrites `FangzHD.ico` and `icon-preview.png` (the small-size contact
sheet). The build picks the `.ico` up automatically; no Unity reimport is
needed because it lives outside the asset database.

The entries are 32 bpp DIBs rather than PNGs so each one is exactly the size
of the slot it replaces (1128 bytes for 16 px, 270376 for 256 px) and the
resource tree can be patched in place.
