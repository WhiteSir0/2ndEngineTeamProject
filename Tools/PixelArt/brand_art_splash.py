import math
import random

from brand_art_paint import (
    BLACK,
    CYAN,
    DEEP_PURPLE,
    HOT_PINK,
    MAGENTA,
    NIGHT,
    PINK_LIGHT,
    PINK_PALE,
    WHITE,
    bayer_threshold,
    dithered_pick,
    hex_color,
    mix,
    stamp_rows,
)
from brand_art_virus import CHARACTER_ANGLES, VirusShape, stamp_face
from pixelpng import Canvas

WIDTH = 640
HEIGHT = 360
HORIZON = 316
GROUND_TOP = 344
CALM_LEFT, CALM_TOP, CALM_RIGHT, CALM_BOTTOM = 160, 52, 480, 214

SKY = [
    hex_color("#08081C"),
    hex_color("#0D0D26"),
    NIGHT,
    hex_color("#1B1740"),
    DEEP_PURPLE,
    hex_color("#33215F"),
    hex_color("#2E2C72"),
    hex_color("#254886"),
    hex_color("#1D6690"),
    hex_color("#1E8496"),
    hex_color("#3AA3A3"),
]

MOON_CENTER = (560, 60)
MOON_RADIUS = 13
MOON_LIGHT = hex_color("#FFF1CF")
MOON_SHADE = hex_color("#E2C68C")
MOON_CRATER = hex_color("#EBD6A2")

FAR = hex_color("#141D47")
FAR_RIM = hex_color("#1F2D63")
FAR_WINDOW_DIM = hex_color("#2A3C78")
FAR_WINDOW_WARM = hex_color("#9C8450")
NEAR = hex_color("#09091A")
NEAR_RIM = hex_color("#1D2A5C")
GROUND = hex_color("#07071A")
WINDOW_DARK = hex_color("#15153A")
WINDOW_WARM = hex_color("#E9C46E")
WINDOW_WARM_DIM = hex_color("#A9884A")
WINDOW_CYAN = hex_color("#46B9E3")
CLOCK_FACE = hex_color("#D6C990")
STAR_DIM = hex_color("#45457A")
STAR_MID = hex_color("#8C8CC4")


def _sky_value(x, y):
    return (min(y, GROUND_TOP) / GROUND_TOP) ** 1.35


def _paint_sky(canvas):
    for y in range(HEIGHT):
        for x in range(WIDTH):
            canvas.set(x, y, dithered_pick(SKY, _sky_value(x, y), x, y))


def _in_calm(x, y):
    return CALM_LEFT <= x <= CALM_RIGHT and CALM_TOP <= y <= CALM_BOTTOM


def _paint_moon(canvas):
    mx, my = MOON_CENTER
    for y in range(my - MOON_RADIUS - 1, my + MOON_RADIUS + 2):
        for x in range(mx - MOON_RADIUS - 1, mx + MOON_RADIUS + 2):
            inside = (x + 0.5 - mx) ** 2 + (y + 0.5 - my) ** 2 <= MOON_RADIUS ** 2
            cut = math.hypot(x + 0.5 - (mx + 6), y + 0.5 - (my - 4))
            if inside and cut > MOON_RADIUS - 1:
                canvas.set(x, y, MOON_SHADE if cut < MOON_RADIUS + 0.6 else MOON_LIGHT)
    for x, y in [(mx - 9, my + 1), (mx - 8, my + 2), (mx - 6, my + 7), (mx - 10, my - 4)]:
        canvas.set(x, y, MOON_CRATER)


TWINKLES = [(58, 30), (214, 26), (446, 34), (606, 150), (22, 118), (372, 18), (498, 70)]
SPARKLES = [(118, 58), (612, 214), (262, 18)]


def _plus(canvas, x, y, core, arm, reach=1):
    canvas.set(x, y, core)
    for distance in range(1, reach + 1):
        color = arm if distance == 1 else mix(arm, NIGHT, 0.45)
        for dx, dy in ((distance, 0), (-distance, 0), (0, distance), (0, -distance)):
            canvas.set(x + dx, y + dy, color)


