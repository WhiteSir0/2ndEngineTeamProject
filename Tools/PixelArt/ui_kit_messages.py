from ui_kit_core import Sprite, checker
from ui_kit_paint import Layer, compose, ellipse, polygon, thick_line

SIZE = 32

EXCLAMATION = (
    ".KKK.",
    "KKKKK",
    "KKKKK",
    "KKKKK",
    ".KKK.",
    ".KKK.",
    ".KKK.",
    "..K..",
    "..K..",
    ".....",
    ".KKK.",
    ".KKK.",
    ".KKK.",
)

INFO_I = (
    "..bBB.",
    "..BBN.",
    "......",
    "bBBB..",
    ".BBB..",
    ".BBB..",
    ".BBB..",
    ".BBB..",
    ".BBB..",
    ".BBB..",
    "bBBBBN",
)

QUESTION = (
    "..bBBBB..",
    ".bBBBBBB.",
    "bBBN..BBN",
    "BBN...BBN",
    "......BBN",
    ".....BBN.",
    "....BBN..",
    "...BBN...",
    "...BBN...",
    ".........",
    "...bBN...",
    "...BBN...",
)


def drop_shadow(mask, dx=2, dy=2):
    shadow = Layer(SIZE)
    shifted = {(x + dx, y + dy) for x, y in mask}
    for x, y in shifted:
        if checker(x, y):
            shadow.put(x, y, "K")
    return shadow


def outline_mask(mask):
    grown = set(mask)
    for x, y in mask:
        grown.update(((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)))
    return grown


def msg_error():
    cx = cy = 15.0
    disc = ellipse(cx, cy, 13.75, 13.75)
    body = Layer(SIZE)
    body.directional(disc, ("r", "R", "R", "R", "d", "M"), 1.0, 1.0)
    for x, y in ((8, 7), (9, 6), (10, 6), (7, 8), (7, 9), (11, 5), (12, 5)):
        body.put(x, y, "W")
    cross = thick_line(10, 10, 20, 20, 1.75) | thick_line(20, 10, 10, 20, 1.75)
    body.fill({(x + 1, y + 1) for x, y in cross} & disc, "M")
    body.fill(cross, "W", None, "L")
    outlined = body.outlined()
    return compose(SIZE, drop_shadow(outline_mask(disc)), outlined)


def msg_warning():
    triangle = polygon([(15.0, 2.2), (28.6, 27.0), (1.4, 27.0)])
    body = Layer(SIZE)
    body.gradient(triangle, ("y", "Y", "Y", "F"), 3, 26)
    edge = {cell for cell in triangle if any((cell[0] + dx, cell[1] + dy) not in triangle for dx, dy in ((1, 0), (0, 1)))}
    body.fill(edge, "O")
    body.stamp(EXCLAMATION, 13, 10)
    return compose(SIZE, drop_shadow(outline_mask(triangle)), body.outlined())


def bubble_mask():
    oval = ellipse(15.0, 12.5, 13.4, 10.9)
    tail = polygon([(6.0, 19.0), (13.0, 21.5), (4.0, 29.0)])
    return oval | tail


def message_bubble(glyph, x, y):
    mask = bubble_mask()
    body = Layer(SIZE)
    body.fill(mask, "W", None, "S")
    body.dither({cell for cell in mask if cell[0] + cell[1] > 33 and cell[1] > 15}, "L")
    body.stamp(glyph, x, y)
    return compose(SIZE, drop_shadow(outline_mask(mask)), body.outlined())


def msg_info():
    return message_bubble(INFO_I, 13, 5)


def msg_question():
    return message_bubble(QUESTION, 11, 6)


def build():
    return [
        Sprite("msg_error.png", msg_error()),
        Sprite("msg_warning.png", msg_warning()),
        Sprite("msg_info.png", msg_info()),
        Sprite("msg_question.png", msg_question()),
    ]
