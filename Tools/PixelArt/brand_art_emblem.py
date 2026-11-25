from brand_art_paint import (
    BLACK,
    BRAND_SHADOW,
    CLEAR,
    CYAN,
    FACE,
    HOT_PINK,
    LIGHT,
    NAVY,
    NIGHT,
    SHADOW,
    TITLE_BLUE,
    WHITE,
    hex_color,
    mix,
    stamp_rows,
    transparent,
)
from brand_art_virus import (
    CHARACTER_ANGLES,
    EYE_LARGE,
    MOUTH_LARGE,
    VirusShape,
    stamp_face,
)

SCREEN_LINE = hex_color("#1E2150")
SCREEN_CODE = hex_color("#2C3A78")


def title_gradient(canvas, x, y, width, height):
    for column in range(width):
        step = round(column / max(1, width - 1) * 5) / 5.0
        canvas.vline(x + column, y, y + height - 1, mix(NAVY, TITLE_BLUE, step))


CLOSE_GLYPH = [
    ".K.K.",
    "..K..",
    ".K.K.",
]


def mini_close_button(canvas, x, y):
    canvas.fill_rect(x, y, 7, 5, FACE)
    canvas.bevel(x, y, 7, 5, WHITE, BLACK)
    stamp_rows(canvas, CLOSE_GLYPH, {"K": BLACK}, x + 1, y + 1)


TITLE_ICON = [
    ".PPP.",
    "PKPKP",
    "PPPPP",
    ".P.P.",
]

TITLE_TEXT = [
    "W.W.WWW.WWW.WWW",
    "W.W..W..W.W.W..",
    "W.W..W..W.W.WWW",
    "W.W..W..W.W...W",
    "WWW.WWW.WWW.WWW",
]

GLITCH_FRAGMENTS = [
    (41, 15, 3, 3, FACE),
    (41, 20, 2, 2, HOT_PINK),
    (44, 18, 2, 2, CYAN),
    (43, 24, 2, 2, FACE),
    (41, 29, 2, 2, CYAN),
    (46, 21, 1, 1, HOT_PINK),
    (47, 15, 1, 1, FACE),
    (46, 27, 1, 1, CYAN),
    (44, 31, 1, 1, HOT_PINK),
]

BROKEN_EDGE = [
    (38, 16), (39, 16), (38, 17), (39, 17),
    (39, 21), (39, 22), (38, 22),
    (39, 25), (39, 26),
    (38, 29), (39, 29), (38, 30), (39, 30),
]


def _fragment(canvas, x, y, width, height, color):
    canvas.fill_rect(x, y, width, height, color)
    if width >= 2 and height >= 2:
        canvas.hline(x, x + width - 1, y + height - 1, mix(color, BLACK, 0.4))
        canvas.vline(x + width - 1, y, y + height - 1, mix(color, BLACK, 0.4))
        canvas.set(x, y, mix(color, WHITE, 0.55))


def _screen_backdrop(canvas, x, y, width, height):
    canvas.fill_rect(x, y, width, height, NIGHT)
    for row in range(0, height, 2):
        canvas.hline(x, x + width - 1, y + row, SCREEN_LINE)
    code_rows = [(2, [1, 2, 3, 5, 6, 9, 10, 11, 12, 15, 16, 20, 21, 22, 24, 25]), (5, [1, 2, 4, 5, 6, 7, 10, 11, 18, 19, 20, 23, 24, 25, 26])]
    for row, columns in code_rows:
        for column in columns:
            if column < width:
                canvas.set(x + column, y + row, SCREEN_CODE)


def logo_emblem():
    canvas = transparent(48, 48)
    left, top, width, height = 1, 6, 38, 37
    silhouette = {(x, y) for y in range(top - 1, top + height + 1) for x in range(left - 1, left + width + 1)} - set(BROKEN_EDGE)
    for x, y in {(x + 2, y + 2) for x, y in silhouette} - silhouette:
        canvas.set(x, y, BRAND_SHADOW)
    canvas.fill_rect(left, top, width, height, FACE)
    canvas.rect_outline(left - 1, top - 1, width + 2, height + 2, BLACK)
    canvas.bevel(left, top, width, height, WHITE, SHADOW, LIGHT, None)
    title_gradient(canvas, left + 2, top + 2, width - 4, 7)
    stamp_rows(canvas, TITLE_ICON, {"P": HOT_PINK, "K": BLACK}, left + 4, top + 4)
    stamp_rows(canvas, TITLE_TEXT, {"W": WHITE}, left + 11, top + 3)
    mini_close_button(canvas, left + width - 11, top + 3)
    screen_left, screen_top = left + 2, top + 10
    screen_width, screen_height = width - 4, height - 13
    canvas.bevel(screen_left, screen_top, screen_width, screen_height, SHADOW, WHITE, BLACK, LIGHT)
    inner_left, inner_top = screen_left + 2, screen_top + 2
    inner_width, inner_height = screen_width - 4, screen_height - 4
    _screen_backdrop(canvas, inner_left, inner_top, inner_width, inner_height)

    def inside_screen(point):
        return inner_left <= point[0] < inner_left + inner_width and inner_top <= point[1] < inner_top + inner_height

    cx, cy = inner_left + inner_width / 2.0, inner_top + inner_height - 6.0
    shape = VirusShape(cx, cy, 8.6, CHARACTER_ANGLES, 1.4, 2.0, 1.8)
    shape.paint(canvas, clip=inside_screen)
    stamp_face(canvas, cx, cy, EYE_LARGE, 1.5, -2.5, MOUTH_LARGE, 2.5, ["bb"], 5.0, 1.5)
    for x, y in BROKEN_EDGE:
        canvas.set(x, y, CLEAR)
    for fragment in GLITCH_FRAGMENTS:
        _fragment(canvas, *fragment)
    return canvas
