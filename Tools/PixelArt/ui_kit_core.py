import math

from pixelpng import Canvas, hex_color

BLACK = hex_color("#000000")
SHADOW = hex_color("#808080")
FACE = hex_color("#C0C0C0")
LIGHT = hex_color("#DFDFDF")
WHITE = hex_color("#FFFFFF")
NAVY = hex_color("#000080")
TITLE_BLUE = hex_color("#1084D0")
DESKTOP_TEAL = hex_color("#008080")
TOOLTIP_YELLOW = hex_color("#FFFFE1")
INACTIVE_DARK = hex_color("#808080")
INACTIVE_LIGHT = hex_color("#B5B5B5")
HOT_PINK = hex_color("#FF4FA3")
MAGENTA = hex_color("#C2185B")
ACCENT_CYAN = hex_color("#4FD8FF")
ACCENT_ORANGE = hex_color("#FF9E3D")
DEEP_VIOLET = hex_color("#2A1B4F")

BAYER_4X4 = (
    (0, 8, 2, 10),
    (12, 4, 14, 6),
    (3, 11, 1, 9),
    (15, 7, 13, 5),
)

BASE_PALETTE = {
    "K": BLACK,
    "k": hex_color("#404040"),
    "G": SHADOW,
    "S": FACE,
    "L": LIGHT,
    "W": WHITE,
    "N": NAVY,
    "B": hex_color("#0050D8"),
    "b": TITLE_BLUE,
    "i": hex_color("#8CCBF4"),
    "T": DESKTOP_TEAL,
    "t": hex_color("#20B0B0"),
    "C": ACCENT_CYAN,
    "Y": hex_color("#FFFF00"),
    "y": hex_color("#FFF4A8"),
    "F": hex_color("#F8D850"),
    "O": hex_color("#C89828"),
    "o": hex_color("#7C5C10"),
    "R": hex_color("#FF0000"),
    "M": hex_color("#800000"),
    "E": hex_color("#008000"),
    "g": hex_color("#00D000"),
    "P": HOT_PINK,
    "m": MAGENTA,
    "A": ACCENT_ORANGE,
    "V": DEEP_VIOLET,
    "e": hex_color("#F6F0DC"),
    "c": hex_color("#DCD2B0"),
    "u": hex_color("#ACA07C"),
    "U": hex_color("#6E6448"),
}


class Sprite:
    def __init__(self, name, canvas, border=None, pivot=None, wrap="clamp"):
        self.name = name
        self.canvas = canvas
        self.border = border
        self.pivot = pivot
        self.wrap = wrap


def hotspot_pivot(width, height, x, y):
    return (x / width, 1.0 - y / height)


def grid(rows, palette=None, width=None, height=None):
    width = width if width is not None else len(rows[0])
    height = height if height is not None else len(rows)
    for index, row in enumerate(rows):
        if len(row) != width:
            raise ValueError("Grid row %d has width %d, expected %d: %r" % (index, len(row), width, row))
    if len(rows) != height:
        raise ValueError("Grid has %d rows, expected %d" % (len(rows), height))
    canvas = Canvas(width, height)
    canvas.stamp(rows, palette if palette is not None else BASE_PALETTE)
    return canvas


def stamp(canvas, rows, x=0, y=0, palette=None):
    canvas.paste(grid(rows, palette), x, y)


def recolor(canvas, mapping):
    result = Canvas(canvas.width, canvas.height)
    for yy in range(canvas.height):
        for xx in range(canvas.width):
            color = canvas.get(xx, yy)
            result.set(xx, yy, mapping.get(color, color))
    return result


def checker(x, y, phase=0):
    return (x + y + phase) % 2 == 0


def ramp_color(ramp, level, x, y):
    level = max(0.0, min(1.0, level)) * (len(ramp) - 1)
    base = int(math.floor(level))
    fraction = level - base
    if base >= len(ramp) - 1:
        return ramp[-1]
    if fraction < 0.33:
        return ramp[base]
    if fraction < 0.67:
        return ramp[base + 1] if checker(x, y) else ramp[base]
    return ramp[base + 1]
