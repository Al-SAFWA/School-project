# إعادة المكتبتين بعد انتهاء الاختبارات

> **الحالة الآن:** `ReaLTaiizor` و`FontAwesome.Sharp` **محذوفتان من مشروع النظام الجديد فقط**.
> مشروعك القديم `login1.csproj` **لم يُمسّ** — ما زال يشير إليهما (`packages.config` سليم).

---

## كيف نُعيدهما — بدون كسر أي شيء

**القاعدة:** لا نستبدل الأدوات المحلية دفعة واحدة. نُعيد المكتبتين **بجانبها**،
ثم نُبدّل عنصراً بعنصر — ونفحص بعد كل عنصر.

### 1) أضف المكتبتين إلى المشروع

في `src\School.Presentation\School.Presentation.csproj` أضف داخل `<Project>`:

```xml
<ItemGroup>
  <PackageReference Include="ReaLTaiizor" Version="3.8.2.1" />
  <PackageReference Include="FontAwesome.Sharp" Version="6.6.0" />
</ItemGroup>
```

### 2) القاعدة الذهبية لمنع CS0104 من العودة

`ReaLTaiizor.Controls` تحتوي أصنافاً بأسماء `Panel` و`Label` و`Button`.
**أي ملف يستوردها يجب ألا يستخدم الأسماء المجرّدة.**

اختر واحداً من الحلّين، والتزم به في كل ملف:

**الحل (أ) — استيراد كامل (الذي يستخدمه ملفك الأصلي):**
```csharp
using ReaLTaiizor.Controls;
private System.Windows.Forms.Panel pnlMain;      // الاسم الكامل دائماً
```

**الحل (ب) — استيراد الأصناف المحددة فقط (الأنظف):**
```csharp
using CyberButton    = ReaLTaiizor.Controls.CyberButton;
using CyberTextBox   = ReaLTaiizor.Controls.CyberTextBox;
using CyberGroupBox  = ReaLTaiizor.Controls.CyberGroupBox;
// Panel / Label / Button من System.Windows.Forms تبقى بلا التباس
```

**توصيتي: (ب).** لا التباس أبداً، ويمكن خلط أدوات المكتبة مع أدوات WinForms في نفس الملف.

### 3) جدول التبديل — الأداة المحلية ← أداة المكتبة

| المحلية (الآن) | المكتبة (عند الإعادة) | ملاحظة |
|---|---|---|
| `RoundedTextBox` | `CyberTextBox` | الخصائص: `ColorBackground`, `ColorBackground_Pen`, `RoundingInt` |
| `RoundedButton` | `CyberButton` | النص في `TextButton` لا `Text` |
| `RoundedCard` | `CyberGroupBox` | اللون في `ColorBackground` لا `FillColor` |
| `Label` (المستخدم كأيقونة) | `FontAwesome.Sharp.IconPictureBox` | `IconChar`, `IconSize`, `IconColor` |

**كل الخصائص المطلوبة محفوظة في:** `catalog/screens.json` — انظر مفتاح `Form1` →
`controls.cyberButton1.colors` مثلاً. الأرقام الأصلية موجودة، لا حاجة للتخمين.

### 4) اختبر بعد كل عنصر

```powershell
dotnet build src\School.Presentation\School.Presentation.csproj
```

**إن ظهر CS0104:** صنف في هذا الملف بلا `System.Windows.Forms.` أو بلا استيراد محدّد. أصلحه قبل المتابعة.

---

## ملاحظة معمارية — لماذا تأجيل الإعادة آمن

الأدوات المحلية (`RoundedTextBox` / `RoundedButton` / `RoundedCard`) موجودة في
`src\School.Presentation\Helpers\` — **ثلاث ملفات مستقلة لا يعرفها أي كود آخر**.

الشاشات تستخدمها بالاسم فقط. فاستبدالها لاحقاً = تعديل ملف الشاشة وحده،
بلا لمس طبقات Business أو DataAccess. **العزل مقصود.**

---

## الشاشات القادمة — قرار مطلوب قبلها

عند نقل الشاشات الـ21، كل شاشة أصلية تستخدم 80–130 عنصراً من `ReaLTaiizor`.
خياران:

| الخيار | الأثر | الأنسب لو |
|---|---|---|
| **استخدام المكتبة مباشرة** | الشكل مطابق 100% بأقل جهد | نريد مطابقة بصرية تامة |
| **الاستمرار بالأدوات المحلية** | كود أقل، بلا تبعيات، لكن فرق بصري طفيف | نريد منتجاً خفيفاً للبيع |

**قراري كمهندس:** استخدم المكتبة في الشاشات القادمة **إن** أردت مطابقة تامة للتصميم،
لأن كتابة 100 عنصر يدوياً لكل شاشة ستكون 21 × 100 = 2100 عنصر — عمل ضخم وفيه احتمال خطأ بشري أكبر.

**لكن القرار قرارك.** أبلغني قبل المرحلة 3، وسألتزم.
