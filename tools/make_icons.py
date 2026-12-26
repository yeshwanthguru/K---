# Makes placeholder app icons (a navy square, orange disc, white "K") at the sizes Android needs.
# Usage: python3 tools/make_icons.py <project-root>   (writes Assets/Icons/icon_<size>.png)
import os, struct, sys, zlib

BG = (13, 27, 51)
DISC = (232, 134, 26)
INK = (255, 255, 255)
K = [
    "X...X",
    "X..X.",
    "XX...",
    "X.X..",
    "X..X.",
]

def png_bytes(size, rgba):
    raw = bytearray()
    stride = size * 4
    for y in range(size):
        raw.append(0)
        raw += rgba[y * stride:(y + 1) * stride]
    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)
    header = struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0)
    return b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(bytes(raw), 9)) + chunk(b"IEND", b"")

def draw(size):
    rgba = bytearray(size * size * 4)
    c = size / 2.0
    r = size * 0.42
    cell = size * 0.07
    left = c - 2.5 * cell
    top = c - 2.5 * cell
    for y in range(size):
        for x in range(size):
            color = BG
            dx, dy = x + 0.5 - c, y + 0.5 - c
            if dx * dx + dy * dy <= r * r:
                color = DISC
            gx = int((x + 0.5 - left) // cell)
            gy = int((y + 0.5 - top) // cell)
            if 0 <= gx < 5 and 0 <= gy < 5 and K[gy][gx] == "X":
                color = INK
            i = (y * size + x) * 4
            rgba[i:i + 4] = bytes((color[0], color[1], color[2], 255))
    return bytes(rgba)

def main():
    root = sys.argv[1]
    out = os.path.join(root, "Assets", "Icons")
    os.makedirs(out, exist_ok=True)
    for size in (48, 72, 96, 144, 192, 512):
        path = os.path.join(out, "icon_%d.png" % size)
        with open(path, "wb") as f:
            f.write(png_bytes(size, draw(size)))
        print("wrote", path)

if __name__ == "__main__":
    main()