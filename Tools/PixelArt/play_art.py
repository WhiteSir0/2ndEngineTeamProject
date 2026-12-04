import math
import os
import random

from brand_art_paint import (
    BLACK,
    CYAN,
    HOT_PINK,
    MAGENTA,
    PINK_DEEP,
    PINK_LIGHT,
    PINK_PALE,
    WHITE,
    bayer4_threshold,
    outline_points,
    segment_points,
    stamp_rows,
    transparent,
)
from pixelpng import ImportManifest, hex_color
from ui_kit_chrome import stepped_gradient
from ui_kit_paint import ellipse, polygon, rect

NAVY = hex_color("#000080")
TITLE_BLUE = hex_color("#1084D0")
NIGHT = hex_color("#141433")
DEEP_VIOLET = hex_color("#2A1B4F")
SHADOW = hex_color("#808080")
FACE = hex_color("#C0C0C0")
LIGHT_GRAY = hex_color("#DFDFDF")
ORANGE = hex_color("#FF9E3D")
ORANGE_DEEP = hex_color("#C8560E")
YELLOW = hex_color("#FFE14D")
YELLOW_PALE = hex_color("#FFF6B8")
CYAN_PALE = hex_color("#C8F4FF")
RED = hex_color("#E02828")
RED_DARK = hex_color("#800000")
RED_LIGHT = hex_color("#FF8A8A")
WOOD = hex_color("#9C5C28")
WOOD_LIGHT = hex_color("#D09058")
WOOD_DARK = hex_color("#6A3A18")
ERROR_DARK = hex_color("#800000")
ERROR_LIGHT = hex_color("#E04848")

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PLAY_FOLDER = os.path.join(PROJECT_ROOT, "Assets", "SSW", "Art", "Play")

PLAYER_SIZE = 24
GROUND_Y = 21.6
BASE_X = 11.5
BASE_Y = 11.5
BASE_RADIUS = 5.6
SPIKE_ANGLES = (-135, -90, -45, 0, 45, 90, 135, 180)


def _normalized(x, y, z):
    length = math.sqrt(x * x + y * y + z * z)
    return x / length, y / length, z / length


LIGHT = _normalized(-0.48, -0.62, 0.62)


def rotate(x, y, degrees):
    radians = math.radians(degrees)
    cos, sin = math.cos(radians), math.sin(radians)
    return x * cos - y * sin, x * sin + y * cos


def ellipse_points(cx, cy, rx, ry, tilt=0.0):
    points = set()
    reach = int(math.ceil(max(rx, ry))) + 1
    for y in range(int(cy) - reach, int(cy) + reach + 1):
        for x in range(int(cx) - reach, int(cx) + reach + 1):
            lx, ly = rotate(x + 0.5 - cx, y + 0.5 - cy, -tilt)
            if (lx / rx) ** 2 + (ly / ry) ** 2 <= 1.0:
                points.add((x, y))
    return points


def ellipse_tone(x, y, cx, cy, rx, ry, tilt, highlight=True):
    lx, ly = rotate(x + 0.5 - cx, y + 0.5 - cy, -tilt)
    nx, ny = rotate(lx / rx, ly / ry, tilt)
    nz = math.sqrt(max(0.0, 1.0 - nx * nx - ny * ny))
    clean = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
    lit = clean + (bayer4_threshold(x, y) - 0.5) * 0.16
    if highlight and clean > 0.965:
        return PINK_PALE
    if highlight and clean > 0.84:
        return PINK_LIGHT
    if lit > 0.22:
        return HOT_PINK
    if lit > -0.08:
        return MAGENTA
    return PINK_DEEP


FACE_PALETTE = {"K": BLACK, "W": WHITE, "b": PINK_LIGHT, "D": PINK_DEEP, "m": MAGENTA}

EYES = {
    "open": ["WK", "KK", "KK"],
    "look_up": ["KW", "KK", ".."],
    "round": ["KKK", "KWK", "KKK"],
    "focus": ["KK", "KK"],
    "squeeze": ["K..", ".KK", "K.."],
    "x": ["K.K", ".K.", "K.K"],
}

MOUTHS = {
    "smile": ["K..K", ".KK."],
    "grin": ["KKKK", "K..K", ".KK."],
    "open": [".KK.", "KDDK", ".KK."],
    "o": [".K.", "KDK", ".K."],
    "flat": ["KKK"],
    "wavy": [".K.K", "K.K."],
}


class Spike:
    def __init__(self, angle, stalk=0.9, knob=1.25):
        self.angle = angle
        self.stalk = stalk
        self.knob = knob


class Foot:
    def __init__(self, x, y, behind=False):
        self.x = x
        self.y = y
        self.behind = behind


class VirusPose:
    def __init__(self, cx=BASE_X, cy=BASE_Y, rx=BASE_RADIUS, ry=BASE_RADIUS, tilt=0.0, spikes=None, feet=None,
                 eyes="open", mouth="smile", face_dx=1.1, face_dy=-0.3, sway=0.0, glow_tips=False):
        self.cx = cx
        self.cy = cy
        self.rx = rx
        self.ry = ry
        self.tilt = tilt
        self.spikes = spikes if spikes is not None else [Spike(angle + sway) for angle in SPIKE_ANGLES]
        self.feet = feet if feet is not None else []
        self.eyes = eyes
        self.mouth = mouth
        self.face_dx = face_dx
        self.face_dy = face_dy
        self.glow_tips = glow_tips

    def to_frame(self, local_x, local_y):
        rx, ry = rotate(local_x, local_y, self.tilt)
        return self.cx + rx, self.cy + ry

    def knob_center(self, spike):
        radians = math.radians(spike.angle)
        edge_x = math.cos(radians) * self.rx
        edge_y = math.sin(radians) * self.ry
        reach = spike.stalk + spike.knob * 0.6
        return self.to_frame(edge_x + math.cos(radians) * reach, edge_y + math.sin(radians) * reach)

    def stalk_start(self, spike):
        radians = math.radians(spike.angle)
        return self.to_frame(math.cos(radians) * (self.rx - 1.2), math.sin(radians) * (self.ry - 1.2))


