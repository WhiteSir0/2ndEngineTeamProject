import os

from pixelpng import ImportManifest, hex_color
from ui_kit_paint import Layer, compose, ellipse, polygon, rect, ring, thick_line

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
AVATAR_FOLDER = os.path.join(PROJECT_ROOT, "Assets", "SSW", "Art", "Avatars")

SIZE = 48

BLACK = hex_color("#000000")
WHITE = hex_color("#FFFFFF")
SILVER = hex_color("#C0C0C0")
SILVER_LIGHT = hex_color("#DFDFDF")
GRAY = hex_color("#808080")
GRAY_DARK = hex_color("#404040")
CHARCOAL = hex_color("#262626")

SKY_YELLOW = hex_color("#FFF4A8")
SUN_YELLOW = hex_color("#F8D850")
GRASS = hex_color("#00B000")
GRASS_LIGHT = hex_color("#90EE80")
GRASS_DARK = hex_color("#006800")
COMB_RED = hex_color("#E02828")
COMB_LIGHT = hex_color("#FF8080")
COMB_DARK = hex_color("#900000")
BEAK = hex_color("#FFA030")
BEAK_DARK = hex_color("#C06010")

PINK_PALE = hex_color("#FFD3EA")
PINK_LIGHT = hex_color("#FF9DCB")
HOT_PINK = hex_color("#FF4FA3")
MAGENTA = hex_color("#C2185B")
LAVENDER = hex_color("#D8C0F4")
LAVENDER_DARK = hex_color("#9C7CD0")
VIOLET = hex_color("#4A3A7C")

SKY = hex_color("#8CCBF4")
SKY_PALE = hex_color("#D8F0FF")
SKY_DEEP = hex_color("#4FA8E0")
FUR = hex_color("#9C5C28")
FUR_LIGHT = hex_color("#C8844A")
FUR_DARK = hex_color("#6A3A18")
MUZZLE = hex_color("#F0D0A0")
MUZZLE_DARK = hex_color("#D09058")
BOW_BLUE = hex_color("#1084D0")
BOW_DARK = hex_color("#000080")

NAVY = hex_color("#000080")
NIGHT = hex_color("#141433")
GOLD = hex_color("#F8D850")
GOLD_LIGHT = hex_color("#FFF4A8")
GOLD_DARK = hex_color("#C89828")
GOLD_DEEP = hex_color("#7C5C10")
SKIN = hex_color("#F8D0A0")
SKIN_LIGHT = hex_color("#FFE4C4")
SKIN_DARK = hex_color("#D09058")
SUIT = hex_color("#30304A")
SUIT_LIGHT = hex_color("#50506E")
SUIT_DARK = hex_color("#16162A")
TIE = hex_color("#C01818")
TIE_LIGHT = hex_color("#F04848")
TIE_DARK = hex_color("#700000")
HAIR_GRAY = hex_color("#A8A8A8")

LOCK_BG_TOP = hex_color("#3A3A46")
LOCK_BG_BOTTOM = hex_color("#1C1C24")
SILHOUETTE = hex_color("#0E0E14")
SILHOUETTE_EDGE = hex_color("#5A5A6A")


def framed_background(top, bottom, split=0.5):
    layer = Layer(SIZE)
    inner = rect(1, 1, SIZE - 2, SIZE - 2)
    for x, y in inner:
        t = (y - 1) / float(SIZE - 3)
        lower = t > split + 0.05 or (t > split - 0.05 and (x + y) % 2 == 0)
        layer.put(x, y, bottom if lower else top)
    for x in range(SIZE):
        layer.put(x, 0, BLACK)
        layer.put(x, SIZE - 1, BLACK)
    for y in range(SIZE):
        layer.put(0, y, BLACK)
        layer.put(SIZE - 1, y, BLACK)
    return layer


def inner_bevel(layer, light, dark, inset=1):
    last = SIZE - 1 - inset
    layer.hline(inset, last, inset, light)
    layer.vline(inset, inset, last, light)
    layer.hline(inset, last, last, dark)
    layer.vline(last, inset, last, dark)


