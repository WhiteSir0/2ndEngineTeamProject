import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from pixelpng import Canvas

WIDTH = 146
HEIGHT = 78
CENTER_X = 73.0
CENTER_Y = 33.0
FOCAL = 58.0
HALF_WIDTH = 1.0
CEILING = 0.55
FLOOR = 0.78
DEPTH = 13.0
LIGHTS = [(1.6, 1.0), (4.2, 0.95), (6.8, 0.35), (9.4, 0.0), (12.0, 0.0)]
FIGURE = (0.34, 10.6, 0.11, 0.62)
STAMP = "98 11 24"
STAMP_COLOR = (255, 150, 46)
OUTPUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "SSW", "Art", "Play", "photo_hallway.png")

DIGITS = {
    "0": ["111", "101", "101", "101", "111"],
    "1": ["010", "110", "010", "010", "111"],
    "2": ["111", "001", "111", "100", "111"],
    "4": ["101", "101", "111", "001", "001"],
    "8": ["111", "101", "111", "101", "111"],
    "9": ["111", "101", "111", "001", "111"],
}


def light_at(x, y, z):
    total = 0.0
    for depth, power in LIGHTS:
        dz = z - depth
        dy = y + CEILING
        distance = dz * dz + x * x * 0.7 + dy * dy * 0.4
        total += power / (1.0 + distance * 0.45)
    return total


def surface(dx, dy):
    side = HALF_WIDTH / abs(dx) if abs(dx) > 1e-4 else 1e9
    if dy > 1e-4:
        vertical = FLOOR / dy
        kind_vertical = "floor"
    elif dy < -1e-4:
        vertical = CEILING / -dy
        kind_vertical = "ceiling"
    else:
        vertical = 1e9
        kind_vertical = "floor"
    if min(side, vertical) > DEPTH:
        return "back", DEPTH
    if side < vertical:
        return ("left" if dx < 0 else "right"), side
    return kind_vertical, vertical


def shade(kind, x, y, z):
    lit = light_at(x, y, z)
    ambient = 0.32 / (1.0 + z * 0.35)
    if kind == "floor":
        tile = (math.floor(x / 0.5) + math.floor(z / 0.5)) % 2
        base = 0.46 if tile == 0 else 0.38
        gloss = 0.0
        for depth, power in LIGHTS:
            if abs(x) < 0.3:
                gloss += power * 0.55 / (1.0 + ((z - depth) * 3.0) ** 2)
        return base * (lit + ambient) + gloss, (0.86, 0.92, 0.80)
    if kind == "ceiling":
        for depth, power in LIGHTS:
            if abs(z - depth) < 0.3 and abs(x) < 0.22:
                flicker = 1.0 if power > 0.5 else (0.55 if power > 0.0 else 0.08)
                return 1.25 * flicker, (0.92, 1.0, 0.86)
        grid = abs((x / 0.6) - round(x / 0.6)) < 0.05 or abs((z / 0.6) - round(z / 0.6)) < 0.04
        return (0.5 if grid else 0.66) * (lit + ambient), (0.9, 0.92, 0.84)
    if kind == "left":
        if y > -0.12:
            seam = abs((z / 0.34) - round(z / 0.34)) < 0.07
            vent = -0.02 < y < 0.08 and not seam
            base = 0.2 if seam else (0.28 if vent else 0.36)
            return base * (lit + ambient), (0.62, 0.78, 0.74)
        return 0.6 * (lit + ambient), (0.95, 0.93, 0.80)
    if kind == "right":
        for start in (2.8, 7.6):
            if start < z < start + 0.9 and y > -0.35:
                if y < -0.12 and start + 0.2 < z < start + 0.6:
                    return 0.08 * (lit + ambient), (0.6, 0.7, 0.8)
                return 0.26 * (lit + ambient), (0.75, 0.55, 0.38)
        if -0.42 < y < -0.2:
            return 0.12 * (lit + ambient), (0.55, 0.65, 0.75)
        return 0.6 * (lit + ambient), (0.95, 0.93, 0.80)
    if abs(x) < 0.32 and y > -0.3:
        return 0.015, (0.6, 0.6, 0.6)
    return 0.5 * (lit + ambient), (0.95, 0.93, 0.80)


def figure_hit(dx, dy):
    fx, fz, half, height = FIGURE
    x = dx * fz
    y = dy * fz
    if abs(x - fx) < half and FLOOR - height < y < FLOOR:
        return True
    head_y = FLOOR - height - 0.07
    return (x - fx) ** 2 + (y - head_y) ** 2 < 0.075 ** 2


def grade(value, tint):
    value = max(0.0, value)
    exposed = value * 1.5
    mapped = exposed / (1.0 + exposed)
    shadow = (12, 20, 18)
    highlight = (236, 238, 205)
    rgb = []
    for i in range(3):
        channel = shadow[i] + (highlight[i] - shadow[i]) * mapped * tint[i]
        rgb.append(channel)
    return rgb


def render():
    rng = random.Random(1998)
    canvas = Canvas(WIDTH, HEIGHT)
    for py in range(HEIGHT):
        for px in range(WIDTH):
            dx = (px + 0.5 - CENTER_X) / FOCAL
            dy = (py + 0.5 - CENTER_Y) / FOCAL
            kind, depth = surface(dx, dy)
            x = dx * depth
            y = dy * depth
            value, tint = shade(kind, x, y, depth)
            if depth > FIGURE[1] and figure_hit(dx, dy):
                value, tint = 0.01, (0.5, 0.5, 0.5)
            rgb = grade(value, tint)
            u = (px - WIDTH / 2.0) / (WIDTH / 2.0)
            v = (py - HEIGHT / 2.0) / (HEIGHT / 2.0)
            vignette = max(0.0, 1.0 - 0.42 * (u * u + v * v * 1.3))
            grain = rng.gauss(0.0, 7.0)
            line = -6.0 if py % 2 == 0 else 0.0
            color = [min(255, max(0, int(c * vignette + grain + line))) for c in rgb]
            canvas.set(px, py, (color[0], color[1], color[2], 255))
    stamp(canvas)
    return canvas


def stamp(canvas):
    width = sum(4 if ch != " " else 3 for ch in STAMP)
    x = WIDTH - width - 4
    y = HEIGHT - 9
    for ch in STAMP:
        if ch == " ":
            x += 3
            continue
        for row, bits in enumerate(DIGITS[ch]):
            for column, bit in enumerate(bits):
                if bit == "1":
                    glow = (150, 60, 20, 255)
                    canvas.set(x + column + 1, y + row + 1, glow)
                    canvas.set(x + column, y + row, STAMP_COLOR + (255,))
        x += 4


if __name__ == "__main__":
    image = render()
    image.save(os.path.normpath(OUTPUT))
    preview = sys.argv[1] if len(sys.argv) > 1 else None
    if preview:
        scaled = Canvas(WIDTH * 4, HEIGHT * 4)
        for py in range(HEIGHT * 4):
            for px in range(WIDTH * 4):
                scaled.set(px, py, image.get(px // 4, py // 4))
        scaled.save(preview)
    print("ok")
