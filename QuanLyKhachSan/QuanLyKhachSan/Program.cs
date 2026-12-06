using System;
using System.Threading;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => XuLyLoi(e.Exception, false);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => XuLyLoi(e.ExceptionObject as Exception, true);

            while (true)
            {
                bool daDangNhap;
                using (FrmLogin loginForm = new FrmLogin())
                {
                    daDangNhap = loginForm.ShowDialog() == DialogResult.OK;
                }
                if (!daDangNhap) break;

                Session.DangXuat = false;
                using (FrmMain mainForm = new FrmMain())
                {
                    Application.Run(mainForm);
                }
                if (!Session.DangXuat) break;
            }
        }

        private static void XuLyLoi(Exception ex, bool fatNhat)
        {
            if (ex == null) return;
            try { AuditLog.Ghi("Lỗi chưa được xử lý", ex.Message); } catch { }

            string thongBao = fatNhat
                ? $"Ứng dụng gặp lỗi nghiêm trọng và sẽ đóng.\n\n{ex.Message}"
                : $"Ứng dụng gặp lỗi khi thao tác với cơ sở dữ liệu / giao diện.\n\n{ex.Message}\n\n" +
                  "Vui lòng thử lại; nếu lỗi còn diễn ra hãy ghi lại nội dung này và báo cho quản lý.";
            MessageBox.Show(thongBao, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