def clipped(mask):
    return {cell for cell in mask if 1 <= cell[0] < SIZE - 1 and 1 <= cell[1] < SIZE - 1}


def avatar_myeonghui():
    background = framed_background(SKY_YELLOW, GRASS_LIGHT, 0.72)
    background.fill(clipped(ellipse(39.5, 9.5, 5.0, 5.0)), SUN_YELLOW, SKY_YELLOW, hex_color("#E8B830"))
    hill = clipped({cell for cell in ellipse(24, 58, 34, 19)})
    background.fill(hill, GRASS, GRASS_LIGHT, GRASS_DARK)
    background.dither({cell for cell in hill if cell[1] > 44}, GRASS_DARK)
    inner_bevel(background, WHITE, SUN_YELLOW)
    tail = Layer(SIZE)
    tail.fill(polygon([(6, 22), (13, 29), (11, 35), (6, 30)]), WHITE, None, SILVER)
    tail.fill(polygon([(9, 18), (15, 27), (12, 30), (8, 24)]), SILVER_LIGHT, WHITE, SILVER)
    feet = Layer(SIZE)
    for fx in (19, 28):
        feet.fill(rect(fx, 40, 2, 4), BEAK, None, BEAK_DARK)
        feet.fill(rect(fx - 2, 43, 6, 2), BEAK, None, BEAK_DARK)
    body = Layer(SIZE)
    body_mask = ellipse(24.5, 32.0, 13.5, 9.5) | ellipse(24.5, 21.0, 10.0, 9.5)
    body.fill(body_mask, WHITE, None, SILVER)
    body.dither({cell for cell in body_mask if cell[1] > 37 or cell[0] > 34}, SILVER)
    for side in (-1, 1):
        wing_center = 24.5 + side * 11.0
        wing = ellipse(wing_center, 32.0, 3.6, 6.0)
        body.fill(wing, SILVER_LIGHT, WHITE, GRAY)
        body.line(int(wing_center) - side, 30, int(wing_center), 35, SILVER)
    comb = Layer(SIZE)
    comb.fill(ellipse(20.5, 11.0, 2.6, 2.8) | ellipse(24.5, 9.5, 2.8, 3.2) | ellipse(28.5, 11.0, 2.6, 2.8), COMB_RED, COMB_LIGHT, COMB_DARK)
    face = Layer(SIZE)
    for ex in (20.5, 28.5):
        face.put(int(ex) - 1, 19, BLACK)
        face.put(int(ex), 19, BLACK)
        face.put(int(ex) - 1, 20, BLACK)
        face.put(int(ex), 20, BLACK)
        face.put(int(ex) - 1, 19, WHITE)
        for cell in ring(ex, 19.5, 3.9, 2.9):
            face.put(cell[0], cell[1], BLACK)
    face.hline(23, 25, 18, BLACK)
    face.put(15, 18, BLACK)
    face.put(16, 18, BLACK)
    face.put(32, 18, BLACK)
    face.put(33, 18, BLACK)
    beak = Layer(SIZE)
    beak.fill(polygon([(22.0, 23.0), (27.0, 23.0), (24.5, 27.5)]), BEAK, hex_color("#FFD080"), BEAK_DARK)
    wattle = Layer(SIZE)
    wattle.fill(ellipse(24.5, 29.0, 1.6, 1.8), COMB_RED, COMB_LIGHT, COMB_DARK)
    face.put(17, 23, COMB_LIGHT)
    face.put(18, 23, COMB_LIGHT)
    face.put(31, 23, COMB_LIGHT)
    face.put(32, 23, COMB_LIGHT)
    return compose(SIZE, background, tail.outlined(), feet.outlined(), comb.outlined(), body.outlined(), face, wattle.outlined(), beak.outlined())


