from pixelpng import Canvas, hex_color

from ui_kit_core import (
    BAYER_4X4,
    BLACK,
    FACE,
    INACTIVE_DARK,
    INACTIVE_LIGHT,
    LIGHT,
    NAVY,
    SHADOW,
    TITLE_BLUE,
    TOOLTIP_YELLOW,
    WHITE,
    Sprite,
    checker,
    grid,
    stamp,
)

RAISED_WINDOW = (LIGHT, BLACK, WHITE, SHADOW)
RAISED_BUTTON = (WHITE, BLACK, LIGHT, SHADOW)
RAISED_HOVER = (WHITE, BLACK, WHITE, SHADOW)
PRESSED_BUTTON = (BLACK, WHITE, SHADOW, LIGHT)
SUNKEN_FIELD = (SHADOW, WHITE, BLACK, LIGHT)
THIN_SUNKEN = (SHADOW, WHITE)
ETCHED = (SHADOW, WHITE, WHITE, SHADOW)

HOVER_FACE = hex_color("#C8C8C8")

CHROME_PALETTE = {
    "K": BLACK,
    "G": SHADOW,
    "S": FACE,
    "L": LIGHT,
    "W": WHITE,
    "N": NAVY,
    "Y": TOOLTIP_YELLOW,
}

CLOSE_GLYPH = (
    "KK....KK",
    ".KK..KK.",
    "..KKKK..",
    "...KK...",
    "..KKKK..",
    ".KK..KK.",
    "KK....KK",
)

MINIMIZE_GLYPH = (
    "KKKKKK",
    "KKKKKK",
)

MAXIMIZE_GLYPH = (
    "KKKKKKKKK",
    "KKKKKKKKK",
    "K.......K",
    "K.......K",
    "K.......K",
    "K.......K",
    "K.......K",
    "K.......K",
    "KKKKKKKKK",
)

HELP_GLYPH = (
    ".KKKK.",
    "KK..KK",
    "....KK",
    "...KK.",
    "..KK..",
    "......",
    "..KK..",
)

CHECK_GLYPH = (
    "......K",
    ".....KK",
    "K...KKK",
    "KK.KKK.",
    "KKKKK..",
    ".KKK...",
    "..K....",
)

ARROW_UP_GLYPH = (
    "...K...",
    "..KKK..",
    ".KKKKK.",
    "KKKKKKK",
)

MENU_ARROW_GLYPH = (
    "K...",
    "KK..",
    "KKK.",
    "KKKK",
    "KKK.",
    "KK..",
    "K...",
)

RADIO_SHAPE = (
    "....oooo....",
    "..ooiiiioo..",
    ".oiiwwwwiio.",
    ".oiwwwwwwio.",
    "oiwwwwwwwwio",
    "oiwwwwwwwwio",
    "oiwwwwwwwwio",
    "oiwwwwwwwwio",
    ".oiwwwwwwio.",
    ".oiiwwwwiio.",
    "..ooiiiioo..",
    "....oooo....",
)

RADIO_DOT = (
    ".KK.",
    "KKKK",
    "KKKK",
    ".KK.",
)

SLIDER_THUMB = (
    "WWWWWWWWWWK",
    "WLLLLLLLLGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    "WLsssssssGK",
    ".WLsssssGK.",
    "..WLsssGK..",
    "...WLsGK...",
    "....WGK....",
    ".....K.....",
)

TAB_SHAPE = (
    "..WWWWWWWWWWWW..",
    ".WLLLLLLLLLLLLK.",
    "WLSSSSSSSSSSSSGK",
)

BALLOON_CLOSE = (
    ".GGGGGGG.",
    "GW.....WG",
    "G.KK.KK.G",
    "G..KKK..G",
    "G...K...G",
    "G..KKK..G",
    "G.KK.KK.G",
    "GW.....WG",
    ".GGGGGGG.",
)


def beveled(width, height, bevel, fill=FACE):
    canvas = Canvas(width, height, fill)
    canvas.bevel(0, 0, width, height, *bevel)
    return canvas


def outlined_box(width, height, edge, fill):
    canvas = Canvas(width, height, fill)
    canvas.rect_outline(0, 0, width, height, edge)
    return canvas


def checker_fill(canvas, x, y, width, height, first, second):
    for yy in range(y, y + height):
        for xx in range(x, x + width):
            canvas.set(xx, yy, first if checker(xx, yy) else second)


