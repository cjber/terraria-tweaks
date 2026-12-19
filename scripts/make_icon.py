#!/usr/bin/env python3
"""Rebuild the Tinkerer's Tweaks icons from the Soap Bar sprite.

The 40x40 grid is the native drawing: the Soap Bar item sprite from make_art.py at native size with a few
hand-placed bubbles around it. icon.png is a 2x nearest-neighbour copy, media/icon-400.png is a 10x
nearest-neighbour copy, and icon_workshop.png is a 12x nearest-neighbour copy (480x480, the Workshop size), and icon_small.png is the central 30x30 crop at native scale. Plain background,
no gradients, glow or anti-aliasing.
"""

from pathlib import Path
from PIL import Image

from make_art import ITEM, PALETTE

ROOT = Path(__file__).resolve().parent.parent
BACKGROUND = (27, 42, 54, 255)

BUBBLE = [
    ".KKK.",
    "KCCCK",
    "KCWCK",
    "KCCCK",
    ".KKK.",
]
BIG_BUBBLE = [
    "..KKKK..",
    ".KCCCCK.",
    "KCWWCCCK",
    "KCWCCCCK",
    "KCCCCCCK",
    "KCCCCCCK",
    ".KCCCCK.",
    "..KKKK..",
]


def _place(canvas: Image.Image, grid: list[str], left: int, top: int) -> None:
    for y, row in enumerate(grid):
        for x, key in enumerate(row):
            if key != ".":
                canvas.putpixel((left + x, top + y), PALETTE[key])


def build() -> Image.Image:
    canvas = Image.new("RGBA", (40, 40), BACKGROUND)
    _place(canvas, ITEM, 8, 15)
    _place(canvas, BIG_BUBBLE, 24, 5)
    _place(canvas, BUBBLE, 10, 8)
    _place(canvas, BUBBLE, 30, 31)
    return canvas


def main() -> None:
    icon = build()
    icon.resize((80, 80), Image.Resampling.NEAREST).save(ROOT / "TweaksForTerraria" / "icon.png")
    icon.crop((5, 5, 35, 35)).resize((30, 30), Image.Resampling.NEAREST).save(
        ROOT / "TweaksForTerraria" / "icon_small.png"
    )
    icon.resize((400, 400), Image.Resampling.NEAREST).save(ROOT / "media" / "icon-400.png")
    icon.resize((480, 480), Image.Resampling.NEAREST).save(ROOT / "TweaksForTerraria" / "icon_workshop.png")
    print("wrote icon.png, icon_small.png, icon_workshop.png and media/icon-400.png")


if __name__ == "__main__":
    main()
