using System;
using System.Windows.Forms;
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
    }
}
