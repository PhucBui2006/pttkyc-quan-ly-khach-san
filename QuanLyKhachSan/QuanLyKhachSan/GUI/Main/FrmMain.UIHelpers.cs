using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        public static readonly Color MauNutThem = Color.FromArgb(22, 163, 74);
        public static readonly Color MauNutSua = Color.FromArgb(217, 119, 6);
        public static readonly Color MauNutXoa = Color.FromArgb(220, 38, 38);
        public static readonly Color MauNutTaiLai = Color.FromArgb(100, 116, 139);
        public static readonly Color MauNutChiTiet = Color.FromArgb(71, 85, 105);

        private Guna.UI2.WinForms.Guna2Button CreateGunaButton(string text, Color color, int width)
        {
            Guna.UI2.WinForms.Guna2Button btn = new Guna.UI2.WinForms.Guna2Button();
            btn.Text = text;
            btn.FillColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.BorderRadius = 0;
            btn.Size = new Size(width, 42);
            btn.Margin = new Padding(0, 0, 0, 10);
            btn.Cursor = Cursors.Hand;
            btn.Animated = true;
            btn.HoverState.FillColor = ControlPaint.Light(color, 0.15f);
            return btn;
        }

        private static Image? TaiIconTuResource(string tenFile)
        {
            string duongDan = Path.Combine(AppContext.BaseDirectory, "Resources", "Icons", tenFile);
            if (!File.Exists(duongDan)) return null;
            using var ms = new MemoryStream(File.ReadAllBytes(duongDan));
            return Image.FromStream(ms);
        }

        private static Image? TaoIconThaoTac(string loai, int co = 16)
        {
            return TaiIconTuResource($"{loai.ToLowerInvariant()}.png");
        }

        private Guna.UI2.WinForms.Guna2Button CreateNutThaoTac(string loai, string text, Color color, EventHandler onClick = null, int rightMargin = 8)
        {
            int coIcon = Math.Max(16, (int)Math.Round(16f * DeviceDpi / 96f));
            var btn = new Guna.UI2.WinForms.Guna2Button();
            btn.Text = text;
            btn.FillColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.BorderRadius = 0;
            btn.Height = 38;
            btn.Cursor = Cursors.Hand;
            btn.Animated = true;
            btn.HoverState.FillColor = ControlPaint.Light(color, 0.15f);
            btn.Margin = new Padding(0, 0, rightMargin, 0);

            Image icon = TaoIconThaoTac(loai, coIcon);
            if (icon != null)
            {
                btn.Image = icon;
                btn.ImageSize = new Size(coIcon, coIcon);
                btn.ImageOffset = new Point(-2, 0);
                btn.TextOffset = new Point(2, 0);
            }

            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                int textW = (int)Math.Ceiling(g.MeasureString(text, btn.Font).Width);
                int iconW = icon != null ? (coIcon + 8) : 0;
                btn.Width = Math.Max(92, 16 + iconW + textW + 16);
            }

            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        private Guna.UI2.WinForms.Guna2Button CreateNutVuaChu(string text, Color color)
        {
            Guna.UI2.WinForms.Guna2Button btn = CreateGunaButton(text, color, 120);
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                btn.Width = (int)Math.Ceiling(g.MeasureString(text, btn.Font).Width) + 50;
            }
            return btn;
        }

        private (Guna.UI2.WinForms.Guna2Panel Header, FlowLayoutPanel Actions) TaoHeaderTrang(string tieuDe, int height = 124)
        {
            var pnlHeader = new Guna.UI2.WinForms.Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                FillColor = UITheme.CardBg,
                Padding = new Padding(20, 12, 20, 12),
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1
            };

            pnlHeader.Controls.Add(new Label
            {
                Text = tieuDe,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 44,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            });

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 12)
            };
            pnlHeader.Controls.Add(flow);
            return (pnlHeader, flow);
        }

    }
}