def paint_virus(canvas, pose, outline=BLACK):
    body = ellipse_points(pose.cx, pose.cy, pose.rx, pose.ry, pose.tilt)
    stalks = set()
    knobs = []
    for spike in pose.spikes:
        kx, ky = pose.knob_center(spike)
        sx, sy = pose.stalk_start(spike)
        stalks |= segment_points(sx, sy, kx, ky, 2.0)
        knobs.append((kx, ky, spike.knob, ellipse_points(kx, ky, spike.knob, spike.knob)))
    legs = set()
    feet = []
    for foot in pose.feet:
        start_x = pose.cx + (foot.x - pose.cx) * 0.6
        start_y = pose.cy + pose.ry * 0.55
        legs |= segment_points(start_x, start_y, foot.x, foot.y - 0.6, 2.0)
        feet.append((foot, ellipse_points(foot.x, foot.y, 1.9, 1.35)))
    knob_union = set()
    for _, _, _, points in knobs:
        knob_union |= points
    foot_union = set()
    for _, points in feet:
        foot_union |= points
    everything = body | stalks | knob_union | legs | foot_union
    for x, y in (stalks | legs) - body - knob_union - foot_union:
        canvas.set(x, y, MAGENTA)
    for foot, points in sorted(feet, key=lambda item: not item[0].behind):
        for x, y in points - body:
            tone = ellipse_tone(x, y, foot.x, foot.y, 2.3, 1.7, 0.0, highlight=not foot.behind)
            canvas.set(x, y, MAGENTA if foot.behind and tone == HOT_PINK else tone)
    for kx, ky, radius, points in knobs:
        for x, y in points - body:
            if pose.glow_tips and math.hypot(x + 0.5 - kx, y + 0.5 - ky) < radius * 0.7:
                canvas.set(x, y, CYAN_PALE if y < ky else CYAN)
            else:
                canvas.set(x, y, ellipse_tone(x, y, kx, ky, radius + 0.5, radius + 0.5, 0.0))
    for x, y in body:
        canvas.set(x, y, ellipse_tone(x, y, pose.cx, pose.cy, pose.rx, pose.ry, pose.tilt))
    if outline is not None:
        for x, y in outline_points(everything):
            canvas.set(x, y, outline)
    paint_face(canvas, pose, body)
    return everything


def paint_face(canvas, pose, body):
    fx, fy = pose.to_frame(pose.face_dx * pose.rx / BASE_RADIUS, pose.face_dy)
    eye = EYES[pose.eyes]
    eye_width = len(eye[0])
    eye_top = int(round(fy - 2.5))
    left_x = int(round(fx - 1.5 - eye_width))
    right_x = int(round(fx + 1.5))
    mouth = MOUTHS[pose.mouth]
    mouth_x = int(round(fx - len(mouth[0]) / 2.0))
    mouth_y = int(round(fy + 1.5))
    clear_face_shadow(canvas, body, left_x - 1, eye_top - 1, right_x + eye_width, mouth_y + len(mouth))
    stamp_rows(canvas, eye, FACE_PALETTE, left_x, eye_top)
    stamp_rows(canvas, eye, FACE_PALETTE, right_x, eye_top)
    stamp_rows(canvas, mouth, FACE_PALETTE, mouth_x, mouth_y)
    for blush_x in (left_x - 1, right_x + eye_width):
        if (blush_x, eye_top + 3) in body:
            canvas.set(blush_x, eye_top + 3, PINK_LIGHT)


def clear_face_shadow(canvas, body, left, top, right, bottom):
    for y in range(top, bottom + 1):
        for x in range(left, right + 1):
            if (x, y) in body and canvas.get(x, y) in (MAGENTA, PINK_DEEP):
                canvas.set(x, y, HOT_PINK)


def virus_frame(pose):
    canvas = transparent(PLAYER_SIZE, PLAYER_SIZE)
    paint_virus(canvas, pose)
    return canvas


def streamed(angle, back=0.0, down=0.0):
    right_side = -90.0 < angle < 90.0
    angle += down if right_side else -down
    upper = angle < 0.0 or angle > 180.0
    return angle - back if upper else angle + back


def spike_ring(sway=0.0, back=0.0, down=0.0, front_stalk=1.0):
    spikes = []
    for angle in SPIKE_ANGLES:
        stalk = front_stalk if angle == SPIKE_ANGLES[2] else 1.0
        spikes.append(Spike(streamed(angle + sway, back, down), stalk))
    return spikes


def paint_thruster(canvas, pixels):
    for x, y, color in pixels:
        if canvas.inside(x, y) and canvas.get(x, y)[3] == 0:
            canvas.set(x, y, color)


