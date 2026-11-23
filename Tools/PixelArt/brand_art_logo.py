from brand_art_emblem import logo_emblem
from brand_art_paint import (
    BRAND_SHADOW,
    HOT_PINK,
    INK,
    MAGENTA,
    PINK_LIGHT,
    WHITE,
    bayer4_threshold,
    hex_color,
    mix,
    transparent,
)
from brand_art_type import WORD_GLYPHS, LetterStyle, render_text

CHROME_TOP = hex_color("#FFFFFF")
CHROME_MID = hex_color("#DDE3F5")
CHROME_HORIZON = hex_color("#8E9AD0")
CHROME_BOTTOM = hex_color("#EEF1FF")
CHROME_SHADE = hex_color("#5B63A8")


def chrome_face(t, x, y):
    if t < 0.5:
        return mix(CHROME_TOP, CHROME_MID, t / 0.5)
    lower = (t - 0.5) / 0.5
    return mix(CHROME_HORIZON, CHROME_BOTTOM, lower + (bayer4_threshold(x, y) - 0.5) * 0.25)


def pink_face(t, x, y):
    if t < 0.5:
        return mix(PINK_LIGHT, HOT_PINK, t / 0.5)
    return mix(HOT_PINK, MAGENTA, (t - 0.5) / 0.5 * 0.6)


UIOS_STYLE = LetterStyle(chrome_face, WHITE, CHROME_SHADE, INK, BRAND_SHADOW)
NINETY_EIGHT_STYLE = LetterStyle(pink_face, hex_color("#FFC2E0"), MAGENTA, INK, BRAND_SHADOW)

WORDMARK_GAP = 8
LOGO_GAP = 4
LOGO_WORDMARK_DROP = 1


def logo_wordmark():
    uios = render_text("UIOS", WORD_GLYPHS, 3, UIOS_STYLE)
    ninety_eight = render_text("98", WORD_GLYPHS, 3, NINETY_EIGHT_STYLE)
    canvas = transparent(uios.width + WORDMARK_GAP + ninety_eight.width, max(uios.height, ninety_eight.height))
    canvas.paste(uios, 0, 0)
    canvas.paste(ninety_eight, uios.width + WORDMARK_GAP, 0)
    return canvas


def logo_large():
    emblem = logo_emblem()
    wordmark = logo_wordmark()
    canvas = transparent(emblem.width + LOGO_GAP + wordmark.width, emblem.height)
    canvas.paste(emblem, 0, 0)
    canvas.paste(wordmark, emblem.width + LOGO_GAP, (emblem.height - wordmark.height) // 2 + LOGO_WORDMARK_DROP)
    return canvas