def stepped_gradient(width, height, left, right, steps):
    canvas = Canvas(width, height)
    band = width // steps
    for step in range(steps):
        t = step / (steps - 1)
        color = tuple(round(left[i] + (right[i] - left[i]) * t) for i in range(3)) + (255,)
        canvas.fill_rect(step * band, 0, band, height, color)
    return canvas


def title_button(glyph, origin, pressed):
    canvas = beveled(16, 14, PRESSED_BUTTON if pressed else RAISED_BUTTON)
    offset = 1 if pressed else 0
    stamp(canvas, glyph, origin[0] + offset, origin[1] + offset, CHROME_PALETTE)
    return canvas


def title_buttons():
    glyphs = (
        ("close", CLOSE_GLYPH, (4, 3)),
        ("min", MINIMIZE_GLYPH, (4, 9)),
        ("max", MAXIMIZE_GLYPH, (3, 2)),
        ("help", HELP_GLYPH, (5, 3)),
    )
    sprites = []
    for name, glyph, origin in glyphs:
        sprites.append(Sprite("titlebtn_%s.png" % name, title_button(glyph, origin, False)))
        sprites.append(Sprite("titlebtn_%s_pressed.png" % name, title_button(glyph, origin, True)))
    return sprites


def checkbox(interior, checked, check_color=BLACK):
    canvas = beveled(13, 13, SUNKEN_FIELD, interior)
    if checked:
        stamp(canvas, CHECK_GLYPH, 3, 3, {"K": check_color})
    return canvas


def checkboxes():
    return [
        Sprite("checkbox.png", checkbox(WHITE, False)),
        Sprite("checkbox_checked.png", checkbox(WHITE, True)),
        Sprite("checkbox_pressed.png", checkbox(FACE, False)),
        Sprite("checkbox_checked_pressed.png", checkbox(FACE, True)),
        Sprite("checkbox_disabled.png", checkbox(FACE, False)),
    ]


def radio(interior, checked):
    canvas = Canvas(12, 12)
    for yy, row in enumerate(RADIO_SHAPE):
        for xx, key in enumerate(row):
            top_left = xx + yy <= 11
            if key == "o":
                canvas.set(xx, yy, SHADOW if top_left else WHITE)
            elif key == "i":
                canvas.set(xx, yy, BLACK if top_left else LIGHT)
            elif key == "w":
                canvas.set(xx, yy, interior)
    if checked:
        stamp(canvas, RADIO_DOT, 4, 4, CHROME_PALETTE)
    return canvas


def radios():
    return [
        Sprite("radio.png", radio(WHITE, False)),
        Sprite("radio_checked.png", radio(WHITE, True)),
        Sprite("radio_pressed.png", radio(FACE, False)),
    ]


def slider_thumb(pressed):
    canvas = grid(SLIDER_THUMB, {"W": WHITE, "L": LIGHT, "G": SHADOW, "K": BLACK, "s": FACE})
    if pressed:
        for yy, row in enumerate(SLIDER_THUMB):
            for xx, key in enumerate(row):
                if key == "s" and checker(xx, yy):
                    canvas.set(xx, yy, WHITE)
    return canvas


def sliders():
    track = beveled(8, 4, SUNKEN_FIELD)
    tick = Canvas(1, 4, BLACK)
    return [
        Sprite("slider_track.png", track, border=(2, 2, 2, 2)),
        Sprite("slider_thumb.png", slider_thumb(False), pivot=(0.5, 0.5)),
        Sprite("slider_thumb_pressed.png", slider_thumb(True), pivot=(0.5, 0.5)),
        Sprite("slider_tick.png", tick),
    ]


def progress():
    frame = Canvas(8, 8, FACE)
    frame.bevel(0, 0, 8, 8, *THIN_SUNKEN)
    block = Canvas(6, 10, NAVY)
    return [
        Sprite("progress_frame.png", frame, border=(2, 2, 2, 2)),
        Sprite("progress_block.png", block),
    ]


def tab():
    canvas = Canvas(16, 16)
    stamp(canvas, TAB_SHAPE, 0, 0, CHROME_PALETTE)
    for yy in range(3, 16):
        stamp(canvas, (TAB_SHAPE[2],), 0, yy, CHROME_PALETTE)
    return canvas


