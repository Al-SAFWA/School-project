using System;
using System.Windows.Forms;
using School.Presentation.Composition;

namespace School.Presentation
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (s, e) => ShowFatal(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowFatal(e.ExceptionObject as Exception);

            try
            {
                ApplicationHost.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + Environment.NewLine +
                                "تحقق من SCHOOLDB_CONNECTION أو appsettings.json.",
                    "SchoolSystem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private static void ShowFatal(Exception ex)
        {
            // لا نُظهر Stack Trace للمستخدم (قد يكشف أسماء الجداول ومسارات الملفات)
            MessageBox.Show("حدث خطأ غير متوقع. راجع سجل النظام.\n" + ex?.GetType().Name,
                "SchoolSystem", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
