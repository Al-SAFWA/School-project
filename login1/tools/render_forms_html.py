#!/usr/bin/env python3
"""
render_forms_html.py — يرسم نماذجكم من ملفات *.Designer.cs كما هي (بمواضعها وألوانها).
لا إعادة تصميم: كل رقم (x,y,w,h,color,font) مأخوذ من ملفاتكم.
المخرَج: gallery.html — صفحة تعرض كل النماذج مصغّرة.
"""
import re, os, html

SRC = os.path.join(os.path.dirname(__file__), '..', 'design-source')
OUT = os.path.join(os.path.dirname(__file__), 'design-preview')

NAMED = {'MidnightBlue': '#191970', 'Navy': '#000080', 'White': '#FFFFFF', 'Black': '#000000',
         'Brown': '#A52A2A', 'Purple': '#800080', 'Green': '#008000', 'Red': '#FF0000',
         'Transparent': 'transparent', 'Gray': '#808080', 'Silver': '#C0C0C0',
         'PaleTurquoise': '#AFEEEE', 'LightGray': '#D3D3D3', 'DarkGray': '#A9A9A9'}

RE_CTRL = re.compile(r'this\.(\w+)\s*=\s*new\s+([\w.]+)\(\);')
RE_PROP = re.compile(r'this\.(\w+)\.(\w+)\s*=\s*(.+?);')
RE_ADD  = re.compile(r'this\.(\w+)\.Controls\.Add\(this\.(\w+)\);')

def color(v):
    m = re.search(r'FromArgb\(int\)\(\(byte\)\((\d+)\)\).*?\(byte\)\((\d+)\).*?\(byte\)\((\d+)\)', v or '', re.S)
    if m: return '#%02X%02X%02X' % tuple(int(x) for x in m.groups())
    m = re.search(r'Color\.(\w+)', v or '')
    return NAMED.get(m.group(1)) if m else None

def num(v, pat):
    m = re.search(pat, v or '')
    return int(m.group(1)) if m else None

def xy(v):
    m = re.search(r'Point\((-?\d+),\s*(-?\d+)\)', v or '')
    return (int(m.group(1)), int(m.group(2))) if m else (0, 0)

def wh(v):
    m = re.search(r'Size\((-?\d+),\s*(-?\d+)\)', v or '')
    return (int(m.group(1)), int(m.group(2))) if m else (100, 40)

def font(v):
    m = re.search(r'Font\("([^"]+)",\s*([\d.]+)[fF](?:,\s*System\.Drawing\.FontStyle\.(\w+))?', v or '')
    if not m: return ('Segoe UI', 9, False)
    return (m.group(1), float(m.group(2)), (m.group(3) or '').lower() == 'bold')

def text_of(v):
    m = re.search(r'^"((?:[^"\\]|\\.)*)"$', (v or '').strip())
    return m.group(1).replace('\\n',' ').replace('\\"','"') if m else None

def fill_style(node):
    p, t = node['props'], node['type']
    if t in ('CyberButton', 'CyberGroupBox'):
        c1 = color(p.get('ColorBackground_1','')) or color(p.get('ColorBackground','')) or '#253444'
        c2 = color(p.get('ColorBackground_2','')) or c1
        return f'background:linear-gradient(135deg,{c1} 0%,{c2} 100%)'
    if t == 'CyberTextBox':
        return 'background:' + (color(p.get('ColorBackground','')) or '#FFFFFF')
    bg = color(p.get('BackColor',''))
    return 'background:' + (bg if bg and bg != 'transparent' else 'transparent')

def border_style(node):
    t = node['type']
    if t in ('CyberButton','CyberTextBox','CyberGroupBox'):
        return 'border:1px solid rgba(224,224,224,.85)'
    return 'border:0'

ICON = 'IconPictureBox'
def render(node, nodes, ox, oy, out, depth=0, root=False):
    p = node['props']
    x, y = xy(p.get('Location',''))
    w, h = wh(p.get('Size',''))
    ax, ay = (0, 0) if root else (ox + x, oy + y)
    t = node['type']
    fam, size, bold = font(p.get('Font',''))
    fg = color(p.get('ForeColor','')) or ('#F5F5F5' if t in ('CyberButton','CyberGroupBox') else '#000000')
    txt = text_of(p.get('Text','')) or ''

    radius = 6 if t in ('CyberButton','CyberTextBox','CyberGroupBox') else 0
    if root:
        # النموذج نفسه: يملأ اللوحة بدل أن يخرج عنها
        style = (f"position:absolute;left:0;top:0;width:100%;height:100%;"
                 f"{fill_style(node)};{border_style(node)};border-radius:0")
    else:
        style = (f"position:absolute;left:{ax}px;top:{ay}px;width:{w}px;height:{h}px;"
                 f"{fill_style(node)};{border_style(node)};border-radius:{radius}px")
    content = ''
    if t == ICON:
        # الأيقونات تأتي من حزمة FontAwesome — نرسم مربعاً رمادياً للدلالة عليها
        content = '<div style="width:100%;height:100%;border:1px dashed #cfd8dc;border-radius:4px"></div>'
    elif txt and t != 'Panel':
        content = (f'<div style="font-family:{fam},Segoe UI;font-size:{size}pt;'
                   f'font-weight:{"700" if bold else "400"};color:{fg};'
                   f'display:flex;align-items:center;justify-content:center;width:100%;height:100%;'
                   f'padding:0 8px;text-align:center;overflow:hidden">{html.escape(txt)}</div>')
    out.append(f'<div class="n" data-t="{t}" style="{style}">{content}')
    for c in node['children']:
        if c in nodes: render(nodes[c], nodes, 0 if root else ax, 0 if root else ay, out, depth+1)
    out.append('</div>')

