using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        // Tông xanh dương chuẩn mẫu TCSOFT HOTEL với độ tương phản & phân tách rõ ràng
        private static readonly Color SidebarBg = Color.FromArgb(11, 93, 167);
        private static readonly Color SidebarDark = Color.FromArgb(8, 72, 132);
        private static readonly Color SidebarDivider = Color.FromArgb(56, 139, 214);
        private static readonly Color SidebarChildBg = Color.FromArgb(248, 250, 252);
        private static readonly Color SidebarChildHover = Color.FromArgb(235, 244, 255);
        private static readonly Color SidebarChildDivider = Color.FromArgb(203, 213, 225);
        private static readonly Color SidebarActiveBg = Color.FromArgb(245, 158, 11);
        private static readonly Color SidebarActiveBorder = Color.FromArgb(217, 119, 6);

        private Panel pnlSidebarScroll = null!;
        private readonly List<SidebarGroup> sidebarGroups = new List<SidebarGroup>();
        private SidebarNavButton? navDangChon;

        private sealed class SidebarGroup
        {
            public SidebarGroupHeader Header { get; }
            public List<SidebarNavButton> Items { get; } = new List<SidebarNavButton>();
            public bool Expanded { get; set; }

            public SidebarGroup(SidebarGroupHeader header, bool expanded = false)
            {
                Header = header;
                Expanded = expanded;
                Header.Expanded = expanded;
            }
        }

        private sealed class SidebarGroupHeader : Control
        {
            private bool hovered;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            internal bool Expanded { get; set; }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            internal NavIcon IconType { get; }

            public SidebarGroupHeader(string text, NavIcon icon)
            {
                Text = text;
                IconType = icon;
                Height = 56;
                Cursor = Cursors.Hand;
                Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.StandardClick, true);
            }

            protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color bg = Expanded
                    ? (hovered ? Color.FromArgb(241, 245, 249) : Color.White)
                    : (hovered ? SidebarDark : SidebarBg);
                Color fg = Expanded ? Color.FromArgb(15, 23, 42) : Color.White;
                Color iconColor = Expanded ? SidebarBg : Color.White;
                Color border = Expanded ? Color.FromArgb(190, 204, 220) : SidebarDivider;

                using (var br = new SolidBrush(bg))
                    g.FillRectangle(br, ClientRectangle);

                using (var pen = new Pen(border, 1))
                    g.DrawLine(pen, 0, Height - 1, Width, Height - 1);

                if (Expanded)
                {
                    using var accent = new SolidBrush(SidebarBg);
                    g.FillRectangle(accent, 0, 0, 4, Height);
                }

                int iconSz = 26;
                int iconX = 18;
                int iconY = (Height - iconSz) / 2;
                DrawSidebarIcon(g, IconType, new Rectangle(iconX, iconY, iconSz, iconSz), iconColor, bg);

                int textLeft = iconX + iconSz + 14;
                Rectangle textRect = new Rectangle(textLeft, 0, Math.Max(10, Width - textLeft - 34), Height);
                TextRenderer.DrawText(g, Text, Font, textRect, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                // Mũi tên đóng/mở bên phải
                int cx = Width - 20;
                int cy = Height / 2;
                using var chevPen = new Pen(fg, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                Point[] pts = Expanded
                    ? new[] { new Point(cx - 5, cy + 2), new Point(cx, cy - 3), new Point(cx + 5, cy + 2) }
                    : new[] { new Point(cx - 5, cy - 2), new Point(cx, cy + 3), new Point(cx + 5, cy - 2) };
                g.DrawLines(chevPen, pts);
            }
        }

        private sealed class SidebarNavButton : Control
        {
            private bool hovered;
            private bool active;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            internal bool Allowed { get; set; } = true;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            internal NavIcon IconType { get; }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            internal bool Active
            {
                get => active;
                set { if (active != value) { active = value; Invalidate(); } }
            }

            public SidebarNavButton(string text, NavIcon icon)
            {
                Text = text;
                Tag = icon;
                IconType = icon;
                Height = 48;
                Cursor = Cursors.Hand;
                Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.StandardClick, true);
            }

            protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color bg = active
                    ? SidebarActiveBg
                    : (hovered ? SidebarChildHover : SidebarChildBg);
                Color fg = active ? Color.White : Color.FromArgb(15, 23, 42);
                Color iconColor = active ? Color.White : SidebarBg;
                Color border = active ? SidebarActiveBorder : SidebarChildDivider;

                using (var br = new SolidBrush(bg))
                    g.FillRectangle(br, ClientRectangle);

                // Thanh chỉ báo bên trái để phân biệt cấp con thụt vào
                using (var bar = new SolidBrush(active ? SidebarDark : SidebarChildDivider))
                    g.FillRectangle(bar, 0, 0, active ? 4 : 3, Height);

                using (var pen = new Pen(border, 1))
                    g.DrawLine(pen, 0, Height - 1, Width, Height - 1);

                int iconSz = 22;
                int iconX = 36;
                int iconY = (Height - iconSz) / 2;
                DrawSidebarIcon(g, IconType, new Rectangle(iconX, iconY, iconSz, iconSz), iconColor, bg);

                int textLeft = iconX + iconSz + 12;
                Rectangle textRect = new Rectangle(textLeft, 0, Math.Max(10, Width - textLeft - 14), Height);
                TextRenderer.DrawText(g, Text, Font, textRect, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        private void InitializeSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 308,
                BackColor = SidebarBg
            };
            this.Controls.Add(pnlSidebar);

            Panel pnlSidebarBorder = new Panel
            {
                Dock = DockStyle.Right,
                Width = 2,
                BackColor = SidebarDark
            };
            pnlSidebar.Controls.Add(pnlSidebarBorder);

            // Dải phân cách rõ ràng giữa Header ("Quản lý khách sạn") và danh sách tab Sidebar
            Panel pnlHeaderSep = new Panel
            {
                Dock = DockStyle.Top,
                Height = 8,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            pnlHeaderSep.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 2, BackColor = SidebarDark });
            pnlHeaderSep.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(190, 204, 220) });
            pnlSidebar.Controls.Add(pnlHeaderSep);

            Label lblVersion = new Label
            {
                Text = "v2.5  •  GRAND LUXURY",
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(203, 213, 225),
                BackColor = SidebarDark
            };
            pnlSidebar.Controls.Add(lblVersion);

            pnlSidebarScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = SidebarBg
            };
            pnlSidebarScroll.Resize += (s, e) => LayoutSidebar();
            pnlSidebar.Controls.Add(pnlSidebarScroll);
            pnlSidebarScroll.BringToFront();

            btnNavDashboard = CreateNavButton("Tổng quan", NavIcon.TongQuan, () => LoadDashboardView());
            btnNavRoomMap = CreateNavButton("Sơ đồ phòng", NavIcon.SoDoPhong, () => LoadRoomMapView());
            btnNavBooking = CreateNavButton("Đặt phòng", NavIcon.DatPhong, () => LoadBookingManagementView());
            btnNavRooms = CreateNavButton("Phòng", NavIcon.Phong, () => LoadRoomManagementView());
            btnNavRoomTypes = CreateNavButton("Loại phòng", NavIcon.LoaiPhong, () => LoadRoomTypeManagementView());
            btnNavCustomers = CreateNavButton("Khách hàng", NavIcon.KhachHang, () => LoadCustomerManagementView());
            btnNavServices = CreateNavButton("Dịch vụ", NavIcon.DichVu, () => LoadServiceManagementView());
            btnNavServiceUsage = CreateNavButton("Sử dụng dịch vụ", NavIcon.SuDungDichVu, () => LoadServiceUsageView());
            btnNavPromotions = CreateNavButton("Khuyến mãi", NavIcon.KhuyenMai, () => LoadPromotionManagementView());
            btnNavPayment = CreateNavButton("Thanh toán", NavIcon.ThanhToan, () => LoadPaymentManagementView());
            btnNavCongNo = CreateNavButton("Công nợ", NavIcon.CongNo, () => LoadCongNoView());
            btnNavStatistics = CreateNavButton("Thống kê", NavIcon.ThongKe, () => LoadStatisticsManagementView());
            btnNavEmployees = CreateNavButton("Nhân viên", NavIcon.NhanVien, () => LoadEmployeeManagementView());
            btnNavAudit = CreateNavButton("Nhật ký", NavIcon.NhatKy, () => LoadAuditManagementView());
            btnNavInvoices = CreateNavButton("Tra cứu hóa đơn", NavIcon.TraCuuHoaDon, () => LoadInvoiceLookupView());
            btnNavSettings = CreateNavButton("Cài đặt", NavIcon.CaiDat, () => LoadSettingsView());

            navButtons = new[]
            {
                btnNavDashboard, btnNavRoomMap, btnNavBooking, btnNavRooms, btnNavRoomTypes,
                btnNavCustomers, btnNavServices, btnNavServiceUsage, btnNavPromotions,
                btnNavPayment, btnNavCongNo, btnNavStatistics, btnNavEmployees, btnNavAudit, btnNavInvoices, btnNavSettings
            };

            sidebarGroups.Clear();
            AddSidebarGroup("Quản lý phòng", NavIcon.Phong, expanded: true,
                btnNavDashboard, btnNavRoomMap, btnNavBooking, btnNavRooms, btnNavRoomTypes);
            AddSidebarGroup("Khách & Dịch vụ", NavIcon.KhachHang, expanded: false,
                btnNavCustomers, btnNavServices, btnNavServiceUsage);
            AddSidebarGroup("Quản lý thu chi", NavIcon.ThanhToan, expanded: false,
                btnNavPayment, btnNavCongNo, btnNavPromotions, btnNavInvoices);
            AddSidebarGroup("Thống kê & Nhật ký", NavIcon.ThongKe, expanded: false,
                btnNavStatistics, btnNavAudit);
            AddSidebarGroup("Hệ thống", NavIcon.CaiDat, expanded: false,
                btnNavEmployees, btnNavSettings);

            if (pnlHeaderBrand != null) pnlHeaderBrand.Width = pnlSidebar.Width;
            LayoutSidebar();
        }

        private SidebarNavButton CreateNavButton(string text, NavIcon icon, Action onClick)
        {
            var btn = new SidebarNavButton(text, icon);
            btn.Click += (s, e) => ChuyenTrang(onClick);
            return btn;
        }

        private void AddSidebarGroup(string title, NavIcon icon, bool expanded, params SidebarNavButton[] items)
        {
            var header = new SidebarGroupHeader(title, icon);
            var group = new SidebarGroup(header, expanded);
            group.Items.AddRange(items);

            header.Click += (s, e) =>
            {
                bool next = !group.Expanded;
                foreach (var g in sidebarGroups)
                {
                    g.Expanded = g == group && next;
                    g.Header.Expanded = g.Expanded;
                    g.Header.Invalidate();
                }
                LayoutSidebar();
            };

            pnlSidebarScroll.Controls.Add(header);
            foreach (var item in items)
                pnlSidebarScroll.Controls.Add(item);

            sidebarGroups.Add(group);
        }

        private void LayoutSidebar()
        {
            if (pnlSidebarScroll == null || pnlSidebar == null) return;

            int w = Math.Max(180, pnlSidebarScroll.ClientSize.Width);
            int y = 0;

            pnlSidebarScroll.SuspendLayout();
            foreach (var group in sidebarGroups)
            {
                bool anyAllowed = false;
                foreach (var item in group.Items)
                {
                    if (item.Allowed) { anyAllowed = true; break; }
                }

                group.Header.Visible = anyAllowed;
                if (!anyAllowed)
                {
                    foreach (var item in group.Items) item.Visible = false;
                    continue;
                }

                group.Header.SetBounds(0, y, w, group.Header.Height);
                y += group.Header.Height;

                foreach (var item in group.Items)
                {
                    bool show = group.Expanded && item.Allowed;
                    item.Visible = show;
                    if (show)
                    {
                        item.SetBounds(0, y, w, item.Height);
                        y += item.Height;
                    }
                }
            }
            pnlSidebarScroll.ResumeLayout(true);
        }

        private void ApDungPhanQuyen()
        {
            DatTrangThaiNav(btnNavDashboard, QuyenHan.Dashboard);
            DatTrangThaiNav(btnNavRoomMap, QuyenHan.RoomMap);
            DatTrangThaiNav(btnNavBooking, QuyenHan.Booking);
            DatTrangThaiNav(btnNavRooms, QuyenHan.Rooms);
            DatTrangThaiNav(btnNavRoomTypes, QuyenHan.RoomTypes);
            DatTrangThaiNav(btnNavCustomers, QuyenHan.Customers);
            DatTrangThaiNav(btnNavServices, QuyenHan.Services);
            DatTrangThaiNav(btnNavServiceUsage, QuyenHan.ServiceUsage);
            DatTrangThaiNav(btnNavPromotions, QuyenHan.Promotions);
            DatTrangThaiNav(btnNavPayment, QuyenHan.Payment);
            DatTrangThaiNav(btnNavCongNo, QuyenHan.Invoices);
            DatTrangThaiNav(btnNavStatistics, QuyenHan.Statistics);
            DatTrangThaiNav(btnNavEmployees, QuyenHan.Employees);
            DatTrangThaiNav(btnNavAudit, QuyenHan.Audit);
            DatTrangThaiNav(btnNavInvoices, QuyenHan.Invoices);
            DatTrangThaiNav(btnNavSettings, QuyenHan.Settings);

            LayoutSidebar();
        }

        private static void DatTrangThaiNav(SidebarNavButton btn, string chucNang)
        {
            if (btn == null) return;
            btn.Allowed = QuyenHan.ChoPhep(Session.TenChucVu, chucNang);
        }

        private void SetActiveNav(SidebarNavButton activeBtn)
        {
            if (navButtons == null) return;
            navDangChon = activeBtn;

            foreach (var b in navButtons)
            {
                if (b != null) b.Active = (b == activeBtn);
            }

            foreach (var g in sidebarGroups)
            {
                bool contains = g.Items.Contains(activeBtn);
                g.Expanded = contains;
                g.Header.Expanded = contains;
                g.Header.Invalidate();
            }

            LayoutSidebar();
        }
    }
}
