import os

from pixelpng import ImportManifest

import ui_kit_chrome
import ui_kit_cursors
import ui_kit_icons
import ui_kit_messages

PROJECT_ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
ART_ROOT = os.path.join(PROJECT_ROOT, "Assets", "SSW", "Art")


def build_all():
    return {
        "UI": ui_kit_chrome.build() + ui_kit_messages.build(),
        "Icons": ui_kit_icons.build(),
        "Cursors": ui_kit_cursors.build(),
    }


def write_folder(folder, sprites):
    manifest = ImportManifest(folder)
    for sprite in sprites:
        sprite.canvas.save(os.path.join(folder, sprite.name))
        manifest.add(sprite.name, border=sprite.border, pivot=sprite.pivot, wrap=sprite.wrap)
    manifest.save()
    return len(sprites)


def main():
    for folder_name, sprites in build_all().items():
        count = write_folder(os.path.join(ART_ROOT, folder_name), sprites)
        print("%s: %d sprites" % (folder_name, count))


if __name__ == "__main__":
    main()