def build(name):
    path = os.path.join(SRC, f'{name}.Designer.cs')
    if not os.path.exists(path): return None
    src = open(path, encoding='utf-8-sig', errors='ignore').read()
    nodes = {n: {'name':n,'type':c.split('.')[-1],'props':{},'children':[]}
             for n,c in RE_CTRL.findall(src)}
    for n, prop, val in RE_PROP.findall(src):
        if n in nodes: nodes[n]['props'][prop] = val
    for parent, child in RE_ADD.findall(src):
        if parent in nodes and child in nodes: nodes[parent]['children'].append(child)
    roots = [n for n in nodes if not any(n in v['children'] for v in nodes.values())]
    m = re.search(r'this\.ClientSize\s*=\s*new System\.Drawing\.Size\((\d+),\s*(\d+)\)', src)
    W, H = (int(m.group(1)), int(m.group(2))) if m else (1830, 1050)
    out = []
    for r in roots: render(nodes[r], nodes, 0, 0, out, 0, True)
    return {'name': name, 'w': W, 'h': H, 'body': ''.join(out), 'count': len(nodes)}

def main():
    os.makedirs(OUT, exist_ok=True)
    names = ['Form1','School','Dashboard','Classes','Subjects','Grades','Attendance','Employee',
             'Fees','Reports','Users','Users Roles','Settings','General Settings',
             'Academic Settings','Security Settings','Appearance Settings','Backup Restore Settings']
    cards = []
    for n in names:
        f = build(n)
        if not f: continue
        scale = min(0.55, 1080 / f['w'])
        cards.append(f'''
<section class="form">
  <h2>{html.escape(f['name'])} <span class="meta">{f['count']} عنصراً · {f['w']}×{f['h']}</span></h2>
  <div class="frame" style="width:{int(f['w']*scale)}px;height:{int(f['h']*scale)}px">
    <div class="canvas" style="width:{f['w']}px;height:{f['h']}px;transform:scale({scale});transform-origin:top left">
      {f['body']}
    </div>
  </div>
</section>''')
        print(f"{n:26s} {f['count']:3d} عنصراً  {f['w']}×{f['h']}")

    page = f'''<!DOCTYPE html><html lang="ar" dir="rtl"><head><meta charset="utf-8">
<title>واجهاتكم كما هي في ملفات التصميم</title>
<style>
 body{{margin:0;background:#eceff1;font-family:"Segoe UI",Tahoma,sans-serif;padding:24px;color:#253444}}
 h1{{font-size:20px;margin:0 0 6px}} .lead{{color:#52606d;font-size:13px;margin:0 0 22px;line-height:1.7}}
 .form{{margin-bottom:34px}}
 h2{{font-size:14px;margin:0 0 8px;color:#253444}}
 .meta{{font-weight:400;color:#78909c;font-size:11.5px;margin-inline-start:8px}}
 .frame{{overflow:hidden;background:#fff;border:1px solid #cfd8dc;border-radius:8px;
        box-shadow:0 6px 18px rgba(37,52,68,.13)}}
 .canvas{{position:relative;overflow:hidden}}
 .n{{box-sizing:border-box;overflow:hidden}}
</style></head><body>
<h1>واجهاتكم — مستخرجة من ملفات التصميم</h1>
<p class="lead">كل موضع ولون وحجم أدناه مأخوذ حرفياً من ملفات <code>*.Designer.cs</code> الخاصة بكم.
الإطارات المنقّطة = أيقونات FontAwesome (لا يمكن رسمها بلا المكتبة). لم أُعدّل أي ملف من ملفاتكم — قراءة فقط.</p>
{''.join(cards)}
</body></html>'''
    open(os.path.join(OUT,'gallery.html'),'w',encoding='utf-8').write(page)
    print('\\n→ tools/design-preview/gallery.html')

if __name__ == '__main__':
    main()
