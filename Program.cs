using System;
using System.Windows.Forms;
using VisionViewers.Enum;
using VisionViewers.SqlLite;
using VisionViewers.Services;

namespace VisionViewers
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ReportUnhandled(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                if (e.ExceptionObject is Exception ex) VisionRuntime.Log(ex);
            };

            try
            {
                SqlLiteConnect.Initialize();
                VisionRuntime.Initialize(AppSettingsService.Read().SolutionPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể khởi tạo SQLite database:\r\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            bool restart;
            try
            {
                using (var main = new frmMain())
                {
                    Application.Run(main);
                    restart = main.RestartRequested;
                }
            }
            finally { VisionRuntime.Shutdown(); }
            if (restart) Application.Restart();
        }

        // UI-thread exceptions, including ones escaping async void handlers, land here.
        private static void ReportUnhandled(Exception ex)
        {
            VisionRuntime.Log(ex);
            var language = LanguageType.English;
            try { language = AppSettingsService.Read().Language; }
            catch (Exception readError) { VisionRuntime.Log(readError); }
            var message = language == LanguageType.Vietnamese
                ? "Đã xảy ra lỗi không mong muốn. Chi tiết đã được ghi vào log."
                : language == LanguageType.Korean
                    ? "예기치 않은 오류가 발생했습니다. 자세한 내용은 로그에 기록되었습니다."
                    : "An unexpected error occurred. Details were written to the log.";
            MessageBox.Show(message + "\r\n\r\n" + ex.Message, "VisionViewers", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
