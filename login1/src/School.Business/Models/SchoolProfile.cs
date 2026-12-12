using System;

namespace School.Business.Models
{
    /// <summary>
    /// هوية المدرسة — هي الفرق الوحيد بين نسخة مدرسة وأخرى.
    /// تُقرأ من جدول SchoolSettings، بلا أي تعديل في الكود عند بيع نسخة جديدة.
    /// </summary>
    public sealed class SchoolProfile
    {
        public string NameAr { get; set; }
        public string NameFr { get; set; }
        public string AddressAr { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string LogoPath { get; set; }
        public string DefaultLanguage { get; set; } = "ar";
        public string Currency { get; set; } = "MRU";
        public string CurrencySymbol { get; set; } = "أوقية";
        public int AcademicYearId { get; set; } = 1;

        /// <summary>اسم المدرسة حسب لغة الواجهة الحالية (يُفضّل الفرنسي إن وُجد).</summary>
        public string NameFor(string language)
        {
            if (string.Equals(language, "fr", StringComparison.OrdinalIgnoreCase))
                return string.IsNullOrWhiteSpace(NameFr) ? NameAr : NameFr;
            return string.IsNullOrWhiteSpace(NameAr) ? NameFr : NameAr;
        }
    }

    /// <summary>معلومات الترخيص والنسخة — تظهر في شاشة «حول» وتُستخدم للدعم.</summary>
    public sealed class DeploymentInfo
    {
        public string CustomerName { get; set; }
        public string Edition { get; set; }
        public DateTime InstalledAtUtc { get; set; }
        public string LicenseKeyMasked { get; set; }   // لا نعرض المفتاح كاملاً في الواجهة
        public string Version { get; set; }
    }
}
