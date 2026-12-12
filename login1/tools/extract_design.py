#!/usr/bin/env python3
"""
extract_design.py — استخراج تصميم واجهات WinForms ثم رسمه كصورة SVG مطابقة.

الغرض: نرى واجهاتكم الحقيقية بدون تشغيل Windows.
المصدر: ملفات *.Designer.cs (الحقيقة الوحيدة — لا تخمين ولا إعادة تصميم).

يدعم: Location / Size / Dock / BackColor / ForeColor / Text / Font / Controls.
لا يعدّل أي ملف من ملفاتكم (قراءة فقط).
"""
import re, os, sys, html, glob

SRC = os.path.join(os.path.dirname(__file__), '..', 'design-source')
OUT = os.path.join(os.path.dirname(__file__), 'design-preview')

NAMED = {
    'MidnightBlue': '#191970', 'Navy': '#000080', 'White': '#FFFFFF', 'Black': '#000000',
    'Brown': '#A52A2A', 'Purple': '#800080', 'Green': '#008000', 'Red': '#FF0000',
    'Transparent': 'none', 'Gray': '#808080', 'Silver': '#C0C0C0', 'Brown ': '#A52A2A',
    'PaleTurquoise': '#AFEEEE', 'LightGray': '#D3D3D3', 'DarkGray': '#A9A9A9',
}

RE_CTRL = re.compile(r'this\.(\w+)\s*=\s*new\s+([\w.]+)\(\);')
RE_PROP = re.compile(r'this\.(\w+)\.(\w+)\s*=\s*(.+?);')
RE_ADD = re.compile(r'this\.(\w+)\.Controls\.Add\(this\.(\w+)\);')

def parse_color(value):
    v = value.strip()
    m = re.search(r'FromArgb\(int\)\(\(byte\)\((\d+)\)\).*?\(byte\)\((\d+)\).*?\(byte\)\((\d+)\)', v, re.S)
    if m:
        return '#%02X%02X%02X' % tuple(int(x) for x in m.groups())
    m = re.search(r'Color\.(\w+)', v)
    if m and m.group(1) in NAMED:
        return NAMED[m.group(1)]
    return None

def parse_point(value):
    m = re.search(r'new System\.Drawing\.Point\((-?\d+),\s*(-?\d+)\)', value)
    return (int(m.group(1)), int(m.group(2))) if m else None

def parse_size(value):
    m = re.search(r'new System\.Drawing\.Size\((-?\d+),\s*(-?\d+)\)', value)
    return (int(m.group(1)), int(m.group(2))) if m else None

def parse_font(value):
    m = re.search(r'new System\.Drawing\.Font\("([^"]+)",\s*([\d.]+)[fF](?:,\s*System\.Drawing\.FontStyle\.(\w+))?', value)
    if not m:
        return None
    return {'family': m.group(1), 'size': float(m.group(2)), 'bold': (m.group(3) or '').lower() == 'bold'}

def parse_text(value):
    m = re.search(r'^"((?:[^"\\]|\\.)*)"$', value.strip())
    if not m:
        return None
    return m.group(1).replace('\\n', '\n').replace('\\"', '"')

def control_fill(node):
    """لون التعبئة الفعلي: عناصر ReaLTaiizor تستخدم ColorBackground/ColorBackground_1 بدل BackColor."""
    p = node.props
    t = node.type
    if t in ('CyberButton', 'CyberGroupBox'):
        # تدرّج من ColorBackground_1 إلى ColorBackground_2
        c1 = parse_color(p.get('ColorBackground_1', ''))
        c2 = parse_color(p.get('ColorBackground_2', ''))
        return ('gradient', c1, c2)
    if t == 'CyberTextBox':
        return ('solid', parse_color(p.get('ColorBackground', '')) or '#FFFFFF')
    if t == 'Panel':
        return ('solid', parse_color(p.get('BackColor', '')) or '#FFFFFF')
    return ('solid', parse_color(p.get('BackColor', '')) or 'none')

def parse_dock(value):
    m = re.search(r'DockStyle\.(\w+)', value)
    return m.group(1) if m else None

class Node:
    def __init__(self, name, ctype):
        self.name, self.type = name, ctype
        self.props, self.children = {}, []
    def __repr__(self):
        return f"<{self.type} {self.name}>"

