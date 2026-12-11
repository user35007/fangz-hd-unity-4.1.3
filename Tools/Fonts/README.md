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

## FangzHD Screenshot (`FangzHD Screenshot/`)

The newest face drawn for this port, traced from the game's own lettering; it
matches the Options artwork and is used by the CONTROLS and AUDIO pages. The
face now covers printable ASCII (A-Z, digits, and punctuation); the digits and
symbols were drawn as brush strokes and vector-traced to match the capitals, so
the bake no longer borrows glyphs from Disgusting Behavior. The TTF is supplied
with the project; `extend_screenshot_glyphs.py` in `_work/tools` is the one-off
generator used to add the missing characters. `reshape_screenshot_glyphs.py`
then rebuilds each capital from measurements taken off the game's own artwork
(the CAMPAIGN / WAREHOUSE / SURVIVAL title cards and the options screen): ink
height, ink width, vertical centre and letter pitch, all normalised by the
title height. Typing a word therefore reproduces the spacing and bouncing
baseline of the screenshots instead of drifting off the line. `B J K Q X Z`
never appear in the reference art, so their size band is estimated from the
traced outlines.

## Rebuilding an atlas

```
python build_disgusting_font.py    # Disgusting Behavior
python build_handdrawn_font.py     # FangzHD Hand Drawn
python build_screenshot_font.py    # FangzHD Screenshot
```

Both scripts rasterise the TTF with Pillow, shelf-pack the glyphs and write the
atlas, BMFont metrics, material and `UIFont` prefab into the Unity project.
`mSize` stays 32 so one baked pixel lands on screen at one unit.
