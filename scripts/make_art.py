#!/usr/bin/env python3
"""Draw the Soap Bar line, the Suds Rink tiles, items, shot and Momentum icon, pixel by pixel.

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
    "G": (232, 188, 72, 255),   # hallowed gold
    "g": (168, 118, 36, 255),   # gold shade
    "S": (170, 180, 194, 255),  # steel
    "s": (104, 114, 132, 255),  # steel shade
    "d": (56, 62, 78, 255),     # steel dark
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


def blank(w: int, h: int) -> list[list[str]]:
    return [["."] * w for _ in range(h)]


def put(g: list[list[str]], x: int, y: int, key: str) -> None:
    g[y][x] = key


def rect(g: list[list[str]], x: int, y: int, w: int, h: int, key: str) -> None:
    for yy in range(y, y + h):
        for xx in range(x, x + w):
            g[yy][xx] = key


def rows(g: list[list[str]]) -> list[str]:
    return ["".join(r) for r in g]


def ring(g: list[list[str]], x: int, y: int, w: int, h: int) -> None:
    """A soap bubble outline with a lit upper-left edge."""
    for xx in range(x + 1, x + w - 1):
        put(g, xx, y, "W")
        put(g, xx, y + h - 1, "w")
    for yy in range(y + 1, y + h - 1):
        put(g, x, yy, "W")
        put(g, x + w - 1, yy, "w")


def interior(bubbles: list[tuple[int, int, int, int]], patches: list[tuple[int, int, int, int]], dots: list[tuple[int, int]]) -> list[str]:
    g = blank(16, 16)
    rect(g, 0, 0, 16, 16, "C")
    for x, y, w, h in patches:
        rect(g, x, y, w, h, "B")
    for x, y, w, h in bubbles:
        ring(g, x, y, w, h)
    for x, y in dots:
        put(g, x, y, "W")
    return rows(g)


BLOCK_CELLS = [
    interior([(3, 2, 5, 4), (9, 8, 5, 4)], [(11, 3, 2, 2), (2, 10, 2, 2)], [(12, 13), (6, 9), (13, 6)]),
    # edge overlays: top, bottom, left, right
    None, None, None, None,
    interior([(8, 1, 4, 4), (2, 8, 5, 5)], [(2, 2, 2, 2), (12, 11, 2, 2)], [(5, 5), (13, 8), (10, 13)]),
    interior([(1, 3, 4, 4), (7, 9, 5, 4)], [(10, 3, 3, 2), (2, 12, 2, 2)], [(8, 2), (13, 6), (4, 10)]),
]


def block_sheet() -> list[str]:
    cells = list(BLOCK_CELLS)
    top = blank(16, 16)
    rect(top, 0, 0, 16, 1, "K")
    rect(top, 0, 1, 16, 1, "W")
    bottom = blank(16, 16)
    rect(bottom, 0, 14, 16, 1, "b")
    rect(bottom, 0, 15, 16, 1, "K")
    left = blank(16, 16)
    rect(left, 0, 0, 1, 16, "K")
    rect(left, 1, 0, 1, 16, "w")
    right = blank(16, 16)
    rect(right, 14, 0, 1, 16, "b")
    rect(right, 15, 0, 1, 16, "K")
    cells[1], cells[2], cells[3], cells[4] = rows(top), rows(bottom), rows(left), rows(right)
    return [row for cell in cells for row in cell]


def platform_sheet() -> list[str]:
    middle = blank(16, 16)
    rect(middle, 0, 0, 16, 1, "K")
    rect(middle, 0, 1, 16, 1, "W")
    rect(middle, 0, 2, 16, 2, "C")
    rect(middle, 0, 4, 16, 1, "b")
    rect(middle, 0, 5, 16, 1, "K")
    for x, y in [(3, 2), (4, 3), (10, 2), (13, 3)]:
        put(middle, x, y, "W")
    left = [row[:] for row in middle]
    for y in range(6):
        put(left, 0, y, "K")
    put(left, 0, 0, ".")
    put(left, 0, 5, ".")
    put(left, 1, 1, "W")
    right = [row[:] for row in middle]
    for y in range(6):
        put(right, 15, y, "K")
    put(right, 15, 0, ".")
    put(right, 15, 5, ".")
    return rows(middle) + rows(left) + rows(right)


def block_item() -> list[str]:
    g = blank(16, 16)
    rect(g, 1, 1, 14, 14, "C")
    rect(g, 1, 12, 14, 3, "B")
    rect(g, 12, 1, 3, 14, "B")
    rect(g, 1, 14, 14, 1, "b")
    rect(g, 14, 1, 1, 14, "b")
    rect(g, 2, 2, 12, 1, "W")
    rect(g, 2, 2, 1, 10, "W")
    ring(g, 4, 4, 5, 4)
    put(g, 10, 9, "W")
    put(g, 6, 11, "W")
    for x in range(1, 15):
        put(g, x, 0, "K")
        put(g, x, 15, "K")
    for y in range(1, 15):
        put(g, 0, y, "K")
        put(g, 15, y, "K")
    return rows(g)


def platform_item() -> list[str]:
    g = blank(16, 16)
    rect(g, 0, 5, 16, 6, "C")
    rect(g, 0, 5, 16, 1, "K")
    rect(g, 0, 10, 16, 1, "K")
    rect(g, 1, 6, 14, 1, "W")
    rect(g, 0, 9, 16, 1, "b")
    put(g, 0, 5, ".")
    put(g, 15, 5, ".")
    put(g, 0, 10, ".")
    put(g, 15, 10, ".")
    for y in range(6, 10):
        put(g, 0, y, "K")
        put(g, 15, y, "K")
    for x, y in [(4, 7), (5, 8), (10, 7), (12, 8)]:
        put(g, x, y, "W")
    return rows(g)


def launcher() -> list[str]:
    g = blank(40, 20)
    # Barrel: a wide steel tube with a gold muzzle ring.
    rect(g, 17, 7, 20, 7, "K")
    rect(g, 18, 8, 18, 5, "S")
    rect(g, 18, 8, 18, 1, "W")
    rect(g, 18, 11, 18, 2, "s")
    rect(g, 36, 6, 3, 9, "K")
    rect(g, 36, 7, 2, 7, "G")
    rect(g, 36, 12, 2, 2, "g")
    rect(g, 37, 8, 1, 4, "d")
    # Receiver and soap magazine on top.
    rect(g, 5, 5, 14, 11, "K")
    rect(g, 6, 6, 12, 9, "s")
    rect(g, 6, 6, 12, 2, "S")
    rect(g, 6, 13, 12, 2, "d")
    rect(g, 9, 2, 8, 4, "K")
    rect(g, 10, 3, 6, 3, "C")
    rect(g, 10, 3, 6, 1, "W")
    rect(g, 14, 4, 2, 2, "B")
    ring(g, 11, 6, 4, 3)
    # Gold bands.
    rect(g, 22, 7, 2, 7, "K")
    rect(g, 22, 8, 2, 5, "G")
    rect(g, 22, 11, 2, 2, "g")
    rect(g, 30, 7, 2, 7, "K")
    rect(g, 30, 8, 2, 5, "G")
    rect(g, 30, 11, 2, 2, "g")
    # Stock and grip.
    rect(g, 1, 7, 5, 9, "K")
    rect(g, 2, 8, 3, 7, "B")
    rect(g, 2, 8, 3, 1, "C")
    rect(g, 9, 16, 5, 4, "K")
    rect(g, 10, 16, 3, 3, "b")
    rect(g, 10, 16, 3, 1, "B")
    return rows(g)


SHOT = [
    "....KKKKKK....",
    "..KKCCCCCCKK..",
    ".KCCWWCCCCCCK.",
    ".KCWWCCCCCCCBK",
    "KCWCCKKKKKKCBK",
    "KCWCKCCCCCCKBK",
    "KCCCKCWWCBBKBK",
    "KCCCKBBBBBbKBK",
    "KCCCKKKKKKKCBK",
    ".KCCCCCCCCCBbK",
    ".KBCCCCCCCBBK.",
    "..KKBBBBBBbKK.",
    "....KKKKKK....",
    "..............",
]


def momentum_icon() -> list[str]:
    g = blank(32, 32)
    def chevron(x0: int, y0: int, key: str, edge: str) -> None:
        for k in range(7):
            for dy in (0, 1):
                put(g, x0 + k, y0 + k + dy, edge if dy == 1 else key)
                put(g, x0 + k, y0 + 13 - k - dy, edge if dy == 1 else key)
            put(g, x0 + k + 1, y0 + k, "K")
            put(g, x0 + k + 1, y0 + 13 - k, "K")
    chevron(5, 8, "C", "B")
    chevron(12, 8, "C", "B")
    chevron(19, 8, "W", "C")
    # Speed streaks behind the chevrons.
    for x in range(1, 9):
        put(g, x, 6, "w" if x > 3 else ".")
    for x in range(2, 10):
        put(g, x, 25, "w" if x > 4 else ".")
    for x in range(0, 5):
        put(g, x, 15, "C")
        put(g, x, 16, "B")
    # Soap bubbles drifting off the top.
    ring(g, 22, 1, 5, 5)
    ring(g, 27, 20, 4, 4)
    put(g, 14, 3, "W")
    put(g, 16, 27, "W")
    return rows(g)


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
    items = ROOT / "TweaksForTerraria/Content/Items"
    save(block_item(), items / "SlickSoapBlock.png", (16, 16))
    save(platform_item(), items / "SlickSoapPlatform.png", (16, 16))
    save(launcher(), items / "SoapBarLauncher.png", (40, 20))
    save(SHOT, ROOT / "TweaksForTerraria/Content/Projectiles/SoapBarShot.png", (14, 14))
    save(momentum_icon(), ROOT / "TweaksForTerraria/Content/Buffs/Momentum.png", (32, 32))
    save(block_sheet(), ROOT / "TweaksForTerraria/Content/Tiles/SlickSoapBlock.png", (16, 112))
    save(platform_sheet(), ROOT / "TweaksForTerraria/Content/Tiles/SlickSoapPlatform.png", (16, 48))
    print("wrote the Soap Bar line and the Suds Rink art")


if __name__ == "__main__":
    main()
