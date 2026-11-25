from brand_art_paint import (
    BLACK,
    CYAN,
    DEEP_PURPLE,
    FACE,
    HOT_PINK,
    MAGENTA,
    NAVY,
    NIGHT,
    PINK_LIGHT,
    SHADOW,
    TITLE_BLUE,
    WHITE,
    hex_color,
    mix,
    opaque_points,
    rotated_ccw,
    smooth_ramp,
    stamp_rows,
    transparent,
)
from brand_art_type import BANNER_GLYPHS, text_mask
from pixelpng import Canvas

BANNER_WIDTH = 21
BANNER_BG_HEIGHT = 128
BANNER_TEXT_BOTTOM_MARGIN = 4
BANNER_TEXT_TOP_MARGIN = 2
BANNER_SHADOW = hex_color("#0A0A26")

BANNER_STOPS = [
    (0.0, hex_color("#0E0E2C")),
    (0.35, NIGHT),
    (0.7, DEEP_PURPLE),
    (1.0, hex_color("#241E7A")),
]


def startmenu_banner_bg():
    canvas = Canvas(BANNER_WIDTH, BANNER_BG_HEIGHT)
    for y in range(BANNER_BG_HEIGHT):
        color = smooth_ramp(BANNER_STOPS, y / (BANNER_BG_HEIGHT - 1))
        canvas.hline(0, BANNER_WIDTH - 1, y, color)
    return canvas


def startmenu_banner_text():
    uios_points, uios_width, glyph_height = text_mask("UIOS", BANNER_GLYPHS, 2)
    digits_points, digits_width, _ = text_mask("98", BANNER_GLYPHS, 2)
    gap = 5
    length = uios_width + gap + digits_width
    flat = transparent(length, glyph_height)
    for x, y in uios_points:
        flat.set(x, y, WHITE)
    for x, y in digits_points:
        flat.set(uios_width + gap + x, y, PINK_LIGHT)
    upright = rotated_ccw(flat)
    offset_x = (BANNER_WIDTH - glyph_height - 1) // 2
    height = length + BANNER_TEXT_TOP_MARGIN + BANNER_TEXT_BOTTOM_MARGIN + 1
    canvas = transparent(BANNER_WIDTH, height)
    letters = opaque_points(upright)
    for x, y in letters:
        canvas.set(offset_x + x + 1, BANNER_TEXT_TOP_MARGIN + y + 1, BANNER_SHADOW)
    for x, y in letters:
        canvas.set(offset_x + x, BANNER_TEXT_TOP_MARGIN + y, upright.get(x, y))
    return canvas


START_LOGO = [
    "KKKKKKKKKKKKK...",
    "KNNNNnnnBBWWK...",
    "KNNNNnnnBBGGK...",
    "KWDDDDDDDDDSK...",
    "KWDPDDDDDPDSK.c.",
    "KWDDPLLPPDDSK...",
    "KWDPLPPPPMDSKp..",
    "KWPPKPPPKMPSK...",
    "KWDPKPPPKMDSK..c",
    "KWDPPPKPPMDSK.p.",
    "KWDPPPPPMMDSK...",
    "KWDDPPPPMDDSK...",
    "KSSSSSSSSSSSK...",
    "KKKKKKKKKKKKK...",
]

START_LOGO_PALETTE = {
    "K": BLACK,
    "N": NAVY,
    "n": mix(NAVY, TITLE_BLUE, 0.5),
    "B": TITLE_BLUE,
    "W": WHITE,
    "G": FACE,
    "S": SHADOW,
    "D": NIGHT,
    "P": HOT_PINK,
    "L": PINK_LIGHT,
    "M": MAGENTA,
    "p": HOT_PINK,
    "c": CYAN,
}


def start_logo():
    canvas = transparent(16, 14)
    stamp_rows(canvas, START_LOGO, START_LOGO_PALETTE)
    return canvas
