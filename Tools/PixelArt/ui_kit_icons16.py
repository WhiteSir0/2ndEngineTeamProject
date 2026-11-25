from ui_kit_core import grid
from ui_kit_paint import ICON_PALETTE, Layer, box3d, compose, rect

SIZE = 16

COMPUTER = (
    "................",
    ".........KKKKKKK",
    "KKKKKKKKKKKeeeuK",
    "KeeeeeeeeuKcccuK",
    "KetTTTTTTuKcKKuK",
    "KeTTTNNNTuKcccuK",
    "KeTTTWWWTuKcKKuK",
    "KeTTTWWWTuKcccuK",
    "KeTTTTTTTuKcccuK",
    "KePcccccguKcuuuK",
    "KuuuuuuuuuKcccuK",
    "KKKKKKKKKKKcccuK",
    ".KKKuuuKKKeccguK",
    ".KeeeeeeeKuuuuuK",
    "..KKKKKKKKKKKKKK",
    "................",
)

RECYCLE_EMPTY = (
    "................",
    "....KKKKKKKK....",
    "..KKWWWWWWWWKK..",
    ".KWLkkkkkkkkLGK.",
    ".KSWLLLLLLLLLGK.",
    "..KLWGWLGLSxGK..",
    "..KLWGWLGLSxGK..",
    "..KLWGWLGLSxGK..",
    "..KGGGGGGGGGGK..",
    "...KWGWLGLxGK...",
    "...KWGWLGLxGK...",
    "...KWGWLGLxGK...",
    "...KWGWLGLxGK...",
    "...KSGSGGGxGK...",
    "....KKKKKKKK....",
    "................",
)

PAPER_PILE = (
    "....KKK..KKK....",
    "...KWWWKKWWSK...",
    "..KWWLWWWWLWSK..",
    ".KWLWWSWWWWLWSK.",
)

NOTEPAD = (
    "................",
    "..KKKKKKKKKKKKK.",
    "..KSbSbSbSbSbSK.",
    "..KNNNNNNNNNNNK.",
    "..KWWrWWWWWWWSK.",
    "..KiirNNiNNNiSK.",
    "..KWWrWWWWWWWSK.",
    "..KiirNNNiNNiSK.",
    "..KWWrWWWWWWWSK.",
    "..KiirNiNNNNiSK.",
    "..KWWrWWWWWWWSK.",
    "..KiirGGiGGGiSK.",
    "..KWWrWWWWWWWSK.",
    "..KSSSSSSSSSSSK.",
    "..KKKKKKKKKKKKK.",
    "................",
)

FOLDER = (
    "................",
    "................",
    ".KKKKK..........",
    "KyyyyyK.........",
    "KyFFFFyKKKKKKKK.",
    "KyFFFFFFFFFFFFOK",
    "KoooooooooooooOK",
    "KyyyyyyyyyyyyyOK",
    "KyFFFFFFFFFFFFOK",
    "KyFFFFFFFFFFFFOK",
    "KyFFFFFFFFFFFFOK",
    "KyFFFFFFFFFFFFOK",
    "KyFFFFFFFFFFFFOK",
    "KyFFFFFFFFFFFFOK",
    "KOOOOOOOOOOOOOOK",
    "KKKKKKKKKKKKKKKK",
)

FOLDER_OPEN = (
    "................",
    "................",
    ".KKKKK..........",
    "KOOOOOKKKKKKK...",
    "KOKKKKKKKKKOK...",
    "KOKWWWWWWWKOK...",
    "KOKWGGGGWWKOK...",
    "KOKWWWWWWWKOK...",
    "KOKKKKKKKKKKKKKK",
    "KOKyyyyyyyyyyyyK",
    "KyFFFFFFFFFFFFOK",
    "KyFFFFFFFFFFFOK.",
    "KyFFFFFFFFFFFOK.",
    "KOOOOOOOOOOOOK..",
    "KKKKKKKKKKKKKK..",
    "................",
)

NETWORK = (
    "................",
    "KKKKKKK.........",
    "KeeeeuK.........",
    "KetTTuK.........",
    "KeTTTuK.........",
    "KeccguK.........",
    "KKKKKKK.........",
    "..KuK....KKKKKKK",
    ".KKKKK...KeeeeuK",
    "...K.....KetTTuK",
    "...K.....KeTTTuK",
    "...KKKKKKKeccguK",
    ".........KKKKKKK",
    "...........KuK..",
    "..........KKKKK.",
    "................",
)