def _paint_stars(canvas):
    rng = random.Random(1998)
    mx, my = MOON_CENTER
    for _ in range(340):
        x = rng.randrange(WIDTH)
        y = int((rng.random() ** 1.6) * (HORIZON - 30))
        if _in_calm(x, y) and rng.random() < 0.9:
            continue
        if math.hypot(x - mx, y - my) < MOON_RADIUS + 6:
            continue
        roll = rng.random()
        if roll < 0.55:
            color = STAR_DIM
        elif roll < 0.83:
            color = STAR_MID
        elif roll < 0.93:
            color = WHITE
        elif roll < 0.97:
            color = mix(CYAN, STAR_MID, 0.3)
        else:
            color = mix(HOT_PINK, STAR_MID, 0.3)
        canvas.set(x, y, color)
    for x, y in TWINKLES:
        _plus(canvas, x, y, WHITE, STAR_MID)
    for x, y in SPARKLES:
        _plus(canvas, x, y, WHITE, mix(WHITE, STAR_MID, 0.5), 2)


NODES = {
    "a": (34, 64),
    "b": (92, 36),
    "c": (130, 98),
    "d": (66, 142),
    "e": (140, 176),
    "f": (24, 206),
    "g": (100, 232),
    "h": (606, 112),
    "i": (514, 104),
    "j": (574, 178),
    "k": (502, 196),
    "l": (622, 238),
    "m": (548, 250),
    "n": (212, 240),
    "o": (428, 238),
    "p": (320, 226),
}

INFECTED_NODES = {"p", "e", "k", "n"}

EDGES = [
    ("a", "b"), ("b", "c"), ("a", "d"), ("c", "d"), ("c", "e"), ("d", "e"), ("d", "f"), ("f", "g"),
    ("e", "g"), ("e", "n"), ("g", "n"), ("n", "p"), ("p", "o"), ("o", "k"), ("k", "j"), ("j", "i"),
    ("i", "h"), ("h", "j"), ("j", "l"), ("l", "m"), ("k", "m"), ("m", "o"), ("i", "k"),
]

PACKETS = [("e", "n", 0.45, HOT_PINK), ("p", "o", 0.55, HOT_PINK), ("c", "d", 0.4, CYAN), ("j", "i", 0.6, CYAN), ("k", "m", 0.35, HOT_PINK), ("f", "g", 0.5, CYAN)]


def _line_pixels(x0, y0, x1, y1):
    pixels = []
    dx, dy = abs(x1 - x0), -abs(y1 - y0)
    sx, sy = (1 if x0 < x1 else -1), (1 if y0 < y1 else -1)
    error = dx + dy
    while True:
        pixels.append((x0, y0))
        if x0 == x1 and y0 == y1:
            return pixels
        doubled = 2 * error
        if doubled >= dy:
            error += dy
            x0 += sx
        if doubled <= dx:
            error += dx
            y0 += sy


def _paint_network(canvas):
    for first, second in EDGES:
        x0, y0 = NODES[first]
        x1, y1 = NODES[second]
        tint = HOT_PINK if first in INFECTED_NODES and second in INFECTED_NODES else CYAN
        for index, (x, y) in enumerate(_line_pixels(x0, y0, x1, y1)):
            strength = 0.34 if index % 4 == 0 else 0.2
            canvas.set(x, y, mix(canvas.get(x, y), tint, strength))
    for first, second, fraction, color in PACKETS:
        x0, y0 = NODES[first]
        x1, y1 = NODES[second]
        pixels = _line_pixels(x0, y0, x1, y1)
        x, y = pixels[int(len(pixels) * fraction)]
        canvas.set(x, y, mix(color, WHITE, 0.4))
        canvas.set(x + 1, y, color)
    for name, (x, y) in NODES.items():
        tint = HOT_PINK if name in INFECTED_NODES else CYAN
        for dy in range(-4, 5):
            for dx in range(-4, 5):
                distance = math.hypot(dx, dy)
                if 1.5 < distance <= 4.2 and (1.0 - distance / 4.6) * 0.9 > bayer_threshold(x + dx, y + dy):
                    canvas.set(x + dx, y + dy, mix(canvas.get(x + dx, y + dy), tint, 0.3))
        _plus(canvas, x, y, mix(tint, WHITE, 0.6), tint)


