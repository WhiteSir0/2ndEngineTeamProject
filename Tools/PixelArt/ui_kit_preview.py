import os
import struct
import sys
import zlib

from pixelpng import Canvas, hex_color

import ui_kit
from ui_kit_core import NAVY, WHITE, recolor

TEAL = hex_color("#008080")
SILVER = hex_color("#C0C0C0")
INK = hex_color("#1C1C1C")


class Sheet:
    def __init__(self, width, height, color):
        self.width = width
        self.height = height
        self.data = bytearray(bytes(color[:3]) * (width * height))

    def fill(self, x, y, width, height, color):
        for yy in range(max(0, y), min(self.height, y + height)):
            start = (yy * self.width + max(0, x)) * 3
            end = (yy * self.width + min(self.width, x + width)) * 3
            self.data[start:end] = bytes(color[:3]) * ((end - start) // 3)

    def put(self, x, y, color):
        if not (0 <= x < self.width and 0 <= y < self.height):
            return
        alpha = color[3]
        if alpha == 0:
            return
        index = (y * self.width + x) * 3
        if alpha == 255:
            self.data[index:index + 3] = bytes(color[:3])
            return
        for channel in range(3):
            base = self.data[index + channel]
            self.data[index + channel] = round(color[channel] * alpha / 255 + base * (255 - alpha) / 255)

    def draw(self, canvas, x, y, scale):
        for yy in range(canvas.height):
            for xx in range(canvas.width):
                color = canvas.get(xx, yy)
                if color[3] == 0:
                    continue
                for sy in range(scale):
                    for sx in range(scale):
                        self.put(x + xx * scale + sx, y + yy * scale + sy, color)

    def save(self, path):
        raw = bytearray()
        stride = self.width * 3
        for yy in range(self.height):
            raw.append(0)
            raw.extend(self.data[yy * stride:(yy + 1) * stride])

        def chunk(kind, body):
            payload = kind + body
            return struct.pack(">I", len(body)) + payload + struct.pack(">I", zlib.crc32(payload) & 0xFFFFFFFF)

        header = struct.pack(">IIBBBBB", self.width, self.height, 8, 2, 0, 0, 0)
        with open(path, "wb") as handle:
            handle.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(bytes(raw), 6)) + chunk(b"IEND", b""))


def slice_index(position, size, source_size, low, high, tiled):
    if position < low:
        return position
    if position >= size - high:
        return source_size - (size - position)
    middle_source = source_size - low - high
    middle_target = size - low - high
    offset = position - low
    if tiled:
        return low + offset % middle_source
    return low + offset * middle_source // middle_target


def nine_slice(sprite, width, height, tiled=False):
    left, bottom, right, top = sprite.border if sprite.border else (0, 0, 0, 0)
    source = sprite.canvas
    result = Canvas(width, height)
    for yy in range(height):
        sy = slice_index(yy, height, source.height, top, bottom, tiled)
        for xx in range(width):
            sx = slice_index(xx, width, source.width, left, right, tiled)
            color = source.get(sx, sy)
            if color[3] > 0:
                result.set(xx, yy, color)
    return result


def paste(target, canvas, x, y):
    target.paste(canvas, x, y)


def grid_sheet(sprites, columns, cell, scale, backgrounds, gap=4):
    rows = (len(sprites) + columns - 1) // columns
    block_width = columns * (cell + gap) * scale + gap * scale
    block_height = rows * (cell + gap) * scale + gap * scale
    sheet = Sheet(block_width * len(backgrounds), block_height, INK)
    for block, background in enumerate(backgrounds):
        sheet.fill(block * block_width, 0, block_width - scale * 2, block_height, background)
        for index, sprite in enumerate(sprites):
            column = index % columns
            row = index // columns
            x = block * block_width + (gap + column * (cell + gap)) * scale
            y = (gap + row * (cell + gap)) * scale
            offset_x = (cell - sprite.canvas.width) // 2 * scale
            offset_y = (cell - sprite.canvas.height) // 2 * scale
            sheet.draw(sprite.canvas, x + offset_x, y + offset_y, scale)
    return sheet


def by_name(sprites):
    return {sprite.name: sprite for sprite in sprites}


def window_mockup(ui, icons, width, height, active=True):
    window = nine_slice(ui["window_frame.png"], width, height)
    title = nine_slice(ui["titlebar_active.png" if active else "titlebar_inactive.png"], width - 6, 14)
    paste(window, title, 3, 3)
    paste(window, icons["icon16_computer.png"].canvas, 5, 2)
    right = width - 5
    paste(window, ui["titlebtn_close.png"].canvas, right - 16, 3)
    paste(window, ui["titlebtn_max.png"].canvas, right - 16 - 2 - 16, 3)
    paste(window, ui["titlebtn_min.png"].canvas, right - 16 - 2 - 32, 3)
    return window


