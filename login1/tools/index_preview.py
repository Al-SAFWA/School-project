#!/usr/bin/env python3
"""صفحة فهرس بسيطة تعرض صور النماذج (PNG) — تعمل بلا مشاكل في المعاينة."""
import os
OUT = os.path.join(os.path.dirname(__file__), 'design-preview')
files = sorted(f for f in os.listdir(OUT) if f.endswith('.png'))
names = {'Dashboard':'لوحة التحكم','Form1':'تسجيل الدخول','School':'الشاشة الرئيسية',
         'Classes':'الفصول','Subjects':'المواد','Grades':'الدرجات','Attendance':'الحضور والغياب',
         'Employee':'الموظفون','Fees':'الرسوم','Reports':'التقارير','Users':'المستخدمون',
         'Users_Roles':'الأدوار والصلاحيات','Settings':'الإعدادات',
         'General_Settings':'الإعدادات العامة','Academic_Settings':'الإعدادات الأكاديمية',
         'Security_Settings':'إعدادات الأمان','Appearance_Settings':'إعدادات المظهر',
         'Backup_Restore_Settings':'النسخ والاستعادة'}
cards=[]
for f in files:
    key=f[:-4]
    ar=names.get(key,key)
    cards.append(f'''<section>
  <h2>{ar} <span>{key}</span></h2>
  <img src="{f}" alt="{key}">
</section>''')
page=f'''<!DOCTYPE html><html lang="ar" dir="rtl"><head><meta charset="utf-8">
<title>واجهاتكم — {len(files)} نموذجاً</title>
<style>
 body{{margin:0;background:#eceff1;font-family:"Segoe UI",Tahoma,sans-serif;padding:24px;color:#253444}}
 h1{{font-size:20px;margin:0 0 6px}}
 p.lead{{color:#52606d;font-size:13px;margin:0 0 22px;line-height:1.8;max-width:900px}}
 section{{margin-bottom:30px}}
 h2{{font-size:15px;margin:0 0 8px}}
 h2 span{{font-weight:400;color:#78909c;font-size:11.5px;margin-inline-start:8px;font-family:monospace}}
 img{{width:100%;max-width:1100px;border:1px solid #cfd8dc;border-radius:8px;display:block}} 
</style></head><body>
<h1>واجهاتكم — مستخرجة من ملفات التصميم</h1>
<p class="lead">كل موضع ولون وحجم مأخوذ من ملفات <code>*.Designer.cs</code> عندكم (قراءة فقط).
المربعات البيضاء = أيقونات FontAwesome التي لا تُرسم بلا المكتبة. الصور بجودة أعلى من المعاينة الحقيقية لأن الظلال والأيقونات النهائية من ReaLTaiizor لا يمكن محاكاتها كاملة.</p>
{''.join(cards)}
</body></html>'''
open(os.path.join(OUT,'index.html'),'w',encoding='utf-8').write(page)
print('→ index.html مع', len(files), 'صورة')
