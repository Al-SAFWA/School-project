# شاشة الدخول — من التصميم الأصلي إلى الكود (بدون تغيير بكسل)

## المبدأ
الكود الجديد **لا يعيد تصميم الشاشة**: يستخدم نفس المكتبات ونفس الإحداثيات ونفس الألوان من `Form1.Designer.cs`.

## جدول المطابقة الحرفي

| العنصر | الملف الأصلي | الكود الجديد | القيمة |
|---|---|---|---|
| النافذة | `this.ClientSize` | `LoginForm.Designer.cs` | `1860 × 871` |
| الخلفية | `panel2.BackColor` | `pnlPanel.BackColor` | `SystemColors.ActiveCaption` = `#99B4D1` |
| الصورة | `pictureBox1` + `Resources\...jpeg` | `PictureBox` + `Resources/login-background.jpeg` (مضمّنة) | `(0,0) 657×871` `Zoom` |
| Welcome Back | `linkLabelEdit3` | `lblWelcome` (`LinkLabelEdit`) | `(1132,102) 301×46` MSS **20 Bold** |
| Username | `linkLabelEdit1` | `lblUsername` | `(1177,247) 150×40` MSS **14** |
| Password | `linkLabelEdit2` | `lblPassword` | `(1177,418) 138×32` MSS **14** |
| حقل 1 | `cyberTextBox1` | `txtUsername` (`CyberTextBox`) | `(1121,304) 369×49` أبيض / Pen `#E0E0E0` / Arial 12 |
| حقل 2 | `cyberTextBox2` | `txtPassword` | `(1121,459) 370×48` + `PasswordChar` |
| أيقونة المستخدم | `iconPictureBox1` `IconChar.User` | `icUser` | `(1121,250) 44×40` `IconColor=MidnightBlue` |
| أيقونة القفل | `iconPictureBox4` `IconChar.Lock` | `icLock` | `(1121,418) 39×35` |
| زر LOGIN | `cyberButton1` | `btnLogin` (`CyberButton`) | `(1153,554) 291×52` `ColorBackground=#191970` `RoundingInt=20` |
| أيقونة الزر | `iconPictureBox2` `IconChar.SignIn` | `icSignIn` | `(1223,567) 38×29` أبيض |
| بطاقة Administrator | `cyberGroupBox1` | `boxAdmin` | `(1049,644) 212×115` `ColorBackground=#AFEEEE` |
| بطاقة Registrar | `cyberGroupBox2` | `boxRegistrar` | `(1380,644) 219×115` `ColorBackground=#C0FFC0` |
| أيقونة Administrator | `iconPictureBox5` `IconChar.UserAlt` | `icAdmin` | `(12,20) 51×54` داخل البطاقة |
| أيقونة Registrar | `?` `IconChar.Users` | `icRegistrar` | `(12,20) 52×54` أخضر |

## المكتبات — قرار مُعدّل بموافقتك
طلبتُ سابقاً تقليل المكتبات، لكن **هذه الشاشة تعتمد عليها**: `CyberButton` و`CyberTextBox` و`CyberGroupBox` و`LinkLabelEdit` و`IconPictureBox` كلها من:
- `ReaLTaiizor 3.8.2.1` (MIT)
- `FontAwesome.Sharp 6.6.0` (MIT)

**القرار:** نُبقيها لأن إزالتها تعني إعادة تصميم شاشتكم — وهذا مرفوض. أضفتُها إلى `School.Presentation.csproj`.

## الفرق الوحيد عن الأصل (مقصود)
| الأمر | الأصل | الجديد | السبب |
|---|---|---|---|
| زر الدخول | تحقق ثابت `"manger"/"000"` | `AuthenticationService` → قاعدة البيانات بـ PBKDF2 | الأمان — لا كلمة مرور في الكود |
| العنوان | ثابت | اسم المدرسة من `SchoolSettings` | نسخة لكل مدرسة |

## ما يحتاج تشغيلاً على Windows للتأكد
1. الخط **Microsoft Sans Serif** — غير موجود على Linux، لذلك لا يمكنني معاينته بدقة هنا.
2. أيقونات FontAwesome ترسمها المكتبة (لا أرسمها يدوياً في الكود).
3. `CyberButton` له تأثيرات إضاءة داخلية عند التحويم.

```powershell
dotnet restore
dotnet build src\School.Presentation\School.Presentation.csproj
dotnet run --project src\School.Presentation
```