def player_idle():
    cycle = [
        (0.0, 0.0, 0.0, [(10, 21, CYAN), (13, 22, CYAN_PALE)]),
        (-0.7, 0.15, 7.0, [(11, 21, CYAN_PALE), (12, 22, CYAN)]),
        (-1.2, 0.25, 14.0, [(11, 20, WHITE), (12, 21, CYAN), (10, 22, CYAN)]),
        (-0.7, 0.15, 7.0, [(12, 21, CYAN_PALE), (11, 22, CYAN)]),
    ]
    frames = []
    for lift, stretch, sway, sparks in cycle:
        pose = VirusPose(
            cy=BASE_Y + lift,
            rx=BASE_RADIUS - stretch,
            ry=BASE_RADIUS + stretch,
            spikes=spike_ring(sway),
        )
        canvas = virus_frame(pose)
        paint_thruster(canvas, sparks)
        frames.append(canvas)
    return frames


def player_run():
    steps = [
        (-0.4, 0.2, 4.0, [(0, 11, CYAN), (1, 12, WHITE), (2, 12, CYAN_PALE), (1, 13, CYAN)]),
        (-0.8, 0.1, 9.0, [(1, 10, CYAN), (0, 12, CYAN), (1, 12, WHITE), (2, 11, CYAN_PALE), (1, 14, CYAN)]),
        (-0.4, -0.1, 14.0, [(0, 11, CYAN_PALE), (1, 12, WHITE), (2, 12, CYAN), (1, 13, CYAN)]),
        (0.3, 0.2, 9.0, [(0, 12, CYAN), (1, 11, CYAN_PALE), (2, 12, WHITE), (1, 13, CYAN)]),
        (0.6, 0.1, 4.0, [(1, 11, WHITE), (0, 13, CYAN), (2, 12, CYAN_PALE), (0, 10, CYAN)]),
        (0.2, -0.1, 0.0, [(0, 12, CYAN), (1, 12, WHITE), (2, 11, CYAN), (1, 13, CYAN_PALE)]),
    ]
    frames = []
    for bob, squash, sway, sparks in steps:
        pose = VirusPose(
            cx=BASE_X + 1.1,
            cy=BASE_Y + bob,
            rx=BASE_RADIUS + squash + 0.3,
            ry=BASE_RADIUS - squash - 0.15,
            tilt=8.0,
            spikes=[Spike(streamed(angle + sway, 4.0, 0.0), 0.9, 1.15) for angle in SPIKE_ANGLES],
            eyes="open",
            mouth="smile",
            face_dx=1.4,
        )
        canvas = virus_frame(pose)
        paint_thruster(canvas, sparks)
        frames.append(canvas)
    return frames


def player_jump():
    pose = VirusPose(
        cy=BASE_Y - 1.0,
        rx=5.0,
        ry=6.4,
        tilt=4.0,
        spikes=spike_ring(down=8.0),
        eyes="look_up",
        mouth="grin",
        face_dy=-1.0,
    )
    canvas = virus_frame(pose)
    paint_thruster(canvas, [(10, 20, CYAN), (11, 21, WHITE), (12, 21, CYAN_PALE), (11, 22, CYAN), (13, 20, CYAN)])
    return [canvas]


def player_fall():
    pose = VirusPose(
        cx=BASE_X,
        cy=BASE_Y - 0.4,
        rx=6.2,
        ry=5.2,
        spikes=spike_ring(down=-8.0),
        eyes="round",
        mouth="o",
    )
    canvas = virus_frame(pose)
    paint_thruster(canvas, [(10, 2, CYAN), (13, 1, CYAN_PALE)])
    return [canvas]


def paint_afterimage(canvas, cx, cy, rx, ry, density):
    for x, y in ellipse_points(cx, cy, rx, ry):
        if canvas.get(x, y)[3] != 0:
            continue
        if density >= 2 and (x + y) % 2 == 0:
            canvas.set(x, y, CYAN_PALE if y < cy else CYAN)
        elif density == 1 and x % 2 == 0 and y % 2 == 0:
            canvas.set(x, y, PINK_LIGHT if y < cy else CYAN)


def paint_speed_lines(canvas, lines):
    for x0, x1, y, color in lines:
        for x in range(x0, x1 + 1):
            if canvas.inside(x, y) and canvas.get(x, y)[3] == 0:
                canvas.set(x, y, color)


DASH_SPIKES = (-158.0, -124.0, -82.0, 82.0, 124.0, 158.0)

DASH_SHAPES = [
    (13.2, 6.8, 4.8, 0.7, [(-3.2, 2)], [(0, 4, 9, WHITE), (1, 5, 12, CYAN), (0, 4, 15, CYAN)]),
    (14.0, 7.4, 4.3, 0.4, [(-3.2, 2), (-6.2, 1)], [(0, 6, 8, CYAN), (0, 7, 11, WHITE), (0, 7, 13, WHITE), (1, 6, 16, CYAN)]),
    (13.6, 7.1, 4.6, 0.5, [(-3.2, 1)], [(0, 2, 9, CYAN), (4, 6, 9, CYAN), (0, 5, 12, WHITE), (2, 5, 15, CYAN)]),
]


def player_dash():
    frames = []
    for cx, rx, ry, stalk, ghosts, lines in DASH_SHAPES:
        canvas = transparent(PLAYER_SIZE, PLAYER_SIZE)
        pose = VirusPose(
            cx=cx,
            cy=BASE_Y,
            rx=rx,
            ry=ry,
            tilt=0.0,
            spikes=[Spike(angle, stalk, 1.05) for angle in DASH_SPIKES],
            eyes="focus",
            mouth="grin",
            face_dx=1.8,
            glow_tips=True,
        )
        paint_virus(canvas, pose)
        for offset, density in ghosts:
            paint_afterimage(canvas, cx + offset, pose.cy, rx - 0.4, ry - 0.2, density)
        paint_speed_lines(canvas, lines)
        frames.append(canvas)
    return frames


