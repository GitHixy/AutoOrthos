"""
Generates AutoOrthos's icon (icon.png, 512x512).

Same panel language as AutoPalace and the other GitHixy plugins - deep-navy glass and brass - so they
read as siblings. The subject: Eureka Orthos's Pylon of Passage, a crystal obelisk on a brass plinth
inside a ring of light, and the same brass "play" badge for the autopilot.

Run from the repository root:  python tools/make_icon.py
"""
from PIL import Image, ImageDraw, ImageFilter

INK_TOP = (0x1A, 0x24, 0x3A)
INK_BOTTOM = (0x05, 0x08, 0x0F)
GOLD = (0xD6, 0xB0, 0x68)
GOLD_BRIGHT = (0xF6, 0xDE, 0xA2)
GOLD_DEEP = (0x8A, 0x6A, 0x2E)
CRYSTAL = (0x6F, 0xB8, 0xE0)
CRYSTAL_HOT = (0xD8, 0xF2, 0xFF)
LINE = (0x2C, 0x38, 0x4D)

SS = 4
SIZE = 512
CORNER = 112


def S(v):
    return int(round(v * SS))


def layer():
    return Image.new('RGBA', (SIZE * SS, SIZE * SS), (0, 0, 0, 0))


def background():
    img = Image.new('RGBA', (SIZE * SS, SIZE * SS))
    d = ImageDraw.Draw(img)
    for y in range(SIZE * SS):
        t = y / (SIZE * SS - 1)
        c = tuple(int(INK_TOP[i] + (INK_BOTTOM[i] - INK_TOP[i]) * t) for i in range(3))
        d.line([(0, y), (SIZE * SS, y)], fill=c + (255,))
    glow = layer()
    g = ImageDraw.Draw(glow)
    g.ellipse([S(130), S(170), S(382), S(470)], fill=CRYSTAL + (90,))
    glow = glow.filter(ImageFilter.GaussianBlur(S(55)))
    img.alpha_composite(glow)
    return img


def arch_polygon(cx, top, half_w, bottom, steps=48):
    """An arch: half-circle on top of a rectangle, as a polygon."""
    import math
    pts = []
    r = half_w
    cy = top + r
    for i in range(steps + 1):
        a = math.pi + math.pi * i / steps
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    pts.append((cx + half_w, bottom))
    pts.append((cx - half_w, bottom))
    return [(S(x), S(y)) for x, y in pts]


def main():
    img = background()

    # A ring of light behind the pylon.
    ring = layer()
    rd = ImageDraw.Draw(ring)
    rd.ellipse([S(126), S(96), S(386), S(356)], outline=CRYSTAL + (170,), width=S(10))
    ring = ring.filter(ImageFilter.GaussianBlur(S(6)))
    img.alpha_composite(ring)
    sharp = layer()
    ImageDraw.Draw(sharp).ellipse([S(132), S(102), S(380), S(350)], outline=CRYSTAL_HOT + (200,), width=S(3))
    img.alpha_composite(sharp)

    # The pylon: a tall crystal, lit on its left face.
    glow = layer()
    ImageDraw.Draw(glow).polygon([(S(256), S(70)), (S(312), S(170)), (S(290), S(392)), (S(222), S(392)), (S(200), S(170))], fill=CRYSTAL + (150,))
    glow = glow.filter(ImageFilter.GaussianBlur(S(26)))
    img.alpha_composite(glow)
    py = layer()
    pd = ImageDraw.Draw(py)
    pd.polygon([(S(256), S(84)), (S(200), S(172)), (S(222), S(388)), (S(256), S(388))], fill=CRYSTAL_HOT + (255,))
    pd.polygon([(S(256), S(84)), (S(312), S(172)), (S(290), S(388)), (S(256), S(388))], fill=CRYSTAL + (255,))
    pd.line([(S(256), S(84)), (S(256), S(388))], fill=(0x3A, 0x7C, 0xA8, 255), width=S(3))
    pd.line([(S(200), S(172)), (S(312), S(172))], fill=(0x3A, 0x7C, 0xA8, 200), width=S(3))
    img.alpha_composite(py)

    # Brass plinth.
    base = layer()
    bd0 = ImageDraw.Draw(base)
    bd0.rounded_rectangle([S(176), S(384), S(336), S(410)], S(6), fill=GOLD + (255,))
    bd0.rounded_rectangle([S(146), S(408), S(366), S(434)], S(6), fill=GOLD_DEEP + (255,), outline=GOLD + (255,), width=S(3))
    img.alpha_composite(base)

    # Autopilot badge.
    badge = layer()
    bd = ImageDraw.Draw(badge)
    bd.ellipse([S(352), S(352), S(472), S(472)], fill=(0x13, 0x19, 0x26, 255), outline=GOLD + (255,), width=S(8))
    bd.polygon([(S(396), S(380)), (S(396), S(444)), (S(448), S(412))], fill=GOLD_BRIGHT + (255,))
    img.alpha_composite(badge)

    # Rounded panel with a thin border.
    mask = Image.new('L', img.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, SIZE * SS - 1, SIZE * SS - 1], S(CORNER), fill=255)
    out = Image.new('RGBA', img.size, (0, 0, 0, 0))
    out.paste(img, (0, 0), mask)
    ImageDraw.Draw(out).rounded_rectangle([S(3), S(3), SIZE * SS - S(4), SIZE * SS - S(4)], S(CORNER - 3), outline=LINE + (255,), width=S(5))

    out.resize((SIZE, SIZE), Image.LANCZOS).save('icon.png')
    print('icon.png written')


if __name__ == '__main__':
    main()
