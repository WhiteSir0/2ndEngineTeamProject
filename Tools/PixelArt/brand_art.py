import os

from brand_art_badge import bios_badge
from brand_art_banner import startmenu_banner_bg, startmenu_banner_text, start_logo
from brand_art_emblem import logo_emblem
from brand_art_fx import crt_scanline, crt_vignette, noise_frame, splash_bar, wallpaper_tile
from brand_art_logo import logo_large, logo_wordmark
from brand_art_splash import shutdown_safe, splash_bg
from brand_art_virus import icon16_virus, icon32_virus
from pixelpng import ImportManifest

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
BRAND_FOLDER = os.path.join(PROJECT_ROOT, "Assets", "SSW", "Art", "Brand")

NOISE_FRAME_COUNT = 4


def brand_sprites():
    sprites = [
        ("logo_large.png", logo_large(), {}),
        ("logo_emblem.png", logo_emblem(), {"readable": True}),
        ("logo_wordmark.png", logo_wordmark(), {"readable": True}),
        ("start_logo.png", start_logo(), {}),
        ("startmenu_banner_bg.png", startmenu_banner_bg(), {}),
        ("startmenu_banner_text.png", startmenu_banner_text(), {"pivot": (0.5, 0.0)}),
        ("splash_bg.png", splash_bg(), {}),
        ("splash_bar.png", splash_bar(), {"wrap": "repeat"}),
        ("bios_badge.png", bios_badge(), {}),
        ("wallpaper_tile.png", wallpaper_tile(), {"wrap": "repeat"}),
        ("crt_scanline.png", crt_scanline(), {"wrap": "repeat"}),
        ("crt_vignette.png", crt_vignette(), {"filter_mode": "bilinear"}),
        ("icon32_virus.png", icon32_virus(), {}),
        ("icon16_virus.png", icon16_virus(), {}),
        ("shutdown_safe.png", shutdown_safe(), {}),
    ]
    for index in range(NOISE_FRAME_COUNT):
        sprites.append(("noise_%02d.png" % index, noise_frame(index), {"wrap": "repeat"}))
    return sprites


def main():
    manifest = ImportManifest(BRAND_FOLDER)
    for file_name, canvas, options in brand_sprites():
        canvas.save(os.path.join(BRAND_FOLDER, file_name))
        manifest.add(file_name, **options)
        print("%-28s %4d x %d" % (file_name, canvas.width, canvas.height))
    manifest.save()


if __name__ == "__main__":
    main()