def eighth_note(layer, x, y, height, color, light, beam_to=None):
    layer.fill(ellipse(x + 1.5, y + height + 0.5, 2.4, 1.7), color, light, None)
    layer.vline(x + 3, y, y + height, color)
    if beam_to is None:
        layer.line(x + 3, y, x + 6, y + 3, color)
        layer.line(x + 4, y, x + 6, y + 2, color)
        return
    end_x, end_height = beam_to
    layer.fill(ellipse(end_x + 1.5, y + end_height + 0.5, 2.4, 1.7), color, light, None)
    layer.vline(end_x + 3, y, y + end_height, color)
    layer.hline(x + 3, end_x + 3, y, color)
    layer.hline(x + 3, end_x + 3, y + 1, color)


def avatar_dayul():
    background = framed_background(PINK_PALE, LAVENDER, 0.55)
    inner_bevel(background, WHITE, LAVENDER_DARK)
    for x, y in ((8, 8), (40, 34), (11, 38), (36, 6), (6, 24)):
        background.put(x, y, WHITE)
        background.put(x - 1, y, PINK_LIGHT)
        background.put(x + 1, y, PINK_LIGHT)
        background.put(x, y - 1, PINK_LIGHT)
        background.put(x, y + 1, PINK_LIGHT)
    notes = Layer(SIZE)
    eighth_note(notes, 6, 9, 8, MAGENTA, HOT_PINK, beam_to=(13, 7))
    eighth_note(notes, 33, 25, 7, VIOLET, LAVENDER_DARK)
    eighth_note(notes, 9, 29, 6, HOT_PINK, PINK_LIGHT)
    handle = Layer(SIZE)
    handle.fill(thick_line(26.0, 26.0, 13.0, 41.0, 2.6), GRAY_DARK, GRAY, CHARCOAL)
    handle.fill(thick_line(24.5, 27.5, 21.5, 31.0, 3.2), HOT_PINK, PINK_LIGHT, MAGENTA)
    handle.put(16, 37, SILVER)
    handle.put(17, 36, SILVER)
    head = Layer(SIZE)
    head_mask = ellipse(30.5, 18.5, 8.0, 8.0)
    head.fill(head_mask, SILVER, WHITE, GRAY)
    for x, y in head_mask:
        if (x + y) % 2 == 0 and (x - 30.5) + (y - 18.5) > -4:
            head.put(x, y, GRAY if (x - 30.5) + (y - 18.5) > 4 else SILVER_LIGHT)
    head.fill(ellipse(27.5, 15.0, 2.2, 2.0), WHITE)
    ring_band = {cell for cell in ring(30.5, 18.5, 8.0, 6.6) if (cell[0] - 30.5) - (cell[1] - 18.5) < -2 and (cell[0] - 30.5) + (cell[1] - 18.5) > 0}
    for cell in ring_band:
        head.put(cell[0], cell[1], MAGENTA)
    return compose(SIZE, background, notes.outlined(VIOLET), handle.outlined(), head.outlined())


