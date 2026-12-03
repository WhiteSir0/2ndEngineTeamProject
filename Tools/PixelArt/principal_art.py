import argparse
import math
import os
import sys

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

from pixelpng import Canvas, hex_color

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DEFAULT_OUTPUT = os.path.join(PROJECT_ROOT, "Assets", "SSW", "Art", "Play")

BLACK = hex_color("#000000")
OUTLINE = hex_color("#10101A")
WHITE = hex_color("#FFFFFF")

SKIN_SPEC = hex_color("#FFF4E4")
SKIN_LIGHT = hex_color("#FFE4C4")
SKIN_BASE = hex_color("#F4C696")
SKIN_MID = hex_color("#D89462")
SKIN_DARK = hex_color("#A45E3A")
SKIN_FLUSH = hex_color("#E4927A")

HAIR_LIGHT = hex_color("#EEF2F8")
HAIR_BASE = hex_color("#B8C2CE")
HAIR_MID = hex_color("#7C8698")
HAIR_DARK = hex_color("#464C5E")

BROW_DARK = hex_color("#1E202C")
BROW_MID = hex_color("#484C5C")

SUIT_LIGHT = hex_color("#565E78")
SUIT_BASE = hex_color("#323850")
SUIT_DARK = hex_color("#1A1E32")
SHIRT_SHADOW = hex_color("#C4CCD8")

TIE_LIGHT = hex_color("#FF5858")
TIE_BASE = hex_color("#CE1A24")
TIE_DARK = hex_color("#7A0C16")

GOLD_LIGHT = hex_color("#FFF2A0")
GOLD_BASE = hex_color("#F8D448")
GOLD_DARK = hex_color("#B8841C")
GOLD_DEEP = hex_color("#6C4C0C")

GLASS_RIM = hex_color("#181A28")
GLASS_TOP = hex_color("#4A5064")
LENS_TINT = hex_color("#E2F3FF")
LENS_SHADE = hex_color("#B6DAF4")
LENS_GLARE = hex_color("#9ED6FF")

MOUTH_DARK = hex_color("#4A0E16")
MOUTH_MID = hex_color("#9E2832")
MOUTH_LINE = hex_color("#7A382E")

SWEAT_OUTLINE = hex_color("#102A4C")
SWEAT_DARK = hex_color("#1878C8")
SWEAT_BASE = hex_color("#78D2FF")

BG_CALM_LIGHT = hex_color("#26365A")
BG_CALM_BASE = hex_color("#1B2744")
BG_CALM_DARK = hex_color("#131C32")

BG_ANGRY_LIGHT = hex_color("#4C1C2A")
BG_ANGRY_BASE = hex_color("#36121E")
BG_ANGRY_DARK = hex_color("#220A12")

BG_EXPOSED_LIGHT = hex_color("#224046")
BG_EXPOSED_BASE = hex_color("#183034")
BG_EXPOSED_DARK = hex_color("#102024")

BG_HURT_LIGHT = hex_color("#6A1A20")
BG_HURT_BASE = hex_color("#4C1016")
BG_HURT_DARK = hex_color("#30080C")

REC_BRIGHT = hex_color("#FF6868")
REC_RED = hex_color("#D82020")
REC_DARK = hex_color("#7A1014")

STAMP_LIGHT = hex_color("#F43C38")
STAMP_BASE = hex_color("#D2161A")
STAMP_DARK = hex_color("#960C12")
STAMP_RIM = hex_color("#5C080E")

TARGET_RED = hex_color("#DC1818")
TOOLTIP_YELLOW = hex_color("#FFFFE1")

WARN_LIGHT = hex_color("#FFF4A8")
WARN_YELLOW = hex_color("#FFFF00")
WARN_MID = hex_color("#F8D850")
WARN_SHADOW = hex_color("#C89828")

NAVY = hex_color("#000080")
NAVY_DEEP = hex_color("#000054")
TITLE_BLUE = hex_color("#1084D0")
SKY_BLUE = hex_color("#8CCBF4")

PORTRAIT_WIDTH = 40
PORTRAIT_HEIGHT = 48

HEAD_SPANS = (
    (4, 17, 22),
    (5, 14, 25),
    (6, 12, 27),
    (7, 11, 28),
    (8, 11, 28),
    (9, 10, 29),
    (10, 10, 29),
    (11, 10, 29),
    (12, 10, 29),
    (13, 10, 29),
    (14, 10, 29),
    (15, 10, 29),
    (16, 10, 29),
    (17, 10, 29),
    (18, 10, 29),
    (19, 10, 29),
    (20, 10, 29),
    (21, 10, 29),
    (22, 11, 28),
    (23, 11, 28),
    (24, 11, 28),
    (25, 11, 28),
    (26, 12, 27),
    (27, 12, 27),
    (28, 13, 26),
    (29, 14, 25),
    (30, 16, 23),
)

