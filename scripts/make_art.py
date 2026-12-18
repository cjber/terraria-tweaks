#!/usr/bin/env python3
"""Draw the Soap Bar item, the thrown Soap Bar and the Lathered buff icon, pixel by pixel.

Every sprite is an explicit character grid at the game's native size (item 24x16, projectile 14x14, buff 32x32).
No scaling, filters or vanilla textures are involved.
"""

from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
PALETTE = {
    ".": (0, 0, 0, 0),
    "K": (24, 52, 82, 255),     # outline
    "B": (58, 132, 196, 255),   # soap blue
    "b": (36, 94, 156, 255),    # soap shade
    "C": (136, 204, 240, 255),  # soap light
    "W": (240, 248, 255, 255),  # highlight, foam
    "w": (176, 210, 232, 255),  # foam shade
    "P": (250, 250, 255, 255),
}

ITEM = [
    "........................",
    "........................",
    "..KKKKKKKKKKKKKKKKKKKK..",
    ".KCCCCCCCCCCCCCCCCCCCCK.",
    "KCWWWWWWCCCCCCCCCCCCCBBK",
    "KCWCCCCCCCCCCCCCCCCCBBBK",
    "KCCCCCCCCKKKKKKCCCCBBBBK",
    "KCCCCCCCKBBBBBBKCCBBBBbK",
    "KCCCCCCCKBBBBBBKCBBBBBbK",
    "KCCCCCCCCKKKKKKCBBBBBbbK",
    "KBBBBBBBBBBBBBBBBBBBBbbK",
    "KbBBBBBBBBBBBBBBBBBBbbbK",
    ".KbbbbbbbbbbbbbbbbbbbbK.",
    "..KKKKKKKKKKKKKKKKKKKK..",
    "........................",
    "........................",
]

# The thrown bar: smaller, tilted look, with a foam cap.
PROJECTILE = [
    "..............",
    "...KKKKKKKK...",
    "..KCWWWCCCCK..",
    ".KCWCCCCCCBBK.",
    ".KCCCKKKCCBBK.",
    ".KCCKBBBKCBbK.",
    ".KCCKBBBKBBbK.",
    ".KCCCKKKCBBbK.",
    ".KBBBBBBBBBbK.",
    ".KbBBBBBBBbbK.",
    "..KbbbbbbbbK..",
    "...KKKKKKKK...",
    "..............",
    "..............",
]

# Three soap bubbles of different sizes over a small lather bar edge.
BUFF = [
    "................................",
    "................................",
    "................................",
    "..........KKKKKK................",
    "........KKCCCCCCKK..............",
    ".......KCCWWWCCCCCK.............",
    "......KCWWWCCCCCCCCK............",
    "......KCWCCCCCCCCCCK.....KKKK...",
    ".....KCCWCCCCCCCCCCCK..KKCCCCKK.",
    ".....KCCCCCCCCCCCCCCK.KCWWCCCCCK",
    ".....KCCCCCCCCCCCCCCK.KCWCCCCCCK",
    ".....KCCCCCCCCCCCCCCK.KCCCCCCCCK",
    "......KCCCCCCCCCCCCK..KCCCCCCCCK",
    "......KCCCCCCCCCCCCK...KCCCCCCK.",
    ".......KCCCCCCCCCCK.....KKCCKK..",
    "........KKCCCCCCKK........KK....",
    "..........KKKKKK................",
    "................................",
    "...KKKK..........KKKKKK.........",
    "..KCCCCK........KCCCCCCK........",
    ".KCWCCCCK......KCWCCCCCCK.......",
    ".KCCCCCCK......KCCCCCCCCK.......",
    ".KCCCCCCK......KCCCCCCCCK.......",
    "..KCCCCK........KCCCCCCK........",
    "...KKKK..........KKKKKK.........",
    "................................",
    "........KKK.....................",
    ".......KCCCK..........KKK.......",
    ".......KCWCK.........KCCCK......",
    ".......KCCCK.........KCCCK......",
    "........KKK...........KKK.......",
    "................................",
]


def save(grid: list[str], path: Path, size: tuple[int, int]) -> None:
    assert len(grid) == size[1] and all(len(r) == size[0] for r in grid), (path, len(grid), [len(r) for r in grid])
    im = Image.new("RGBA", size, (0, 0, 0, 0))
    for y, row in enumerate(grid):
        for x, key in enumerate(row):
            im.putpixel((x, y), PALETTE[key])
    im.save(path)


def main() -> None:
    save(ITEM, ROOT / "TweaksForTerraria/Content/Items/SoapBar.png", (24, 16))
    save(PROJECTILE, ROOT / "TweaksForTerraria/Content/Projectiles/SoapBarProjectile.png", (14, 14))
    save(BUFF, ROOT / "TweaksForTerraria/Content/Buffs/Lathered.png", (32, 32))
    print("wrote Soap Bar, SoapBarProjectile and Lathered")


if __name__ == "__main__":
    main()
