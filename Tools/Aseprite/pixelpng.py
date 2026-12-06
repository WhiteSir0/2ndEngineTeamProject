import json
import os
import struct
import zlib


def hex_color(value, alpha=255):
    value = value.lstrip("#")
    if len(value) == 8:
        return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4, 6))
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4)) + (alpha,)


CLEAR = (0, 0, 0, 0)


class Canvas:
    def __init__(self, width, height, fill=CLEAR):
        self.width = width
        self.height = height
        self.pixels = [list(fill) for _ in range(width * height)]

    def inside(self, x, y):
        return 0 <= x < self.width and 0 <= y < self.height

    def set(self, x, y, color):
        if self.inside(x, y):
            self.pixels[y * self.width + x] = list(color)

    def get(self, x, y):
        return tuple(self.pixels[y * self.width + x])

    def blend(self, x, y, color):
        if not self.inside(x, y):
            return
        alpha = color[3] / 255.0
        if alpha >= 1.0:
            self.set(x, y, color)
            return
        base = self.get(x, y)
        out_alpha = alpha + base[3] / 255.0 * (1.0 - alpha)
        if out_alpha <= 0:
            self.set(x, y, CLEAR)
            return
        mixed = [
            round((color[i] * alpha + base[i] * base[3] / 255.0 * (1.0 - alpha)) / out_alpha)
            for i in range(3)
        ]
        self.set(x, y, (mixed[0], mixed[1], mixed[2], round(out_alpha * 255)))

    def fill_rect(self, x, y, width, height, color):
        for yy in range(y, y + height):
            for xx in range(x, x + width):
                self.set(xx, yy, color)

    def hline(self, x0, x1, y, color):
        for x in range(min(x0, x1), max(x0, x1) + 1):
            self.set(x, y, color)

    def vline(self, x, y0, y1, color):
        for y in range(min(y0, y1), max(y0, y1) + 1):
            self.set(x, y, color)

    def rect_outline(self, x, y, width, height, color):
        self.hline(x, x + width - 1, y, color)
        self.hline(x, x + width - 1, y + height - 1, color)
        self.vline(x, y, y + height - 1, color)
        self.vline(x + width - 1, y, y + height - 1, color)

    def line(self, x0, y0, x1, y1, color):
        dx = abs(x1 - x0)
        dy = -abs(y1 - y0)
        sx = 1 if x0 < x1 else -1
        sy = 1 if y0 < y1 else -1
        error = dx + dy
        while True:
            self.set(x0, y0, color)
            if x0 == x1 and y0 == y1:
                return
            doubled = 2 * error
            if doubled >= dy:
                error += dy
                x0 += sx
            if doubled <= dx:
                error += dx
                y0 += sy

    def bevel(self, x, y, width, height, top_left_outer, bottom_right_outer, top_left_inner=None, bottom_right_inner=None):
        self.hline(x, x + width - 2, y, top_left_outer)
        self.vline(x, y, y + height - 2, top_left_outer)
        self.hline(x, x + width - 1, y + height - 1, bottom_right_outer)
        self.vline(x + width - 1, y, y + height - 1, bottom_right_outer)
        if top_left_inner is not None:
            self.hline(x + 1, x + width - 3, y + 1, top_left_inner)
            self.vline(x + 1, y + 1, y + height - 3, top_left_inner)
        if bottom_right_inner is not None:
            self.hline(x + 1, x + width - 2, y + height - 2, bottom_right_inner)
            self.vline(x + width - 2, y + 1, y + height - 2, bottom_right_inner)

    def stamp(self, rows, palette, x=0, y=0):
        for row_index, row in enumerate(rows):
            for column_index, key in enumerate(row):
                if key in palette and palette[key] is not None:
                    self.blend(x + column_index, y + row_index, palette[key])

    def paste(self, other, x, y):
        for yy in range(other.height):
            for xx in range(other.width):
                color = other.get(xx, yy)
                if color[3] > 0:
                    self.blend(x + xx, y + yy, color)

    def flipped_horizontal(self):
        result = Canvas(self.width, self.height)
        for yy in range(self.height):
            for xx in range(self.width):
                result.set(self.width - 1 - xx, yy, self.get(xx, yy))
        return result

    def outlined(self, color):
        result = Canvas(self.width, self.height)
        for yy in range(self.height):
            for xx in range(self.width):
                if self.get(xx, yy)[3] > 0:
                    continue
                for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = xx + ox, yy + oy
                    if self.inside(nx, ny) and self.get(nx, ny)[3] > 0:
                        result.set(xx, yy, color)
                        break
        result.paste(self, 0, 0)
        return result

    def save(self, path):
        directory = os.path.dirname(path)
        if directory:
            os.makedirs(directory, exist_ok=True)
        raw = bytearray()
        for yy in range(self.height):
            raw.append(0)
            for xx in range(self.width):
                raw.extend(bytes(self.get(xx, yy)))
        def chunk(kind, data):
            body = kind + data
            return struct.pack(">I", len(data)) + body + struct.pack(">I", zlib.crc32(body) & 0xFFFFFFFF)
        header = struct.pack(">IIBBBBB", self.width, self.height, 8, 6, 0, 0, 0)
        png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(bytes(raw), 9)) + chunk(b"IEND", b"")
        with open(path, "wb") as handle:
            handle.write(png)


