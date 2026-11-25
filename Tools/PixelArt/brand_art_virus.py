import math

from brand_art_paint import (
    BLACK,
    HOT_PINK,
    MAGENTA,
    PINK_DEEP,
    PINK_LIGHT,
    PINK_PALE,
    WHITE,
    bayer4_threshold,
    disc_points,
    outline_points,
    segment_points,
    stamp_rows,
    transparent,
)

LIGHT_DIRECTION = (-0.48, -0.62, 0.62)


def _normalized(vector):
    length = math.sqrt(sum(component * component for component in vector))
    return tuple(component / length for component in vector)


LIGHT = _normalized(LIGHT_DIRECTION)


def sphere_tone(x, y, cx, cy, radius, highlight=True):
    nx = (x + 0.5 - cx) / radius
    ny = (y + 0.5 - cy) / radius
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


class VirusShape:
    def __init__(self, cx, cy, radius, angles, stalk_length, stalk_width, knob_radius):
        self.cx = cx
        self.cy = cy
        self.radius = radius
        self.angles = angles
        self.stalk_length = stalk_length
        self.stalk_width = stalk_width
        self.knob_radius = knob_radius

    def knob_center(self, angle):
        distance = self.radius + self.stalk_length + self.knob_radius * 0.6
        radians = math.radians(angle)
        return self.cx + math.cos(radians) * distance, self.cy + math.sin(radians) * distance

    def body_points(self):
        return disc_points(self.cx, self.cy, self.radius)

    def stalk_points(self):
        points = set()
        for angle in self.angles:
            radians = math.radians(angle)
            start = self.radius - 1.0
            kx, ky = self.knob_center(angle)
            sx = self.cx + math.cos(radians) * start
            sy = self.cy + math.sin(radians) * start
            points |= segment_points(sx, sy, kx, ky, self.stalk_width)
        return points

    def knob_points(self):
        knobs = []
        for angle in self.angles:
            kx, ky = self.knob_center(angle)
            knobs.append((kx, ky, disc_points(kx, ky, self.knob_radius)))
        return knobs

    def paint(self, canvas, clip=None, outline=BLACK):
        body = self.body_points()
        stalks = self.stalk_points() - body
        knobs = self.knob_points()
        knob_union = set()
        for _, _, points in knobs:
            knob_union |= points
        stalks -= knob_union
        everything = body | stalks | knob_union
        if clip is not None:
            everything = {p for p in everything if clip(p)}
        for x, y in stalks:
            if (x, y) in everything:
                canvas.set(x, y, MAGENTA)
        for kx, ky, points in knobs:
            for x, y in points:
                if (x, y) in everything:
                    canvas.set(x, y, sphere_tone(x, y, kx, ky, self.knob_radius + 0.4, highlight=self.knob_radius >= 1.4))
        for x, y in body:
            if (x, y) in everything:
                canvas.set(x, y, sphere_tone(x, y, self.cx, self.cy, self.radius))
        if outline is not None:
            for x, y in outline_points(everything):
                if clip is None or clip((x, y)):
                    canvas.set(x, y, outline)
        return everything


FACE_PALETTE = {"K": BLACK, "W": WHITE, "b": PINK_LIGHT, "r": PINK_DEEP, "m": MAGENTA, "p": HOT_PINK}

EYE_LARGE = [
    ".KK.",
    "KWWK",
    "KWKK",
    "KKKK",
    ".KK.",
]

MOUTH_LARGE = [
    "K....K",
    ".KKKK.",
    "..W...",
]


def stamp_face(canvas, cx, cy, eye, eye_dx, eye_dy, mouth, mouth_dy, blush=None, blush_dx=0, blush_dy=0):
    eye_width = len(eye[0])
    left_x = int(round(cx - eye_dx - eye_width))
    right_x = int(round(cx + eye_dx))
    eye_y = int(round(cy + eye_dy))
    stamp_rows(canvas, eye, FACE_PALETTE, left_x, eye_y)
    stamp_rows(canvas, eye, FACE_PALETTE, right_x, eye_y)
    mouth_width = len(mouth[0])
    stamp_rows(canvas, mouth, FACE_PALETTE, int(round(cx - mouth_width / 2.0)), int(round(cy + mouth_dy)))
    if blush is not None:
        blush_width = len(blush[0])
        stamp_rows(canvas, blush, FACE_PALETTE, int(round(cx - blush_dx - blush_width)), int(round(cy + blush_dy)))
        stamp_rows(canvas, blush, FACE_PALETTE, int(round(cx + blush_dx)), int(round(cy + blush_dy)))


CHARACTER_ANGLES = [-120, -60, -12, 30, 72, 108, 150, 192]


def icon32_virus():
    canvas = transparent(32, 32)
    shape = VirusShape(16.0, 16.5, 9.4, CHARACTER_ANGLES, 1.6, 2.0, 1.9)
    shape.paint(canvas)
    stamp_face(canvas, 16.0, 16.5, EYE_LARGE, 1.5, -2.5, MOUTH_LARGE, 3.0, ["bb"], 5.5, 2.0)
    return canvas


VIRUS_PIXEL_PALETTE = {
    "K": BLACK,
    "W": WHITE,
    "H": PINK_PALE,
    "L": PINK_LIGHT,
    "P": HOT_PINK,
    "M": MAGENTA,
    "D": PINK_DEEP,
}

VIRUS_16 = [
    "..KK........KK..",
    ".KLPK......KLPK.",
    ".KPMK.KKKK.KPMK.",
    "..KKMKLLPPKMKK..",
    "....KLHLPPPK....",
    "...KLHLPPPPMK...",
    ".KKLWKPPPPWKMKK.",
    "KLMLKKPPPPKKMMPK",
    "KPMPLPPPPPPLMMMK",
    ".KKPPPPKKPMMMKK.",
    "...KPPPPMMMMK...",
    "...KMPPMMMDMK...",
    "..KLPKMDDDKMDK..",
    "..KPMKKKKKKMMK..",
    "...KK......KK...",
    "................",
]


def icon16_virus():
    canvas = transparent(16, 16)
    stamp_rows(canvas, VIRUS_16, VIRUS_PIXEL_PALETTE)
    return canvas