def parse_designer(path):
    with open(path, encoding='utf-8-sig', errors='ignore') as f:
        text = f.read()

    nodes = {}
    for name, ctype in RE_CTRL.findall(text):
        nodes[name] = Node(name, ctype.split('.')[-1])

    for name, prop, value in RE_PROP.findall(text):
        if name in nodes:
            nodes[name].props[prop] = value

    for parent, child in RE_ADD.findall(text):
        if parent in nodes and child in nodes:
            nodes[parent].children.append(child)

    roots = [n for n in nodes if not any(n in x.children for x in nodes.values())]
    return nodes, roots

SKIP_TYPES = {'TabPage'}

_grad_id = [0]

def render_fill(node, w, h):
    kind = control_fill(node)
    if kind[0] == 'gradient':
        _, c1, c2 = kind
        if not c1: c1 = c2 or '#253444'
        if not c2: c2 = c1
        _grad_id[0] += 1
        gid = f'g{_grad_id[0]}'
        defn = (f'<linearGradient id="{gid}" x1="0" y1="0" x2="1" y2="1">'
                f'<stop offset="0" stop-color="{c1}"/><stop offset="1" stop-color="{c2}"/>'
                f'</linearGradient>')
        return f'url(#{gid})', defn
    color = kind[1]
    return ('transparent' if color == 'none' else color), ''

def render(node, nodes, depth=0, parent_dock=None):
    p = node.props
    loc = parse_point(p.get('Location', '')) or (0, 0)
    size = parse_size(p.get('Size', '')) or (100, 30)
    dock = parse_dock(p.get('Dock', ''))
    back = parse_color(p.get('BackColor', '')) or '#FFFFFF'
    fore = parse_color(p.get('ForeColor', '')) or '#000000'
    text = parse_text(p.get('Text', '')) or ''
    font = parse_font(p.get('Font', '')) or {'family': 'Segoe UI', 'size': 9, 'bold': False}
    radius = 6 if node.type in ('CyberButton', 'CyberTextBox', 'CyberGroupBox') else 0

    w, h = size
    stroke = 'rgba(0,0,0,.10)'
    fill_svg, grad_def = render_fill(node, w, h)
    text_color = parse_color(p.get('ColorLighting', '')) or fore
    if node.type in ('CyberButton', 'CyberGroupBox'):
        text_color = parse_color(p.get('ForeColor', '')) or '#F5F5F5'

    label = ''
    if text and node.type not in ('Panel',):
        t = html.escape(text)[:60]
        weight = 'bold' if font['bold'] else 'normal'
        label = (f'<text x="{loc[0]+10}" y="{loc[1]+h/2+font["size"]*0.35:.1f}" '
                 f'font-family="{font["family"]},Segoe UI" font-size="{font["size"]}" '
                 f'font-weight="{weight}" fill="{text_color}">{t}</text>')

    kids = ''.join(render(nodes[c], nodes, depth+1) for c in node.children if c in nodes)

    return (f'<defs>{grad_def}</defs><g data-type="{node.type}" data-name="{node.name}">'
            f'<rect x="{loc[0]}" y="{loc[1]}" width="{w}" height="{h}" rx="{radius}" '
            f'fill="{fill_svg}" stroke="{stroke}" stroke-width="1"/>'
            f'{label}{kids}</g>')

def export(name):
    p = os.path.join(SRC, f'{name}.Designer.cs')
    if not os.path.exists(p):
        return None
    nodes, roots = parse_designer(p)
    # حجم النموذج
    w, h = 1366, 768
    with open(p, encoding='utf-8-sig', errors='ignore') as f:
        t = f.read()
    m = re.search(r'this\.ClientSize\s*=\s*new System\.Drawing\.Size\((\d+),\s*(\d+)\)', t)
    if m:
        w, h = int(m.group(1)), int(m.group(2))
    body = ''.join(render(nodes[r], nodes) for r in roots)
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">'
           f'<rect width="{w}" height="{h}" fill="#F5F5F5"/>{body}</svg>')
    os.makedirs(OUT, exist_ok=True)
    out = os.path.join(OUT, f'{name.replace(" ", "_")}.svg')
    with open(out, 'w', encoding='utf-8') as f:
        f.write(svg)
    print(f'{name:26s} عناصر={len(nodes):3d}  جذور={len(roots):2d}  → {os.path.basename(out)}')
    return out

if __name__ == '__main__':
    names = sys.argv[1:] if len(sys.argv) > 1 else [
        'Form1', 'School', 'Dashboard', 'Classes', 'Employee', 'Subjects', 'Grades',
        'Attendance', 'Fees', 'Reports', 'Users', 'Users Roles', 'Settings',
        'General Settings', 'Academic Settings', 'Security Settings', 'Appearance Settings',
        'Backup Restore Settings',
    ]
    for n in names:
        export(n)
