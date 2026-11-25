import hashlib
import json
import os
import re
import shutil
import struct
import subprocess
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, os.path.join(ROOT, "Tools", "PixelArt"))

from pixelpng import Canvas, read_png

MANIFEST_NAME = "SpriteImport.json"
CONFIG_PATH = os.path.join(HERE, "packs.json")


class Sprite:
    def __init__(self, name, x, y, width, height, pivot, border):
        self.name = name
        self.x = x
        self.y = y
        self.width = width
        self.height = height
        self.pivot = pivot
        self.border = border


class Piece:
    def __init__(self, sheet, frame, sprites):
        self.sheet = sheet
        self.source_x = frame["x"]
        self.source_y = frame["y"]
        self.width = frame["w"]
        self.height = frame["h"]
        self.sprites = sprites
        self.x = 0
        self.y = 0


def steam_libraries():
    roots = [
        os.path.expanduser("~/Library/Application Support/Steam"),
        os.path.expanduser("~/.steam/steam"),
        "C:/Program Files (x86)/Steam",
    ]
    libraries = []
    for root in roots:
        listing = os.path.join(root, "steamapps", "libraryfolders.vdf")
        if os.path.isfile(listing):
            with open(listing, encoding="utf-8", errors="ignore") as handle:
                libraries.extend(re.findall(r'"path"\s+"([^"]+)"', handle.read()))
    return [library.replace("\\\\", "/") for library in libraries]


def find_aseprite():
    configured = os.environ.get("ASEPRITE")
    if configured:
        return configured
    on_path = shutil.which("aseprite")
    if on_path:
        return on_path
    folders = ["/Applications", os.path.expanduser("~/Applications"), "C:/Program Files/Aseprite"]
    folders += [os.path.join(library, "steamapps", "common", "Aseprite") for library in steam_libraries()]
    for folder in folders:
        for executable in ("Aseprite.app/Contents/MacOS/aseprite", "Aseprite.exe", "aseprite"):
            candidate = os.path.join(folder, executable)
            if os.path.isfile(candidate):
                return candidate
    raise SystemExit("Aseprite executable not found. Set the ASEPRITE environment variable to its path.")


def source_root(config):
    configured = os.environ.get("ASEPRITE_SOURCES")
    return os.path.abspath(configured or os.path.join(ROOT, config["sourceRoot"]))


def export_source(aseprite, sources, source, work):
    stem = hashlib.md5(source.encode("utf-8")).hexdigest()[:12]
    sheet_path = os.path.join(work, stem + ".png")
    data_path = os.path.join(work, stem + ".json")
    subprocess.run(
        [aseprite, "-b", "--list-tags", "--list-slices", os.path.join(sources, source),
         "--sheet", sheet_path, "--data", data_path, "--format", "json-array", "--sheet-type", "horizontal"],
        check=True, stdout=subprocess.DEVNULL)
    with open(data_path, encoding="utf-8") as handle:
        return read_png(sheet_path), json.load(handle)


def frame_pivot(info):
    for item in info["meta"].get("slices", []):
        key = item["keys"][0]
        if "pivot" in key:
            bounds = key["bounds"]
            return key["pivot"]["x"] / bounds["w"], 1.0 - key["pivot"]["y"] / bounds["h"]
    return 0.5, 0.5


def frame_rows(source, sheet, info):
    frames = info["frames"]
    tags = info["meta"].get("frameTags", [])
    pivot = frame_pivot(info)
    base = source["name"]

    def piece(index, name):
        frame = frames[index]["frame"]
        return Piece(sheet, frame, [Sprite(name, 0, 0, frame["w"], frame["h"], pivot, (0, 0, 0, 0))])

    if tags:
        return [[piece(tag["from"] + i, "%s_%s_%02d" % (base, tag["name"], i)) for i in range(tag["to"] - tag["from"] + 1)] for tag in tags]
    if len(frames) == 1:
        return [[piece(0, base)]]
    return [[piece(i, "%s_%02d" % (base, i)) for i in range(len(frames))]]