def tabs():
    return [
        Sprite("tab_active.png", tab(), border=(3, 0, 3, 3)),
        Sprite("tab_inactive.png", tab(), border=(3, 0, 3, 3)),
        Sprite("tab_page.png", beveled(16, 16, RAISED_BUTTON), border=(3, 3, 3, 3)),
    ]


def buttons():
    default = Canvas(14, 14, FACE)
    default.rect_outline(0, 0, 14, 14, BLACK)
    default.bevel(1, 1, 12, 12, *RAISED_BUTTON)
    default_pressed = Canvas(14, 14, FACE)
    default_pressed.rect_outline(0, 0, 14, 14, BLACK)
    default_pressed.rect_outline(1, 1, 12, 12, SHADOW)
    return [
        Sprite("button_normal.png", beveled(12, 12, RAISED_BUTTON), border=(2, 2, 2, 2)),
        Sprite("button_hover.png", beveled(12, 12, RAISED_HOVER, HOVER_FACE), border=(2, 2, 2, 2)),
        Sprite("button_pressed.png", beveled(12, 12, PRESSED_BUTTON), border=(2, 2, 2, 2)),
        Sprite("button_default.png", default, border=(3, 3, 3, 3)),
        Sprite("button_default_pressed.png", default_pressed, border=(3, 3, 3, 3)),
    ]


def focus_rect():
    canvas = Canvas(8, 8)
    for yy in range(8):
        for xx in range(8):
            on_edge = xx in (0, 7) or yy in (0, 7)
            if on_edge and checker(xx, yy):
                canvas.set(xx, yy, BLACK)
    return canvas


def panels():
    thin = Canvas(6, 6, FACE)
    thin.bevel(0, 0, 6, 6, *THIN_SUNKEN)
    groupbox = Canvas(8, 8)
    groupbox.bevel(0, 0, 8, 8, *ETCHED)
    separator_h = Canvas(4, 2)
    separator_h.hline(0, 3, 0, SHADOW)
    separator_h.hline(0, 3, 1, WHITE)
    separator_v = Canvas(2, 4)
    separator_v.vline(0, 0, 3, SHADOW)
    separator_v.vline(1, 0, 3, WHITE)
    return [
        Sprite("white.png", Canvas(4, 4, WHITE), border=(1, 1, 1, 1)),
        Sprite("window_frame.png", beveled(16, 16, RAISED_WINDOW), border=(4, 4, 4, 4), pivot=(0.0, 1.0)),
        Sprite("panel_raised.png", beveled(8, 8, RAISED_BUTTON), border=(2, 2, 2, 2)),
        Sprite("panel_sunken.png", beveled(8, 8, SUNKEN_FIELD, WHITE), border=(2, 2, 2, 2)),
        Sprite("panel_sunken_face.png", beveled(8, 8, SUNKEN_FIELD), border=(2, 2, 2, 2)),
        Sprite("panel_thin_sunken.png", thin, border=(1, 1, 1, 1)),
        Sprite("groupbox.png", groupbox, border=(2, 2, 2, 2)),
        Sprite("separator_h.png", separator_h),
        Sprite("separator_v.png", separator_v),
        Sprite("focus_rect.png", focus_rect(), border=(1, 1, 1, 1)),
    ]


def title_bars():
    return [
        Sprite("titlebar_active.png", stepped_gradient(128, 14, NAVY, TITLE_BLUE, 32)),
        Sprite("titlebar_inactive.png", stepped_gradient(128, 14, INACTIVE_DARK, INACTIVE_LIGHT, 32)),
    ]


def taskbar():
    bar = Canvas(8, 8, FACE)
    bar.hline(0, 7, 0, LIGHT)
    bar.hline(0, 7, 1, WHITE)
    active = beveled(12, 12, PRESSED_BUTTON)
    checker_fill(active, 2, 2, 8, 8, WHITE, FACE)
    return [
        Sprite("taskbar.png", bar, border=(0, 0, 0, 2)),
        Sprite("task_button.png", beveled(12, 12, RAISED_BUTTON), border=(2, 2, 2, 2)),
        Sprite("task_button_active.png", active, border=(2, 2, 2, 2)),
    ]


def menus():
    return [
        Sprite("menu_frame.png", beveled(8, 8, RAISED_WINDOW), border=(3, 3, 3, 3)),
        Sprite("menu_arrow.png", grid(MENU_ARROW_GLYPH, {"K": BLACK})),
        Sprite("menu_arrow_white.png", grid(MENU_ARROW_GLYPH, {"K": WHITE})),
        Sprite("menu_check.png", grid(CHECK_GLYPH, {"K": BLACK})),
    ]


