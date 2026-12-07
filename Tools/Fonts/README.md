# Fonts used by the desktop port

NGUI 3.0.7 in this project only draws text from BMFont atlases (`UIFont`
prefabs), so the faces below are rasterised into `Assets/Resources/materials/ngui fonts/hd/`
instead of being imported as TTFs. The generated atlas, `.txt` metrics, material
and `UIFont` prefab are committed; the sources are kept here for reference.

## Disgusting Behavior (`Disgusting Behavior/`)

The ragged face the original artists baked into the 2013 options artwork
(`TUTORIAL`, `DIFFICULTY`, ...). It is a commercial typeface by Eduardo Recife
(Misprinted Type) and is **not** redistributed with this repository: the TTF is
git-ignored and only the baked atlas needed to build the game is included.
Used by the reset confirmation box, which needs `?`, `B` and `.`.

## FangzHD Hand Drawn (`FangzHD Hand Drawn/`)

Drawn for this port (TTF supplied with the project). It covers the capitals used
by the Options captions but has no question mark, `B` or period, so it is only
used for the `RESET SAVE` / `RESET ARMED` row.

## Rebuilding an atlas

```
python build_disgusting_font.py    # Disgusting Behavior
python build_handdrawn_font.py     # FangzHD Hand Drawn
```

Both scripts rasterise the TTF with Pillow, shelf-pack the glyphs and write the
atlas, BMFont metrics, material and `UIFont` prefab into the Unity project.
`mSize` stays 32 so one baked pixel lands on screen at one unit.