def slice_rows(sheet, info, pivots, borders):
    sprites = []
    for item in info["meta"].get("slices", []):
        key = item["keys"][0]
        bounds = key["bounds"]
        width, height = bounds["w"], bounds["h"]
        center = key.get("center")
        border = (0, 0, 0, 0)
        if item["name"] in borders:
            border = tuple(borders[item["name"]])
        elif center:
            border = (center["x"], height - center["y"] - center["h"], width - center["x"] - center["w"], center["y"])
        pivot = (0.5, 0.5)
        if item["name"] in pivots:
            pivot = tuple(pivots[item["name"]])
        elif "pivot" in key:
            pivot = (key["pivot"]["x"] / width, 1.0 - key["pivot"]["y"] / height)
        sprites.append(Sprite(item["name"], bounds["x"], bounds["y"], width, height, pivot, border))
    return [[Piece(sheet, info["frames"][0]["frame"], sprites)]]


def arrange(rows, padding):
    width = 0
    top = 0
    for row in rows:
        left = 0
        tallest = 0
        for piece in row:
            piece.x = left
            piece.y = top
            left += piece.width + padding
            tallest = max(tallest, piece.height)
        width = max(width, left - padding)
        top += tallest + padding
    return width, top - padding


def compose(rows, width, height):
    canvas = Canvas(width, height)
    for row in rows:
        for piece in row:
            for yy in range(piece.height):
                for xx in range(piece.width):
                    pixel = piece.sheet.get(piece.source_x + xx, piece.source_y + yy)
                    if pixel[3] > 0:
                        canvas.set(piece.x + xx, piece.y + yy, pixel)
    return canvas


def internal_id(name):
    value = int.from_bytes(hashlib.sha1(("SSW sprite " + name).encode("utf-8")).digest()[:8], "little", signed=True)
    return value if value not in (0, 21300000) else 1


def number(value):
    single = struct.unpack("<f", struct.pack("<f", value))[0]
    for digits in range(1, 10):
        text = "{:.{}g}".format(single, digits)
        if struct.unpack("<f", struct.pack("<f", float(text)))[0] == single:
            return text
    return "{:.9g}".format(single)


def read_guid(meta_path, fallback_key):
    if os.path.isfile(meta_path):
        with open(meta_path, encoding="utf-8") as handle:
            found = re.search(r"^guid: (\w+)", handle.read(), re.M)
            if found:
                return found.group(1)
    return hashlib.md5(fallback_key.encode("utf-8")).hexdigest()


def sprite_yaml(sprite, piece, height):
    x = piece.x + sprite.x
    y = height - (piece.y + sprite.y + sprite.height)
    left, bottom, right, top = sprite.border
    return "\n".join([
        "    - serializedVersion: 2",
        "      name: " + sprite.name,
        "      rect:",
        "        serializedVersion: 2",
        "        x: %d" % x,
        "        y: %d" % y,
        "        width: %d" % sprite.width,
        "        height: %d" % sprite.height,
        "      alignment: 9",
        "      pivot: {x: %s, y: %s}" % (number(sprite.pivot[0]), number(sprite.pivot[1])),
        "      border: {x: %d, y: %d, z: %d, w: %d}" % (left, bottom, right, top),
        "      customData: ",
        "      outline: []",
        "      physicsShape: []",
        "      tessellationDetail: -1",
        "      bones: []",
        "      spriteID: " + hashlib.md5(("SSW sprite id " + sprite.name).encode("utf-8")).hexdigest(),
        "      internalID: %d" % internal_id(sprite.name),
        "      vertices: []",
        "      indices: ",
        "      edges: []",
        "      weights: []",
    ])


def meta_text(guid, rows, height, pixels_per_unit):
    sprites = [(sprite, piece) for row in rows for piece in row for sprite in piece.sprites]
    table = "\n".join("      %s: %d" % (name, internal_id(name)) for name in sorted(sprite.name for sprite, _ in sprites))
    body = "\n".join(sprite_yaml(sprite, piece, height) for sprite, piece in sprites)
    with open(os.path.join(HERE, "sheet_meta.template"), encoding="utf-8") as handle:
        template = handle.read()
    return template.format(guid=guid, ppu=pixels_per_unit, sprites=body, table=table)


