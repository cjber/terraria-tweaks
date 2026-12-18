#!/usr/bin/env python3
"""Rebuild the Terraria Tweaks icons from a pixel grid.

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

# A 30x30 diagonal spanner: a wrapped wooden grip running to an open-ended steel head, centred in a
# 40x40 plain background. The grid is composed from filled shapes, then outlined one pixel wide.
SIZE = 30
HANDLE_FROM = (5.5, 24.5)
HANDLE_TO = (17.0, 13.0)
HEAD_LENGTH = 8.0
HEAD_HALF_WIDTH = 5.0
JAW_HALF_WIDTH = 3.0
JAW_DEPTH = 5.5


def _object() -> list[str]:
    ax, ay = HANDLE_FROM
    bx, by = HANDLE_TO
    dx, dy = bx - ax, by - ay
    length = (dx * dx + dy * dy) ** 0.5
    ux, uy = dx / length, dy / length
    grid = [["."] * SIZE for _ in range(SIZE)]
    for y in range(SIZE):
        for x in range(SIZE):
            px, py = x + 0.5 - ax, y + 0.5 - ay
            along = px * ux + py * uy
            across = -px * uy + py * ux
            if -1.5 <= along <= length and abs(across) <= 2.4:
                # Wood grip: highlight on one edge, shadow on the other.
                grid[y][x] = "V" if across < -1.0 else ("w" if across > 1.0 else "W")
            if length - 1.0 <= along <= length + HEAD_LENGTH and abs(across) <= HEAD_HALF_WIDTH:
                if abs(across) > HEAD_HALF_WIDTH - 1.2 and along > length + HEAD_LENGTH - 1.2:
                    continue  # round off the jaw tips
                if along > length + HEAD_LENGTH - JAW_DEPTH and abs(across) < JAW_HALF_WIDTH:
                    grid[y][x] = "."
                else:
                    grid[y][x] = "L" if across < -2.0 else ("D" if across > 2.0 else "M")
    outline = [row[:] for row in grid]
    for y in range(SIZE):
        for x in range(SIZE):
            if grid[y][x] != ".":
                continue
            for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
                if 0 <= ny < SIZE and 0 <= nx < SIZE and grid[ny][nx] != ".":
                    outline[y][x] = "K"
    return ["".join(row) for row in outline]


OBJECT = _object()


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
