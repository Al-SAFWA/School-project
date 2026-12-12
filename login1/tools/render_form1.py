#!/usr/bin/env python3
"""
render_form1.py — نسخة 2: مطابقة لملف Form1.Designer.cs وللصورة الحقيقية التي أرسلها العميل.

تصحيحان جوهريان:
 1) CyberButton / CyberGroupBox: الخاصية ColorBackground هي اللون الظاهر (MidnightBlue / PaleTurquoise / #C0FFC0)
    أما ColorBackground_1 و _2 فهي ألوان الحدود الخارجية فقط.
 2) FontAwesome.Sharp.IconPictureBox يرسم الأيقونة بلون IconColor، لا ForeColor.

مرجع البكسل من لقطة العميل (1915×966):
   خلفية النافذة  #99B4D1  (153,180,209) = SystemColors.ActiveCaption   ✔
   #191970 15,098 بكسل  #AFEEEE 21,614  #C0FFC0 22,677  #FFFFFF 30,157   ✔
"""
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(__file__)
SRC = os.path.join(HERE, '..', 'design-source')
OUT = os.path.join(HERE, 'design-preview', 'Form1_v2.png')

# مقاس تصميمكم (Form1.Designer.cs)
W, H = 1860, 871

# ---- ألوان مؤكدة بالبكسل ----
C_BG        = (153, 180, 209)   # #99B4D1  SystemColors.ActiveCaption
C_MIDNIGHT  = (25, 25, 112)     # #191970  MidnightBlue
C_PALETURQ  = (175, 238, 238)   # #AFEEEE  PaleTurquoise
C_LIGHTGREEN= (192, 255, 192)   # #C0FFC0
C_WHITE     = (255, 255, 255)   # #FFFFFF
C_BORDER    = (224, 224, 224)   # #E0E0E0
C_TEXT_SOFT = (245, 245, 245)   # #F5F5F5
C_RED       = (192, 0, 0)


def font(pt, bold=False):
    px = max(9, int(pt * 1.34))
    p = ('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf' if bold
         else '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf')
    try:
        return ImageFont.truetype(p, px)
    except Exception:
        return ImageFont.load_default()


def icon(dr, kind, box, color):
    """رسم أيقونات FontAwesome المطلوبة: User / Lock / SignIn / UserAlt / Users."""
    x, y, w, h = box
    cx, cy = x + w / 2, y + h / 2
    s = min(w, h)
    if kind in ('User', 'UserAlt'):
        r = s * 0.18
        dr.ellipse([cx - r, cy - s * 0.34, cx + r, cy - s * 0.34 + 2 * r], fill=color)
        dr.pieslice([cx - s * 0.32, cy + s * 0.02, cx + s * 0.32, cy + s * 0.62],
                    start=180, end=360, fill=color)
    elif kind == 'Lock':
        bw, bh = s * 0.62, s * 0.46
        dr.rounded_rectangle([cx - bw / 2, cy - s * 0.02, cx + bw / 2, cy + bh - s * 0.02],
                             radius=3, fill=color)
        dr.arc([cx - bw * 0.32, cy - s * 0.34, cx + bw * 0.32, cy + s * 0.12],
               start=180, end=360, fill=color, width=max(2, int(s * 0.09)))
    elif kind == 'SignIn':
        dr.ellipse([cx - s * 0.30, cy - s * 0.30, cx + s * 0.30, cy + s * 0.30],
                   outline=color, width=max(2, int(s * 0.10)))
        dr.line([cx + s * 0.02, cy, cx + s * 0.34, cy], fill=color, width=max(2, int(s * 0.10)))
        dr.line([cx + s * 0.18, cy - s * 0.14, cx + s * 0.34, cy], fill=color, width=max(2, int(s * 0.10)))
        dr.line([cx + s * 0.18, cy + s * 0.14, cx + s * 0.34, cy], fill=color, width=max(2, int(s * 0.10)))
    elif kind == 'Users':
        for dx in (-s * 0.22, s * 0.22):
            r = s * 0.13
            dr.ellipse([cx + dx - r, cy - s * 0.26, cx + dx + r, cy - s * 0.26 + 2 * r],
                       fill=(0, 128, 0))
            dr.pieslice([cx + dx - s * 0.22, cy + s * 0.04, cx + dx + s * 0.22, cy + s * 0.50],
                        start=180, end=360, fill=(0, 128, 0))