def balloon_frame():
    rows = (
        "...KKKKKKKKKK...",
        ".KKYYYYYYYYYYKK.",
        ".KYYYYYYYYYYYYK.",
        "KYYYYYYYYYYYYYYK",
    )
    middle = "KYYYYYYYYYYYYYYK"
    full = rows + (middle,) * 8 + tuple(reversed(rows))
    return grid(full, CHROME_PALETTE)


def balloon_tail():
    canvas = Canvas(14, 10)
    edge = []
    x, y = 13, 0
    end_x, end_y = 0, 9
    dx, dy = abs(end_x - x), -abs(end_y - y)
    error = dx + dy
    while True:
        edge.append((x, y))
        if x == end_x and y == end_y:
            break
        doubled = 2 * error
        if doubled >= dy:
            error += dy
            x -= 1
        if doubled <= dx:
            error += dx
            y += 1
    leftmost = {}
    for ex, ey in edge:
        leftmost[ey] = min(leftmost.get(ey, ex), ex)
    for row in range(10):
        canvas.set(0, row, BLACK)
        for xx in range(1, leftmost[row]):
            canvas.set(xx, row, TOOLTIP_YELLOW)
    for ex, ey in edge:
        canvas.set(ex, ey, BLACK)
    return canvas


def balloons():
    return [
        Sprite("tooltip_frame.png", outlined_box(6, 6, BLACK, TOOLTIP_YELLOW), border=(1, 1, 1, 1)),
        Sprite("balloon_frame.png", balloon_frame(), border=(5, 5, 5, 5)),
        Sprite("balloon_tail.png", balloon_tail(), pivot=(0.0, 1.0)),
        Sprite("balloon_close.png", grid(BALLOON_CLOSE, CHROME_PALETTE)),
    ]


def scroll_button(down, pressed):
    if pressed:
        canvas = outlined_box(16, 16, SHADOW, FACE)
    else:
        canvas = beveled(16, 16, RAISED_BUTTON)
    glyph = tuple(reversed(ARROW_UP_GLYPH)) if down else ARROW_UP_GLYPH
    offset = 1 if pressed else 0
    stamp(canvas, glyph, 4 + offset, 6 + offset, CHROME_PALETTE)
    return canvas


def scrollbars():
    track = Canvas(2, 2)
    checker_fill(track, 0, 0, 2, 2, WHITE, FACE)
    return [
        Sprite("scroll_track.png", track, wrap="repeat"),
        Sprite("scroll_up.png", scroll_button(False, False)),
        Sprite("scroll_up_pressed.png", scroll_button(False, True)),
        Sprite("scroll_down.png", scroll_button(True, False)),
        Sprite("scroll_down_pressed.png", scroll_button(True, True)),
    ]


def resize_grip():
    ridge = {0: SHADOW, 1: SHADOW, 2: WHITE}
    canvas = Canvas(12, 12)
    for yy in range(12):
        for xx in range(12):
            distance = 22 - (xx + yy)
            if 0 <= distance <= 10 and distance % 4 in ridge:
                canvas.set(xx, yy, ridge[distance % 4])
    return canvas


def dithers():
    half = Canvas(2, 2)
    half.set(0, 0, BLACK)
    half.set(1, 1, BLACK)
    sprites = [Sprite("dither_50.png", half, wrap="repeat")]
    for level in range(17):
        canvas = Canvas(4, 4)
        for yy in range(4):
            for xx in range(4):
                if BAYER_4X4[yy][xx] < level:
                    canvas.set(xx, yy, BLACK)
        sprites.append(Sprite("dither_fade_%02d.png" % level, canvas, wrap="repeat"))
    return sprites


def build():
    sprites = []
    sprites += panels()
    sprites += buttons()
    sprites += title_bars()
    sprites += title_buttons()
    sprites += checkboxes()
    sprites += radios()
    sprites += sliders()
    sprites += progress()
    sprites += tabs()
    sprites += taskbar()
    sprites += menus()
    sprites += balloons()
    sprites += scrollbars()
    sprites.append(Sprite("resize_grip.png", resize_grip()))
    sprites += dithers()
    return sprites
