"""Compose FangzHD.ico for the Windows player.

Unity 4.5 has no player-icon setting for standalone builds, so the icon is
generated here and written into the built exe's resources by the editor
(Assets/Editor/PlayerIcon.cs). This script only has to run when the art
changes.

The wordmark comes from the "fangz" sprite in the main menu atlas rather than
from Build/icon.png: that PNG carries the same art, but its bottom-right
corner has a black blob burnt into the pixels. The atlas sprite has clean
alpha and stays sharp when scaled.

Usage (from the project root, needs Pillow):
    python Tools/Icon/make_icon.py
"""

import os
import struct

import numpy as np
from PIL import Image, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ATLAS = os.path.join(
    ROOT, "Assets", "Resources", "materials", "ngui atlases", "hd",
    "main menu atlas", "Main menu atlas HD texture.png")
OUT_ICO = os.path.join(ROOT, "Tools", "Icon", "FangzHD.ico")
OUT_PREVIEW = os.path.join(ROOT, "Tools", "Icon", "icon-preview.png")

SPRITE = (0, 38, 391, 288)   # "fangz" in the atlas
SIZES = [16, 24, 32, 48, 64, 96, 128, 192, 256]
CANVAS = 1024


def backdrop():
    yy, xx = np.mgrid[0:CANVAS, 0:CANVAS].astype(np.float32)
    u, v = xx / (CANVAS - 1), yy / (CANVAS - 1)

    top = np.array([38, 29, 60], np.float32)
    bot = np.array([10, 8, 17], np.float32)
    img = top + (bot - top) * v[..., None]

    cx, cy = 0.55, 0.52
    d = np.sqrt(((u - cx) * 1.15) ** 2 + ((v - cy) * 1.55) ** 2)
    glow = np.clip(1.0 - d / 0.62, 0, 1) ** 1.7
    tint = np.array([86, 48, 132], np.float32)
    img = img + (tint - img) * (glow * 0.85)[..., None]

    d2 = np.sqrt((u - 0.94) ** 2 + (v - 0.96) ** 2)
    g2 = np.clip(1.0 - d2 / 0.55, 0, 1) ** 2.0
    img = img + (np.array([52, 20, 74], np.float32) - img) * (g2 * 0.5)[..., None]

    r = np.sqrt((u - 0.5) ** 2 + (v - 0.5) ** 2) / 0.7071
    img = img * (1 - 0.15 * np.clip(r, 0, 1) ** 2.0)[..., None]
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8))


def compose():
    atlas = Image.open(ATLAS).convert("RGBA")
    word = atlas.crop(SPRITE)
    word = word.crop(word.split()[3].getbbox())

    canvas = backdrop()
    fw = int(CANVAS * 0.87)
    fh = round(word.height * fw / word.width)
    art = word.resize((fw, fh), Image.LANCZOS)
    x = (CANVAS - fw) // 2
    y = (CANVAS - fh) // 2

    pad = 80
    shadow = Image.new("L", (CANVAS + pad * 2, CANVAS + pad * 2), 0)
    shadow.paste(art.split()[3], (x + pad, y + pad + 10))
    shadow = shadow.filter(ImageFilter.GaussianBlur(26))
    shade = Image.new("RGB", canvas.size, (0, 0, 0))
    canvas.paste(shade, (0, 0),
                 shadow.crop((pad, pad, pad + CANVAS, pad + CANVAS)).point(lambda v: int(v * 0.55)))

    glow = Image.new("L", (CANVAS + pad * 2, CANVAS + pad * 2), 0)
    glow.paste(art.split()[3], (x + pad, y + pad))
    glow = glow.filter(ImageFilter.GaussianBlur(34)).point(lambda v: int(v * 0.5))
    halo = Image.new("RGB", canvas.size, (120, 70, 190))
    canvas.paste(halo, (0, 0), glow.crop((pad, pad, pad + CANVAS, pad + CANVAS)))

    canvas.paste(art, (x, y), art)
    return canvas


def dib(master, size):
    """32bpp bottom-up DIB, the form the player's icon slots already use."""
    im = master.resize((size, size), Image.LANCZOS).convert("RGBA")
    px = im.load()
    xor = bytearray()
    for y in range(size - 1, -1, -1):
        for x in range(size):
            r, g, b, a = px[x, y]
            xor += bytes((b, g, r, a))
    mask = bytes((((size + 31) // 32) * 4) * size)
    header = struct.pack("<IiiHHIIiiII", 40, size, 2 * size, 1, 32, 0,
                         len(xor) + len(mask), 0, 0, 0, 0)
    return header + bytes(xor) + mask


def write_ico(path, blobs):
    out = struct.pack("<HHH", 0, 1, len(blobs))
    offset = 6 + 16 * len(blobs)
    for size, blob in blobs:
        short = 0 if size >= 256 else size
        out += struct.pack("<BBBBHHII", short, short, 0, 0, 1, 32, len(blob), offset)
        offset += len(blob)
    with open(path, "wb") as f:
        f.write(out + b"".join(b for _, b in blobs))


def main():
    master = compose()
    blobs = [(s, dib(master, s)) for s in SIZES]
    write_ico(OUT_ICO, blobs)
    print("wrote", OUT_ICO, os.path.getsize(OUT_ICO), "bytes")

    sheet = Image.new("RGB", (900, 330), (18, 14, 26))
    sheet.paste(master.resize((300, 300), Image.LANCZOS), (20, 15))
    x = 350
    for s in (128, 96, 64, 48, 32, 24, 16):
        sheet.paste(master.resize((s, s), Image.LANCZOS), (x, 15 + (300 - s) // 2))
        x += s + 10
    sheet.save(OUT_PREVIEW)


if __name__ == "__main__":
    main()
