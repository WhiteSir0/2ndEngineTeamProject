import math
import os

from ui_kit_core import grid
from ui_kit_paint import ICON_PALETTE, Layer, compose, ellipse, polygon, rect

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ICON_FOLDER = os.path.join(PROJECT_ROOT, "Assets", "SSW", "Art", "Icons")


def arc(cx, cy, outer, inner, start, end):
    cells = set()
    for y in range(int(cy - outer) - 1, int(cy + outer) + 2):
        for x in range(int(cx - outer) - 1, int(cx + outer) + 2):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            distance = math.hypot(dx, dy)
            angle = math.degrees(math.atan2(dy, dx))
            if inner <= distance <= outer and start <= angle <= end:
                cells.add((x, y))
    return cells


def mini_window(layer, x, y, width, height, title_height):
    frame = rect(x, y, width, height)
    layer.fill(frame, "S", "W", "G")
    layer.fill(rect(x + 1, y + 1, width - 2, title_height), "N")
    layer.hline(x + width // 2, x + width - 3, y + 1, "b")
    layer.put(x + width - 3, y + 1, "S")
    client = rect(x + 2, y + title_height + 2, width - 4, height - title_height - 4)
    layer.fill(client, "V", None, "n")
    return client


def pulse(layer, cx, cy, radius):
    layer.fill(ellipse(cx, cy, radius, radius), "C", "W", "b")


def icon32_shockwave():
    waves = Layer(32)
    center = (10.5, 23.5)
    for outer, width in ((21.5, 2.2), (15.0, 2.2), (9.0, 2.0)):
        waves.fill(arc(center[0], center[1], outer, outer - width, -96.0, 16.0), "C", "W", "b")
    window = Layer(32)
    client = mini_window(window, 1, 14, 19, 16, 3)
    for cell in client:
        if math.hypot(cell[0] + 0.5 - 10.5, cell[1] + 0.5 - 23.5) > 4.6 and (cell[0] + cell[1]) % 2 == 0:
            window.put(cell[0], cell[1], "n")
    ripple = Layer(32)
    ripple.fill(arc(10.5, 23.5, 5.2, 4.0, -180.0, 180.0) & client, "C")
    pulse(ripple, 10.5, 23.5, 2.2)
    return compose(32, waves.outlined(), window.outlined(), ripple)


def icon32_overclock():
    chip = Layer(32)
    pins = set()
    for index in range(5):
        offset = 8 + index * 3
        pins |= rect(offset, 4, 2, 3) | rect(offset, 25, 2, 3) | rect(4, offset, 3, 2) | rect(25, offset, 3, 2)
    chip.fill(pins, "S", "W", "G")
    body = rect(6, 6, 20, 20)
    chip.fill(body, "x", "G", "k")
    chip.fill(rect(10, 10, 12, 12), "k", "K", "G")
    chip.fill(rect(12, 12, 8, 8), "G", "S", "x")
    chip.put(7, 7, "S")
    bolt = Layer(32)
    shape = polygon([(21.0, 1.0), (9.0, 17.0), (16.0, 17.0), (11.0, 31.0), (25.0, 12.0), (18.0, 12.0), (24.0, 1.0)])
    bolt.fill(shape, "Y", "y", "A")
    sparks = Layer(32)
    for x, y in ((5, 2), (27, 20), (3, 27)):
        sparks.put(x, y, "Y")
        sparks.put(x - 1, y, "A")
        sparks.put(x + 1, y, "A")
        sparks.put(x, y - 1, "A")
        sparks.put(x, y + 1, "A")
    return compose(32, chip.outlined(), bolt.outlined(), sparks)


SHOCKWAVE_16 = (
    "................",
    "......KKKKK.....",
    "........WCbKK...",
    "......KKKKKCbK..",
    ".........KKWCbK.",
    ".......KKKKKCbK.",
    "KKKKKKKKKKKKWCbK",
    "KSWWWWWWWSKKKCbK",
    "KWNNNNNbbSKKWCbK",
    "KWSSSSSSSGKKKCbK",
    "KWVVnVVnVGK.KCbK",
    "KWnVCCCVnGK.KCbK",
    "KWVCWCWCVGK..KK.",
    "KWnVCCCVnGK.....",
    "KSGGGGGGGGK.....",
    "KKKKKKKKKKK.....",
)

OVERCLOCK_16 = (
    "...........KKK..",
    "..K.K.K.K.KyYK..",
    ".KKKKKKKKKyYAK..",
    "KSKxxxxxxKyYK...",
    ".KxkkkkkKyYAKK..",
    "KSxkGGGKyYYYYYK.",
    ".KxkGSKyYYYYYAK.",
    "KSxkGKYYYYYYAK..",
    ".KxkKKKKKyYAK...",
    "KSxkkkkKyYAKxK..",
    ".KxxxxxKyAKKxKS.",
    "..KKKKKyAKkkxK..",
    "..K.K.KYKxxxK...",
    "......KKKKKKKS..",
    "......K.K.K.K...",
    "................",
)


def icon16_shockwave():
    return grid(SHOCKWAVE_16, ICON_PALETTE)


def icon16_overclock():
    return grid(OVERCLOCK_16, ICON_PALETTE)


ICONS = [
    ("icon32_shockwave.png", icon32_shockwave),
    ("icon16_shockwave.png", icon16_shockwave),
    ("icon32_overclock.png", icon32_overclock),
    ("icon16_overclock.png", icon16_overclock),
]


def build():
    return [(file_name, draw(), {}) for file_name, draw in ICONS]


def main():
    for file_name, canvas, _ in build():
        canvas.save(os.path.join(ICON_FOLDER, file_name))


if __name__ == "__main__":
    main()
