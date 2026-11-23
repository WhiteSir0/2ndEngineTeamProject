from pixelpng import Canvas, hex_color

from ui_kit_core import BLACK, WHITE, Sprite, grid, hotspot_pivot

SAND = hex_color("#F0BC48")
SAND_SHADE = hex_color("#B87A18")

CURSOR_PALETTE = {"K": BLACK, "W": WHITE, "s": SAND, "h": SAND_SHADE}

ARROW = (
    "K...........",
    "KK..........",
    "KWK.........",
    "KWWK........",
    "KWWWK.......",
    "KWWWWK......",
    "KWWWWWK.....",
    "KWWWWWWK....",
    "KWWWWWWWK...",
    "KWWWWWWWWK..",
    "KWWWWWWWWWK.",
    "KWWWWWWWWWWK",
    "KWWWWWWKKKKK",
    "KWWWKWWK....",
    "KWWKKWWK....",
    "KWK..KWWK...",
    "KK...KWWK...",
    "K.....KWWK..",
    "......KKK...",
)

HAND = (
    ".....KK.........",
    "....KWWK........",
    "....KWWK........",
    "....KWWK........",
    "....KWWK........",
    "....KWWKKK......",
    "....KWWKWWKKK...",
    "....KWWKWWKWWKK.",
    ".KK.KWWKWWKWWKWK",
    "KWWKKWWKWWKWWKWK",
    "KWWWKWWWWWWWWWWK",
    ".KWWKWWWWWWWWWWK",
    ".KWWWWWWWWWWWWWK",
    "..KWWWWWWWWWWWWK",
    "..KWWWWWWWWWWWWK",
    "...KWWWWWWWWWWK.",
    "....KWWWWWWWWWK.",
    "....KWWWWWWWWK..",
    ".....KWWWWWWWK..",
    ".....KWWWWWWWK..",
    ".....KWWWWWWWK..",
    ".....KKKKKKKKK..",
)

I_BEAM = (
    "KKK.KKK",
    "KWWKWWK",
    "KKKWKKK",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "..KWK..",
    "KKKWKKK",
    "KWWKWWK",
    "KKK.KKK",
)

MOVE = (
    ".........K.........",
    "........KWK........",
    ".......KWWWK.......",
    "......KWWWWWK......",
    "......KKKWKKK......",
    "........KWK........",
    "...KK...KWK...KK...",
    "..KWK...KWK...KWK..",
    ".KWWKKKKKWKKKKKWWK.",
    "KWWWWWWWWWWWWWWWWWK",
    ".KWWKKKKKWKKKKKWWK.",
    "..KWK...KWK...KWK..",
    "...KK...KWK...KK...",
    "........KWK........",
    "......KKKWKKK......",
    "......KWWWWWK......",
    ".......KWWWK.......",
    "........KWK........",
    ".........K.........",
)

HOURGLASS = (
    "KKKKKKKKKKKKK",
    "KWWWWWWWWWWWK",
    "KKKKKKKKKKKKK",
    ".KWWWWWWWWWK.",
    ".KWWWWWWWWWK.",
    ".KWWWWWWWWWK.",
    ".KWWWWWWWWWK.",
    "..KWWWWWWWK..",
    "...KWWWWWK...",
    "....KWWWK....",
    ".....KWK.....",
    ".....KWK.....",
    "....KWWWK....",
    "...KWWWWWK...",
    "..KWWWWWWWK..",
    ".KWWWWWWWWWK.",
    ".KWWWWWWWWWK.",
    ".KWWWWWWWWWK.",
    ".KWWWWWWWWWK.",
    "KKKKKKKKKKKKK",
    "KWWWWWWWWWWWK",
    "KKKKKKKKKKKKK",
)

HOURGLASS_FLIP = (
    (
        ".............",
        ".............",
        ".............",
        ".............",
        "KKKKKKKKKKKKK",
        "KWWWWWWWWWWWK",
        "KKKKKKKKKKKKK",
        ".KWWWWWWWWWK.",
        "..KWWWWWWWK..",
        "....KWWWK....",
        ".....KsK.....",
        "....KsshK....",
        "..KsssssshK..",
        ".KsssssssshK.",
        ".KsssssssshK.",
        "KKKKKKKKKKKKK",
        "KWWWWWWWWWWWK",
        "KKKKKKKKKKKKK",
        ".............",
        ".............",
        ".............",
        ".............",
    ),
    (
        ".............",
        ".............",
        ".............",
        ".............",
        "KKKKKKKKKKKKK",
        "KWWWWWWWWWWWK",
        "KKKKKKKKKKKKK",
        ".KsssssssshK.",
        "..KsssssshK..",
        "....KsshK....",
        ".....KWK.....",
        "....KWWWK....",
        "..KWWWWWWWK..",
        ".KWWWWWWWWWK.",
        ".KWWWWWWWWWK.",
        "KKKKKKKKKKKKK",
        "KWWWWWWWWWWWK",
        "KKKKKKKKKKKKK",
        ".............",
        ".............",
        ".............",
        ".............",
    ),
)

MINI_HOURGLASS = (
    "KKKKKKKKK",
    "KWWWWWWWK",
    "KKKKKKKKK",
    ".KWWWWWK.",
    ".KWWWWWK.",
    "..KWWWK..",
    "...KWK...",
    "..KWWWK..",
    ".KWWWWWK.",
    ".KWWWWWK.",
    "KKKKKKKKK",
    "KWWWWWWWK",
    "KKKKKKKKK",
)

