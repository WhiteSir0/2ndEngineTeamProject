from ui_kit_core import Sprite

import ui_kit_icons16
import ui_kit_icons32


def build():
    sprites = []
    for name, draw in ui_kit_icons32.ICONS.items():
        sprites.append(Sprite("icon32_%s.png" % name, draw()))
    for name, draw in ui_kit_icons16.ICONS.items():
        sprites.append(Sprite("icon16_%s.png" % name, draw()))
    for name, draw in ui_kit_icons16.TRAY_ICONS.items():
        sprites.append(Sprite("icon16_%s.png" % name, draw()))
    return sprites
