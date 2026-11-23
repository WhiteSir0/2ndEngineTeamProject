import math

from pixelpng import Canvas, hex_color

from ui_kit_core import BASE_PALETTE, checker, grid, ramp_color

ICON_PALETTE = dict(BASE_PALETTE)
ICON_PALETTE.update({
    "s": hex_color("#F8D0A0"),
    "z": hex_color("#D09058"),
    "h": hex_color("#6A3A18"),
    "H": hex_color("#9C5C28"),
    "n": hex_color("#202060"),
    "d": hex_color("#A00000"),
    "j": hex_color("#E8E8E8"),
    "x": hex_color("#585858"),
    "q": hex_color("#F0F8FF"),
    "Q": hex_color("#B8D8E8"),
    "r": hex_color("#FF8080"),
    "a": hex_color("#90EE80"),
    "v": hex_color("#4A3A7C"),
})


def color_of(key):
    return ICON_PALETTE[key] if isinstance(key, str) else key


def rect(x, y, width, height):
    return {(xx, yy) for yy in range(y, y + height) for xx in range(x, x + width)}


def rounded_rect(x, y, width, height):
    return rect(x, y, width, height) - {(x, y), (x + width - 1, y), (x, y + height - 1), (x + width - 1, y + height - 1)}


def ellipse(cx, cy, rx, ry):
    cells = set()
    for yy in range(int(cy - ry) - 1, int(cy + ry) + 2):
        for xx in range(int(cx - rx) - 1, int(cx + rx) + 2):
            dx = (xx + 0.5 - cx) / rx
            dy = (yy + 0.5 - cy) / ry
            if dx * dx + dy * dy <= 1.0:
                cells.add((xx, yy))
    return cells


def polygon(points):
    cells = set()
    min_y = int(math.floor(min(p[1] for p in points)))
    max_y = int(math.ceil(max(p[1] for p in points)))
    count = len(points)
    for yy in range(min_y, max_y + 1):
        sample_y = yy + 0.5
        crossings = []
        for index in range(count):
            x0, y0 = points[index]
            x1, y1 = points[(index + 1) % count]
            if (y0 <= sample_y < y1) or (y1 <= sample_y < y0):
                crossings.append(x0 + (sample_y - y0) * (x1 - x0) / (y1 - y0))
        crossings.sort()
        for start, end in zip(crossings[0::2], crossings[1::2]):
            for xx in range(int(math.ceil(start - 0.5)), int(math.floor(end - 0.5)) + 1):
                cells.add((xx, yy))
    return cells


def thick_line(x0, y0, x1, y1, radius):
    cells = set()
    length_sq = (x1 - x0) ** 2 + (y1 - y0) ** 2
    for yy in range(int(min(y0, y1) - radius) - 1, int(max(y0, y1) + radius) + 2):
        for xx in range(int(min(x0, x1) - radius) - 1, int(max(x0, x1) + radius) + 2):
            px, py = xx + 0.5, yy + 0.5
            t = 0.0 if length_sq == 0 else max(0.0, min(1.0, ((px - x0) * (x1 - x0) + (py - y0) * (y1 - y0)) / length_sq))
            qx, qy = x0 + t * (x1 - x0), y0 + t * (y1 - y0)
            if (px - qx) ** 2 + (py - qy) ** 2 <= radius * radius:
                cells.add((xx, yy))
    return cells


def ring(cx, cy, outer, inner):
    return ellipse(cx, cy, outer, outer) - ellipse(cx, cy, inner, inner)


def edge_cells(mask, offsets):
    return {cell for cell in mask if any((cell[0] + ox, cell[1] + oy) not in mask for ox, oy in offsets)}


def top_left_edge(mask):
    return edge_cells(mask, ((-1, 0), (0, -1)))


def bottom_right_edge(mask):
    return edge_cells(mask, ((1, 0), (0, 1)))


class Layer:
    def __init__(self, width, height=None):
        self.canvas = Canvas(width, width if height is None else height)

    def put(self, x, y, key):
        self.canvas.set(x, y, color_of(key))

    def fill(self, mask, base, light=None, dark=None):
        lit = top_left_edge(mask) if light is not None else set()
        shaded = bottom_right_edge(mask) if dark is not None else set()
        for cell in mask:
            key = base
            if cell in lit:
                key = light
            if cell in shaded:
                key = dark
            self.put(cell[0], cell[1], key)

    def dither(self, mask, key, phase=0):
        for cell in mask:
            if checker(cell[0], cell[1], phase):
                self.put(cell[0], cell[1], key)

    def gradient(self, mask, keys, axis_start, axis_end):
        ramp = [color_of(key) for key in keys]
        span = max(1, axis_end - axis_start)
        for xx, yy in mask:
            self.canvas.set(xx, yy, ramp_color(ramp, (yy - axis_start) / span, xx, yy))

    def directional(self, mask, keys, direction_x, direction_y):
        ramp = [color_of(key) for key in keys]
        projections = {cell: cell[0] * direction_x + cell[1] * direction_y for cell in mask}
        low = min(projections.values())
        span = max(1e-6, max(projections.values()) - low)
        for cell, projection in projections.items():
            self.canvas.set(cell[0], cell[1], ramp_color(ramp, (projection - low) / span, cell[0], cell[1]))

    def line(self, x0, y0, x1, y1, key):
        self.canvas.line(x0, y0, x1, y1, color_of(key))

    def hline(self, x0, x1, y, key):
        self.canvas.hline(x0, x1, y, color_of(key))

    def vline(self, x, y0, y1, key):
        self.canvas.vline(x, y0, y1, color_of(key))

    def stamp(self, rows, x=0, y=0):
        self.canvas.paste(grid(rows, ICON_PALETTE), x, y)

    def paste(self, other, x=0, y=0):
        source = other.canvas if isinstance(other, Layer) else other
        self.canvas.paste(source, x, y)

    def outlined(self, key="K"):
        color = color_of(key)
        source = self.canvas
        result = Canvas(source.width, source.height)
        for yy in range(source.height):
            for xx in range(source.width):
                if source.get(xx, yy)[3] > 0:
                    continue
                for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = xx + ox, yy + oy
                    if source.inside(nx, ny) and source.get(nx, ny)[3] > 0:
                        result.set(xx, yy, color)
                        break
        result.paste(source, 0, 0)
        layer = Layer(source.width, source.height)
        layer.canvas = result
        return layer


def compose(width, *layers, height=None):
    result = Layer(width, height)
    for layer in layers:
        result.paste(layer)
    return result.canvas


def recess(layer, x, y, width, height, shadow="u", lip="e"):
    mask = rect(x, y, width, height)
    border = mask - rect(x + 1, y + 1, width - 2, height - 2)
    layer.fill(border, shadow, shadow, lip)


def box3d(layer, x, y, width, height, depth_x, depth_y, front, top, side):
    side_mask = set()
    for column in range(1, depth_x + 1):
        lift = int(round(column * depth_y / depth_x + 0.001))
        for yy in range(y + depth_y - lift, y + depth_y + height - lift):
            side_mask.add((x + width - 1 + column, yy))
    top_mask = set()
    for row in range(1, depth_y + 1):
        shift = int(round(row * depth_x / depth_y + 0.001))
        for xx in range(x + shift, x + width + shift):
            top_mask.add((xx, y + depth_y - row))
    front_mask = rect(x, y + depth_y, width, height)
    layer.fill(side_mask - top_mask, *side)
    layer.fill(top_mask, *top)
    layer.fill(front_mask, *front)
    return front_mask, top_mask, side_mask
