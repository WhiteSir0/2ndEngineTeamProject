import math

from ui_kit_paint import (
    Layer,
    box3d,
    compose,
    ellipse,
    polygon,
    recess,
    rect,
    ring,
    rounded_rect,
    thick_line,
)

SIZE = 32

QUESTION_MARK = (
    ".YYYYY.",
    "YYyyyYY",
    "YY...YY",
    ".....YY",
    "....YYY",
    "...YYY.",
    "..YYY..",
    "..YY...",
    ".......",
    "..YY...",
    "..YY...",
)

VIRUS_STICKER = (
    "P.m.P",
    ".PPP.",
    "mPWPm",
    ".PPP.",
    "P.m.P",
)


def monitor(layer, x, y, width, height, bottom, screen_painter, border=3, stand=True):
    layer.fill(rounded_rect(x, y, width, height), "c", "e", "u")
    sx, sy = x + border, y + border
    sw, sh = width - border * 2, height - border - bottom
    if border >= 2:
        recess(layer, sx - 1, sy - 1, sw + 2, sh + 2)
    screen_painter(layer, sx, sy, sw, sh)
    layer.put(x + width - 3, y + height - 2 - (bottom - 2) // 2, "g")
    if stand:
        neck_width = max(2, width // 3)
        neck_x = x + (width - neck_width) // 2
        layer.fill(rect(neck_x, y + height, neck_width, 2), "u")
        layer.hline(neck_x, neck_x + neck_width - 1, y + height, "U")
        base_width = min(width - 4, neck_width * 2 + 2)
        layer.fill(rect(x + (width - base_width) // 2, y + height + 2, base_width, 2), "c", "e", "u")


def desktop_screen(layer, x, y, width, height):
    layer.fill(rect(x, y, width, height), "T")
    layer.hline(x, x + width - 1, y + height - 1, "S")
    layer.put(x, y + height - 1, "g")
    layer.put(x + 1, y + height - 1, "W")
    wx = x + width - 9
    layer.fill(rect(wx, y + 2, 7, 5), "W", None, "G")
    layer.hline(wx, wx + 6, y + 2, "N")
    layer.put(wx + 6, y + 2, "S")
    layer.hline(wx + 1, wx + 4, y + 4, "G")
    layer.put(x + 1, y + 1, "S")
    layer.put(x + 1, y + 3, "S")
    layer.put(x + 1, y + 5, "S")
    layer.put(x, y, "t")
    layer.put(x + 1, y, "t")
    layer.put(x, y + 1, "t")


def wallpaper_screen(layer, x, y, width, height):
    layer.gradient(rect(x, y, width, height), ("N", "B", "b", "i"), y, y + height - 2)
    layer.fill(ellipse(x + width - 5, y + 3.5, 2.5, 2.5), "Y", "W", "F")
    hill = {cell for cell in ellipse(x + 5, y + height + 3, 10, 7) if x <= cell[0] < x + width and cell[1] < y + height}
    layer.fill(hill, "g", "a", "E")
    far = {cell for cell in ellipse(x + width - 2, y + height + 4, 9, 7) if x <= cell[0] < x + width and cell[1] < y + height} - hill
    layer.fill(far, "E", "g")
    layer.put(x, y, "i")
    layer.put(x + 1, y, "i")
    layer.put(x, y + 1, "i")


def power_screen(layer, x, y, width, height):
    layer.fill(rect(x, y, width, height), "n")
    layer.hline(x, x + width - 1, y + height - 1, "K")
    cx = x + width / 2.0
    cy = y + height / 2.0 + 0.5
    symbol = ring(cx, cy, 5.3, 3.2)
    symbol = {cell for cell in symbol if not (cell[1] + 0.5 < cy and abs(cell[0] + 0.5 - cx) < 2.2)}
    bar = rect(int(cx) - 1, int(cy) - 6, 2, 6)
    layer.fill(symbol, "R", "r", "d")
    layer.fill(bar, "R", "r", "d")
    layer.put(x, y, "v")
    layer.put(x + 1, y, "v")
    layer.put(x, y + 1, "v")


def tower(layer):
    box3d(layer, 19, 2, 9, 24, 3, 2, ("c", "e", "u"), ("e",), ("u", None, "U"))
    recess(layer, 20, 6, 7, 4)
    layer.hline(21, 25, 7, "K")
    layer.hline(21, 25, 8, "G")
    recess(layer, 20, 11, 7, 3)
    layer.hline(22, 25, 12, "K")
    layer.put(21, 12, "u")
    for yy in (16, 18, 20):
        layer.hline(21, 25, yy, "u")
    layer.fill(rect(21, 23, 2, 2), "S", "W", "G")
    layer.put(25, 24, "g")


def icon_computer():
    back = Layer(SIZE)
    tower(back)
    front = Layer(SIZE)
    monitor(front, 1, 7, 20, 17, 4, desktop_screen)
    front.stamp(VIRUS_STICKER, 2, 19)
    return compose(SIZE, back.outlined(), front.outlined())


def icon_display():
    layer = Layer(SIZE)
    monitor(layer, 2, 2, 28, 21, 5, wallpaper_screen)
    return compose(SIZE, layer.outlined())


def icon_shutdown():
    layer = Layer(SIZE)
    monitor(layer, 2, 2, 28, 21, 5, power_screen)
    return compose(SIZE, layer.outlined())


def mini_screen(layer, x, y, width, height):
    layer.fill(rect(x, y, width, height), "T")
    layer.put(x, y, "t")
    layer.put(x + 1, y, "t")
    layer.put(x, y + 1, "t")
    layer.hline(x + 2, x + width - 2, y + 2, "W")


def icon_network():
    cable = Layer(SIZE)
    cable.hline(6, 25, 23, "K")
    cable.vline(16, 12, 23, "K")
    cable.vline(6, 23, 25, "K")
    cable.vline(25, 23, 25, "K")
    cable.hline(6, 25, 24, "G")
    machines = []
    for x, y in ((10, 1), (1, 17), (20, 17)):
        layer = Layer(SIZE)
        monitor(layer, x, y, 11, 8, 2, mini_screen, border=2)
        machines.append(layer.outlined())
    return compose(SIZE, cable, *machines)


def folder_closed(layer, x=2, y=5, width=27, height=22):
    tab = polygon([(x + 1, y), (x + 9, y), (x + 11, y + 2), (x, y + 2), (x, y + 1)])
    back = rect(x, y + 2, width, 3)
    layer.fill(tab | back, "F", "y", "O")
    front = rect(x, y + 4, width, height - 4)
    layer.fill(front, "F", "y", "O")
    layer.hline(x + 1, x + width - 1, y + 3, "o")
    layer.dither(rect(x + 1, y + height - 2, width - 2, 1), "O")


def icon_folder():
    layer = Layer(SIZE)
    folder_closed(layer)
    return compose(SIZE, layer.outlined())


def open_folder_layers(paper=True):
    back = Layer(SIZE)
    tab = polygon([(3, 4), (11, 4), (13, 6), (2, 6), (2, 5)])
    back.fill(tab | rect(2, 6, 24, 21), "O", "F", "o")
    layers = [back.outlined()]
    if paper:
        sheet = Layer(SIZE)
        sheet.fill(rect(6, 3, 17, 14), "W", None, "S")
        for yy in (6, 8, 10, 12):
            sheet.hline(8, 20 - (yy % 4) * 2, yy, "G")
        layers.append(sheet.outlined())
    front = Layer(SIZE)
    front_mask = polygon([(8, 12), (31, 12), (26, 28), (2, 28)])
    front.fill(front_mask, "F", "y", "O")
    front.dither({cell for cell in front_mask if cell[1] == 26}, "O")
    layers.append(front.outlined())
    return layers


def icon_folder_open():
    return compose(SIZE, *open_folder_layers())


def bin_body(layer):
    body = polygon([(5, 8), (27, 8), (24, 29), (8, 29)]) | ellipse(16, 28.5, 8, 1.6)
    center = 12.0
    for xx, yy in body:
        distance = abs(xx + 0.5 - center) / 12.0
        layer.put(xx, yy, "W" if distance < 0.18 else ("L" if distance < 0.45 else ("S" if distance < 0.85 else "G")))
    for index in range(1, 7):
        top_x = 5 + index * 22 / 7.0
        bottom_x = 8 + index * 16 / 7.0
        for yy in range(10, 29):
            t = (yy - 8) / 21.0
            xx = int(round(top_x + (bottom_x - top_x) * t - 0.5))
            layer.put(xx, yy, "G" if xx < 20 else "x")
    for yy in (14, 21):
        for xx, cy in body:
            if cy == yy:
                layer.put(xx, yy, "G" if xx < 20 else "x")
    rim = ellipse(16, 8, 11.5, 3.2)
    layer.fill(rim, "L", "W", "G")
    return body


def icon_recycle_empty():
    layer = Layer(SIZE)
    bin_body(layer)
    layer.fill(ellipse(16, 8, 9.5, 2.0), "k", None, "x")
    return compose(SIZE, layer.outlined())


def crumpled(layer, cx, cy, rx, ry):
    blob = ellipse(cx, cy, rx, ry)
    layer.fill(blob, "W", "W", "S")
    layer.put(int(cx), int(cy), "S")
    layer.put(int(cx) - 1, int(cy) + 1, "S")
    layer.put(int(cx) + 1, int(cy) - 1, "L")
    return blob


def icon_recycle_full():
    layer = Layer(SIZE)
    bin_body(layer)
    layer.fill(ellipse(16, 8, 9.5, 2.0), "k", None, "x")
    papers = Layer(SIZE)
    papers.fill(polygon([(17, 0), (24, 2), (21, 9), (14, 8)]), "W", None, "S")
    papers.hline(18, 21, 3, "i")
    papers.hline(17, 21, 5, "i")
    crumpled(papers, 11.5, 6.5, 4.5, 3.5)
    crumpled(papers, 22.5, 7, 3.5, 2.5)
    crumpled(papers, 16, 8, 3, 2)
    return compose(SIZE, layer.outlined(), papers.outlined())


def document(layer, x, y, width, height, fold):
    page = polygon([(x, y), (x + width - fold, y), (x + width, y + fold), (x + width, y + height), (x, y + height)])
    layer.fill(page, "W", None, "S")
    flap = polygon([(x + width - fold, y), (x + width - fold, y + fold), (x + width, y + fold)])
    layer.fill(flap, "L", "W", "G")
    layer.line(x + width - fold, y, x + width - fold, y + fold - 1, "G")
    layer.line(x + width - fold, y + fold - 1, x + width - 1, y + fold - 1, "G")
    return page


def icon_notepad():
    layer = Layer(SIZE)
    page = rect(6, 5, 20, 25)
    layer.fill(page, "W", None, "S")
    layer.dither(rect(23, 6, 2, 23), "L")
    for yy in range(10, 28, 3):
        layer.hline(7, 23, yy, "i")
    layer.vline(10, 6, 28, "r")
    for yy, length in ((9, 10), (12, 12), (15, 7), (18, 11), (21, 9), (24, 5)):
        for xx in range(12, 12 + length):
            if (xx * 7 + yy) % 5 != 0:
                layer.put(xx, yy, "N" if yy < 16 else "G")
    binding = Layer(SIZE)
    binding.fill(rect(6, 3, 20, 3), "b", "i", "N")
    coils = Layer(SIZE)
    for index in range(6):
        xx = 8 + index * 3
        coils.fill(rect(xx, 1, 2, 5), "S", "W", "G")
    return compose(SIZE, layer.outlined(), binding.outlined(), coils.outlined())


def icon_erase():
    paper = Layer(SIZE)
    document(paper, 4, 2, 19, 26, 6)
    for yy, length in ((10, 13), (13, 11), (16, 14), (19, 9), (22, 12)):
        paper.hline(7, 7 + length - 1, yy, "G")
    paper.hline(7, 14, 7, "N")
    cross = Layer(SIZE)
    first = thick_line(15, 17, 28, 30, 1.9)
    second = thick_line(28, 17, 15, 30, 1.9)
    cross.fill(second, "R", "r", "d")
    cross.fill(first, "R", "r", "d")
    return compose(SIZE, paper.outlined(), cross.outlined())


def floppy(layer, x, y, size, label_lines=True):
    body = rect(x, y, size, size) - {(x + size - 1, y), (x + size - 2, y), (x + size - 1, y + 1)}
    layer.fill(body, "N", "B", "n")
    shutter_x = x + size // 4 + 1
    shutter_w = size // 2
    shutter_h = size * 3 // 8
    layer.fill(rect(shutter_x, y, shutter_w, shutter_h), "S", "W", "G")
    layer.fill(rect(shutter_x + shutter_w - 4, y + 1, 2, shutter_h - 2), "n")
    label = rect(x + 3, y + size // 2, size - 6, size // 2)
    layer.fill(label, "W", None, "S")
    if label_lines:
        for yy in range(y + size // 2 + 2, y + size - 1, 2):
            layer.hline(x + 5, x + size - 6, yy, "i")
    layer.put(x + 1, y + size - 2, "K")
    return body


def play_badge(layer, cx, cy, radius):
    disc = ellipse(cx, cy, radius, radius)
    layer.fill(disc, "g", "a", "E")
    layer.dither({cell for cell in disc if cell[0] + cell[1] > cx + cy + radius * 0.6}, "E")
    triangle = polygon([(cx - radius * 0.35, cy - radius * 0.6), (cx + radius * 0.65, cy), (cx - radius * 0.35, cy + radius * 0.6)])
    layer.fill(triangle, "W", None, "L")


def sparkle(layer, x, y):
    layer.stamp((
        "...K...",
        "..KYK..",
        ".KYWYK.",
        "KYWWWYK",
        ".KYWYK.",
        "..KYK..",
        "...K...",
    ), x, y)


def icon_newgame():
    disk = Layer(SIZE)
    floppy(disk, 2, 3, 22)
    badge = Layer(SIZE)
    play_badge(badge, 22.5, 22.5, 7.5)
    star = Layer(SIZE)
    sparkle(star, 24, 1)
    return compose(SIZE, disk.outlined(), badge.outlined(), star)


def right_arrow(layer, x, y):
    shape = polygon([(x, y + 4), (x + 7, y + 4), (x + 7, y), (x + 14, y + 7), (x + 7, y + 14), (x + 7, y + 10), (x, y + 10)])
    layer.fill(shape, "b", "i", "N")
    layer.dither({cell for cell in shape if cell[1] > y + 7}, "B")


def icon_continue():
    layers = open_folder_layers(paper=False)
    disk = Layer(SIZE)
    floppy(disk, 9, 1, 14, label_lines=False)
    arrow = Layer(SIZE)
    right_arrow(arrow, 16, 16)
    return compose(SIZE, layers[0], disk.outlined(), layers[1], arrow.outlined())


def gear(layer, cx, cy, body, teeth, hole, count):
    cells = set()
    for yy in range(int(cy - teeth) - 1, int(cy + teeth) + 2):
        for xx in range(int(cx - teeth) - 1, int(cx + teeth) + 2):
            dx, dy = xx + 0.5 - cx, yy + 0.5 - cy
            distance = math.hypot(dx, dy)
            angle = math.atan2(dy, dx) / (2 * math.pi) * count + 0.25
            on_tooth = (angle % 1.0) < 0.5
            if hole < distance <= body or (distance <= teeth and on_tooth and distance > hole):
                cells.add((xx, yy))
    layer.fill(cells, "S", "W", "G")
    layer.dither({cell for cell in cells if cell[0] + cell[1] > cx + cy + 2}, "G")
    return cells


def icon_settings():
    panel = Layer(SIZE)
    panel.fill(rect(2, 3, 23, 21), "S", "W", "G")
    panel.fill(rect(3, 4, 21, 3), "N")
    panel.hline(3, 23, 4, "b")
    panel.put(22, 5, "S")
    for index, (track_x, knob_y) in enumerate(((7, 15), (13, 10), (19, 17))):
        panel.vline(track_x, 9, 21, "K")
        panel.vline(track_x + 1, 9, 21, "W")
        knob = rect(track_x - 2, knob_y, 5, 3)
        panel.fill(knob, ("P", "C", "A")[index], "W", "K")
    cog = Layer(SIZE)
    gear(cog, 23.5, 23.5, 5.2, 7.6, 2.0, 8)
    return compose(SIZE, panel.outlined(), cog.outlined())


def icon_sound():
    speaker = Layer(SIZE)
    speaker.fill(rect(3, 12, 6, 9), "S", "W", "G")
    cone = polygon([(9, 12), (17, 4), (17, 29), (9, 21)])
    speaker.directional(cone, ("W", "L", "S", "G"), 0.35, 1.0)
    speaker.fill(rect(17, 4, 2, 25), "G", "S", "x")
    waves = Layer(SIZE)
    for radius in (5.5, 10.0):
        arc = set()
        for yy in range(SIZE):
            for xx in range(20, SIZE):
                dx, dy = xx + 0.5 - 18, yy + 0.5 - 16.5
                if abs(math.hypot(dx, dy) - radius) < 0.9 and abs(dy) < dx * 1.1:
                    arc.add((xx, yy))
        waves.fill(arc, "b", "i", "N")
    return compose(SIZE, speaker.outlined(), waves.outlined())


def icon_joystick():
    base = Layer(SIZE)
    box3d(base, 4, 19, 20, 6, 4, 3, ("x", "G", "k"), ("G", "S"), ("k",))
    base.fill(ellipse(9, 21, 2.5, 1.2), "R", "r", "d")
    base.fill(ellipse(25, 20, 1.6, 1.0), "Y")
    stick = Layer(SIZE)
    stick.fill(rect(15, 8, 3, 14), "S", "W", "G")
    stick.fill(ellipse(16.5, 22, 3.5, 1.5), "k")
    ball = Layer(SIZE)
    ball.fill(ellipse(16.5, 6, 5, 5), "R", "r", "d")
    ball.put(14, 3, "W")
    ball.put(13, 4, "W")
    ball.put(14, 4, "W")
    return compose(SIZE, base.outlined(), stick.outlined(), ball.outlined())


def drive_box(layer, y):
    front, top, side = box3d(layer, 3, y, 22, 7, 4, 4, ("S", "W", "G"), ("L", "W"), ("G", None, "x"))
    return y + 4


def icon_drive_hdd():
    layer = Layer(SIZE)
    front_y = drive_box(layer, 12)
    layer.fill(rect(5, front_y + 3, 3, 2), "g", "a", "E")
    layer.hline(10, 22, front_y + 2, "G")
    layer.hline(10, 22, front_y + 3, "W")
    layer.hline(10, 22, front_y + 4, "G")
    layer.hline(10, 22, front_y + 5, "W")
    layer.fill(rect(9, 13, 10, 2), "W", None, "S")
    return compose(SIZE, layer.outlined())


def icon_drive_floppy():
    drive = Layer(SIZE)
    front_y = drive_box(drive, 16)
    drive.hline(8, 20, front_y + 2, "K")
    drive.hline(8, 20, front_y + 3, "W")
    drive.fill(rect(21, front_y + 4, 3, 2), "S", "W", "G")
    drive.put(5, front_y + 4, "g")
    disk = Layer(SIZE)
    floppy(disk, 8, 1, 14, label_lines=False)
    return compose(SIZE, drive.outlined(), disk.outlined())


def icon_drive_cd():
    drive = Layer(SIZE)
    front_y = drive_box(drive, 16)
    drive.fill(rect(6, front_y + 2, 16, 2), "S", "G", "W")
    drive.fill(rect(19, front_y + 5, 3, 1), "G")
    drive.put(5, front_y + 5, "g")
    disc = Layer(SIZE)
    cx, cy, rx, ry = 15.5, 9.0, 11.5, 6.5
    surface = ellipse(cx, cy, rx, ry)
    disc.directional(surface, ("W", "L", "L", "S"), 1.0, 1.6)
    rainbow = ("C", "a", "Y", "A", "P")
    for xx, yy in surface:
        dx = xx + 0.5 - cx
        dy = (yy + 0.5 - cy) * rx / ry
        radius = math.hypot(dx, dy)
        angle = math.degrees(math.atan2(dy, dx))
        in_sheen = abs(angle + 135) < 24 or abs(angle - 45) < 24
        if in_sheen and 4.5 < radius < 10.8:
            disc.put(xx, yy, rainbow[min(len(rainbow) - 1, int((radius - 4.5) / 1.3))])
    disc.fill(ellipse(cx, cy, 3.6, 2.1), "S", "W", "G")
    disc.fill(ellipse(cx, cy, 1.6, 1.0), "k")
    return compose(SIZE, drive.outlined(), disc.outlined())


def key(layer, bow_center, tip, metal, teeth_side):
    bx, by = bow_center
    tx, ty = tip
    length = math.hypot(tx - bx, ty - by)
    ux, uy = (tx - bx) / length, (ty - by) / length
    px, py = -uy * teeth_side, ux * teeth_side
    bow = ellipse(bx, by, 4.6, 4.6) - ellipse(bx - ux * 0.5, by - uy * 0.5, 1.6, 1.6)
    shaft = thick_line(bx + ux * 4, by + uy * 4, tx, ty, 1.2)
    teeth = set()
    for t in (0.72, 0.9):
        sx, sy = bx + (tx - bx) * t, by + (ty - by) * t
        teeth |= thick_line(sx, sy, sx + px * 2.6, sy + py * 2.6, 1.0)
    base, light, dark = metal
    layer.fill(bow | shaft | teeth, base, light, dark)


def icon_keys():
    ring_layer = Layer(SIZE)
    ring_layer.fill(ring(16, 5.0, 4.0, 2.2), "S", "W", "G")
    silver = Layer(SIZE)
    key(silver, (23.5, 11.5), (6, 29), ("S", "W", "G"), -1)
    gold = Layer(SIZE)
    key(gold, (8.5, 11.5), (26, 29), ("F", "y", "O"), 1)
    return compose(SIZE, ring_layer.outlined(), silver.outlined(), gold.outlined())


def icon_help():
    back = Layer(SIZE)
    back.fill(rect(9, 6, 18, 24), "N", None, "n")
    pages = Layer(SIZE)
    pages.fill(rect(8, 5, 18, 23), "W", None, "S")
    for xx in range(25, 27):
        for yy in range(6, 28, 2):
            pages.put(xx, yy, "S")
    cover = Layer(SIZE)
    cover.fill(rect(4, 2, 20, 24), "b", "i", "N")
    cover.fill(rect(4, 2, 3, 24), "B", "b", "N")
    cover.vline(7, 3, 24, "N")
    mark = Layer(SIZE)
    mark.stamp(QUESTION_MARK, 12, 7)
    return compose(SIZE, back.outlined(), pages.outlined(), cover.outlined(), mark.outlined())


def icon_user():
    body = Layer(SIZE)
    shoulders = {cell for cell in ellipse(16, 31.5, 12.5, 10) if cell[1] <= 29}
    body.fill(shoulders, "T", "t", "N")
    body.dither({cell for cell in shoulders if cell[0] > 22}, "N")
    collar = polygon([(12, 21), (20, 21), (16, 26)])
    body.fill(collar, "W", None, "S")
    neck = Layer(SIZE)
    neck.fill(rect(14, 17, 5, 5), "s", None, "z")
    head = Layer(SIZE)
    face = ellipse(16.5, 11, 6, 7)
    head.fill(face, "s", "q", "z")
    hair = {cell for cell in ellipse(16.5, 9.5, 6.6, 6.2) if cell[1] < 9 or (cell[1] < 13 and (cell[0] < 12 or cell[0] > 20))}
    head.fill(hair, "H", "z", "h")
    head.put(14, 12, "K")
    head.put(18, 12, "K")
    head.hline(15, 17, 15, "z")
    return compose(SIZE, body.outlined(), neck.outlined(), head.outlined())


ICONS = {
    "computer": icon_computer,
    "recycle_empty": icon_recycle_empty,
    "recycle_full": icon_recycle_full,
    "notepad": icon_notepad,
    "folder": icon_folder,
    "folder_open": icon_folder_open,
    "network": icon_network,
    "settings": icon_settings,
    "display": icon_display,
    "sound": icon_sound,
    "joystick": icon_joystick,
    "newgame": icon_newgame,
    "continue": icon_continue,
    "erase": icon_erase,
    "shutdown": icon_shutdown,
    "drive_hdd": icon_drive_hdd,
    "drive_floppy": icon_drive_floppy,
    "drive_cd": icon_drive_cd,
    "keys": icon_keys,
    "help": icon_help,
    "user": icon_user,
}
