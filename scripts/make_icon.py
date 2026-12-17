#!/usr/bin/env python3
"""Rebuild the Terraria Tweaks icons from a hand-placed pixel grid.

The 40x40 grid is the native drawing. icon.png is a 2x nearest-neighbour copy, media/icon-400.png
is a 10x nearest-neighbour copy, and icon_small.png is the central 30x30 crop at native scale.
No gradients, glow or anti-aliasing.
"""

from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
BACKGROUND = (27, 42, 54, 255)
PALETTE = {
    "K": (17, 25, 33, 255),      # outline
    "D": (73, 90, 106, 255),     # dark steel
    "M": (126, 147, 163, 255),   # mid steel
    "L": (188, 207, 218, 255),   # light steel
    "w": (104, 60, 40, 255),     # grip shadow
    "W": (158, 98, 58, 255),     # grip wood
    "V": (196, 138, 84, 255),    # grip highlight
    ".": BACKGROUND,
}

# A 30x30 upright open-ended wrench with a wrapped grip, centred in a 40x40 plain background.
OBJECT = [
    "..............................",
    "..............................",
    "......KKKK........KKKK........",
    ".....KLLMMK......KMMDDK.......",
    ".....KLMMMDK....KMMDDDK.......",
    ".....KLMMMDK....KMMDDDK.......",
    ".....KLMMMDK....KMMDDDK.......",
    ".....KLMMDKKKKKKKMMDDDK.......",
    ".....KLMMMMMMMMMMMMMDDK.......",
    "......KMMMMMMMMMMMMMDDK.......",
    ".......KKMMMMMMMMMMDKK........",
    "........KKLMMMMMMMMDKK........",
    ".........KLLMMMMMMMMK.........",
    "..........KLLMMMMMMK..........",
    "..........KLLMMMMMDK..........",
    "..........KLLMMMMMDK..........",
    "..........KLLMMMMMDK..........",
    "..........KVVWWWWWK...........",
    "..........KVVWWWWWK...........",
    "..........KVVWWWWwK...........",
    "..........KVWWWWwwK...........",
    "..........KVWWWWwwK...........",
    "..........KWWWWWwwK...........",
    "..........KWWWWwwwK...........",
    "..........KWWWWwwwK...........",
    "...........KWWwwwK............",
    "............KKKKK.............",
    "..............................",
    "..............................",
]


def build() -> Image.Image:
    canvas = Image.new("RGBA", (40, 40), BACKGROUND)
    for y, row in enumerate(OBJECT):
        for x, key in enumerate(row):
            if key != ".":
                canvas.putpixel((x + 5, y + 5), PALETTE[key])
    return canvas


def main() -> None:
    icon = build()
    icon.resize((80, 80), Image.Resampling.NEAREST).save(ROOT / "TerrariaTweaks" / "icon.png")
    icon.crop((5, 5, 35, 35)).resize((30, 30), Image.Resampling.NEAREST).save(
        ROOT / "TerrariaTweaks" / "icon_small.png"
    )
    icon.resize((400, 400), Image.Resampling.NEAREST).save(ROOT / "media" / "icon-400.png")
    print("wrote icon.png, icon_small.png and media/icon-400.png")


if __name__ == "__main__":
    main()