def _far_skyline(canvas):
    rng = random.Random(4242)
    x = 0
    while x < WIDTH:
        width = rng.randint(14, 34)
        center_distance = abs(x + width / 2.0 - 320)
        cap = 14 if center_distance < 150 else 40
        height = rng.randint(8, cap)
        top = GROUND_TOP - height
        canvas.fill_rect(x, top, width, height, FAR)
        canvas.hline(x, x + width - 1, top, FAR_RIM)
        if height > 14:
            for wy in range(top + 4, GROUND_TOP - 3, 5):
                for wx in range(x + 3, x + width - 3, 4):
                    roll = rng.random()
                    if roll < 0.12:
                        canvas.set(wx, wy, FAR_WINDOW_WARM)
                    elif roll < 0.4:
                        canvas.set(wx, wy, FAR_WINDOW_DIM)
        x += width + rng.randint(0, 6)


def _tree(canvas, cx, base, radius):
    for y in range(base - int(radius * 2.4), base):
        for x in range(cx - radius - 1, cx + radius + 2):
            crown_y = base - radius * 1.4
            inside = (x - cx) ** 2 + ((y - crown_y) * 0.9) ** 2 <= radius * radius
            trunk = abs(x - cx) <= 1 and y > crown_y
            if inside or trunk:
                canvas.set(x, y, NEAR)


def _rim(canvas, color, left, right, top, bottom):
    edge = []
    for y in range(top, bottom):
        for x in range(left, right):
            if canvas.get(x, y) == NEAR and canvas.get(x, y - 1) != NEAR:
                edge.append((x, y))
    for x, y in edge:
        canvas.set(x, y, color)


WINDOW_WIDTH = 7
WINDOW_HEIGHT = 6
WINDOW_GLOW_REACH = 2


def _window(canvas, x, y, color, lit_windows):
    canvas.fill_rect(x, y, WINDOW_WIDTH, WINDOW_HEIGHT, color)
    canvas.vline(x + 3, y, y + WINDOW_HEIGHT - 1, NEAR)
    if color != WINDOW_DARK:
        lit_windows.append((x, y, color))


def _window_glow(canvas, lit_windows):
    for x, y, color in lit_windows:
        strength = 0.12 if color in (WINDOW_WARM, WINDOW_WARM_DIM) else 0.2
        for yy in range(y - WINDOW_GLOW_REACH, y + WINDOW_HEIGHT + WINDOW_GLOW_REACH):
            for xx in range(x - WINDOW_GLOW_REACH, x + WINDOW_WIDTH + WINDOW_GLOW_REACH):
                inside = x <= xx < x + WINDOW_WIDTH and y <= yy < y + WINDOW_HEIGHT
                if not inside and canvas.get(xx, yy) == NEAR and bayer_threshold(xx, yy) < 0.5:
                    canvas.set(xx, yy, mix(NEAR, color, strength))


