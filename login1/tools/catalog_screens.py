#!/usr/bin/env python3
"""فهرس الشاشات: يقرأ كل *.Designer.cs في login1 ويستخرج العناصر والألوان والنصوص
ويُنتج  docs/08_Screens_Catalog.md  +  catalog/screens.json
لا يعدّل أي ملف من ملفات المستخدم — قراءة فقط.
"""
import json
import re
from collections import Counter, OrderedDict
from pathlib import Path

ROOT = Path("/home/user/up/School-project/login1")
OUT_JSON = Path("/home/user/SchoolSystem/catalog/screens.json")
OUT_MD = Path("/home/user/SchoolSystem/docs/08_Screens_Catalog.md")

# ---- استخراج ----
DECL = re.compile(r"private\s+([\w\.]+)\s+(\w+)\s*;")
NEW = re.compile(r"this\.(\w+)\s*=\s*new\s+([\w\.]+)\s*\(")
TEXT = re.compile(r"this\.(\w+)\.Text\s*=\s*\"([^\"]*)\"")
COLOR = re.compile(r"this\.(\w+)\.(\w*(?:Color|Background|ForeColor)\w*)\s*=\s*Color\.FromArgb\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)")
# النمط الذي يولّده مصمّم WinForms القديم: Color.FromArgb(((int)(((byte)(25)))), ...)
COLOR_BYTE = re.compile(
    r"this\.(\w+)\.(\w*(?:Color|Background|ForeColor)\w*)\s*=\s*System\.Drawing\.Color\.FromArgb\("
    r"\s*\(\(int\)\(\(\(byte\)\((\d+)\)\)\)\)\s*,\s*\(\(int\)\(\(\(byte\)\((\d+)\)\)\)\)\s*,"
    r"\s*\(\(int\)\(\(\(byte\)\((\d+)\)\)\)\)"
)
# Color.Transparent / Color.Empty
COLOR_EMPTY = re.compile(r"this\.(\w+)\.(\w*(?:Color|Background|ForeColor)\w*)\s*=\s*System\.Drawing\.Color\.(Transparent|Empty)")
COLOR_NAMED = re.compile(r"this\.(\w+)\.(\w*(?:Color|Background|ForeColor)\w*)\s*=\s*(?:System\.Drawing\.)?Color\.(\w+)")
SIZE = re.compile(r"this\.(\w+)\.Size\s*=\s*new\s+System\.Drawing\.Size\(\s*(\d+)\s*,\s*(\d+)\s*\)")
LOC = re.compile(r"this\.(\w+)\.Location\s*=\s*new\s+System\.Drawing\.Point\(\s*(-?\d+)\s*,\s*(-?\d+)\s*\)")
FONT = re.compile(r"this\.(\w+)\.Font\s*=\s*new\s+System\.Drawing\.Font\(\s*\"([^\"]+)\"\s*,\s*([\d\.]+)")
SQL_WORDS = re.compile(r"\b(SELECT|INSERT|UPDATE|DELETE|SqlCommand|SqlDataAdapter|SqlConnection)\b", re.I)


def hexc(r, g, b):
    return "#{:02X}{:02X}{:02X}".format(int(r), int(g), int(b))


def parse_designer(path: Path):
    src = path.read_text(encoding="utf-8", errors="replace")
    types = dict((v, t) for t, v in DECL.findall(src))
    for name, typ in NEW.findall(src):
        types.setdefault(name, typ)
    props = OrderedDict()
    for name, typ in types.items():
        props[name] = {"type": typ.split(".")[-1], "full": typ}
    for name, txt in TEXT.findall(src):
        if name in props and txt.strip():
            props[name]["text"] = txt
    for name, prop, r, g, b in COLOR.findall(src):
        if name in props:
            props[name].setdefault("colors", {})[prop] = hexc(r, g, b)
    for name, prop, named in COLOR_NAMED.findall(src):
        if name in props:
            props[name].setdefault("colors", {}).setdefault(prop, "Color." + named)
    for name, prop, r, g, b in COLOR_BYTE.findall(src):
        if name in props:
            props[name].setdefault("colors", {})[prop] = hexc(r, g, b)
    for name, prop, named in COLOR_EMPTY.findall(src):
        if name in props:
            props[name].setdefault("colors", {}).setdefault(prop, "Color." + named)
    for name, w, h in SIZE.findall(src):
        if name in props:
            props[name]["size"] = [int(w), int(h)]
    for name, x, y in LOC.findall(src):
        if name in props:
            props[name]["loc"] = [int(x), int(y)]
    for name, fam, sz in FONT.findall(src):
        if name in props:
            props[name]["font"] = (fam, float(sz))
    return props