def avatar_seonhan():
    background = framed_background(SKY_PALE, SKY, 0.45)
    inner_bevel(background, WHITE, SKY_DEEP)
    for cx, cy, rx in ((10.0, 10.0, 5.0), (38.0, 14.0, 4.0)):
        background.fill(clipped(ellipse(cx, cy, rx, 2.2) | ellipse(cx + 2.0, cy - 1.5, rx * 0.6, 2.0)), WHITE, None, SKY_PALE)
    body = Layer(SIZE)
    body_mask = clipped(ellipse(24.0, 46.0, 15.0, 12.0))
    body.fill(body_mask, FUR, FUR_LIGHT, FUR_DARK)
    body.fill(clipped(ellipse(24.0, 46.0, 8.0, 7.0)), MUZZLE, None, MUZZLE_DARK)
    ears = Layer(SIZE)
    for ex in (13.0, 35.0):
        ears.fill(ellipse(ex, 12.0, 5.2, 5.2), FUR, FUR_LIGHT, FUR_DARK)
        ears.fill(ellipse(ex + (0.6 if ex < 24 else -0.6), 12.6, 2.6, 2.6), MUZZLE, None, MUZZLE_DARK)
    head = Layer(SIZE)
    head_mask = ellipse(24.0, 22.5, 13.0, 11.5)
    head.fill(head_mask, FUR, FUR_LIGHT, FUR_DARK)
    head.dither({cell for cell in head_mask if cell[0] + cell[1] > 54}, FUR_DARK)
    head.fill(ellipse(24.0, 27.5, 6.0, 4.6), MUZZLE, SKIN_LIGHT, MUZZLE_DARK)
    head.fill(ellipse(24.0, 24.8, 2.4, 1.6), CHARCOAL, GRAY_DARK, None)
    head.put(23, 24, SILVER)
    head.vline(24, 26, 28, CHARCOAL)
    head.line(21, 29, 23, 30, CHARCOAL)
    head.line(25, 30, 27, 29, CHARCOAL)
    head.hline(23, 25, 30, CHARCOAL)
    head.put(24, 30, MUZZLE)
    for ex in (18, 29):
        head.fill(rect(ex, 19, 2, 3), BLACK)
        head.put(ex, 19, WHITE)
    for bx in (15, 32):
        head.put(bx, 25, COMB_LIGHT)
        head.put(bx + 1, 25, COMB_LIGHT)
    bow = Layer(SIZE)
    bow.fill(polygon([(15.0, 34.0), (23.0, 37.0), (15.0, 41.0)]) | polygon([(33.0, 34.0), (25.0, 37.0), (33.0, 41.0)]), BOW_BLUE, SKY, BOW_DARK)
    bow.fill(rect(22, 35, 4, 4), BOW_BLUE, SKY, BOW_DARK)
    return compose(SIZE, background, body.outlined(), ears.outlined(), head.outlined(), bow.outlined())


def avatar_principal():
    background = framed_background(NAVY, NIGHT, 0.5)
    for x, y in rect(2, 2, SIZE - 4, SIZE - 4):
        if (x * 5 + y * 3) % 23 == 0:
            background.put(x, y, hex_color("#1C1C6A"))
    border = rect(1, 1, SIZE - 2, SIZE - 2) - rect(4, 4, SIZE - 8, SIZE - 8)
    background.fill(border, GOLD, GOLD_LIGHT, GOLD_DARK)
    background.hline(3, SIZE - 4, 3, GOLD_DEEP)
    background.vline(3, 3, SIZE - 4, GOLD_DEEP)
    background.hline(4, SIZE - 5, SIZE - 4, GOLD_LIGHT)
    background.vline(SIZE - 4, 4, SIZE - 4, GOLD_LIGHT)
    for cx, cy in ((2, 2), (SIZE - 3, 2), (2, SIZE - 3), (SIZE - 3, SIZE - 3)):
        background.put(cx, cy, WHITE)
    suit = Layer(SIZE)
    shoulders = {cell for cell in ellipse(24.0, 50.0, 19.0, 14.0) if 4 <= cell[1] < SIZE - 4 and 4 <= cell[0] < SIZE - 4}
    suit.fill(shoulders, SUIT, SUIT_LIGHT, SUIT_DARK)
    shirt = polygon([(18.0, 35.0), (30.0, 35.0), (24.0, 44.0)])
    suit.fill(shirt, WHITE, None, SILVER)
    suit.line(17, 36, 22, 44, SUIT_DARK)
    suit.line(31, 36, 26, 44, SUIT_DARK)
    tie = Layer(SIZE)
    tie.fill(polygon([(22.0, 36.0), (26.0, 36.0), (25.0, 38.0), (23.0, 38.0)]), TIE, TIE_LIGHT, TIE_DARK)
    tie.fill(polygon([(23.0, 38.0), (25.0, 38.0), (27.0, 44.0), (24.0, 46.5), (21.0, 44.0)]), TIE, TIE_LIGHT, TIE_DARK)
    tie.put(24, 41, GOLD)
    neck = Layer(SIZE)
    neck.fill(rect(20, 29, 8, 6), SKIN, None, SKIN_DARK)
    head = Layer(SIZE)
    head_mask = ellipse(24.0, 21.0, 9.5, 11.0)
    head.fill(head_mask, SKIN, SKIN_LIGHT, SKIN_DARK)
    for side in (-1, 1):
        ear = ellipse(24.0 + side * 9.6, 22.0, 1.8, 2.8)
        head.fill(ear - head_mask, SKIN, None, SKIN_DARK)
        tuft = {cell for cell in ellipse(24.0 + side * 8.0, 15.0, 2.6, 4.0) if cell in head_mask or cell in ear}
        head.fill(tuft, HAIR_GRAY, WHITE, GRAY)
    head.fill({cell for cell in head_mask if cell[1] <= 11}, HAIR_GRAY, WHITE, GRAY)
    head.put(21, 12, SKIN_LIGHT)
    head.put(22, 12, SKIN_LIGHT)
    for side in (-1, 1):
        inner_x = 24 + side * 1
        outer_x = 24 + side * 7
        head.line(inner_x, 19, outer_x, 16, BLACK)
        head.line(inner_x, 18, outer_x, 15, CHARCOAL)
        head.line(inner_x + side, 20, outer_x, 17, BLACK)
        eye_x = 24 + side * 4 - (1 if side < 0 else 0)
        head.fill(rect(eye_x, 21, 2, 2), BLACK)
        head.put(eye_x + (1 if side < 0 else 0), 21, WHITE)
    head.line(24, 22, 24, 25, SKIN_DARK)
    head.put(25, 25, SKIN_DARK)
    mustache = polygon([(18.5, 27.0), (24.0, 26.0), (29.5, 27.0), (28.0, 29.0), (24.0, 28.0), (20.0, 29.0)])
    head.fill(mustache, HAIR_GRAY, WHITE, GRAY)
    head.hline(22, 26, 30, SKIN_DARK)
    return compose(SIZE, background, suit.outlined(), tie.outlined(), neck.outlined(), head.outlined())