def read_png(path):
    with open(path, "rb") as handle:
        data = handle.read()
    position = 8
    width = height = 0
    compressed = b""
    while position < len(data):
        length = struct.unpack(">I", data[position:position + 4])[0]
        kind = data[position + 4:position + 8]
        body = data[position + 8:position + 8 + length]
        if kind == b"IHDR":
            width, height, depth, color_type = struct.unpack(">IIBB", body[:10])
            if depth != 8 or color_type != 6:
                raise ValueError("Only 8-bit RGBA PNG files are supported: " + path)
        elif kind == b"IDAT":
            compressed += body
        position += 12 + length
    raw = zlib.decompress(compressed)
    stride = width * 4
    canvas = Canvas(width, height)
    previous = bytearray(stride)
    offset = 0
    for yy in range(height):
        method = raw[offset]
        line = bytearray(raw[offset + 1:offset + 1 + stride])
        offset += 1 + stride
        for i in range(stride):
            left = line[i - 4] if i >= 4 else 0
            up = previous[i]
            upper_left = previous[i - 4] if i >= 4 else 0
            if method == 1:
                line[i] = (line[i] + left) & 0xFF
            elif method == 2:
                line[i] = (line[i] + up) & 0xFF
            elif method == 3:
                line[i] = (line[i] + (left + up) // 2) & 0xFF
            elif method == 4:
                estimate = left + up - upper_left
                pa, pb, pc = abs(estimate - left), abs(estimate - up), abs(estimate - upper_left)
                predictor = left if pa <= pb and pa <= pc else (up if pb <= pc else upper_left)
                line[i] = (line[i] + predictor) & 0xFF
        for xx in range(width):
            canvas.set(xx, yy, tuple(line[xx * 4:xx * 4 + 4]))
        previous = line
    return canvas


class ImportManifest:
    def __init__(self, folder):
        self.folder = folder
        self.entries = {}

    def add(self, file_name, border=None, pivot=None, filter_mode="point", wrap="clamp", readable=False, ppu=16):
        entry = {"file": file_name, "ppu": ppu, "filter": filter_mode, "wrap": wrap, "readable": readable}
        if border is not None:
            entry["border"] = list(border)
        if pivot is not None:
            entry["pivot"] = list(pivot)
        self.entries[file_name] = entry

    def save(self):
        os.makedirs(self.folder, exist_ok=True)
        path = os.path.join(self.folder, "SpriteImport.json")
        with open(path, "w", encoding="utf-8") as handle:
            json.dump({"sprites": [self.entries[key] for key in sorted(self.entries)]}, handle, indent=2, ensure_ascii=False)
            handle.write("\n")