def main():
    img = Image.new('RGB', (W, H), C_BG)
    dr = ImageDraw.Draw(img)

    # ---------- 1) الصورة اليسرى: pictureBox1 (0,0) 657×871 ----------
    photo = None
    for f in os.listdir(SRC):
        if f.lower().endswith(('.jpeg', '.jpg')):
            photo = Image.open(os.path.join(SRC, f))
            break
    if photo:
        tw, th = 657, 871
        ratio = max(tw / photo.width, th / photo.height)
        new = (max(tw, int(photo.width * ratio) + 1), max(th, int(photo.height * ratio) + 1))
        r = photo.resize(new, Image.LANCZOS)
        img.paste(r.crop(((r.width - tw) // 2, (r.height - th) // 2,
                          (r.width - tw) // 2 + tw, (r.height - th) // 2 + th)), (0, 0))

    # ---------- 2) airSeparator1 (164,85) 75×1 ----------
    dr.rectangle([164, 85, 239, 86], fill=(140, 160, 180))

    # ---------- 3) Welcome Back (1132,102) MSS 20 Bold ----------
    dr.text((1132, 108), 'Welcome Back', font=font(20, bold=True), fill=C_MIDNIGHT)

    # ---------- 4) Username / Password ----------
    dr.text((1177, 250), 'Username', font=font(14, bold=True), fill=(32, 34, 37))
    dr.text((1177, 421), 'Password', font=font(14, bold=True), fill=(32, 34, 37))

    # أيقونات الحقول: MidnightBlue (IconColor في Designer)
    icon(dr, 'User', (1121, 250, 44, 40), C_MIDNIGHT)
    icon(dr, 'Lock', (1121, 418, 39, 35), C_MIDNIGHT)

    # ---------- 5) الحقلان: أبيض + حد #E0E0E0 ----------
    for (x, y, w, h) in [(1121, 304, 369, 49), (1121, 459, 370, 48)]:
        dr.rounded_rectangle([x, y, x + w, y + h], radius=4, fill=C_WHITE, outline=C_BORDER, width=2)

    # ---------- 6) زر LOGIN: ColorBackground = MidnightBlue ----------
    x, y, w, h = 1153, 554, 291, 52
    dr.rounded_rectangle([x, y, x + w, y + h], radius=20, fill=C_MIDNIGHT,
                         outline=C_BORDER, width=2)
    icon(dr, 'SignIn', (1223, 567, 38, 29), C_WHITE)
    f = font(11, bold=True)
    tw = dr.textlength('LOGIN', font=f)
    dr.text((x + w / 2 - tw / 2 + 18, y + h / 2 - 10), 'LOGIN', font=f, fill=C_TEXT_SOFT)

    # ---------- 7) بطاقع الدور: Paint السطح بـ BackColor ----------
    cards = [
        (1049, 644, 212, 115, C_PALETURQ, 'UserAlt', C_MIDNIGHT, 'Administrator', 69),
        (1380, 644, 219, 115, C_LIGHTGREEN, 'Users', (0, 128, 0), 'Registrar', 90),
    ]
    for (bx, by, bw, bh, face, kind, ic, label, tx) in cards:
        dr.rounded_rectangle([bx, by, bx + bw, by + bh], radius=15, fill=face,
                             outline=C_BORDER, width=2)
        icon(dr, kind, (bx + 12, by + 20, 51, 54), ic)
        dr.text((bx + tx, by + 22), label, font=font(9), fill=(32, 34, 37))

    # ---------- 8) Registrar أعلى اليسار (linkLabelEdit5 بـ 90,20) ----------
    dr.text((90, 20), 'Registrar', font=font(9), fill=C_MIDNIGHT)\
        if False else None   # هذه التسمية تظهر داخل البطاقة فقط؛ نترك الإطار نظيفاً

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    img.save(OUT)
    print('→', OUT, f'{W}×{H}')


if __name__ == '__main__':
    main()