def controls_mockup(ui, icons):
    canvas = Canvas(300, 210)
    window = window_mockup(ui, icons, 300, 210)
    paste(canvas, window, 0, 0)
    tabs_y = 22
    paste(canvas, nine_slice(ui["tab_inactive.png"], 46, 18), 56, tabs_y + 2)
    paste(canvas, nine_slice(ui["tab_inactive.png"], 46, 18), 100, tabs_y + 2)
    paste(canvas, nine_slice(ui["tab_page.png"], 284, 120), 8, tabs_y + 18)
    paste(canvas, nine_slice(ui["tab_active.png"], 50, 21), 8, tabs_y)
    paste(canvas, nine_slice(ui["groupbox.png"], 120, 70), 16, 50)
    for index, name in enumerate(("checkbox.png", "checkbox_checked.png", "checkbox_pressed.png", "checkbox_checked_pressed.png", "checkbox_disabled.png")):
        paste(canvas, ui[name].canvas, 24 + index * 18, 60)
    for index, name in enumerate(("radio.png", "radio_checked.png", "radio_pressed.png")):
        paste(canvas, ui[name].canvas, 24 + index * 18, 80)
    paste(canvas, ui["menu_check.png"].canvas, 84, 82)
    paste(canvas, ui["menu_arrow.png"].canvas, 96, 82)
    paste(canvas, nine_slice(ui["slider_track.png"], 96, 4), 24, 108)
    paste(canvas, ui["slider_thumb.png"].canvas, 40, 99)
    paste(canvas, ui["slider_thumb_pressed.png"].canvas, 80, 99)
    for index in range(7):
        paste(canvas, ui["slider_tick.png"].canvas, 29 + index * 14, 121)
    paste(canvas, nine_slice(ui["panel_sunken.png"], 140, 76), 144, 50)
    paste(canvas, nine_slice(ui["scroll_track.png"], 16, 40, tiled=True), 266, 68)
    paste(canvas, ui["scroll_up.png"].canvas, 266, 52)
    paste(canvas, ui["scroll_down_pressed.png"].canvas, 266, 108)
    paste(canvas, nine_slice(ui["button_normal.png"], 16, 20), 266, 74)
    for index, name in enumerate(("icon16_folder.png", "icon16_notepad.png", "icon16_drive_hdd.png", "icon16_drive_cd.png")):
        paste(canvas, icons[name].canvas, 148, 54 + index * 18)
    paste(canvas, nine_slice(ui["focus_rect.png"], 60, 16, tiled=True), 166, 54)
    paste(canvas, nine_slice(ui["progress_frame.png"], 200, 16), 16, 144)
    for index in range(14):
        paste(canvas, nine_slice(ui["progress_block.png"], 6, 12), 18 + index * 8, 146)
    paste(canvas, nine_slice(ui["separator_h.png"], 268, 2), 16, 166)
    paste(canvas, nine_slice(ui["button_default.png"], 75, 23), 50, 176)
    paste(canvas, nine_slice(ui["button_normal.png"], 75, 23), 131, 176)
    paste(canvas, nine_slice(ui["button_hover.png"], 75, 23), 212, 176)
    paste(canvas, nine_slice(ui["button_pressed.png"], 40, 23), 220, 140)
    paste(canvas, nine_slice(ui["button_default_pressed.png"], 40, 23), 254, 140)
    paste(canvas, nine_slice(ui["panel_sunken_face.png"], 30, 20), 8, 176)
    paste(canvas, ui["resize_grip.png"].canvas, 300 - 14, 210 - 14)
    return canvas


