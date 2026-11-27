# Builds the annotated step images for the Player Forge Steam guide (uk + en).
# Usage: python -I make_guide.py <screenshots folder>
import os, sys, math
from PIL import Image, ImageDraw, ImageFont, ImageFilter

SRC = sys.argv[1]
OUT = os.path.dirname(os.path.abspath(__file__))
ACC = (249, 115, 22)
FONT = "C:/Windows/Fonts/segoeuib.ttf"

def font(sz): return ImageFont.truetype(FONT, sz)

def box(d, r, w=6):
    d.rounded_rectangle(r, radius=10, outline=ACC, width=w)

def badge(d, xy, n, s=26):
    x, y = xy
    d.ellipse((x - s, y - s, x + s, y + s), fill=ACC, outline=(255, 255, 255), width=3)
    f = font(int(s * 1.15))
    d.text((x, y), str(n), font=f, fill=(255, 255, 255), anchor="mm")

def arrow(d, a, b, w=10):
    d.line([a, b], fill=ACC, width=w)
    ang = math.atan2(b[1] - a[1], b[0] - a[0]); L = 34
    p1 = (b[0] - L * math.cos(ang - 0.45), b[1] - L * math.sin(ang - 0.45))
    p2 = (b[0] - L * math.cos(ang + 0.45), b[1] - L * math.sin(ang + 0.45))
    d.polygon([b, p1, p2], fill=ACC)

def blur(im, r):
    reg = im.crop(r).filter(ImageFilter.GaussianBlur(14)); im.paste(reg, r[:2])

def caption(im, text):
    W = im.width; f = font(max(20, min(40, W // 48)))
    lines = text.split("\n")
    h = (f.size + 12) * len(lines) + 28
    out = Image.new("RGB", (W, im.height + h), (17, 19, 28))
    out.paste(im, (0, h))
    d = ImageDraw.Draw(out)
    d.rectangle((0, 0, 10, h), fill=ACC)
    for i, l in enumerate(lines):
        d.text((32, 14 + i * (f.size + 12)), l, font=f, fill=(255, 255, 255))
    return out

def load(name, crop=None, scale=None):
    im = Image.open(os.path.join(SRC, name)).convert("RGB")
    if crop: im = im.crop(crop)
    if scale: im = im.resize((int(im.width * scale), int(im.height * scale)), Image.LANCZOS)
    return im

# captions use only the UI's own words and arrows, so one set of images fits every language
T = {
 "01": "imgbb.com  →  Upload  →  Don't autodelete  →  Ctrl+C",
 "02": "F7  →  Nickname  →  Country  →  Age  →  Role / IGL  →  Quick level",
 "03": "Ctrl+V  →  Load  /  From disk  →  Create player",
 "04": "Squad",
 "05": "Match",
 "06": "My players  →  Copy code",
 "07": "Add by code  →  Ctrl+V  →  Check",
}

def build(key, im, draw):
    d = ImageDraw.Draw(im); draw(im, d)
    os.makedirs(os.path.join(OUT, "img"), exist_ok=True)
    caption(im, T[key]).save(os.path.join(OUT, "img", key + ".png"), optimize=True)

build("01", load("14.png", crop=(500, 100, 1500, 706)), lambda im, d: (box(d, (165, 492, 810, 570)), arrow(d, (960, 430), (820, 510))))
build("02", load("35.png"), lambda im, d: (
    box(d, (300, 140, 985, 310)), badge(d, (270, 225), 1),
    box(d, (300, 315, 990, 485)), badge(d, (270, 400), 2),
    box(d, (305, 548, 975, 597)), badge(d, (270, 572), 3)))
build("03", load("36.png"), lambda im, d: (
    box(d, (45, 678, 1012, 724)), badge(d, (22, 700), 1),
    box(d, (285, 849, 773, 898)), badge(d, (250, 873), 2)))
build("04", load("37.webp"), lambda im, d: (box(d, (288, 786, 474, 1075)), arrow(d, (700, 900), (482, 920))))
build("05", load("39.webp"), lambda im, d: (
    box(d, (25, 910, 382, 1008)),
    box(d, (650, 318, 790, 418)), arrow(d, (560, 560), (690, 425))))
build("06", load("21.webp", crop=(480, 80, 1560, 1050)), lambda im, d: (
    box(d, (686, 92, 1004, 136)), badge(d, (1040, 114), 1), box(d, (746, 168, 988, 214)), badge(d, (1024, 191), 2)))
build("07", load("24.webp", crop=(480, 80, 1560, 1050)), lambda im, d: (
    box(d, (366, 92, 676, 136)), badge(d, (330, 114), 1),
    box(d, (44, 160, 806, 254)), badge(d, (20, 207), 2, 20),
    box(d, (808, 160, 994, 254)), badge(d, (1030, 207), 3)))
print("ok")