MONITOR_TOP = (
    ".KKKKKKKKKKKKKK.",
    ".KeeeeeeeeeeeuK.",
)

MONITOR_BOTTOM = (
    ".KeccccccccgcuK.",
    ".KuuuuuuuuuuuuK.",
    ".KKKKKKKKKKKKKK.",
    "......KuuK......",
    "....KeeeeeeK....",
    "....KKKKKKKK....",
    "................",
)

WALLPAPER = (
    "NNNNNNNYYN",
    "NBNBNBNYYB",
    "BBBBBBBBBB",
    "bBbBbBbBbB",
    "bbbbbbbbgg",
    "gggbbbgggE",
    "aggggEEEEE",
)

POWER = (
    "nnnnRnnnnn",
    "nnRnRnRnnn",
    "nRnnRnnRnn",
    "nRnnRnnRnn",
    "nRnnnnnRnn",
    "nnRnnnRnnn",
    "nnnRRRnnnn",
)

SOUND = (
    "................",
    ".........K......",
    "........KK...K..",
    ".......KWK....K.",
    "......KWLK....K.",
    "KKKKKKWLLK.K...K",
    "KWWWKWLLSK..K..K",
    "KWSSKWLSSK..K..K",
    "KWSSKWLSSK..K..K",
    "KWSSKWSSGK..K..K",
    "KGGGKWSSGK..K..K",
    "KKKKKKSGGK.K...K",
    "......KGGK....K.",
    ".......KGK....K.",
    "........KK...K..",
    ".........K......",
)

JOYSTICK = (
    "................",
    "......KKK.......",
    ".....KrRRK......",
    ".....KRRRK......",
    ".....KRRdK......",
    "......KKK.......",
    "......KSK.......",
    "......KSK.......",
    "......KSK.......",
    "..KKKKKSKKKKKK..",
    ".KSRRSSkSSSYSGK.",
    ".KGGGGGGGGGGGkK.",
    ".KxxxxxxxxxxxkK.",
    ".KkkkkkkkkkkkkK.",
    ".KKKKKKKKKKKKKK.",
    "................",
)

FLOPPY = (
    "KKKKKKKKKKK.",
    "KBNSSSSSSNNK",
    "KBNSSSSnSNNK",
    "KBNSSSSnSNNK",
    "KBNGGGGGGNNK",
    "KBNNNNNNNNNK",
    "KBNWWWWWWWNK",
    "KBNWiiiiiWNK",
    "KBNWWWWWWWNK",
    "KKNWiiiiWWNK",
    "KnnnnnnnnnnK",
    "KKKKKKKKKKKK",
)

PLAY_BADGE = (
    "..KKKK..",
    ".KaaggK.",
    "KagWgggK",
    "KagWWggK",
    "KggWWWEK",
    "KggWWgEK",
    ".KgWgEK.",
    "..KKKK..",
)

ARROW_BADGE = (
    "....K...",
    "....KK..",
    "KKKKKiK.",
    "KiiiiibK",
    "KbbbbbbK",
    "KKKKKbK.",
    "....KK..",
    "....K...",
)

DOCUMENT = (
    "................",
    ".KKKKKKKK.......",
    ".KWWWWWWKLK.....",
    ".KWNNNWWKLLK....",
    ".KWWWWWWKKKKK...",
    ".KWGGGGGGGWSK...",
    ".KWWWWWWWWWSK...",
    ".KWGGGGGGWWSK...",
    ".KWWWWWWWWWSK...",
    ".KWGGGGGGGWSK...",
    ".KWWWWWWWWWSK...",
    ".KWGGGGWWWWSK...",
    ".KWWWWWWWWWSK...",
    ".KSSSSSSSSSSK...",
    ".KKKKKKKKKKKK...",
    "................",
)

RED_X = (
    "KK.....KK",
    "KrK...KrK",
    "KRRK.KRdK",
    ".KRRKRdK.",
    "..KRRdK..",
    ".KrRKRdK.",
    "KrRK.KRdK",
    "KRK...KdK",
    "KK.....KK",
)