SHOULDER_SPANS = (
    (35, 12, 27),
    (36, 9, 30),
    (37, 7, 32),
    (38, 5, 34),
    (39, 4, 35),
    (40, 3, 36),
    (41, 2, 37),
    (42, 2, 37),
    (43, 1, 38),
    (44, 1, 38),
    (45, 1, 38),
    (46, 1, 38),
    (47, 1, 38),
)

HAIR_LEFT = (
    (9, 10, 12),
    (10, 9, 12),
    (11, 9, 11),
    (12, 9, 11),
    (13, 9, 11),
    (14, 9, 11),
    (15, 9, 11),
    (16, 10, 11),
    (17, 10, 11),
)

HAIR_RIGHT = (
    (9, 27, 29),
    (10, 27, 30),
    (11, 28, 30),
    (12, 28, 30),
    (13, 28, 30),
    (14, 28, 30),
    (15, 28, 30),
    (16, 28, 29),
    (17, 28, 29),
)

MUSTACHE_GRID = (
    "..LLLLLLLL..",
    ".LBBBBBBBBS.",
    "SBSSSSSSSBSS",
)

SWEAT_GRID = (
    "..O..",
    "..O..",
    ".OWO.",
    ".OBO.",
    "OWBBO",
    "OBBDO",
    "OBDDO",
    ".ODO.",
    "..O..",
)

BAN_GLYPH = (
    "XX...XX..XX..",
    "XX...XX..XX..",
    "XX...XX..XX..",
    "XXXXXXX..XX..",
    "XXXXXXX..XXXX",
    "XX...XX..XXXX",
    "XX...XX..XX..",
    "XXXXXXX..XX..",
    "XXXXXXX..XX..",
    ".........XX..",
    ".XX..........",
    ".XX..........",
    ".XX..........",
    ".XXXXXXXXXXX.",
    ".XXXXXXXXXXX.",
)

RYEO_GLYPH = (
    "..........XX.",
    "XXXXXXX...XX.",
    "XXXXXXX...XX.",
    ".....XX...XX.",
    ".....XX.XXXX.",
    ".....XX.XXXX.",
    "XXXXXXX...XX.",
    "XXXXXXX...XX.",
    "XX......XXXX.",
    "XX......XXXX.",
    "XX........XX.",
    "XX........XX.",
    "XXXXXXX...XX.",
    "XXXXXXX...XX.",
    "..........XX.",
)

WARN_ICON_GRID = (
    "................",
    ".......KK.......",
    "......KllK......",
    "......KlYK......",
    ".....KlYYOK.....",
    ".....KlKKOK.....",
    "....KlYKKYOK....",
    "....KlYKKYOK....",
    "...KlYYKKYMOK...",
    "...KlYYKKYMOK...",
    "..KlYYYYYYMMOK..",
    "..KlYYMKKMMOOK..",
    ".KlYYMMKKMMMOOK.",
    ".KOOOOOOOOOOOOK.",
    ".KKKKKKKKKKKKKK.",
    "..K.K.K.K.K.K.K.",
)

WORD_TAIL_GRID = (
    "KYYYYYK",
    "KYYYYK.",
    "KYYYK..",
    "KYYK...",
    "KYK....",
    "KK.....",
)

STAMP_CHIPS = (
    (12, 2), (13, 2), (29, 3), (38, 10), (41, 18), (41, 19),
    (39, 31), (31, 39), (30, 40), (16, 41), (6, 34), (3, 26),
    (2, 17), (5, 9), (21, 1), (22, 42),
)

STAMP_DRY_VOIDS = (
    (10, 5), (17, 3), (26, 3), (35, 8), (39, 15), (39, 24),
    (36, 33), (27, 39), (19, 40), (9, 36), (5, 29), (4, 21),
    (6, 12), (15, 7), (31, 9), (12, 34), (32, 34),
    (11, 11), (28, 11), (14, 32), (30, 32),
)


def paint_curtain_background(canvas, palette):
    light, base, dark = palette
    for y in range(canvas.height):
        for x in range(canvas.width):
            fold = (x + 2) % 8
            if fold in (0, 1):
                color = dark
            elif fold == 4:
                color = light
            else:
                color = base
            if y >= 34 and (x + y) % 2 == 0 and color == light:
                color = base
            if y >= 40 and (x + y) % 2 == 0 and color == base:
                color = dark
            canvas.set(x, y, color)


def outline_cells(canvas, cells, color):
    for x, y in cells:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, ny = x + ox, y + oy
            if (nx, ny) not in cells and canvas.inside(nx, ny):
                canvas.set(nx, ny, color)