def _school(canvas):
    rng = random.Random(77)
    lit_windows = []
    canvas.fill_rect(186, 306, 44, GROUND_TOP - 306, NEAR)
    canvas.fill_rect(411, 306, 44, GROUND_TOP - 306, NEAR)
    canvas.fill_rect(228, 292, 185, 3, NEAR)
    canvas.fill_rect(230, 294, 181, GROUND_TOP - 294, NEAR)
    canvas.fill_rect(302, 258, 37, 36, NEAR)
    for row in range(14):
        canvas.hline(316 - row, 324 + row, 244 + row, NEAR)
    canvas.vline(320, 230, 244, NEAR)
    canvas.hline(317, 323, 235, NEAR)
    canvas.hline(316, 324, 239, NEAR)
    for x in range(466, 531):
        arch = round(9 * math.sin(math.pi * (x - 466) / 64.0))
        canvas.vline(x, 314 - arch, GROUND_TOP - 1, NEAR)
    canvas.vline(214, 266, 305, NEAR)
    for row in range(5):
        canvas.hline(215, 215 + 8 - row * 2, 267 + row, MAGENTA if row < 4 else NEAR)
    for y in range(266, 280):
        for x in range(312, 329):
            if (x + 0.5 - 320.5) ** 2 + (y + 0.5 - 273) ** 2 <= 36:
                canvas.set(x, y, CLOCK_FACE)
    canvas.vline(320, 269, 273, NEAR)
    canvas.hline(321, 323, 273, NEAR)
    lab_columns = {0, 1, 2, 3, 4, 5}
    infected = {(1, 2), (1, 3)}
    for floor, y in enumerate((300, 314, 328)):
        for column, x in enumerate(range(238, 404, 12)):
            if floor == 2 and 304 <= x <= 330:
                continue
            if floor == 1 and column in lab_columns:
                color = HOT_PINK if (floor, column) in infected else WINDOW_CYAN
            else:
                roll = rng.random()
                color = WINDOW_WARM if roll < 0.16 else (WINDOW_WARM_DIM if roll < 0.3 else WINDOW_DARK)
            _window(canvas, x, y, color, lit_windows)
    canvas.fill_rect(311, 330, 19, GROUND_TOP - 330, WINDOW_WARM_DIM)
    canvas.vline(320, 330, GROUND_TOP - 1, NEAR)
    canvas.hline(309, 331, 329, NEAR)
    for wing_left in (191, 416):
        for y in (312, 326):
            for x in range(wing_left, wing_left + 36, 11):
                roll = rng.random()
                _window(canvas, x, y, WINDOW_WARM if roll < 0.12 else WINDOW_DARK, lit_windows)
    for x in range(472, 528, 9):
        canvas.fill_rect(x, 322, 5, 3, WINDOW_DARK if x % 2 else WINDOW_WARM_DIM)
    return lit_windows


def _fence(canvas):
    for x in range(0, WIDTH):
        if 186 <= x <= 530:
            continue
        canvas.set(x, 336, NEAR)
        canvas.set(x, 340, NEAR)
        if x % 6 == 0:
            canvas.vline(x, 334, GROUND_TOP - 1, NEAR)


def _street_lamp(canvas, x):
    canvas.vline(x, 312, GROUND_TOP - 1, NEAR)
    canvas.hline(x - 2, x + 2, 311, NEAR)
    canvas.set(x, 312, WINDOW_WARM)
    for dy in range(-6, 7):
        for dx in range(-6, 7):
            distance = math.hypot(dx, dy)
            if 1.0 < distance < 6.5 and (1.0 - distance / 6.5) * 0.8 > bayer_threshold(x + dx, 313 + dy):
                pixel = canvas.get(x + dx, 313 + dy)
                canvas.set(x + dx, 313 + dy, mix(pixel, WINDOW_WARM, 0.25))


def splash_bg():
    canvas = Canvas(WIDTH, HEIGHT)
    _paint_sky(canvas)
    canvas.fill_rect(0, GROUND_TOP, WIDTH, HEIGHT - GROUND_TOP, GROUND)
    return canvas


SHUTDOWN_GLOW = [BLACK, hex_color("#05050F"), hex_color("#0A0A1E"), hex_color("#10102C"), NIGHT, hex_color("#1F173F")]
SHUTDOWN_CENTER = (322, 144)
BED_OUTER = (320, 144, 60)
BED_CUT = (310, 126, 59)
BED_EDGE = hex_color("#C9A564")
BUBBLE = hex_color("#BFF2FF")

SLEEPY_EYE = [
    "KK.......KK",
    ".KKK...KKK.",
    "..KKKKKKK..",
]

SLEEPY_MOUTH = [
    ".KK.",
    "KrrK",
    ".KK.",
]

SLEEPY_BLUSH = [
    ".bbbb",
    "bbbb.",
]

Z_LARGE = [
    "#########",
    "#########",
    "......##.",
    ".....##..",
    "....##...",
    "...##....",
    "..##.....",
    "#########",
    "#########",
]

Z_MEDIUM = [
    "######",
    "....#.",
    "...#..",
    "..#...",
    ".#....",
    "######",
]