USER = (
    "................",
    ".....KKKKKK.....",
    "....KHHHHHHK....",
    "....KhsssshK....",
    "....KsKssKsK....",
    "....KssssszK....",
    "....KssssszK....",
    ".....KssszK.....",
    "......KszK......",
    "...KKKKWWKKKK...",
    "..KtTTTWWTTTNK..",
    ".KtTTTTWWTTTTNK.",
    ".KtTTTTTTTTTTNK.",
    "KtTTTTTTTTTTTNNK",
    "KKKKKKKKKKKKKKKK",
    "................",
)

SETTINGS_PANEL = (
    "KKKKKKKKKK",
    "KNNNNNNNNK",
    "KWSSSSSSGK",
    "KWSKSSKSGK",
    "KWPPPSKSGK",
    "KWSKSCCCGK",
    "KWSKSSKSGK",
    "KWSKSSKSGK",
    "KGGGGGGGGK",
    "KKKKKKKKKK",
)

TRAY_SPEAKER = (
    "................",
    ".......K........",
    "......KK........",
    ".....KWK....K...",
    "....KWLK..K..K..",
    "KKKKWLLK...K..K.",
    "KWWKLLSK...K..K.",
    "KWSKLLSK...K..K.",
    "KWSKLSSK...K..K.",
    "KGGKLSGK...K..K.",
    "KKKKSSGK..K..K..",
    "....KSGK....K...",
    ".....KGK........",
    "......KK........",
    ".......K........",
    "................",
)

MUTE_X = (
    "dR...Rd",
    "RRR.RRR",
    ".RRRRR.",
    "..RRR..",
    ".RRRRR.",
    "RRR.RRR",
    "dR...Rd",
)

MINI_MONITOR = (
    "KKKKKKK",
    "KeeeeuK",
    "KetTTuK",
    "KeTTTuK",
    "KeccguK",
    "KKKKKKK",
    "..KuK..",
    ".KKKKK.",
)

LIT_MONITOR = (
    "KKKKKKK",
    "KeeeeuK",
    "KeWCCuK",
    "KeCCCuK",
    "KeccguK",
    "KKKKKKK",
    "..KuK..",
    ".KKKKK.",
)

GOLD_KEY = (
    ".KKKK...........",
    "KyyFOK..........",
    "KyKKOKKKKKKKKKK.",
    "KFKKOyyyyyyyyyyK",
    "KFOOOFFFFFFFFFOK",
    ".KKKKKKKKKFOKFOK",
    ".........KFOKKKK",
    ".........KKKK...",
)

CD_DISC = (
    "...KKKKKKK...",
    ".KKWWCPLLLKK.",
    "KWWCPYLLLLLGK",
    "KWLLLSkSLLLGK",
    "KLLLLLLLYPCGK",
    ".KKLLLLLPCGKK",
    "...KKKKKKK...",
)

GEAR_MASK = (
    "....XX....",
    ".XX.XX.XX.",
    ".XXXXXXXX.",
    "..XXXXXX..",
    "XXXX..XXXX",
    "XXXX..XXXX",
    "..XXXXXX..",
    ".XXXXXXXX.",
    ".XX.XX.XX.",
    "....XX....",
)

QUESTION_SMALL = (
    ".YYY.",
    "YY.YY",
    "...YY",
    "..YY.",
    "..Y..",
    ".....",
    "..Y..",
)


def from_rows(rows):
    return grid(rows, ICON_PALETTE)


def stacked(*parts):
    layer = Layer(SIZE)
    for rows, x, y in parts:
        layer.stamp(rows, x, y)
    return layer.canvas


def monitor_with(screen):
    rows = list(MONITOR_TOP)
    rows += [".Ke" + line + "uK." for line in screen]
    rows += list(MONITOR_BOTTOM)
    return from_rows(rows)


def icon_recycle_full():
    return stacked((RECYCLE_EMPTY, 0, 0), (PAPER_PILE, 0, 0))


def icon_newgame():
    return stacked((FLOPPY, 0, 1), (PLAY_BADGE, 8, 8))


def icon_continue():
    return stacked((FOLDER_OPEN, 0, 0), (ARROW_BADGE, 8, 8))


def icon_erase():
    return stacked((DOCUMENT, 0, 0), (RED_X, 7, 7))