def build_suit(canvas, dx, dy):
    suit_cells = set()
    for y, x0, x1 in SHOULDER_SPANS:
        for x in range(x0, x1 + 1):
            px, py = x + dx, y + dy
            if canvas.inside(px, py):
                suit_cells.add((px, py))

    outline_cells(canvas, suit_cells, OUTLINE)

    for px, py in suit_cells:
        x = px - dx
        y = py - dy
        if y <= 37 and x < 20:
            color = SUIT_LIGHT
        elif y == 38 and x < 14:
            color = SUIT_LIGHT
        elif x >= 27 and y >= 40:
            color = SUIT_DARK
        elif x <= 5 and y >= 43:
            color = SUIT_DARK
        else:
            color = SUIT_BASE
        canvas.set(px, py, color)

    for y in range(36, 48):
        half = max(1, 5 - (y - 36) // 2)
        for x in range(20 - half, 20 + half):
            px, py = x + dx, y + dy
            if canvas.inside(px, py):
                color = SHIRT_SHADOW if (x == 20 + half - 1 or y == 36) else WHITE
                canvas.set(px, py, color)

    lapel_left = ((13, 35), (14, 36), (14, 37), (15, 38), (15, 39), (16, 40), (16, 41), (17, 42), (17, 43), (18, 44), (18, 45))
    lapel_right = ((26, 35), (25, 36), (25, 37), (24, 38), (24, 39), (23, 40), (23, 41), (22, 42), (22, 43), (21, 44), (21, 45))
    for lx, ly in lapel_left:
        canvas.set(lx + dx, ly + dy, SUIT_DARK)
        canvas.set(lx - 1 + dx, ly + dy, SUIT_LIGHT)
    for rx, ry in lapel_right:
        canvas.set(rx + dx, ry + dy, SUIT_DARK)
        canvas.set(rx + 1 + dx, ry + dy, SUIT_LIGHT)

    canvas.fill_rect(18 + dx, 36 + dy, 4, 2, TIE_BASE)
    canvas.set(18 + dx, 36 + dy, TIE_LIGHT)
    canvas.set(19 + dx, 36 + dy, TIE_LIGHT)
    canvas.set(21 + dx, 37 + dy, TIE_DARK)
    canvas.hline(18 + dx, 21 + dx, 38 + dy, TIE_DARK)

    for y in range(39, 48):
        left_x = 18 if y < 44 else 17
        right_x = 21 if y < 44 else 22
        for x in range(left_x, right_x + 1):
            if x == left_x:
                color = TIE_LIGHT if y < 46 else TIE_BASE
            elif x == right_x:
                color = TIE_DARK
            else:
                color = TIE_BASE
            canvas.set(x + dx, y + dy, color)

    canvas.set(18 + dx, 42 + dy, GOLD_LIGHT)
    canvas.set(19 + dx, 42 + dy, GOLD_BASE)
    canvas.set(20 + dx, 42 + dy, GOLD_BASE)
    canvas.set(21 + dx, 42 + dy, GOLD_DARK)

    canvas.set(27 + dx, 40 + dy, GOLD_LIGHT)
    canvas.set(28 + dx, 40 + dy, GOLD_BASE)
    canvas.set(27 + dx, 41 + dy, GOLD_BASE)
    canvas.set(28 + dx, 41 + dy, GOLD_DARK)


def build_neck(canvas, dx, dy):
    neck_cells = set()
    for y in range(31, 36):
        for x in range(16, 24):
            neck_cells.add((x + dx, y + dy))
    outline_cells(canvas, neck_cells, OUTLINE)
    for y in range(31, 36):
        for x in range(16, 24):
            if y == 31:
                color = SKIN_DARK
            elif y == 32 or x >= 22 or x == 16:
                color = SKIN_MID
            else:
                color = SKIN_BASE
            canvas.set(x + dx, y + dy, color)

    for x in (15, 16, 23, 24):
        canvas.set(x + dx, 34 + dy, OUTLINE)
    canvas.fill_rect(15 + dx, 35 + dy, 3, 2, WHITE)
    canvas.fill_rect(22 + dx, 35 + dy, 3, 2, WHITE)
    canvas.set(17 + dx, 36 + dy, SHIRT_SHADOW)
    canvas.set(22 + dx, 36 + dy, SHIRT_SHADOW)


def build_head_base(canvas, dx, dy, jaw_drop, mood):
    head_cells = set()
    for y, x0, x1 in HEAD_SPANS:
        for x in range(x0, x1 + 1):
            head_cells.add((x + dx, y + dy))
    if jaw_drop > 0:
        for x in range(16, 24):
            head_cells.add((x + dx, 31 + dy))
        for x in range(14, 26):
            head_cells.add((x + dx, 30 + dy))

    ear_cells = set()
    for y in range(17, 23):
        ear_cells.add((9 + dx, y + dy))
        ear_cells.add((30 + dx, y + dy))
    for y in range(18, 22):
        ear_cells.add((8 + dx, y + dy))
        ear_cells.add((31 + dx, y + dy))

    hair_cells = set()
    for y, x0, x1 in HAIR_LEFT + HAIR_RIGHT:
        for x in range(x0, x1 + 1):
            hair_cells.add((x + dx, y + dy))

    all_cells = head_cells | ear_cells | hair_cells
    outline_cells(canvas, all_cells, OUTLINE)

    for px, py in ear_cells:
        x = px - dx
        y = py - dy
        if y == 22 or x == 31:
            color = SKIN_MID
        elif x in (9, 30) and y in (19, 20):
            color = SKIN_MID
        else:
            color = SKIN_BASE
        canvas.set(px, py, color)

    for px, py in head_cells:
        x = px - dx
        y = py - dy
        if y <= 9 and 13 <= x <= 21:
            color = SKIN_LIGHT
        elif y >= 28 + jaw_drop or x >= 27:
            color = SKIN_MID
        elif y >= 26 + jaw_drop and (x <= 13 or x >= 25):
            color = SKIN_MID
        elif x == 10 and y >= 19:
            color = SKIN_MID
        else:
            color = SKIN_BASE
        if mood == "angry" and 11 <= y <= 13 and (11 <= x <= 14 or 25 <= x <= 28):
            color = SKIN_FLUSH
        canvas.set(px, py, color)

    for x, y in ((15, 6), (16, 6), (17, 6), (14, 7), (15, 7), (16, 7), (14, 8), (15, 8)):
        canvas.set(x + dx, y + dy, SKIN_SPEC)
    canvas.set(15 + dx, 6 + dy, WHITE)
    canvas.set(16 + dx, 6 + dy, WHITE)

    for y in range(12, 16):
        canvas.set(28 + dx, y + dy, SKIN_MID)
    canvas.hline(16 + dx, 23 + dx, 29 + jaw_drop + dy, SKIN_MID)
    canvas.hline(17 + dx, 22 + dx, 30 + jaw_drop + dy, SKIN_DARK if jaw_drop == 0 else SKIN_MID)

    for px, py in hair_cells:
        x = px - dx
        y = py - dy
        if y <= 10 or (x <= 10 and y <= 12):
            color = HAIR_LIGHT
        elif y >= 15 or x == 30:
            color = HAIR_MID
        elif y == 14 and x in (11, 28):
            color = HAIR_DARK
        else:
            color = HAIR_BASE
        canvas.set(px, py, color)

    canvas.set(13 + dx, 6 + dy, HAIR_BASE)
    canvas.set(14 + dx, 5 + dy, HAIR_LIGHT)
    canvas.set(26 + dx, 6 + dy, HAIR_MID)
    canvas.set(25 + dx, 5 + dy, HAIR_BASE)


def paint_glasses_and_eyes(canvas, dx, dy, mood):
    tilt = 1 if mood == "hurt" else 0
    left_y = 16 + dy
    right_y = 16 + dy + tilt

    canvas.set(10 + dx, left_y + 1, GLASS_RIM)
    canvas.set(29 + dx, right_y + 1, GLASS_RIM)

    for side, gx, gy in ((-1, 11 + dx, left_y), (1, 21 + dx, right_y)):
        canvas.rect_outline(gx, gy, 8, 5, GLASS_RIM)
        canvas.hline(gx + 1, gx + 6, gy, GLASS_TOP)
        canvas.fill_rect(gx + 1, gy + 1, 6, 3, LENS_TINT)
        canvas.hline(gx + 1, gx + 6, gy + 3, LENS_SHADE)

        if mood == "hurt":
            if side < 0:
                for ex, ey in ((2, 1), (3, 1), (4, 2), (3, 3), (2, 3)):
                    canvas.set(gx + ex, gy + ey, OUTLINE)
            else:
                for ex, ey in ((5, 1), (4, 1), (3, 2), (4, 3), (5, 3)):
                    canvas.set(gx + ex, gy + ey, OUTLINE)
            canvas.set(gx + 1, gy + 1, WHITE)
            canvas.set(gx + 6, gy + 1, WHITE if side < 0 else LENS_TINT)
        elif mood == "angry":
            canvas.fill_rect(gx + 1, gy + 1, 6, 1, LENS_SHADE)
            canvas.set(gx + 1, gy + 1, WHITE)
            canvas.set(gx + 2, gy + 1, WHITE)
            canvas.set(gx + 1, gy + 2, WHITE)
            canvas.set(gx + 2, gy + 2, LENS_GLARE)
            px = gx + 3 if side < 0 else gx + 3
            canvas.fill_rect(px, gy + 2, 2, 2, OUTLINE)
            canvas.set(gx + (5 if side < 0 else 2), gy + 2, WHITE)
            canvas.hline(gx + (4 if side < 0 else 1), gx + (6 if side < 0 else 3), gy + 1, BROW_DARK)
        elif mood == "exposed":
            canvas.fill_rect(gx + 1, gy + 1, 6, 3, WHITE)
            canvas.hline(gx + 1, gx + 6, gy + 3, LENS_TINT)
            canvas.set(gx + 3, gy + 2, OUTLINE)
            canvas.set(gx + 4, gy + 2, OUTLINE)
            canvas.set(gx + 1, gy + 1, LENS_TINT)
        else:
            canvas.fill_rect(gx + 1, gy + 1, 6, 3, WHITE)
            canvas.hline(gx + 1, gx + 6, gy + 3, LENS_TINT)
            canvas.set(gx + 1, gy + 1, LENS_TINT)
            canvas.set(gx + 1, gy + 2, LENS_GLARE)
            canvas.fill_rect(gx + 3, gy + 1, 2, 2, OUTLINE)
            canvas.set(gx + 3, gy + 1, BROW_MID)

    canvas.set(19 + dx, left_y + 1, GLASS_RIM)
    canvas.set(20 + dx, left_y + 1 + tilt, GLASS_RIM)
    canvas.set(19 + dx, left_y + 2, SKIN_MID)
    canvas.set(20 + dx, left_y + 2, SKIN_MID)


def paint_brows(canvas, dx, dy, mood):
    if mood == "angry":
        left_points = ((11, 12), (12, 12), (13, 13), (14, 13), (15, 14), (16, 14), (17, 15), (18, 15))
        right_points = ((28, 12), (27, 12), (26, 13), (25, 13), (24, 14), (23, 14), (22, 15), (21, 15))
        for bx, by in left_points + right_points:
            canvas.set(bx + dx, by + dy, BROW_DARK)
            canvas.set(bx + dx, by + 1 + dy, BROW_DARK)
        canvas.set(12 + dx, 12 + dy, BROW_MID)
        canvas.set(27 + dx, 12 + dy, BROW_MID)
        canvas.set(19 + dx, 14 + dy, SKIN_DARK)
        canvas.set(20 + dx, 14 + dy, SKIN_DARK)
        canvas.set(19 + dx, 15 + dy, SKIN_MID)
    elif mood == "exposed":
        left_points = ((12, 14), (13, 14), (14, 13), (15, 13), (16, 12), (17, 12))
        right_points = ((27, 14), (26, 14), (25, 13), (24, 13), (23, 12), (22, 12))
        for bx, by in left_points + right_points:
            canvas.set(bx + dx, by + dy, BROW_DARK)
            canvas.set(bx + dx, by + 1 + dy, BROW_MID)
        canvas.hline(17 + dx, 22 + dx, 11 + dy, SKIN_MID)
    elif mood == "hurt":
        left_points = ((12, 13), (13, 13), (14, 14), (15, 14), (16, 15), (17, 15))
        right_points = ((27, 14), (26, 14), (25, 15), (24, 15), (23, 16), (22, 16))
        for bx, by in left_points + right_points:
            canvas.set(bx + dx, by + dy, BROW_DARK)
    else:
        for bx in range(12, 18):
            by = 13 if bx <= 15 else 14
            canvas.set(bx + dx, by + dy, BROW_DARK)
            canvas.set(bx + dx, by + 1 + dy, BROW_MID if bx <= 13 else BROW_DARK)
        for bx in range(22, 28):
            by = 13 if bx >= 24 else 14
            canvas.set(bx + dx, by + dy, BROW_DARK)
            canvas.set(bx + dx, by + 1 + dy, BROW_MID if bx >= 26 else BROW_DARK)
        canvas.set(19 + dx, 14 + dy, SKIN_MID)


def paint_nose_mustache_mouth(canvas, dx, dy, mood, talking):
    canvas.set(19 + dx, 20 + dy, SKIN_LIGHT)
    canvas.set(19 + dx, 21 + dy, SKIN_LIGHT)
    canvas.set(20 + dx, 20 + dy, SKIN_MID)
    canvas.set(20 + dx, 21 + dy, SKIN_MID)
    canvas.set(20 + dx, 22 + dy, SKIN_MID)
    canvas.set(19 + dx, 22 + dy, SKIN_BASE)
    canvas.set(18 + dx, 22 + dy, SKIN_MID)
    canvas.set(21 + dx, 22 + dy, SKIN_MID)
    canvas.set(19 + dx, 23 + dy, SKIN_DARK)
    canvas.set(20 + dx, 23 + dy, SKIN_DARK)

    mustache_palette = {"L": HAIR_LIGHT, "B": HAIR_BASE, "S": HAIR_MID}
    mustache_y = 23 if talking else 24
    canvas.stamp(MUSTACHE_GRID, mustache_palette, 14 + dx, mustache_y + dy)

    if mood == "hurt":
        canvas.fill_rect(16 + dx, 27 + dy, 8, 3, OUTLINE)
        canvas.hline(17 + dx, 22 + dx, 28 + dy, WHITE)
        canvas.set(19 + dx, 28 + dy, HAIR_BASE)
        canvas.set(21 + dx, 28 + dy, HAIR_BASE)
    elif talking and mood == "angry":
        canvas.fill_rect(16 + dx, 26 + dy, 8, 4, MOUTH_DARK)
        canvas.hline(17 + dx, 22 + dx, 26 + dy, WHITE)
        canvas.hline(17 + dx, 22 + dx, 29 + dy, MOUTH_MID)
        canvas.set(16 + dx, 26 + dy, OUTLINE)
        canvas.set(23 + dx, 26 + dy, OUTLINE)
        canvas.set(16 + dx, 29 + dy, OUTLINE)
        canvas.set(23 + dx, 29 + dy, OUTLINE)
    elif talking and mood == "exposed":
        canvas.fill_rect(18 + dx, 26 + dy, 4, 3, MOUTH_DARK)
        canvas.hline(18 + dx, 21 + dx, 28 + dy, MOUTH_MID)
        canvas.set(17 + dx, 27 + dy, MOUTH_LINE)
        canvas.set(22 + dx, 27 + dy, MOUTH_LINE)
    elif talking:
        canvas.fill_rect(17 + dx, 26 + dy, 6, 3, MOUTH_DARK)
        canvas.hline(18 + dx, 21 + dx, 26 + dy, WHITE)
        canvas.hline(18 + dx, 21 + dx, 28 + dy, MOUTH_MID)
    elif mood == "angry":
        canvas.hline(17 + dx, 22 + dx, 27 + dy, MOUTH_DARK)
        canvas.set(16 + dx, 28 + dy, MOUTH_LINE)
        canvas.set(23 + dx, 28 + dy, MOUTH_LINE)
    elif mood == "exposed":
        canvas.hline(18 + dx, 21 + dx, 27 + dy, MOUTH_DARK)
        canvas.set(17 + dx, 28 + dy, MOUTH_LINE)
        canvas.set(22 + dx, 28 + dy, MOUTH_LINE)
    else:
        canvas.hline(17 + dx, 22 + dx, 27 + dy, MOUTH_LINE)
        canvas.set(16 + dx, 27 + dy, SKIN_MID)
        canvas.set(23 + dx, 27 + dy, SKIN_MID)


def paint_mood_accents(canvas, mood, talking):
    if mood == "exposed":
        sweat_palette = {"O": SWEAT_OUTLINE, "W": WHITE, "B": SWEAT_BASE, "D": SWEAT_DARK}
        canvas.stamp(SWEAT_GRID, sweat_palette, 31, 9 if talking else 7)
    elif mood == "hurt":
        for x, y in ((3, 3), (4, 4), (5, 5), (8, 2), (8, 3), (8, 4), (2, 7), (3, 7), (4, 7)):
            canvas.set(x, y, WHITE)
        for x, y in ((6, 6), (8, 5), (5, 7)):
            canvas.set(x, y, GOLD_BASE)
    else:
        canvas.fill_rect(35, 3, 2, 2, REC_DARK if talking else REC_RED)
        if not talking:
            canvas.set(35, 3, REC_BRIGHT)


def principal_face_frame(mood, talking):
    canvas = Canvas(PORTRAIT_WIDTH, PORTRAIT_HEIGHT)
    bg_map = {
        "calm": (BG_CALM_LIGHT, BG_CALM_BASE, BG_CALM_DARK),
        "angry": (BG_ANGRY_LIGHT, BG_ANGRY_BASE, BG_ANGRY_DARK),
        "exposed": (BG_EXPOSED_LIGHT, BG_EXPOSED_BASE, BG_EXPOSED_DARK),
        "hurt": (BG_HURT_LIGHT, BG_HURT_BASE, BG_HURT_DARK),
    }
    paint_curtain_background(canvas, bg_map[mood])
    dx = 2 if mood == "hurt" else 0
    dy = 1 if mood == "hurt" else 0
    jaw_drop = 1 if talking else 0
    build_suit(canvas, dx, dy)
    build_neck(canvas, dx, dy)
    build_head_base(canvas, dx, dy, jaw_drop, mood)
    paint_glasses_and_eyes(canvas, dx, dy, mood)
    paint_brows(canvas, dx, dy, mood)
    paint_nose_mustache_mouth(canvas, dx, dy, mood, talking)
    paint_mood_accents(canvas, mood, talking)
    return canvas


def principal_face_frames():
    specs = (
        ("calm", False),
        ("calm", True),
        ("angry", False),
        ("angry", True),
        ("exposed", False),
        ("exposed", True),
        ("hurt", False),
    )
    return [principal_face_frame(mood, talking) for mood, talking in specs]


def principal_stamp():
    size = 44
    cx = 21.5
    cy = 21.5
    canvas = Canvas(size, size)

    chip_set = set(STAMP_CHIPS)
    dry_set = set(STAMP_DRY_VOIDS)

    ring_ink = set()
    for y in range(size):
        for x in range(size):
            if (x, y) in chip_set or (x, y) in dry_set:
                continue
            dist = math.hypot(x + 0.5 - cx, y + 0.5 - cy)
            if 18.0 <= dist <= 21.1:
                ring_ink.add((x, y))
            elif 15.1 <= dist <= 16.2:
                ring_ink.add((x, y))
            elif dist < 15.1 and y in (11, 32):
                ring_ink.add((x, y))

    for ox, oy in ((15, 8), (21, 7), (22, 7), (21, 8), (22, 8), (21, 9), (22, 9), (20, 8), (23, 8), (28, 8)):
        ring_ink.add((ox, oy))
    for ox, oy in ((15, 35), (16, 35), (21, 35), (22, 35), (27, 35), (28, 35)):
        ring_ink.add((ox, oy))

    glyph_ink = set()
    for row_index, row in enumerate(BAN_GLYPH):
        for col_index, ch in enumerate(row):
            if ch == "X":
                glyph_ink.add((8 + col_index, 14 + row_index))
    for row_index, row in enumerate(RYEO_GLYPH):
        for col_index, ch in enumerate(row):
            if ch == "X":
                glyph_ink.add((23 + col_index, 14 + row_index))

    dry_glyphs = {(9, 17), (14, 27), (25, 15), (34, 22)}
    glyph_ink -= dry_glyphs

    all_ink = ring_ink | glyph_ink

    for x, y in ring_ink:
        dist = math.hypot(x + 0.5 - cx, y + 0.5 - cy)
        if dist >= 20.1:
            for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, ny = x + ox, y + oy
                if (nx, ny) not in all_ink and (nx, ny) not in chip_set and canvas.inside(nx, ny):
                    if math.hypot(nx + 0.5 - cx, ny + 0.5 - cy) > 20.8:
                        canvas.set(nx, ny, STAMP_RIM)

    for x, y in glyph_ink:
        nx, ny = x + 1, y + 1
        if (nx, ny) not in all_ink and (nx, ny) not in dry_glyphs and canvas.inside(nx, ny):
            canvas.set(nx, ny, STAMP_RIM)

    for x, y in all_ink:
        top_left = (x - 1, y) not in all_ink and (x, y - 1) not in all_ink
        bottom_right = (x + 1, y) not in all_ink or (x, y + 1) not in all_ink
        if (x, y) in glyph_ink:
            if top_left:
                color = STAMP_LIGHT
            elif bottom_right and (x + y) % 2 == 0:
                color = STAMP_DARK
            else:
                color = STAMP_BASE
        else:
            if bottom_right and (x * 3 + y * 5) % 3 != 0:
                color = STAMP_DARK
            elif top_left:
                color = STAMP_LIGHT
            elif (x * 7 + y * 11) % 9 == 0:
                color = STAMP_LIGHT
            else:
                color = STAMP_BASE
        canvas.set(x, y, color)

    for fx, fy in ((4, 9), (39, 12), (6, 36), (37, 34), (11, 4), (33, 40)):
        canvas.set(fx, fy, STAMP_DARK)

    return canvas


def principal_stamp_target():
    size = 44
    cx = 21.5
    cy = 21.5
    canvas = Canvas(size, size)

    bracket_len = 9
    for corner_x, dir_x in ((1, 1), (size - 2, -1)):
        for corner_y, dir_y in ((1, 1), (size - 2, -1)):
            cells = set()
            for i in range(bracket_len):
                cells.add((corner_x + dir_x * i, corner_y))
                cells.add((corner_x + dir_x * i, corner_y + dir_y))
                cells.add((corner_x, corner_y + dir_y * i))
                cells.add((corner_x + dir_x, corner_y + dir_y * i))
            outline_cells(canvas, cells, BLACK)
            for x, y in cells:
                inner = (x == corner_x + dir_x and y == corner_y + dir_y)
                canvas.set(x, y, TOOLTIP_YELLOW if inner else TARGET_RED)

    ring_cells = set()
    for y in range(size):
        for x in range(size):
            dist = math.hypot(x + 0.5 - cx, y + 0.5 - cy)
            if 17.6 <= dist <= 18.8:
                ring_cells.add((x, y))

    ring_dashes = set()
    for x, y in ring_cells:
        if abs(x + 0.5 - cx) < 3.0 or abs(y + 0.5 - cy) < 3.0:
            continue
        angle = math.atan2(y + 0.5 - cy, x + 0.5 - cx)
        bucket = int(math.floor((angle + math.pi) / (2.0 * math.pi) * 32.0))
        if bucket % 2 == 0:
            ring_dashes.add((x, y))

    for x, y in ring_dashes:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, ny = x + ox, y + oy
            if (nx, ny) not in ring_dashes and canvas.inside(nx, ny) and canvas.get(nx, ny)[3] == 0:
                canvas.set(nx, ny, BLACK)
    for x, y in ring_dashes:
        canvas.set(x, y, TARGET_RED)

    cardinal_ticks = (
        ((21, 3), (22, 3), (21, 4), (22, 4), (21, 5), (22, 5), (21, 6), (22, 6)),
        ((21, 37), (22, 37), (21, 38), (22, 38), (21, 39), (22, 39), (21, 40), (22, 40)),
        ((3, 21), (3, 22), (4, 21), (4, 22), (5, 21), (5, 22), (6, 21), (6, 22)),
        ((37, 21), (37, 22), (38, 21), (38, 22), (39, 21), (39, 22), (40, 21), (40, 22)),
    )
    for group in cardinal_ticks:
        group_set = set(group)
        outline_cells(canvas, group_set, BLACK)
        for x, y in group:
            canvas.set(x, y, TARGET_RED)

    cross = {
        (21, 17), (22, 17), (21, 18), (22, 18), (21, 19), (22, 19),
        (21, 24), (22, 24), (21, 25), (22, 25), (21, 26), (22, 26),
        (17, 21), (17, 22), (18, 21), (18, 22), (19, 21), (19, 22),
        (24, 21), (24, 22), (25, 21), (25, 22), (26, 21), (26, 22),
    }
    outline_cells(canvas, cross, BLACK)
    for x, y in cross:
        canvas.set(x, y, TARGET_RED)
    for x, y in ((21, 21), (22, 21), (21, 22), (22, 22)):
        canvas.set(x, y, TOOLTIP_YELLOW)

    return canvas


def principal_warn():
    canvas = Canvas(16, 16)
    palette = {
        "K": BLACK,
        "l": WARN_LIGHT,
        "Y": WARN_YELLOW,
        "M": WARN_MID,
        "O": WARN_SHADOW,
    }
    canvas.stamp(WARN_ICON_GRID, palette)
    return canvas


def principal_word_tail():
    canvas = Canvas(7, 6)
    canvas.stamp(WORD_TAIL_GRID, {"K": BLACK, "Y": TOOLTIP_YELLOW})
    return canvas


def principal_shield_frame(phase):
    width = 192
    height = 104
    border = 4
    canvas = Canvas(width, height)

    shift = phase * 5
    for y in range(height):
        for x in range(width):
            in_inner = border <= x < width - border and border <= y < height - border
            if in_inner:
                continue
            on_outer = x == 0 or y == 0 or x == width - 1 or y == height - 1
            on_inner_rim = (
                (x == border - 1 and border - 1 <= y <= height - border)
                or (x == width - border and border - 1 <= y <= height - border)
                or (y == border - 1 and border - 1 <= x <= width - border)
                or (y == height - border and border - 1 <= x <= width - border)
            )
            if on_outer:
                canvas.set(x, y, BLACK)
            elif on_inner_rim:
                canvas.set(x, y, NAVY_DEEP)
            else:
                outer_band = x == 1 or y == 1 or x == width - 2 or y == height - 2
                pos = (x + y + shift) % 10
                if outer_band:
                    if pos in (0, 1):
                        color = SKY_BLUE
                    elif pos in (2, 3, 4):
                        color = TITLE_BLUE
                    else:
                        color = NAVY
                else:
                    if pos in (1, 2):
                        color = TITLE_BLUE
                    else:
                        color = NAVY
                canvas.set(x, y, color)

    clamp_size = 9
    for cx, sx in ((0, 1), (width - 1, -1)):
        for cy, sy in ((0, 1), (height - 1, -1)):
            for i in range(clamp_size):
                for t in range(4):
                    px = cx + sx * i
                    py = cy + sy * t
                    is_edge = i in (0, clamp_size - 1) or t in (0, 3)
                    if is_edge:
                        canvas.set(px, py, BLACK)
                    elif t == 1:
                        canvas.set(px, py, GOLD_LIGHT if i < 5 else GOLD_BASE)
                    else:
                        canvas.set(px, py, GOLD_DARK if i > 5 else GOLD_BASE)
                for t in range(4):
                    px = cx + sx * t
                    py = cy + sy * i
                    is_edge = i in (0, clamp_size - 1) or t in (0, 3)
                    if is_edge:
                        canvas.set(px, py, BLACK)
                    elif t == 1:
                        canvas.set(px, py, GOLD_LIGHT if i < 5 else GOLD_BASE)
                    else:
                        canvas.set(px, py, GOLD_DARK if i > 5 else GOLD_BASE)
            canvas.set(cx + sx * 1, cy + sy * 1, WHITE)
            canvas.set(cx + sx * 2, cy + sy * 2, GOLD_DEEP)

    return canvas


def build():
    sprites = []
    for index, canvas in enumerate(principal_face_frames()):
        sprites.append(("principal_face_%02d.png" % index, canvas))
    for phase in (0, 1):
        sprites.append(("principal_shield_%02d.png" % phase, principal_shield_frame(phase)))
    sprites.append(("principal_stamp.png", principal_stamp()))
    sprites.append(("principal_stamp_target.png", principal_stamp_target()))
    sprites.append(("principal_warn.png", principal_warn()))
    sprites.append(("principal_word_tail.png", principal_word_tail()))
    return sprites


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default=DEFAULT_OUTPUT)
    args = parser.parse_args()
    os.makedirs(args.out, exist_ok=True)
    for file_name, canvas in build():
        canvas.save(os.path.join(args.out, file_name))


if __name__ == "__main__":
    main()