MINI_HOURGLASS_FLIP = (
    (
        ".........",
        ".........",
        "KKKKKKKKK",
        "KWWWWWWWK",
        "KKKKKKKKK",
        ".KWWWWWK.",
        "...KWK...",
        ".KsssshK.",
        "KKKKKKKKK",
        "KWWWWWWWK",
        "KKKKKKKKK",
        ".........",
        ".........",
    ),
    (
        ".........",
        ".........",
        "KKKKKKKKK",
        "KWWWWWWWK",
        "KKKKKKKKK",
        ".KsssshK.",
        "...KWK...",
        ".KWWWWWK.",
        "KKKKKKKKK",
        "KWWWWWWWK",
        "KKKKKKKKK",
        ".........",
        ".........",
    ),
)

DRAIN_FRAMES = 6


def glass_interior(rows):
    cells = []
    for yy, row in enumerate(rows):
        if row[0] != ".":
            continue
        for xx, key in enumerate(row):
            if key == "W" and "K" in row[:xx] and "K" in row[xx + 1:]:
                cells.append((xx, yy))
    return cells


def split_bulbs(cells, neck_rows):
    top = [cell for cell in cells if cell[1] < neck_rows[0]]
    neck = [cell for cell in cells if cell[1] in neck_rows]
    bottom = [cell for cell in cells if cell[1] > neck_rows[-1]]
    return top, neck, bottom


def drain_order(cells, center):
    return sorted(cells, key=lambda cell: (cell[1], abs(cell[0] - center), cell[0]))


def fill_order(cells, center):
    return sorted(cells, key=lambda cell: (-cell[1], abs(cell[0] - center), cell[0]))


def sand_color(cell, row_cells):
    rightmost = max(xx for xx, yy in row_cells if yy == cell[1])
    return SAND_SHADE if cell[0] == rightmost else SAND


def draw_sand(canvas, cells, all_cells, ox, oy):
    for cell in cells:
        canvas.set(ox + cell[0], oy + cell[1], sand_color(cell, all_cells))


def drain_frame(rows, frame, neck_rows, skip_top_rows, ox=0, oy=0, canvas=None):
    width = len(rows[0])
    center = width // 2
    canvas = canvas if canvas is not None else Canvas(width, len(rows))
    canvas.paste(grid(rows, CURSOR_PALETTE), ox, oy)
    cells = glass_interior(rows)
    top, neck, bottom = split_bulbs(cells, neck_rows)
    top = [cell for cell in top if cell[1] >= skip_top_rows]
    total = len(top)
    moved = round(total * frame / (DRAIN_FRAMES - 1))
    remaining_top = drain_order(top, center)[moved:]
    pile = fill_order(bottom, center)[:moved]
    draw_sand(canvas, remaining_top, top, ox, oy)
    draw_sand(canvas, pile, bottom, ox, oy)
    if 0 < frame < DRAIN_FRAMES - 1:
        pile_top = min((cell[1] for cell in pile), default=len(rows))
        for cell in neck:
            canvas.set(ox + cell[0], oy + cell[1], SAND)
        for yy in range(neck_rows[-1] + 1, pile_top):
            if (yy + frame) % 2 == 0:
                canvas.set(ox + center, oy + yy, SAND)
    return canvas


def busy_frames():
    frames = [drain_frame(HOURGLASS, frame, (10, 11), 4) for frame in range(DRAIN_FRAMES)]
    frames += [grid(rows, CURSOR_PALETTE) for rows in HOURGLASS_FLIP]
    return frames


def working_frames():
    frames = []
    for frame in range(DRAIN_FRAMES):
        canvas = grid(ARROW, CURSOR_PALETTE, 12, 19)
        result = Canvas(22, 22)
        result.paste(canvas, 0, 0)
        drain_frame(MINI_HOURGLASS, frame, (6,), 3, 13, 9, result)
        frames.append(result)
    for rows in MINI_HOURGLASS_FLIP:
        result = Canvas(22, 22)
        result.paste(grid(ARROW, CURSOR_PALETTE), 0, 0)
        result.paste(grid(rows, CURSOR_PALETTE), 13, 9)
        frames.append(result)
    return frames


def cursor(name, rows, hotspot):
    canvas = grid(rows, CURSOR_PALETTE)
    return Sprite(name, canvas, pivot=hotspot_pivot(canvas.width, canvas.height, *hotspot))


def build():
    sprites = [
        cursor("cursor_arrow.png", ARROW, (0, 0)),
        cursor("cursor_hand.png", HAND, (6, 0)),
        cursor("cursor_text.png", I_BEAM, (3, 8)),
        cursor("cursor_move.png", MOVE, (9, 9)),
    ]
    for index, canvas in enumerate(busy_frames()):
        sprites.append(Sprite("cursor_busy_%02d.png" % index, canvas, pivot=hotspot_pivot(13, 22, 6, 11)))
    for index, canvas in enumerate(working_frames()):
        sprites.append(Sprite("cursor_working_%02d.png" % index, canvas, pivot=hotspot_pivot(22, 22, 0, 0)))
    return sprites
