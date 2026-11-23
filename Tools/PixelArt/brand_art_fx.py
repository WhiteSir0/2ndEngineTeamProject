import math
import random

from brand_art_paint import (
    BLACK,
    CYAN,
    DEEP_PURPLE,
    HOT_PINK,
    MAGENTA,
    NIGHT,
    PINK_LIGHT,
    PINK_PALE,
    TEAL,
    WHITE,
    bayer4_threshold,
    bayer_threshold,
    dithered_pick,
    hex_color,
    smoothstep,
    transparent,
    with_alpha,
)
from pixelpng import Canvas

SPLASH_BAR_WIDTH = 64
SPLASH_BAR_HEIGHT = 4
SPLASH_BAR_RAMP_PINK = [NIGHT, DEEP_PURPLE, MAGENTA, HOT_PINK, PINK_LIGHT, PINK_PALE, WHITE]
SPLASH_BAR_RAMP_CYAN = [NIGHT, DEEP_PURPLE, hex_color("#1F5F9A"), hex_color("#2FA6D8"), CYAN, hex_color("#BFF2FF"), WHITE]
SPLASH_BAR_ROW_BIAS = (0.12, 0.0, -0.04, -0.22)


def splash_bar():
    canvas = Canvas(SPLASH_BAR_WIDTH, SPLASH_BAR_HEIGHT)
    for x in range(SPLASH_BAR_WIDTH):
        phase = (x + 0.5) / SPLASH_BAR_WIDTH
        glow = 0.5 - 0.5 * math.cos(2.0 * math.pi * phase)
        glow = glow ** 1.6
        ramp = SPLASH_BAR_RAMP_PINK if phase < 0.5 else SPLASH_BAR_RAMP_CYAN
        for y in range(SPLASH_BAR_HEIGHT):
            canvas.set(x, y, dithered_pick(ramp, glow + SPLASH_BAR_ROW_BIAS[y], x, y, bayer4_threshold))
    return canvas


WALLPAPER_SIZE = 64
WALLPAPER_TONES = [hex_color("#007C7C"), TEAL, hex_color("#038484")]


def periodic_noise_field(size, cells, seed):
    rng = random.Random(seed)
    lattice = [[rng.random() for _ in range(cells)] for _ in range(cells)]
    cell = size / cells
    field = []
    for y in range(size):
        row = []
        gy = y / cell
        iy = int(gy)
        fy = gy - iy
        fy = fy * fy * (3 - 2 * fy)
        for x in range(size):
            gx = x / cell
            ix = int(gx)
            fx = gx - ix
            fx = fx * fx * (3 - 2 * fx)
            a = lattice[iy % cells][ix % cells]
            b = lattice[iy % cells][(ix + 1) % cells]
            c = lattice[(iy + 1) % cells][ix % cells]
            d = lattice[(iy + 1) % cells][(ix + 1) % cells]
            row.append((a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy)
        field.append(row)
    return field


WALLPAPER_BAND = 0.17


def wallpaper_tile():
    canvas = Canvas(WALLPAPER_SIZE, WALLPAPER_SIZE)
    broad = periodic_noise_field(WALLPAPER_SIZE, 4, 98)
    fine = periodic_noise_field(WALLPAPER_SIZE, 16, 7)
    for y in range(WALLPAPER_SIZE):
        for x in range(WALLPAPER_SIZE):
            tone = (broad[y][x] - 0.5) * 0.35 + (fine[y][x] - 0.5) * 0.3
            jitter = (bayer_threshold(x, y) - 0.5) * 0.22
            if tone < -WALLPAPER_BAND + jitter:
                color = WALLPAPER_TONES[0]
            elif tone > WALLPAPER_BAND + jitter:
                color = WALLPAPER_TONES[2]
            else:
                color = WALLPAPER_TONES[1]
            canvas.set(x, y, color)
    return canvas


CRT_SCANLINE_ALPHA = 72


def crt_scanline():
    canvas = transparent(1, 3)
    canvas.set(0, 2, with_alpha(BLACK, CRT_SCANLINE_ALPHA))
    return canvas


VIGNETTE_WIDTH = 64
VIGNETTE_HEIGHT = 36
VIGNETTE_MAX_ALPHA = 0.78


def crt_vignette():
    canvas = transparent(VIGNETTE_WIDTH, VIGNETTE_HEIGHT)
    for y in range(VIGNETTE_HEIGHT):
        for x in range(VIGNETTE_WIDTH):
            nx = (x + 0.5) / (VIGNETTE_WIDTH / 2.0) - 1.0
            ny = (y + 0.5) / (VIGNETTE_HEIGHT / 2.0) - 1.0
            distance = math.sqrt(nx ** 4 * 0.55 + ny ** 4 * 0.55 + (nx * nx + ny * ny) * 0.45)
            alpha = smoothstep(0.62, 1.42, distance) * VIGNETTE_MAX_ALPHA
            canvas.set(x, y, with_alpha(BLACK, int(round(alpha * 255))))
    return canvas


NOISE_SIZE = 64
NOISE_LEVELS = [0, 72, 150, 225, 255]


def noise_frame(index):
    rng = random.Random(9800 + index * 131)
    canvas = Canvas(NOISE_SIZE, NOISE_SIZE)
    row_bias = [rng.gauss(0.0, 0.08) for _ in range(NOISE_SIZE)]
    for _ in range(rng.randint(2, 4)):
        row = rng.randrange(NOISE_SIZE)
        row_bias[row] += rng.choice((0.25, -0.2))
    for y in range(NOISE_SIZE):
        for x in range(NOISE_SIZE):
            value = rng.random() * 0.85 + row_bias[y]
            if rng.random() < 0.04:
                value = 1.0
            level = NOISE_LEVELS[max(0, min(len(NOISE_LEVELS) - 1, int(value * len(NOISE_LEVELS))))]
            canvas.set(x, y, (level, level, level, 255))
    return canvas
