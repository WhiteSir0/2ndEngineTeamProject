import math

from pixelpng import CLEAR, Canvas, hex_color

BLACK = hex_color("#000000")
SHADOW = hex_color("#808080")
FACE = hex_color("#C0C0C0")
LIGHT = hex_color("#DFDFDF")
WHITE = hex_color("#FFFFFF")
NAVY = hex_color("#000080")
TITLE_BLUE = hex_color("#1084D0")
TEAL = hex_color("#008080")
HOT_PINK = hex_color("#FF4FA3")
MAGENTA = hex_color("#C2185B")
CYAN = hex_color("#4FD8FF")
DEEP_PURPLE = hex_color("#2A1B4F")
NIGHT = hex_color("#141433")
TERMINAL_GREEN = hex_color("#7CFF6B")

PINK_PALE = hex_color("#FFD3EA")
PINK_LIGHT = hex_color("#FF9DCB")
PINK_DEEP = hex_color("#7E0E45")
INK = hex_color("#0B0B1E")
BRAND_SHADOW = hex_color("#120C2A")


def _bayer(size):
    matrix = [[0]]
    while len(matrix) < size:
        n = len(matrix)
        bigger = [[0] * (2 * n) for _ in range(2 * n)]
        for y in range(n):
            for x in range(n):
                value = matrix[y][x] * 4
                bigger[y][x] = value
                bigger[y][x + n] = value + 2
                bigger[y + n][x] = value + 3
                bigger[y + n][x + n] = value + 1
        matrix = bigger
    return matrix


BAYER_8 = _bayer(8)
BAYER_4 = _bayer(4)


def bayer_threshold(x, y):
    return (BAYER_8[y % 8][x % 8] + 0.5) / 64.0


def bayer4_threshold(x, y):
    return (BAYER_4[y % 4][x % 4] + 0.5) / 16.0


def mix(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(round(a[i] + (b[i] - a[i]) * t) for i in range(4))


def with_alpha(color, alpha):
    return (color[0], color[1], color[2], alpha)


def smooth_ramp(stops, t):
    t = max(0.0, min(1.0, t))
    for index in range(len(stops) - 1):
        position_a, color_a = stops[index]
        position_b, color_b = stops[index + 1]
        if t <= position_b:
            span = position_b - position_a
            return mix(color_a, color_b, 0.0 if span <= 0 else (t - position_a) / span)
    return stops[-1][1]


def dithered_pick(colors, t, x, y, threshold=bayer_threshold):
    t = max(0.0, min(1.0, t))
    position = t * (len(colors) - 1)
    index = min(int(position), len(colors) - 2)
    fraction = position - index
    return colors[index + 1] if fraction > threshold(x, y) else colors[index]


def clamp01(value):
    return max(0.0, min(1.0, value))


def smoothstep(edge0, edge1, value):
    t = clamp01((value - edge0) / (edge1 - edge0))
    return t * t * (3.0 - 2.0 * t)


def stamp_rows(canvas, rows, palette, x=0, y=0):
    for row_index, row in enumerate(rows):
        for column_index, key in enumerate(row):
            color = palette.get(key)
            if color is not None:
                canvas.set(x + column_index, y + row_index, color)


def outline_points(points, diagonal=False):
    offsets = [(1, 0), (-1, 0), (0, 1), (0, -1)]
    if diagonal:
        offsets += [(1, 1), (-1, -1), (1, -1), (-1, 1)]
    ring = set()
    for px, py in points:
        for ox, oy in offsets:
            neighbour = (px + ox, py + oy)
            if neighbour not in points:
                ring.add(neighbour)
    return ring


def opaque_points(canvas):
    return {(x, y) for y in range(canvas.height) for x in range(canvas.width) if canvas.get(x, y)[3] > 0}


def rotated_ccw(canvas):
    result = Canvas(canvas.height, canvas.width)
    for y in range(canvas.height):
        for x in range(canvas.width):
            result.set(y, canvas.width - 1 - x, canvas.get(x, y))
    return result


def disc_points(cx, cy, radius):
    points = set()
    reach = int(math.ceil(radius)) + 1
    for y in range(int(cy) - reach, int(cy) + reach + 1):
        for x in range(int(cx) - reach, int(cx) + reach + 1):
            if (x + 0.5 - cx) ** 2 + (y + 0.5 - cy) ** 2 <= radius * radius:
                points.add((x, y))
    return points


def segment_points(x0, y0, x1, y1, width):
    points = set()
    half = width / 2.0
    left = int(math.floor(min(x0, x1) - half)) - 1
    right = int(math.ceil(max(x0, x1) + half)) + 1
    top = int(math.floor(min(y0, y1) - half)) - 1
    bottom = int(math.ceil(max(y0, y1) + half)) + 1
    dx, dy = x1 - x0, y1 - y0
    length_sq = dx * dx + dy * dy
    for y in range(top, bottom + 1):
        for x in range(left, right + 1):
            px, py = x + 0.5, y + 0.5
            t = 0.0 if length_sq == 0 else clamp01(((px - x0) * dx + (py - y0) * dy) / length_sq)
            qx, qy = x0 + dx * t, y0 + dy * t
            if (px - qx) ** 2 + (py - qy) ** 2 <= half * half:
                points.add((x, y))
    return points


def transparent(width, height):
    return Canvas(width, height, CLEAR)