def icon_settings():
    panel = Layer(SIZE)
    panel.stamp(SETTINGS_PANEL, 0, 0)
    metal = set()
    for y, row in enumerate(GEAR_MASK):
        for x, key in enumerate(row):
            if key == "X":
                metal.add((x + 5, y + 5))
    hub = {(9, 9), (10, 9), (9, 10), (10, 10)}
    cog = Layer(SIZE)
    cog.fill(metal, "S", "W", "G")
    cog.fill(hub, "K")
    return compose(SIZE, panel, cog.outlined())


def drive_body(layer, y):
    box3d(layer, 1, y, 12, 4, 2, 2, ("S", "W", "G"), ("L", "W"), ("G", None, "x"))
    return y + 2


def icon_drive_hdd():
    layer = Layer(SIZE)
    front_y = drive_body(layer, 6)
    layer.put(2, front_y + 2, "g")
    layer.hline(5, 11, front_y + 1, "G")
    layer.hline(5, 11, front_y + 2, "W")
    return compose(SIZE, layer.outlined())


def icon_drive_floppy():
    drive = Layer(SIZE)
    front_y = drive_body(drive, 9)
    drive.hline(4, 10, front_y + 1, "K")
    drive.put(11, front_y + 2, "G")
    drive.put(2, front_y + 2, "g")
    disk = Layer(SIZE)
    disk.fill(rect(4, 1, 7, 7), "N", "B", "n")
    disk.fill(rect(5, 1, 4, 2), "S", None, "G")
    disk.fill(rect(5, 5, 5, 2), "W")
    return compose(SIZE, drive.outlined(), disk.outlined())


def icon_drive_cd():
    drive = Layer(SIZE)
    front_y = drive_body(drive, 9)
    drive.fill(rect(3, front_y + 1, 8, 1), "G")
    drive.put(2, front_y + 2, "g")
    disc = Layer(SIZE)
    disc.stamp(CD_DISC, 1, 1)
    return compose(SIZE, drive.outlined(), disc)


def icon_keys():
    silver = tuple(row[::-1].replace("F", "S").replace("y", "W").replace("O", "G") for row in GOLD_KEY)
    return stacked((silver, 0, 8), (GOLD_KEY, 0, 1))


def icon_help():
    back = Layer(SIZE)
    back.fill(rect(4, 3, 10, 11), "N")
    pages = Layer(SIZE)
    pages.fill(rect(3, 2, 10, 11), "W", None, "S")
    cover = Layer(SIZE)
    cover.fill(rect(1, 1, 10, 11), "b", "i", "N")
    cover.vline(2, 2, 10, "B")
    cover.vline(3, 1, 11, "N")
    mark = Layer(SIZE)
    mark.stamp(QUESTION_SMALL, 5, 3)
    return compose(SIZE, back.outlined(), pages.outlined(), cover.outlined(), mark.outlined())


def icon_tray_speaker_muted():
    speaker = tuple(row[:9] + "......." for row in TRAY_SPEAKER)
    return stacked((speaker, 0, 0), (MUTE_X, 9, 4))


def icon_tray_network():
    return stacked((MINI_MONITOR, 1, 1), (LIT_MONITOR, 8, 6))


ICONS = {
    "computer": lambda: from_rows(COMPUTER),
    "recycle_empty": lambda: from_rows(RECYCLE_EMPTY),
    "recycle_full": icon_recycle_full,
    "notepad": lambda: from_rows(NOTEPAD),
    "folder": lambda: from_rows(FOLDER),
    "folder_open": lambda: from_rows(FOLDER_OPEN),
    "network": lambda: from_rows(NETWORK),
    "settings": icon_settings,
    "display": lambda: monitor_with(WALLPAPER),
    "sound": lambda: from_rows(SOUND),
    "joystick": lambda: from_rows(JOYSTICK),
    "newgame": icon_newgame,
    "continue": icon_continue,
    "erase": icon_erase,
    "shutdown": lambda: monitor_with(POWER),
    "drive_hdd": icon_drive_hdd,
    "drive_floppy": icon_drive_floppy,
    "drive_cd": icon_drive_cd,
    "keys": icon_keys,
    "help": icon_help,
    "user": lambda: from_rows(USER),
}

TRAY_ICONS = {
    "tray_speaker": lambda: from_rows(TRAY_SPEAKER),
    "tray_speaker_muted": icon_tray_speaker_muted,
    "tray_network": icon_tray_network,
}