def write_if_changed(path, data):
    mode = "rb" if isinstance(data, bytes) else "r"
    if os.path.isfile(path):
        with open(path, mode) as handle:
            if handle.read() == data:
                return False
    with open(path, "wb" if isinstance(data, bytes) else "w") as handle:
        handle.write(data)
    return True


def png_bytes(canvas):
    with tempfile.TemporaryDirectory() as work:
        path = os.path.join(work, "out.png")
        canvas.save(path)
        with open(path, "rb") as handle:
            return handle.read()


def update_manifest(folder, sheets, pixels_per_unit):
    path = os.path.join(folder, MANIFEST_NAME)
    entries = {}
    if os.path.isfile(path):
        with open(path, encoding="utf-8") as handle:
            for entry in json.load(handle)["sprites"]:
                if os.path.isfile(os.path.join(folder, entry["file"])):
                    entries[entry["file"]] = entry
    for sheet in sheets:
        entries[sheet] = {"file": sheet, "ppu": pixels_per_unit, "filter": "point", "wrap": "clamp", "readable": False, "sheet": True}
    text = json.dumps({"sprites": [entries[key] for key in sorted(entries)]}, indent=2, ensure_ascii=False) + "\n"
    return write_if_changed(path, text)


def export_pack(aseprite, sources, pack, work, config):
    rows = []
    for source in pack["sources"]:
        sheet, info = export_source(aseprite, sources, source["file"], work)
        if source.get("slices"):
            rows.extend(slice_rows(sheet, info, pack.get("pivots", {}), pack.get("borders", {})))
        else:
            rows.extend(frame_rows(source, sheet, info))
    width, height = arrange(rows, config["padding"])
    output = os.path.join(ROOT, pack["output"])
    changed = write_if_changed(output, png_bytes(compose(rows, width, height)))
    guid = read_guid(output + ".meta", pack["output"])
    changed |= write_if_changed(output + ".meta", meta_text(guid, rows, height, config["pixelsPerUnit"]))
    return changed


def same_pixels(path, canvas):
    if not os.path.isfile(path):
        return False
    existing = read_png(path)
    return existing.width == canvas.width and existing.height == canvas.height and existing.pixels == canvas.pixels


def export_single(aseprite, sources, single, work):
    sheet, info = export_source(aseprite, sources, single["file"], work)
    changed = False
    for index, frame in enumerate(info["frames"]):
        rect = frame["frame"]
        canvas = Canvas(rect["w"], rect["h"])
        for yy in range(rect["h"]):
            for xx in range(rect["w"]):
                canvas.set(xx, yy, sheet.get(rect["x"] + xx, rect["y"] + yy))
        output = os.path.join(ROOT, single["output"].format(frame=index))
        if not same_pixels(output, canvas):
            canvas.save(output)
            changed = True
    return changed


def main():
    with open(CONFIG_PATH, encoding="utf-8") as handle:
        config = json.load(handle)
    aseprite = find_aseprite()
    sources = source_root(config)
    if not os.path.isdir(sources):
        raise SystemExit("Aseprite source folder not found: " + sources)
    sheets_by_folder = {}
    with tempfile.TemporaryDirectory() as work:
        for pack in config["packs"]:
            if export_pack(aseprite, sources, pack, work, config):
                print("packed " + pack["output"])
            folder, name = os.path.split(os.path.join(ROOT, pack["output"]))
            sheets_by_folder.setdefault(folder, []).append(name)
        for single in config["singles"]:
            if export_single(aseprite, sources, single, work):
                print("exported " + single["output"])
    for folder, sheets in sorted(sheets_by_folder.items()):
        if update_manifest(folder, sheets, config["pixelsPerUnit"]):
            print("updated " + os.path.relpath(os.path.join(folder, MANIFEST_NAME), ROOT))


if __name__ == "__main__":
    main()
