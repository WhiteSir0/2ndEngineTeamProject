from brand_art_paint import hex_color, transparent
from brand_art_type import MICRO_GLYPHS, text_mask

BADGE_WIDTH = 96
BADGE_HEIGHT = 40
EGA_BLUE = hex_color("#0000AA")
EGA_CYAN = hex_color("#00AAAA")
EGA_LIGHT_CYAN = hex_color("#55FFFF")
EGA_YELLOW = hex_color("#FFFF55")

POST_GLYPHS = {
    "U": ["###....###"] * 10 + ["##########", ".########."],
    "I": ["#######"] * 2 + ["..###.."] * 8 + ["#######"] * 2,
    "O": [".########.", "##########"] + ["###....###"] * 8 + ["##########", ".########."],
    "S": [
        ".#########",
        "##########",
        "###.......",
        "###.......",
        "###.......",
        "#########.",
        ".#########",
        ".......###",
        ".......###",
        ".......###",
        "##########",
        "#########.",
    ],
}

CAPTION_GLYPHS = dict(MICRO_GLYPHS, B=["##.", "#.#", "##.", "#.#", "##."])

CHIP_LEFT = 7
CHIP_TOP = 11
CHIP_SIZE = 18
PIN_OFFSETS = (2, 6, 10, 14)
PIN_LENGTH = 3
WORD_LEFT = 36
WORD_TOP = 8
LETTER_SPACING = 4


def _draw_points(canvas, points, color, x, y):
    for px, py in points:
        canvas.set(x + px, y + py, color)


def _draw_chip(canvas):
    right = CHIP_LEFT + CHIP_SIZE - 1
    bottom = CHIP_TOP + CHIP_SIZE - 1
    for offset in PIN_OFFSETS:
        canvas.fill_rect(CHIP_LEFT + offset, CHIP_TOP - PIN_LENGTH, 2, PIN_LENGTH, EGA_CYAN)
        canvas.fill_rect(CHIP_LEFT + offset, bottom + 1, 2, PIN_LENGTH, EGA_CYAN)
        canvas.fill_rect(CHIP_LEFT - PIN_LENGTH, CHIP_TOP + offset, PIN_LENGTH, 2, EGA_CYAN)
        canvas.fill_rect(right + 1, CHIP_TOP + offset, PIN_LENGTH, 2, EGA_CYAN)
    canvas.fill_rect(CHIP_LEFT, CHIP_TOP, CHIP_SIZE, CHIP_SIZE, EGA_BLUE)
    canvas.rect_outline(CHIP_LEFT, CHIP_TOP, CHIP_SIZE, CHIP_SIZE, EGA_LIGHT_CYAN)
    canvas.rect_outline(CHIP_LEFT + 5, CHIP_TOP + 5, CHIP_SIZE - 10, CHIP_SIZE - 10, EGA_CYAN)
    canvas.fill_rect(CHIP_LEFT + 2, CHIP_TOP + 2, 2, 2, EGA_LIGHT_CYAN)


def _draw_wordmark(canvas):
    points, width, height = text_mask("UIOS", POST_GLYPHS, LETTER_SPACING)
    _draw_points(canvas, points, EGA_BLUE, WORD_LEFT + 1, WORD_TOP + 1)
    _draw_points(canvas, points, EGA_LIGHT_CYAN, WORD_LEFT, WORD_TOP)
    rule_y = WORD_TOP + height + 3
    canvas.hline(WORD_LEFT, WORD_LEFT + width - 1, rule_y, EGA_CYAN)
    caption, caption_width, _ = text_mask("BIOS 98", CAPTION_GLYPHS, 1)
    _draw_points(canvas, caption, EGA_YELLOW, WORD_LEFT + width - caption_width, rule_y + 3)


def bios_badge():
    canvas = transparent(BADGE_WIDTH, BADGE_HEIGHT)
    _draw_chip(canvas)
    _draw_wordmark(canvas)
    return canvas