def main():
    catalog = {}
    for d in sorted(ROOT.glob("*.Designer.cs")):
        name = d.name.replace(".Designer.cs", "")
        props = parse_designer(d)
        code = ROOT / (name + ".cs")
        code_lines = 0
        sql_hits = 0
        if code.exists():
            cs = code.read_text(encoding="utf-8", errors="replace")
            code_lines = len(cs.splitlines())
            sql_hits = len(SQL_WORDS.findall(cs))
        colors = Counter()
        for p in props.values():
            for v in p.get("colors", {}).values():
                if v.startswith("#"):
                    colors[v] += 1
        catalog[name] = {
            "designer_file": str(d.relative_to(ROOT)),
            "designer_lines": len(d.read_text(encoding="utf-8", errors="replace").splitlines()),
            "code_lines": code_lines,
            "sql_references": sql_hits,
            "control_count": len(props),
            "controls": props,
            "top_colors": colors.most_common(6),
        }

    OUT_JSON.parent.mkdir(parents=True, exist_ok=True)
    OUT_JSON.write_text(json.dumps(catalog, ensure_ascii=False, indent=1), encoding="utf-8")

    # ---- Markdown ----
    lines = [
        "# فهرس الشاشات — 23 شاشة",
        "",
        "> مولَّد آلياً من ملفاتك الأصلية في `login1/` — قراءة فقط، لم يُعدَّل أي ملف.",
        "> الملف المقروء آلياً: `catalog/screens.json`",
        "",
        "## نظرة عامة",
        "",
        "| # | الشاشة | عناصر | سطور Designer | سطور الكود | مراجع SQL |",
        "|---|---|---|---|---|---|",
    ]
    for i, (name, d) in enumerate(catalog.items(), 1):
        lines.append(
            f"| {i} | **{name}** | {d['control_count']} | {d['designer_lines']} | "
            f"{d['code_lines']} | {d['sql_references']} |"
        )

    lines += ["", "## تفصيل كل شاشة", ""]
    for name, d in catalog.items():
        lines += [f"### {name}", ""]
        lines.append(
            f"- الملف: `{d['designer_file']}` — {d['control_count']} عنصراً، "
            f"{d['designer_lines']} سطر تصميم، {d['code_lines']} سطر كود"
        )
        if d["top_colors"]:
            cols = " · ".join(f"`{c}` ×{n}" for c, n in d["top_colors"])
            lines.append(f"- أكثر الألوان: {cols}")
        rows = [
            (p["type"], n, p.get("text", ""), p.get("size"), p.get("loc"))
            for n, p in d["controls"].items()
            if p.get("text") or p.get("size")
        ]
        if rows:
            lines += ["", "| العنصر | النوع | النص | الحجم | الموضع |", "|---|---|---|---|---|"]
            for typ, n, txt, size, loc in rows[:40]:
                s = f"{size[0]}×{size[1]}" if size else ""
                l = f"{loc[0]},{loc[1]}" if loc else ""
                t = (txt[:28] + "…") if len(txt) > 28 else txt
                lines.append(f"| `{n}` | {typ} | {t} | {s} | {l} |")
            if len(rows) > 40:
                lines.append(f"| … | *و {len(rows)-40} عنصراً آخر* | | | |")
        lines.append("")

    lines += [
        "---",
        "",
        "## كيف نستخدم هذا الفهرس لاحقاً",
        "",
        "عند نقل أي شاشة إلى الطبقات الجديدة:",
        "",
        "1. افتح ملف `Designer.cs` الأصلي — هو **المرجع البصري** (لا يُعدَّل).",
        "2. راجع صف الشاشة في هذا الفهرس: عدد العناصر والألوان المستخدمة.",
        "3. انسخ `Designer.cs` كما هو إلى `src/School.Presentation/Views/<الشاشة>/`.",
        "4. انقل كود SQL من ملف `.cs` إلى مستودع/خدمة مناسبة.",
        "5. اربط الشاشة بالخدمة عبر Controller.",
        "",
        "الألوان محفوظة بالنمطين: `#RRGGBB` للمعرَّفة رقمياً، و`Color.<الاسم>` "
        "(مثل `Color.PaleTurquoise`) للمعرَّفة بالأسماء — كلاهما مطلوب للحفاظ على التصميم.",
        "",
        "> لتحديث الفهرس بعد أي تغيير في التصميم: `python3 tools/catalog_screens.py`",
    ]

    OUT_MD.write_text("\n".join(lines), encoding="utf-8")
    total = sum(d["control_count"] for d in catalog.values())
    print(f"شاشات: {len(catalog)} | عناصر: {total}")
    print(f"JSON: {OUT_JSON}  ({OUT_JSON.stat().st_size//1024} KB)")
    print(f"MD  : {OUT_MD}  ({OUT_MD.stat().st_size//1024} KB)")


if __name__ == "__main__":
    main()
