import os
import re

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
SCRIPTS = os.path.join(ROOT, "Assets", "SSW", "Scripts")
OUTPUT = os.path.join(ROOT, "Assets", "SSW", "Art", "Fonts", "Galmuri", "charset.txt")
STRING_LITERAL = re.compile(r'"((?:[^"\\]|\\.)*)"')


def ks_x_1001():
    characters = []
    for lead in list(range(0xA1, 0xA5)) + list(range(0xB0, 0xC9)):
        for trail in range(0xA1, 0xFF):
            try:
                characters.append(bytes([lead, trail]).decode("euc-kr"))
            except UnicodeDecodeError:
                continue
    return characters


def literal_characters():
    found = set()
    for folder, _, files in os.walk(SCRIPTS):
        for name in files:
            if not name.endswith(".cs"):
                continue
            with open(os.path.join(folder, name), encoding="utf-8") as handle:
                for literal in STRING_LITERAL.findall(handle.read()):
                    found.update(ch for ch in literal if ord(ch) > 0x7E)
    return found


def main():
    characters = [chr(code) for code in range(0x20, 0x7F)]
    characters.extend(ks_x_1001())
    characters.extend(sorted(literal_characters()))
    unique = []
    seen = set()
    for ch in characters:
        if ch not in seen and ch not in "\r\n\t":
            seen.add(ch)
            unique.append(ch)
    with open(OUTPUT, "w", encoding="utf-8", newline="") as handle:
        handle.write("".join(unique))
    print(len(unique), "characters")


if __name__ == "__main__":
    main()