def player_attack():
    poses = [
        VirusPose(cx=BASE_X - 0.8, cy=BASE_Y, rx=5.2, ry=6.1, tilt=-14.0, spikes=spike_ring(-18.0),
                  eyes="focus", mouth="flat", face_dx=0.8, glow_tips=True),
        VirusPose(cx=BASE_X + 1.5, cy=BASE_Y, rx=6.6, ry=5.0, tilt=12.0, spikes=spike_ring(14.0, back=12.0, front_stalk=1.3),
                  eyes="focus", mouth="open", face_dx=2.0, glow_tips=True),
        VirusPose(cx=BASE_X + 0.9, cy=BASE_Y, rx=6.1, ry=5.4, tilt=6.0, spikes=spike_ring(26.0, back=4.0),
                  eyes="focus", mouth="grin", face_dx=1.6, glow_tips=True),
        VirusPose(cx=BASE_X + 0.3, cy=BASE_Y, rx=5.8, ry=5.6, tilt=2.0, spikes=spike_ring(8.0),
                  eyes="open", mouth="smile", face_dx=1.2),
    ]
    return [virus_frame(pose) for pose in poses]


def player_hurt():
    poses = [
        VirusPose(cx=BASE_X - 1.0, cy=BASE_Y - 0.5, rx=5.0, ry=6.2, tilt=-16.0, spikes=spike_ring(-12.0, back=-8.0),
                  eyes="x", mouth="wavy", face_dx=0.5),
        VirusPose(cx=BASE_X + 0.2, cy=BASE_Y + 0.8, rx=6.3, ry=4.8, tilt=-6.0, spikes=spike_ring(6.0, down=-8.0),
                  eyes="x", mouth="wavy", face_dx=0.8),
    ]
    return [virus_frame(pose) for pose in poses]


def bayer(x, y):
    return bayer4_threshold(x, y)


def outline_mask(canvas, mask, color):
    for x, y in outline_points(mask):
        if canvas.inside(x, y) and (x, y) not in mask:
            canvas.set(x, y, color)


SLASH_OUTER = (1.0, 12.0, 26.0, 11.6)
SLASH_FRAMES = [
    ((0.2, 12.6, 24.6, 10.9), (-88.0, -28.0), 0.45),
    ((-3.4, 12.3, 24.2, 10.5), (-88.0, 72.0), 0.35),
    ((-1.8, 12.0, 23.8, 10.7), (-52.0, 88.0), 0.5),
    ((0.4, 11.8, 24.6, 11.0), (12.0, 88.0), 0.85),
]


def slash_frame(inner, sweep, fade):
    canvas = transparent(32, 24)
    ox, oy, orx, ory = SLASH_OUTER
    ix, iy, irx, iry = inner
    start, end = sweep
    mask = set()
    for y in range(canvas.height):
        for x in range(canvas.width):
            u = (x + 0.5 - ox) / orx
            v = (y + 0.5 - oy) / ory
            outer_r = math.hypot(u, v)
            inner_r = math.hypot((x + 0.5 - ix) / irx, (y + 0.5 - iy) / iry)
            if outer_r > 1.0 or inner_r <= 1.0:
                continue
            angle = math.degrees(math.atan2(v, u))
            if not start <= angle <= end:
                continue
            progress = (angle - start) / (end - start)
            if progress < fade and bayer(x, y) > progress / fade:
                continue
            radians = math.atan2(v, u)
            reach = math.hypot(orx * math.cos(radians), ory * math.sin(radians))
            depth = (1.0 - outer_r) * reach
            if depth < 1.0 or progress > 0.9:
                color = WHITE
            elif depth < 2.2:
                color = CYAN_PALE if progress > 0.6 else CYAN
            elif depth < 3.6:
                color = CYAN
            else:
                color = TITLE_BLUE
            canvas.set(x, y, color)
            mask.add((x, y))
    outline_mask(canvas, mask, NIGHT)
    return canvas


def fx_slash():
    return [slash_frame(inner, sweep, fade) for inner, sweep, fade in SLASH_FRAMES]


def star_points(cx, cy, length, thickness):
    points = set()
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        points |= segment_points(cx, cy, cx + dx * length, cy + dy * length, thickness)
    return points


def diagonal_points(cx, cy, inner, outer):
    points = set()
    for dx, dy in ((1, 1), (-1, -1), (1, -1), (-1, 1)):
        points |= segment_points(cx + dx * inner, cy + dy * inner, cx + dx * outer, cy + dy * outer, 1.2)
    return points


def hit_frame(core, ray, diagonal, palette, scatter):
    canvas = transparent(16, 16)
    cx = cy = 8.0
    mask = set()
    if ray > 0:
        mask |= star_points(cx, cy, ray, 2.0 if ray < 6 else 1.6)
    if diagonal is not None:
        mask |= diagonal_points(cx, cy, diagonal[0], diagonal[1])
    core_points = ellipse_points(cx, cy, core, core) if core > 0 else set()
    mask |= core_points
    for x, y in scatter:
        mask.add((x, y))
    center, middle, edge = palette
    for x, y in mask:
        distance = math.hypot(x + 0.5 - cx, y + 0.5 - cy)
        if (x, y) in core_points or distance < core + 1.0:
            canvas.set(x, y, center)
        elif distance < ray * 0.6:
            canvas.set(x, y, middle)
        else:
            canvas.set(x, y, edge)
    outline_mask(canvas, mask, ORANGE_DEEP)
    return canvas


