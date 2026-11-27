"""Auto Sponsors Workshop cover (1024x1024) from a real in-game screenshot.
usage: python -I make_cover.py <screens dir> <out.png>
Layout: brand title on top, the sponsors grid in the middle, the mod's own notifications over it, "by MaxVolt" at the bottom."""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageFont

screens, out = Path(sys.argv[1]), Path(sys.argv[2])
NAVY, GOLD, BLUE = (20, 26, 46), (217, 163, 58), (191, 224, 255)
S = 1024

shot = Image.open(screens / "12.webp").convert("RGB")
grid = shot.crop((280, 222, 1055, 650))          # Under Shield ... Zkillshare / Fella: 3 rows of sponsor cards
toasts = shot.crop((1434, 93, 1977, 271))        # first 4 "Auto Sponsors  Offer to ..." notifications


def font(size, weight="Bold"):
    try:
        f = ImageFont.truetype(r"C:\Windows\Fonts\bahnschrift.ttf", size)
        f.set_variation_by_name(weight)
        return f
    except Exception:
        return ImageFont.truetype(r"C:\Windows\Fonts\arialbd.ttf", size)


def rounded(img, r):
    m = Image.new("L", img.size, 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, img.size[0] - 1, img.size[1] - 1), r, fill=255)
    img = img.convert("RGBA")
    img.putalpha(m)
    return img


def shadow_paste(canvas, img, pos, blur=18, offset=(0, 10), alpha=170):
    sh = Image.new("RGBA", (img.size[0] + blur * 4, img.size[1] + blur * 4), (0, 0, 0, 0))
    a = img.split()[-1].point(lambda v: v * alpha // 255)
    sh.paste((0, 0, 0, 255), (blur * 2, blur * 2), a)
    sh = sh.filter(ImageFilter.GaussianBlur(blur))
    canvas.alpha_composite(sh, (pos[0] - blur * 2 + offset[0], pos[1] - blur * 2 + offset[1]))
    canvas.alpha_composite(img, pos)


# background: navy with a soft blue glow behind the content
cv = Image.new("RGBA", (S, S), NAVY + (255,))
glow = Image.new("RGBA", (S, S), (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse((90, 230, 940, 900), fill=(70, 110, 170, 120))
cv.alpha_composite(glow.filter(ImageFilter.GaussianBlur(140)))

# sponsors grid
gw = 900
g = grid.resize((gw, round(grid.size[1] * gw / grid.size[0])), Image.LANCZOS)
g = rounded(g, 18)
shadow_paste(cv, g, ((S - gw) // 2, 215))

# the mod's notifications, overlapping the grid's lower part
tw = 700
t = toasts.resize((tw, round(toasts.size[1] * tw / toasts.size[0])), Image.LANCZOS)
t = rounded(t, 10)
shadow_paste(cv, t, (S - tw - 38, 215 + g.size[1] - 120), blur=22, offset=(0, 14), alpha=220)

d = ImageDraw.Draw(cv)
# title
tf = font(118, "Bold Condensed")
title = "AUTO SPONSORS"
w = d.textlength(title, font=tf)
d.text(((S - w) / 2, 52), title, font=tf, fill=GOLD + (255,))
# byline
bf = font(40, "SemiBold")
by = "by MaxVolt"
w = d.textlength(by, font=bf)
logo = Image.open(Path(__file__).resolve().parents[1] / "assets" / "maxvolt-logo.png").convert("RGBA").resize((58, 58), Image.LANCZOS)
gap = 14
x0 = (S - (logo.size[0] + gap + w)) / 2
cv.alpha_composite(logo, (round(x0), S - 98))
d.text((x0 + logo.size[0] + gap, S - 92), by, font=bf, fill=(235, 238, 245, 255))

out.parent.mkdir(parents=True, exist_ok=True)
cv.convert("RGB").save(out, "PNG", optimize=True)
print(out, cv.size, out.stat().st_size // 1024, "KB")