def desktop_mockup(ui, icons, cursors):
    canvas = Canvas(400, 300, TEAL)
    names = ("computer", "notepad", "recycle_empty", "recycle_full", "network", "folder", "folder_open",
             "settings", "display", "sound", "joystick", "help")
    for index, name in enumerate(names):
        column = index // 4
        row = index % 4
        paste(canvas, icons["icon32_%s.png" % name].canvas, 8 + column * 44, 6 + row * 42)
    dialog = window_mockup(ui, icons, 220, 96)
    paste(canvas, dialog, 150, 10)
    paste(canvas, ui["msg_warning.png"].canvas, 164, 34)
    paste(canvas, nine_slice(ui["button_default.png"], 60, 23), 198, 76)
    paste(canvas, nine_slice(ui["button_normal.png"], 60, 23), 266, 76)
    inactive = window_mockup(ui, icons, 196, 64, active=False)
    paste(canvas, inactive, 170, 116)
    for index, name in enumerate(("msg_error.png", "msg_info.png", "msg_question.png")):
        paste(canvas, ui[name].canvas, 180 + index * 44, 138)
    menu_y = 300 - 28 - 92
    paste(canvas, nine_slice(ui["menu_frame.png"], 120, 92), 2, menu_y)
    paste(canvas, recolor(nine_slice(ui["white.png"], 114, 18), {WHITE: NAVY}), 5, menu_y + 3)
    for index, name in enumerate(("newgame", "continue", "settings", "erase")):
        paste(canvas, icons["icon16_%s.png" % name].canvas, 8, menu_y + 4 + index * 18)
    paste(canvas, ui["menu_arrow_white.png"].canvas, 110, menu_y + 9)
    paste(canvas, ui["menu_arrow.png"].canvas, 110, menu_y + 27)
    paste(canvas, ui["menu_check.png"].canvas, 108, menu_y + 44)
    paste(canvas, nine_slice(ui["separator_h.png"], 112, 2), 6, menu_y + 76)
    paste(canvas, icons["icon16_shutdown.png"].canvas, 8, menu_y + 78 - 4 + 4)
    taskbar_y = 300 - 28
    paste(canvas, nine_slice(ui["taskbar.png"], 400, 28), 0, taskbar_y)
    paste(canvas, nine_slice(ui["button_pressed.png"], 54, 22), 2, taskbar_y + 4)
    paste(canvas, icons["icon16_computer.png"].canvas, 7, taskbar_y + 8)
    paste(canvas, nine_slice(ui["task_button_active.png"], 100, 22, tiled=True), 60, taskbar_y + 4)
    paste(canvas, icons["icon16_notepad.png"].canvas, 65, taskbar_y + 8)
    paste(canvas, nine_slice(ui["task_button.png"], 100, 22), 162, taskbar_y + 4)
    paste(canvas, icons["icon16_folder_open.png"].canvas, 166, taskbar_y + 7)
    paste(canvas, nine_slice(ui["separator_v.png"], 2, 20), 266, taskbar_y + 5)
    paste(canvas, nine_slice(ui["panel_thin_sunken.png"], 100, 22), 296, taskbar_y + 4)
    paste(canvas, icons["icon16_tray_network.png"].canvas, 300, taskbar_y + 7)
    paste(canvas, icons["icon16_tray_speaker.png"].canvas, 318, taskbar_y + 7)
    paste(canvas, icons["icon16_tray_speaker_muted.png"].canvas, 336, taskbar_y + 7)
    balloon_x, balloon_y = 136, 208
    paste(canvas, nine_slice(ui["balloon_frame.png"], 150, 40), balloon_x, balloon_y)
    paste(canvas, ui["balloon_tail.png"].canvas, balloon_x + 12, balloon_y + 39)
    paste(canvas, ui["balloon_close.png"].canvas, balloon_x + 150 - 13, balloon_y + 4)
    paste(canvas, nine_slice(ui["tooltip_frame.png"], 60, 16), 334, taskbar_y - 20)
    paste(canvas, cursors["cursor_arrow.png"].canvas, 120, 40)
    paste(canvas, cursors["cursor_hand.png"].canvas, 100, 150)
    paste(canvas, cursors["cursor_working_03.png"].canvas, 300, 200)
    paste(canvas, cursors["cursor_busy_02.png"].canvas, 260, 70)
    return canvas


def main(output_folder):
    os.makedirs(output_folder, exist_ok=True)
    built = ui_kit.build_all()
    ui = by_name(built["UI"])
    icons = by_name(built["Icons"])
    cursors = by_name(built["Cursors"])
    chrome = [sprite for sprite in built["UI"] if not sprite.name.startswith("dither_fade") and sprite.canvas.width <= 32]
    chrome += [sprite for sprite in built["UI"] if sprite.name.startswith("dither_fade")]
    grid_sheet(chrome, 14, 32, 4, (TEAL, SILVER)).save(os.path.join(output_folder, "preview_chrome.png"))
    icon32 = [sprite for sprite in built["Icons"] if sprite.name.startswith("icon32_")]
    icon16 = [sprite for sprite in built["Icons"] if sprite.name.startswith("icon16_")]
    grid_sheet(icon32, 7, 32, 4, (TEAL,)).save(os.path.join(output_folder, "preview_icons32_teal.png"))
    grid_sheet(icon32, 7, 32, 4, (SILVER,)).save(os.path.join(output_folder, "preview_icons32_silver.png"))
    grid_sheet(icon16, 8, 16, 6, (TEAL, SILVER)).save(os.path.join(output_folder, "preview_icons16.png"))
    grid_sheet(icon32 + icon16, 16, 32, 2, (TEAL, SILVER)).save(os.path.join(output_folder, "preview_icons_2x.png"))
    grid_sheet(built["Cursors"], 9, 22, 5, (TEAL, SILVER)).save(os.path.join(output_folder, "preview_cursors.png"))
    controls = controls_mockup(ui, icons)
    sheet = Sheet(controls.width * 3, controls.height * 3, TEAL)
    sheet.draw(controls, 0, 0, 3)
    sheet.save(os.path.join(output_folder, "preview_controls.png"))
    desktop = desktop_mockup(ui, icons, cursors)
    sheet = Sheet(desktop.width * 3, desktop.height * 3, TEAL)
    sheet.draw(desktop, 0, 0, 3)
    sheet.save(os.path.join(output_folder, "preview_desktop.png"))
    sheet = Sheet(desktop.width * 2, desktop.height, TEAL)
    sheet.draw(desktop, 0, 0, 1)
    sheet.draw(controls, desktop.width, 0, 1)
    sheet.save(os.path.join(output_folder, "preview_actual_size.png"))


if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit("usage: python3 Tools/PixelArt/ui_kit_preview.py <output-folder>")
    main(sys.argv[1])