def fx_hit():
    return [
        hit_frame(2.6, 5.0, (2.0, 3.6), (WHITE, WHITE, YELLOW_PALE), []),
        hit_frame(2.0, 7.0, (2.6, 5.2), (WHITE, YELLOW_PALE, ORANGE), []),
        hit_frame(0.0, 0.0, (4.0, 6.0), (YELLOW_PALE, ORANGE, ORANGE), [(8, 1), (8, 2), (1, 8), (2, 8), (14, 8), (13, 8), (8, 14), (8, 13)]),
        hit_frame(0.0, 0.0, None, (ORANGE, ORANGE, ORANGE), [(2, 3), (13, 2), (14, 12), (3, 13), (8, 0), (0, 9), (15, 7)]),
    ]


def puff(canvas, cx, cy, radius, sparse):
    points = ellipse_points(cx, cy, radius, radius * 0.85)
    kept = {(x, y) for x, y in points if not sparse or (x + y) % 2 == 0}
    for x, y in kept:
        canvas.set(x, y, WHITE if y + 0.5 < cy - radius * 0.2 and x + 0.5 < cx else (LIGHT_GRAY if y + 0.5 < cy + radius * 0.3 else FACE))
    return kept


def dust_frame(puffs, sparse):
    canvas = transparent(12, 8)
    mask = set()
    for cx, cy, radius in puffs:
        mask |= puff(canvas, cx, cy, radius, sparse)
    if not sparse:
        outline_mask(canvas, mask, SHADOW)
    return canvas


def fx_dust():
    return [
        dust_frame([(3.6, 6.0, 1.8), (8.4, 6.0, 1.8)], False),
        dust_frame([(2.4, 4.8, 2.2), (9.6, 4.8, 2.2), (6.0, 6.2, 1.4)], False),
        dust_frame([(1.8, 3.4, 2.0), (10.2, 3.4, 2.0), (6.0, 5.0, 1.2)], True),
    ]


POOF_PIECES = [(dx, dy) for dy in (-1.5, -0.5, 0.5, 1.5) for dx in (-1.5, -0.5, 0.5, 1.5)]


def poof_frame(step):
    canvas = transparent(24, 24)
    center = 12.0
    if step == 0:
        block = {(x, y) for y in range(6, 18) for x in range(6, 18)}
        for x, y in block:
            canvas.set(x, y, WHITE if (x + y) % 6 else CYAN_PALE)
        outline_mask(canvas, block, NIGHT)
        canvas.line(9, 6, 12, 11, SHADOW)
        canvas.line(12, 11, 16, 14, SHADOW)
        return canvas
    rng = random.Random(40 + step)
    spread = [0.0, 3.2, 4.4, 5.4, 6.2, 6.8][step]
    size = [3, 3, 3, 2, 2, 1][step]
    survival = [1.0, 1.0, 0.85, 0.65, 0.45, 0.25][step]
    for index, (dx, dy) in enumerate(POOF_PIECES):
        if rng.random() > survival:
            continue
        jitter_x = rng.uniform(-0.6, 0.6)
        jitter_y = rng.uniform(-0.6, 0.6) - step * 0.3
        px = int(round(center + dx * spread + jitter_x - size / 2.0))
        py = int(round(center + dy * spread + jitter_y - size / 2.0))
        piece = {(px + i, py + j) for i in range(size) for j in range(size)}
        tone = (WHITE, CYAN_PALE, LIGHT_GRAY, CYAN)[(index + step) % 4] if step < 4 else (CYAN, FACE, CYAN_PALE)[index % 3]
        for x, y in piece:
            canvas.set(x, y, tone)
        if size > 1:
            outline_mask(canvas, piece, NIGHT)
    return canvas


def fx_poof():
    return [poof_frame(step) for step in range(6)]


SPAWN_SHAPE = (5, 4, 19, 21)