def avatar_locked():
    background = framed_background(LOCK_BG_TOP, LOCK_BG_BOTTOM, 0.5)
    inner_bevel(background, GRAY, BLACK)
    figure = Layer(SIZE)
    shoulders = {cell for cell in ellipse(24.0, 49.0, 18.0, 15.0) if cell[1] < SIZE - 1 and 1 <= cell[0] < SIZE - 1}
    figure.fill(shoulders, SILHOUETTE, SILHOUETTE_EDGE, None)
    figure.fill(ellipse(24.0, 18.0, 8.5, 9.5), SILHOUETTE, SILHOUETTE_EDGE, None)
    shackle = Layer(SIZE)
    outer = ellipse(31.5, 30.0, 6.0, 6.5)
    inner = ellipse(31.5, 30.0, 3.4, 3.9)
    shackle.fill({cell for cell in outer - inner if cell[1] <= 32}, SILVER, WHITE, GRAY)
    lock = Layer(SIZE)
    lock_body = rect(23, 32, 17, 12)
    lock.fill(lock_body, GOLD, GOLD_LIGHT, GOLD_DARK)
    lock.dither({cell for cell in lock_body if cell[1] >= 41}, GOLD_DARK)
    lock.hline(24, 38, 35, GOLD_DARK)
    lock.hline(24, 38, 36, GOLD_LIGHT)
    lock.fill(ellipse(31.5, 38.5, 1.6, 1.6), CHARCOAL)
    lock.fill(rect(31, 39, 1, 3), CHARCOAL)
    return compose(SIZE, background, figure, shackle.outlined(), lock.outlined())


AVATARS = [
    ("avatar_myeonghui.png", avatar_myeonghui),
    ("avatar_dayul.png", avatar_dayul),
    ("avatar_seonhan.png", avatar_seonhan),
    ("avatar_principal.png", avatar_principal),
    ("avatar_locked.png", avatar_locked),
]


def build():
    return [(file_name, draw(), {}) for file_name, draw in AVATARS]


def main():
    manifest = ImportManifest(AVATAR_FOLDER)
    for file_name, canvas, options in build():
        canvas.save(os.path.join(AVATAR_FOLDER, file_name))
        manifest.add(file_name, **options)
    manifest.save()


if __name__ == "__main__":
    main()