Z_SMALL = [
    "####",
    "..#.",
    ".#..",
    "####",
]


def _inside_circle(x, y, circle):
    cx, cy, radius = circle
    return (x + 0.5 - cx) ** 2 + (y + 0.5 - cy) ** 2 <= radius * radius


def _circle_distance(x, y, circle):
    cx, cy, radius = circle
    return radius - math.hypot(x + 0.5 - cx, y + 0.5 - cy)


def _paint_moon_bed(canvas):
    ox, oy, outer_radius = BED_OUTER
    for y in range(oy - outer_radius - 8, oy + outer_radius + 9):
        for x in range(ox - outer_radius - 8, ox + outer_radius + 9):
            inside = _inside_circle(x, y, BED_OUTER) and not _inside_circle(x, y, BED_CUT)
            if inside:
                outer_edge = _circle_distance(x, y, BED_OUTER)
                cut_edge = -_circle_distance(x, y, BED_CUT)
                if outer_edge < 1.6:
                    color = BED_EDGE
                elif cut_edge < 1.6:
                    color = MOON_SHADE
                else:
                    color = MOON_LIGHT
                canvas.set(x, y, color)
            else:
                halo = -_circle_distance(x, y, BED_OUTER)
                if 0 < halo < 9 and not _inside_circle(x, y, BED_CUT) and (1.0 - halo / 9.0) * 0.55 > bayer_threshold(x, y):
                    canvas.set(x, y, mix(canvas.get(x, y), MOON_LIGHT, 0.12))
    for x, y in [(280, 180), (281, 180), (298, 192), (346, 190), (347, 190), (364, 176), (322, 197)]:
        canvas.set(x, y, MOON_CRATER)


def _paint_bubble(canvas, cx, cy, radius):
    for y in range(cy - radius - 1, cy + radius + 2):
        for x in range(cx - radius - 1, cx + radius + 2):
            distance = math.hypot(x + 0.5 - cx, y + 0.5 - cy)
            if radius - 1.0 <= distance <= radius:
                canvas.set(x, y, BUBBLE)
            elif distance < radius - 1.0:
                canvas.set(x, y, mix(canvas.get(x, y), BUBBLE, 0.25))
    canvas.set(cx - 2, cy - 2, WHITE)
    canvas.set(cx - 1, cy - 3, WHITE)


def shutdown_safe():
    canvas = Canvas(WIDTH, HEIGHT)
    cx, cy = SHUTDOWN_CENTER
    for y in range(HEIGHT):
        for x in range(WIDTH):
            distance = math.hypot((x - cx) / 1.25, y - cy)
            canvas.set(x, y, dithered_pick(SHUTDOWN_GLOW, 1.0 - distance / 240.0, x, y))
    rng = random.Random(404)
    for _ in range(110):
        x, y = rng.randrange(WIDTH), rng.randrange(HEIGHT)
        if math.hypot(x - cx, y - cy) > 100 and not (150 <= x <= 490 and 216 <= y <= 316):
            canvas.set(x, y, STAR_DIM if rng.random() < 0.7 else STAR_MID)
    for x, y in [(186, 60), (468, 214), (138, 168), (520, 96)]:
        _plus(canvas, x, y, WHITE, STAR_MID)
    _paint_moon_bed(canvas)
    shape = VirusShape(cx, cy, 26.0, CHARACTER_ANGLES, 3.2, 4.0, 4.2)
    shape.paint(canvas)
    stamp_face(canvas, cx, cy, SLEEPY_EYE, 3.5, 1.0, SLEEPY_MOUTH, 9.0, SLEEPY_BLUSH, 14.0, 6.0)
    _paint_bubble(canvas, cx + 10, cy + 12, 5)
    for rows, x, y, color in [(Z_LARGE, 364, 90, PINK_PALE), (Z_MEDIUM, 380, 74, PINK_LIGHT), (Z_SMALL, 392, 62, mix(PINK_LIGHT, DEEP_PURPLE, 0.4))]:
        stamp_rows(canvas, rows, {"#": color}, x, y)
    return canvas