def spawn_frame(step):
    canvas = transparent(24, 24)
    rng = random.Random(70 + step)
    left, top, right, bottom = SPAWN_SHAPE
    if step == 4:
        mask = {(x, y) for y in range(top, bottom) for x in range(left, right)}
        mask -= {(left, top), (right - 1, top), (left, bottom - 1), (right - 1, bottom - 1)}
        for x, y in mask:
            canvas.set(x, y, WHITE if (y % 2 == 0 or (x + y) % 3) else CYAN_PALE)
        for y in range(top + 1, bottom - 1):
            canvas.set(left - 1, y, CYAN)
            canvas.set(right, y, MAGENTA)
        return canvas
    line_counts = [5, 8, 11, 14]
    pull = [0.0, 0.45, 0.8, 1.0][step]
    for index in range(line_counts[step]):
        y = rng.randint(top, bottom - 1) if step >= 2 else rng.randint(1, 22)
        if step == 3:
            y = top + index + (index // 4)
            if y >= bottom:
                continue
        free_x0 = rng.randint(0, 14)
        free_x1 = free_x0 + rng.randint(3, 9)
        jitter = int(round((1.0 - pull) * rng.randint(-3, 3)))
        x0 = int(round(free_x0 * (1.0 - pull) + left * pull)) + jitter
        x1 = int(round(free_x1 * (1.0 - pull) + (right - 1) * pull)) + jitter
        color = CYAN if index % 2 == 0 else HOT_PINK
        core = WHITE if step >= 2 and index % 3 == 0 else color
        for x in range(max(0, x0), min(23, x1) + 1):
            canvas.set(x, y, core)
        canvas.set(x0 - 1, y, CYAN)
        canvas.set(x1 + 1, y, MAGENTA)
    return canvas


def fx_spawn():
    return [spawn_frame(step) for step in range(5)]


SHOCKWAVE_FRAMES = [(7.0, 4.0, 0.0), (15.0, 5.0, 0.0), (24.0, 5.5, 0.15), (32.0, 5.0, 0.35), (39.5, 4.5, 0.55), (45.5, 4.0, 0.75)]


def shockwave_frame(radius, thickness, fade):
    canvas = transparent(96, 96)
    center = 48.0
    for y in range(96):
        for x in range(96):
            distance = math.hypot(x + 0.5 - center, y + 0.5 - center)
            depth = radius - distance
            if depth < 0.0 or depth > thickness * 2.2:
                continue
            threshold = bayer(x, y)
            if depth > thickness:
                if threshold > 0.5 * (1.0 - (depth - thickness) / (thickness * 1.2)) - fade * 0.3:
                    continue
                canvas.set(x, y, CYAN)
                continue
            if threshold < fade:
                continue
            if depth < 1.0:
                canvas.set(x, y, WHITE)
            elif depth < 2.0:
                canvas.set(x, y, CYAN_PALE)
            elif depth < thickness - 1.0:
                canvas.set(x, y, CYAN)
            else:
                canvas.set(x, y, TITLE_BLUE)
    return canvas


def fx_shockwave():
    return [shockwave_frame(radius, thickness, fade) for radius, thickness, fade in SHOCKWAVE_FRAMES]


def bolt_core(rng, cx, cy, start, span, radius):
    layer = transparent(24, 24)
    segments = 5
    points = []
    for index in range(segments + 1):
        angle = math.radians(start + span * index / segments)
        offset = 0.0 if index in (0, segments) else (1.4 if index % 2 else -1.2) * rng.uniform(0.8, 1.1)
        distance = radius + offset
        points.append((int(round(cx + math.cos(angle) * distance)), int(round(cy + math.sin(angle) * distance))))
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        layer.line(x0, y0, x1, y1, WHITE)
    return {(x, y) for y in range(24) for x in range(24) if layer.get(x, y)[3]}


def overclock_frame(step):
    canvas = transparent(24, 24)
    rng = random.Random(90 + step)
    cx, cy = 11.5, 12.5
    core = set()
    for index in range(3):
        start = step * 47.0 + index * 120.0 + rng.uniform(-15.0, 15.0)
        core |= bolt_core(rng, cx, cy, start, rng.uniform(42.0, 58.0), 9.0)
    glow = set()
    for x, y in core:
        for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            neighbour = (x + ox, y + oy)
            if neighbour not in core and canvas.inside(*neighbour) and math.hypot(neighbour[0] + 0.5 - cx, neighbour[1] + 0.5 - cy) > 7.0:
                glow.add(neighbour)
    for x, y in glow:
        canvas.set(x, y, ORANGE if (x + y) % 2 else ORANGE_DEEP)
    for x, y in core:
        canvas.set(x, y, WHITE if (x * 3 + y + step) % 5 == 0 else YELLOW_PALE)
    for index in range(4):
        angle = math.radians(rng.uniform(0.0, 360.0))
        distance = rng.uniform(7.5, 11.0)
        canvas.set(int(round(cx + math.cos(angle) * distance)), int(round(cy + math.sin(angle) * distance)), YELLOW if index % 2 else ORANGE)
    return canvas


def fx_overclock():
    return [overclock_frame(step) for step in range(4)]


BULLET_PALETTE = {"d": RED_DARK, "R": RED, "r": RED_LIGHT, "W": WHITE, "o": ORANGE, "y": YELLOW_PALE}

BULLET_FRAMES = [
    [
        ".dddd.",
        "drrRRd",
        "drWRRd",
        "dRRRRd",
        "dRRRdd",
        ".ddd..",
    ],
    [
        ".dddd.",
        "dRooRd",
        "doyWod",
        "doyyod",
        "dRooRd",
        ".dddd.",
    ],
]


def fx_bullet():
    frames = []
    for rows in BULLET_FRAMES:
        canvas = transparent(6, 6)
        stamp_rows(canvas, rows, BULLET_PALETTE)
        frames.append(canvas)
    return frames


def edge_split(mask):
    light = {cell for cell in mask if (cell[0] - 1, cell[1]) not in mask or (cell[0], cell[1] - 1) not in mask}
    dark = {cell for cell in mask if (cell[0] + 1, cell[1]) not in mask or (cell[0], cell[1] + 1) not in mask}
    return light, dark


class PagePose:
    def __init__(self, x, y, width, height, lean=0.0, legs=None, eyes="open", flash=False, bob=0):
        self.x = x
        self.y = y + bob
        self.width = width
        self.height = height
        self.lean = lean
        self.legs = legs if legs is not None else [(7, 0), (10, 0), (13, 0), (16, 0)]
        self.eyes = eyes
        self.flash = flash

    def shear(self, yy):
        return self.lean * (1.0 - (yy - self.y) / float(self.height))


WORM_EYES = {
    "open": ["KW", "KK", "KK"],
    "angry": ["K.", "KK", "KK"],
    "wide": ["KKK", "KWK", "KKK"],
    "x": ["K.K", ".K.", "K.K"],
}


def paint_page(canvas, pose):
    fold = 4
    x, y, w, h = pose.x, pose.y, pose.width, pose.height
    top_shift = pose.shear(y)
    fold_shift = pose.shear(y + fold)
    page = polygon([(x + top_shift, y), (x + w - fold + top_shift, y), (x + w + fold_shift, y + fold), (x + w, y + h), (x, y + h)])
    flap = polygon([(x + w - fold + top_shift, y), (x + w - fold + fold_shift, y + fold), (x + w + fold_shift, y + fold)])
    light, dark = edge_split(page)
    for cell in page:
        canvas.set(cell[0], cell[1], FACE if cell in dark and not pose.flash else WHITE)
    for cell in flap:
        canvas.set(cell[0], cell[1], WHITE if pose.flash else LIGHT_GRAY)
    if not pose.flash:
        crease_x = int(round(x + w - fold + fold_shift))
        canvas.hline(crease_x, int(round(x + w + fold_shift)) - 1, y + fold - 1, SHADOW)
        canvas.vline(crease_x - 1 if fold_shift < top_shift - 0.5 else crease_x, y, y + fold - 1, SHADOW)
    line_color = LIGHT_GRAY if pose.flash else SHADOW
    title_color = LIGHT_GRAY if pose.flash else NAVY
    for index, row in enumerate(range(y + 3, y + h - 1, 2)):
        shift = int(round(pose.shear(row)))
        length = (w - 7, w - 9, w - 6, w - 10)[index % 4] if index else w - 11
        canvas.hline(x + 2 + shift, x + 2 + shift + length - 1, row, title_color if index == 0 else line_color)
    outline_mask(canvas, page | flap, BLACK)
    return page | flap


def paint_page_eyes(canvas, pose):
    eye = WORM_EYES[pose.eyes]
    row = pose.y + 5
    shift = int(round(pose.shear(row)))
    right = pose.x + pose.width - len(eye[0]) - 2 + shift
    left = right - len(eye[0]) - 2
    for ex in (left, right):
        canvas.fill_rect(ex - 1, row - 1, len(eye[0]) + 2, len(eye) + 2, WHITE)
        stamp_rows(canvas, eye, {"K": BLACK, "W": WHITE}, ex, row)
    if pose.eyes == "angry":
        canvas.line(left - 1, row - 2, left + 1, row - 1, BLACK)
        canvas.line(right + 2, row - 2, right, row - 1, BLACK)


def paint_page_legs(canvas, pose, ground):
    hip_y = pose.y + pose.height + 1
    for index, (hip_x, step) in enumerate(pose.legs):
        hip_x += pose.x - 4
        color = SHADOW if index % 2 else BLACK
        foot_x = hip_x + step
        canvas.line(hip_x, hip_y, foot_x, ground, color)
        canvas.set(foot_x + 1, ground, color)


def worm_frame(pose):
    canvas = transparent(24, 16)
    paint_page_legs(canvas, pose, 15)
    paint_page(canvas, pose)
    paint_page_eyes(canvas, pose)
    return canvas


WORM_LEGS = [
    [(6, -1), (9, 1), (13, -1), (16, 1)],
    [(6, 0), (9, 0), (13, 0), (16, 0)],
    [(6, 1), (9, -1), (13, 1), (16, -1)],
    [(6, 0), (9, 0), (13, 0), (16, 0)],
]


def worm_walk():
    return [worm_frame(PagePose(4, 2, 15, 10, lean=(0.0, 0.6, 0.0, 0.6)[index], legs=legs, bob=(0, -1, 0, -1)[index]))
            for index, legs in enumerate(WORM_LEGS)]


def worm_windup():
    return [
        worm_frame(PagePose(3, 2, 15, 10, lean=-2.0, legs=[(6, 1), (9, 1), (13, 1), (16, 2)], eyes="angry")),
        worm_frame(PagePose(4, 3, 15, 9, lean=-3.0, legs=[(5, 1), (8, 2), (12, 2), (15, 2)], eyes="angry")),
    ]


def worm_lunge():
    return [
        worm_frame(PagePose(3, 2, 17, 10, lean=2.6, legs=[(6, -2), (9, -2), (14, 0), (18, 1)], eyes="wide")),
        worm_frame(PagePose(2, 3, 18, 9, lean=3.0, legs=[(5, -2), (8, -3), (15, -1), (19, 1)], eyes="wide")),
    ]


def worm_hurt():
    return [worm_frame(PagePose(3, 4, 17, 8, lean=-1.0, legs=[(6, -1), (9, 1), (14, -1), (17, 1)], eyes="x", flash=True))]


def target_page(canvas):
    x, y, w, h, fold = 3, 1, 14, 14, 4
    page = polygon([(x, y), (x + w - fold, y), (x + w, y + fold), (x + w, y + h), (x, y + h)])
    flap = polygon([(x + w - fold, y), (x + w - fold, y + fold), (x + w, y + fold)])
    light, dark = edge_split(page)
    for cell in page:
        canvas.set(cell[0], cell[1], FACE if cell in dark else WHITE)
    for cell in flap:
        canvas.set(cell[0], cell[1], LIGHT_GRAY)
    canvas.hline(x + w - fold, x + w - 1, y + fold - 1, SHADOW)
    canvas.vline(x + w - fold, y, y + fold - 1, SHADOW)
    cx, cy = 9.5, 8.5
    for radius, color in ((4.5, RED), (3.2, WHITE), (1.8, RED)):
        for cell in ellipse(cx, cy, radius, radius):
            if cell in page:
                canvas.set(cell[0], cell[1], color)
    canvas.set(8, 6, RED_LIGHT)
    return page | flap


def dummy_upright():
    canvas = transparent(20, 24)
    post = rect(9, 15, 2, 6)
    for cell in post:
        canvas.set(cell[0], cell[1], WOOD_LIGHT if cell[0] == 9 else WOOD)
    shape = target_page(canvas) | post
    outline_mask(canvas, shape, BLACK)
    return canvas


def dummy_base(canvas):
    base = rect(4, 21, 12, 2) | rect(6, 20, 8, 1)
    for cell in base:
        canvas.set(cell[0], cell[1], WOOD_LIGHT if cell[1] == 20 or (cell[1] == 21 and cell[0] in (4, 5)) else (WOOD_DARK if cell[1] == 22 else WOOD))
    outline_mask(canvas, base, BLACK)


def leaned(upright, lean, pivot_y=20):
    result = transparent(upright.width, upright.height)
    for y in range(upright.height):
        shift = int(round(lean * (pivot_y - y) / float(pivot_y))) if y < pivot_y else 0
        for x in range(upright.width):
            color = upright.get(x, y)
            if color[3]:
                result.set(x + shift, y, color)
    return result


def dummy_frame(lean):
    canvas = leaned(dummy_upright(), lean)
    dummy_base(canvas)
    return canvas


def dummy_idle():
    return [dummy_frame(0.0), dummy_frame(1.0)]


def dummy_hit():
    return [dummy_frame(2.4)]


POPUP_EYE_LOOK = [(-2, 0, "open"), (2, 0, "open"), (0, 0, "half"), (0, 0, "closed")]


def popup_eye_frame(look_x, look_y, lid):
    canvas = transparent(24, 24)
    triangle = polygon([(12.0, 0.6), (23.4, 22.4), (0.6, 22.4)])
    light, dark = edge_split(triangle)
    for cell in triangle:
        tone = RED
        if cell in light and cell[1] < 21:
            tone = RED_LIGHT
        if cell in dark or cell[1] == 21:
            tone = ERROR_DARK
        canvas.set(cell[0], cell[1], tone)
    outline_mask(canvas, triangle, BLACK)
    cx, cy = 12.0, 14.5
    white = ellipse(cx, cy, 5.6, 3.3)
    if lid == "closed":
        canvas.hline(7, 16, 15, BLACK)
        canvas.hline(8, 15, 16, ERROR_DARK)
        canvas.set(7, 16, BLACK)
        canvas.set(16, 16, BLACK)
        return canvas
    top_cut = cy - 0.5 if lid == "half" else -1.0
    white = {cell for cell in white if cell[1] + 0.5 > top_cut}
    for cell in white:
        canvas.set(cell[0], cell[1], WHITE)
    pupil_x, pupil_y = int(round(cx + look_x)) - 1, int(round(cy + look_y)) - 1
    for cell in rect(pupil_x, pupil_y, 3, 3):
        if cell in white:
            canvas.set(cell[0], cell[1], NIGHT)
    if (pupil_x, pupil_y) in white:
        canvas.set(pupil_x, pupil_y, WHITE)
    for cell in outline_points(white):
        if cell in triangle:
            canvas.set(cell[0], cell[1], BLACK)
    return canvas


def popup_eye():
    return [popup_eye_frame(*look) for look in POPUP_EYE_LOOK]


HEART_ROWS = [
    ".KKK...KKK.",
    "KRRRK.KRRRK",
    "KRWRRKRRRdK",
    "KRRRRRRRRdK",
    "KRRRRRRRRdK",
    ".KRRRRRRdK.",
    "..KRRRRdK..",
    "...KRRdK...",
    "....KdK....",
    ".....K.....",
]


def hud_heart():
    canvas = transparent(11, 10)
    stamp_rows(canvas, HEART_ROWS, {"K": BLACK, "R": RED, "d": ERROR_DARK, "W": WHITE})
    return canvas


def titlebar_error():
    return stepped_gradient(128, 14, ERROR_DARK, ERROR_LIGHT, 32)


ANIMATIONS = [
    ("player_idle", player_idle),
    ("player_run", player_run),
    ("player_jump", player_jump),
    ("player_fall", player_fall),
    ("player_dash", player_dash),
    ("player_attack", player_attack),
    ("player_hurt", player_hurt),
    ("fx_slash", fx_slash),
    ("fx_hit", fx_hit),
    ("fx_dust", fx_dust),
    ("fx_poof", fx_poof),
    ("fx_spawn", fx_spawn),
    ("fx_shockwave", fx_shockwave),
    ("fx_overclock", fx_overclock),
    ("fx_bullet", fx_bullet),
    ("worm_walk", worm_walk),
    ("worm_windup", worm_windup),
    ("worm_lunge", worm_lunge),
    ("worm_hurt", worm_hurt),
    ("dummy_idle", dummy_idle),
    ("dummy_hit", dummy_hit),
    ("popup_eye", popup_eye),
]

SINGLE_SPRITES = [
    ("titlebar_error.png", titlebar_error),
    ("hud_heart.png", hud_heart),
]


def build():
    sprites = []
    for prefix, draw in ANIMATIONS:
        for index, canvas in enumerate(draw()):
            sprites.append(("%s_%02d.png" % (prefix, index), canvas, {}))
    for file_name, draw in SINGLE_SPRITES:
        sprites.append((file_name, draw(), {}))
    return sprites


def main():
    manifest = ImportManifest(PLAY_FOLDER)
    for file_name, canvas, options in build():
        canvas.save(os.path.join(PLAY_FOLDER, file_name))
        manifest.add(file_name, **options)
    manifest.save()


if __name__ == "__main__":
    main()
