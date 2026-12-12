#!/usr/bin/env python3
"""يرسم النموذج كصورة PNG (خطوط وألوان ومواضع من ملفات Designer.cs)."""
import re, os, sys
from PIL import Image, ImageDraw, ImageFont
import render_forms_html as R

OUT = os.path.join(os.path.dirname(__file__), 'design-preview')

def font_for(size_pt, bold):
    px = max(8, int(size_pt * 1.33))
    candidates = ['/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf' if bold
                  else '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf']
    for c in candidates:
        if os.path.exists(c):
            try: return ImageFont.truetype(c, px)
            except Exception: pass
    return ImageFont.load_default()

def to_rgb(c, default=(255, 255, 255)):
    if not c or c == 'transparent': return default
    if isinstance(c, tuple): return c
    c = str(c).lstrip('#')
    if len(c) == 6: return tuple(int(c[i:i+2], 16) for i in (0, 2, 4))
    return default

def draw_node(dr, node, nodes, ox, oy, root=False):
    p = node['props']; t = node['type']
    if root:
        x = y = 0
        w, h = 0, 0          # الجذر يملأ الصورة
        ax = ay = 0
    else:
        dx, dy = R.xy(p.get('Location', ''))
        w, h = R.wh(p.get('Size', ''))
        ax, ay = ox + dx, oy + dy
        x, y = ax, ay

    # التعبئة
    kind = R.fill_style(node)
    if 'linear-gradient' in kind:
        m = re.findall(r'#([0-9A-Fa-f]{6})', kind)
        fill = to_rgb('#' + m[0]) if m else (37, 52, 68)
    elif 'transparent' in kind:
        fill = None
    else:
        m = re.findall(r'#([0-9A-Fa-f]{6})', kind)
        fill = to_rgb('#' + m[0]) if m else None

    if not root:
        radius = 6 if t in ('CyberButton', 'CyberTextBox', 'CyberGroupBox') else 0
        box = [x, y, x + w, y + h]
        if fill:
            if radius: dr.rounded_rectangle(box, radius=radius, fill=fill)
            else: dr.rectangle(box, fill=fill)
        if t in ('CyberButton', 'CyberTextBox', 'CyberGroupBox'):
            dr.rounded_rectangle(box, radius=radius, outline=(224, 224, 224))

        txt = R.text_of(p.get('Text', ''))
        if txt and t != 'Panel' and t != 'IconPictureBox':
            fam, size, bold = R.font(p.get('Font', ''))
            fg = to_rgb(R.color(p.get('ForeColor', '')) or '#000000', (245, 245, 245) if t in ('CyberButton', 'CyberGroupBox') else (0, 0, 0))
            f = font_for(size, bold)
            tw = dr.textlength(txt, font=f)
            dr.text((x + max(4, (w - tw) / 2), y + h / 2 - size * 0.75), txt, font=f, fill=to_rgb(fg, (0, 0, 0)))
        elif t == 'IconPictureBox':
            dr.rectangle([x, y, x + w, y + h], outline=(200, 210, 215))

    cx, cy = (0, 0) if root else (ax, ay)
    for c in node['children']:
        if c in nodes: draw_node(dr, nodes[c], nodes, cx, cy)

def export(name, scale=0.6):
    path = os.path.join(R.SRC, f'{name}.Designer.cs')
    if not os.path.exists(path): return None
    src = open(path, encoding='utf-8-sig', errors='ignore').read()
    nodes = {n: {'name': n, 'type': c.split('.')[-1], 'props': {}, 'children': []}
             for n, c in R.RE_CTRL.findall(src)}
    for n, prop, val in R.RE_PROP.findall(src):
        if n in nodes: nodes[n]['props'][prop] = val
    for parent, child in R.RE_ADD.findall(src):
        if parent in nodes and child in nodes: nodes[parent]['children'].append(child)
    roots = [n for n in nodes if not any(n in v['children'] for v in nodes.values())]

    m = re.search(r'this\.ClientSize\s*=\s*new System\.Drawing\.Size\((\d+),\s*(\d+)\)', src)
    W, H = (int(m.group(1)), int(m.group(2))) if m else (1830, 1050)

    img = Image.new('RGB', (int(W * scale), int(H * scale)), (245, 245, 245))
    dr = ImageDraw.Draw(img)
    # نرسم بمقاس كامل ثم نصغّر لتحسين الجودة
    big = Image.new('RGB', (W, H), (245, 245, 245))
    dr = ImageDraw.Draw(big)
    for r in roots:
        # خلفية النموذج
        bg = R.color(nodes[r]['props'].get('BackColor', ''))
        if bg and bg != 'transparent':
            dr.rectangle([0, 0, W, H], fill=to_rgb(bg))
        draw_node(dr, nodes[r], nodes, 0, 0, root=True)
    big = big.resize((int(W * scale), int(H * scale)), Image.LANCZOS)
    os.makedirs(OUT, exist_ok=True)
    out = os.path.join(OUT, name.replace(' ', '_') + '.png')
    big.save(out)
    print('→', os.path.basename(out), f'{W}x{H}', len(nodes), 'عنصراً')
    return out

if __name__ == '__main__':
    for n in (sys.argv[1:] or ['Dashboard', 'Form1', 'Classes', 'Grades']):
        export(n)
