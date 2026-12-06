using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace QuanLyKhachSan
{
    public static class UITheme
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void ApplyTitleBar(Form form)
        {
            if (form == null) return;
            void apply()
            {
                if (!form.IsHandleCreated) return;
                int captionColor = (Forest.B << 16) | (Forest.G << 8) | Forest.R;
                int textColor = 0x00FFFFFF;
                DwmSetWindowAttribute(form.Handle, 35, ref captionColor, sizeof(int));
                DwmSetWindowAttribute(form.Handle, 36, ref textColor, sizeof(int));
            }
            if (form.IsHandleCreated) apply();
            else form.HandleCreated += (s, e) => apply();
        }

        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
        public static readonly Color PrimaryLight = Color.FromArgb(219, 234, 254);
        public static readonly Color PrimarySoft = Color.FromArgb(239, 246, 255);
        public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);

        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentDark = PrimaryDark;
        public static readonly Color AccentLight = Color.FromArgb(219, 234, 254);

        public static readonly Color Secondary = Color.FromArgb(75, 85, 99);
        public static readonly Color AppBg = Color.FromArgb(226, 230, 236);
        public static readonly Color CardBg = Color.FromArgb(255, 255, 255);
        public static readonly Color CardBorder = Color.FromArgb(165, 178, 195);

        public static readonly Color Forest = Color.FromArgb(30, 58, 138);
        public static readonly Color ForestLight = Color.FromArgb(30, 64, 175);
        public static readonly Color ForestDark = Color.FromArgb(23, 37, 84);
        public static readonly Color SidebarBg = Color.FromArgb(29, 78, 216);
        public static readonly Color SidebarHover = Color.FromArgb(37, 99, 235);
        public static readonly Color SidebarActive = Color.FromArgb(29, 78, 216);
        public static readonly Color SidebarText = Color.White;
        public static readonly Color SidebarActiveText = Color.White;
        public static readonly Color SidebarMeta = Color.FromArgb(209, 213, 219);

        public static readonly Color NavBackground = Color.White;
        public static readonly Color NavHover = Color.FromArgb(239, 246, 255);
        public static readonly Color NavActive = Color.FromArgb(219, 234, 254);
        public static readonly Color NavText = Color.FromArgb(15, 23, 42);
        public static readonly Color NavActiveText = Color.FromArgb(29, 78, 216);
        public static readonly Color NavMeta = Color.FromArgb(107, 114, 128);
        public static readonly Color NavBorder = Color.FromArgb(195, 205, 218);

        public static readonly Color HeaderBg = Forest;
        public static readonly Color HeaderBorder = Color.FromArgb(43, 115, 80);
        public static readonly Color HeaderText = Color.White;
        public static readonly Color HeaderSubText = Color.FromArgb(229, 231, 235);

        public static readonly Color StatusAvailable = Color.FromArgb(22, 163, 74);
        public static readonly Color StatusOccupied = Color.FromArgb(37, 99, 235);
        public static readonly Color StatusReserved = Color.FromArgb(217, 119, 6);
        public static readonly Color StatusCleaning = Color.FromArgb(100, 116, 139);
        public static readonly Color StatusMaintenance = Color.FromArgb(220, 38, 38);

        public static readonly Color TextMain = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);
        public static readonly Color TextLight = Color.FromArgb(243, 244, 246);

        public static readonly Color GridHeaderBg = Color.FromArgb(226, 232, 240);
        public static readonly Color GridHeaderText = Color.FromArgb(15, 23, 42);
        public static readonly Color GridAltRow = Color.FromArgb(250, 252, 250);
        public static readonly Color GridSelectionBg = Color.FromArgb(254, 249, 195);
        public static readonly Color GridLine = Color.FromArgb(190, 201, 215);

        public static readonly Color Info = Color.FromArgb(37, 99, 235);
        public static readonly Color Teal = Color.FromArgb(13, 148, 136);
        public static readonly Color Amber = Color.FromArgb(217, 119, 6);
        public static readonly Color Slate = Color.FromArgb(100, 116, 139);

        public static readonly Color BgLight = AppBg;
        public static readonly Color BorderCard = CardBorder;
        public static readonly Color BorderInput = Color.FromArgb(209, 213, 219);
        public static readonly Color TextSecondary = TextMuted;
        public static readonly Color DeepNavy = TextMain;
        public static readonly Color Navy = Forest;
        public static readonly Color Emerald = StatusAvailable;
        public static readonly Color Danger = StatusMaintenance;
        public static readonly Color Warning = StatusReserved;
        public static readonly Color Gold = Accent;

        public static readonly Font FontHeading = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font FontSubheading = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font FontRegular = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        public static readonly Font FontSmall = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBoldSmall = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static void BatDoubleBuffered(Control c)
        {
            if (c == null) return;
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .SetValue(c, true, null);
        }

        public static void ApplyModernGrid(DataGridView dgv)
        {
            if (dgv == null) return;
            BatDoubleBuffered(dgv);

            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = GridLine;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowTemplate.Height = 46;
            dgv.Font = FontRegular;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = 46;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = GridHeaderText;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = GridHeaderText;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 6, 0, 6);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgv.DefaultCellStyle.BackColor = CardBg;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
            dgv.DefaultCellStyle.SelectionBackColor = GridSelectionBg;
            dgv.DefaultCellStyle.SelectionForeColor = TextMain;
            dgv.DefaultCellStyle.Padding = new Padding(12, 4, 12, 4);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = GridSelectionBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextMain;
            dgv.AlternatingRowsDefaultCellStyle.Padding = new Padding(12, 4, 12, 4);

            dgv.CellPainting += (s, e) => VeLuoiVaBadgeTrangThai(dgv, e);
        }

        public static void ApplyModernGunaGrid(Guna2DataGridView dgv)
        {
            if (dgv == null) return;

            ApplyModernGrid(dgv);
            dgv.ThemeStyle.GridColor = GridLine;
            dgv.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.ThemeStyle.HeaderStyle.BackColor = GridHeaderBg;
            dgv.ThemeStyle.HeaderStyle.ForeColor = GridHeaderText;
            dgv.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgv.ThemeStyle.HeaderStyle.Height = 46;

            dgv.ThemeStyle.RowsStyle.BackColor = CardBg;
            dgv.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(55, 65, 81);
            dgv.ThemeStyle.RowsStyle.Font = FontRegular;
            dgv.ThemeStyle.RowsStyle.Height = 46;
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = GridSelectionBg;
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = TextMain;

            dgv.ThemeStyle.AlternatingRowsStyle.BackColor = GridAltRow;
            dgv.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.FromArgb(55, 65, 81);
            dgv.ThemeStyle.AlternatingRowsStyle.Font = FontRegular;
            dgv.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = GridSelectionBg;
            dgv.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = TextMain;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        }

        public static void AutoFitColumnWidths(DataGridView dgv, int padding = 34, int maxWidth = 900)
        {
            if (dgv == null) return;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;

                Font headerFont = col.HeaderCell.InheritedStyle.Font
                                  ?? dgv.ColumnHeadersDefaultCellStyle.Font
                                  ?? dgv.Font;
                int width = TextRenderer.MeasureText(col.HeaderText, headerFont).Width;

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    DataGridViewCell cell = row.Cells[col.Index];
                    string text = cell.FormattedValue?.ToString() ?? "";
                    if (text.Length == 0) continue;
                    Font cellFont = cell.InheritedStyle.Font ?? dgv.Font;
                    width = Math.Max(width, TextRenderer.MeasureText(text, cellFont).Width);
                }

                col.Width = Math.Min(width + padding, maxWidth);
            }
            dgv.Invalidate();
        }

        public static Color GetReadableTextColor(Color background)
        {
            double luminance = (0.299 * background.R + 0.587 * background.G + 0.114 * background.B) / 255.0;
            return luminance > 0.62 ? TextMain : Color.White;
        }

        public static Guna2Button CreateButton(string text, Color bg, int width = 120, int height = 42)
        {
            var btn = new Guna2Button();
            btn.Text = text;
            btn.FillColor = bg;
            btn.ForeColor = GetReadableTextColor(bg);
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.BorderRadius = 0;
            btn.Size = new Size(width, height);
            btn.Cursor = Cursors.Hand;
            btn.Animated = true;
            btn.HoverState.FillColor = ControlPaint.Dark(bg, 0.08f);
            btn.HoverState.ForeColor = GetReadableTextColor(ControlPaint.Dark(bg, 0.08f));
            return btn;
        }

        public static Guna2Button CreateOutlineButton(string text, Color color, int width = 120, int height = 42)
        {
            var btn = new Guna2Button();
            btn.Text = text;
            btn.FillColor = CardBg;
            btn.ForeColor = TextMain;
            btn.BorderColor = color;
            btn.BorderThickness = 1;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.BorderRadius = 0;
            btn.Size = new Size(width, height);
            btn.Cursor = Cursors.Hand;
            btn.Animated = true;
            btn.HoverState.FillColor = ControlPaint.Light(color, 0.88f);
            btn.HoverState.ForeColor = TextMain;
            return btn;
        }

        public static Guna2TextBox CreateTextBox(string placeholder = "", int width = 300, int height = 42)
        {
            var txt = new Guna2TextBox();
            txt.PlaceholderText = placeholder;
            txt.PlaceholderForeColor = Color.FromArgb(156, 163, 175);
            txt.Font = new Font("Segoe UI", 10.5F);
            txt.ForeColor = TextMain;
            txt.BorderRadius = 0;
            txt.BorderColor = BorderInput;
            txt.FocusedState.BorderColor = Primary;
            txt.HoverState.BorderColor = PrimaryHover;
            txt.Size = new Size(width, height);
            return txt;
        }

        public static Guna2ComboBox CreateComboBox(int width = 300, int height = 42)
        {
            var cb = new Guna2ComboBox();
            cb.Font = new Font("Segoe UI", 10.5F);
            cb.ForeColor = TextMain;
            cb.BorderRadius = 0;
            cb.BorderColor = BorderInput;
            cb.FocusedState.BorderColor = Primary;
            cb.HoverState.BorderColor = PrimaryHover;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Size = new Size(width, height);
            return cb;
        }
        public static void AutoFitDropDownWidth(Guna2ComboBox cb, int extraPadding = 56)
        {
            if (cb == null) return;
            int maxW = cb.Width;
            Font f = cb.Font ?? SystemFonts.DefaultFont;
            if (cb.Items != null && cb.Items.Count > 0)
            {
                foreach (var item in cb.Items)
                {
                    string text = cb.GetItemText(item);
                    if (string.IsNullOrEmpty(text)) continue;
                    int w = TextRenderer.MeasureText(text, f).Width + extraPadding;
                    if (w > maxW) maxW = w;
                }
            }
            cb.Width = maxW;
            cb.DropDownWidth = maxW;
        }

        public static readonly Color InputBg = Color.FromArgb(248, 250, 252);
        public static readonly Color InputBorder = Color.FromArgb(99, 185, 132);
        public static readonly Color InputHoverBorder = Color.FromArgb(34, 140, 88);
        public static readonly Color InputIcon = Color.FromArgb(148, 163, 184);

        public static Guna2TextBox CreateSearchBox(string placeholder, int width, int height = 40)
        {
            using (Font f = new Font("Segoe UI", 10.5F))
            {
                int minW = TextRenderer.MeasureText(placeholder, f).Width + 85;
                if (minW < 290) minW = 290;
                if (width < minW) width = minW;
            }
            Guna2TextBox txt = new Guna2TextBox()
            {
                PlaceholderText = placeholder,
                PlaceholderForeColor = InputIcon,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = TextMain,
                FillColor = InputBg,
                BorderRadius = 0,
                BorderThickness = 1,
                BorderColor = InputBorder,
                IconLeft = VeKinhLup(InputIcon),
                IconLeftSize = new Size(17, 17),
                IconLeftOffset = new Point(2, 0),
                IconRightCursor = Cursors.Hand,
                IconRightSize = new Size(13, 13),
                IconRightOffset = new Point(-4, 0),
                Size = new Size(width, height)
            };
            txt.FocusedState.BorderColor = Primary;
            txt.FocusedState.FillColor = CardBg;
            txt.HoverState.BorderColor = InputHoverBorder;
            txt.HoverState.FillColor = CardBg;

            Image iconXoa = VeDauX(InputIcon);
            txt.TextChanged += (s, e) =>
                txt.IconRight = string.IsNullOrEmpty(txt.Text) ? null : iconXoa;
            txt.IconRightClick += (s, e) => txt.Clear();

            return txt;
        }

        public static Guna2ComboBox CreateFilterComboBox(int width, int height = 40)
        {
            if (width < 195) width = 195;
            Guna2ComboBox cb = new Guna2ComboBox()
            {
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = TextMain,
                FillColor = InputBg,
                BorderRadius = 0,
                BorderThickness = 1,
                BorderColor = InputBorder,
                DropDownStyle = ComboBoxStyle.DropDownList,
                ItemHeight = 34,
                Size = new Size(width, height),
                DropDownWidth = width
            };
            cb.FocusedState.BorderColor = Primary;
            cb.FocusedState.FillColor = CardBg;
            cb.HoverState.BorderColor = InputHoverBorder;
            cb.HoverState.FillColor = CardBg;

            cb.ItemsAppearance.BackColor = CardBg;
            cb.ItemsAppearance.ForeColor = TextMain;
            cb.ItemsAppearance.Font = new Font("Segoe UI", 10.5F);
            cb.ItemsAppearance.SelectedBackColor = PrimarySoft;
            cb.ItemsAppearance.SelectedForeColor = PrimaryDark;
            return cb;
        }

        public static GraphicsPath CreateRectPath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(rect);
            return path;
        }












        public static (Color TextColor, Color BgColor, Color BorderColor) GetStatusColors(string trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai))
                return (Color.FromArgb(51, 65, 85), Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240));

            string st = trangThai.Trim().ToLowerInvariant();

            if ((st.Contains("hoạt động") && !st.Contains("ngưng") && !st.Contains("ngừng"))
                || st == "trống"
                || st == "đã thanh toán"
                || st == "đã nhận phòng"
                || st == "đang áp dụng")
            {
                return (
                    Color.FromArgb(21, 128, 61),
                    Color.FromArgb(220, 252, 231),
                    Color.FromArgb(187, 247, 208)
                );
            }

            if (st.Contains("ngưng") || st.Contains("ngừng")
                || st == "bảo trì"
                || st == "đã hủy")
            {
                return (
                    Color.FromArgb(185, 28, 28),
                    Color.FromArgb(254, 226, 226),
                    Color.FromArgb(254, 202, 202)
                );
            }

            if (st.Contains("sắp tới") || st.Contains("sắp diễn ra")
                || st == "đã đặt"
                || st.Contains("chờ")
                || st == "chưa thanh toán"
                || st == "hết hạn"
                || st == "no-show")
            {
                return (
                    Color.FromArgb(180, 83, 9),
                    Color.FromArgb(254, 243, 199),
                    Color.FromArgb(253, 230, 138)
                );
            }

            if (st == "đang ở" || st == "đang lưu trú"
                || st == "đã xác nhận"
                || st == "thanh toán một phần"
                || st == "trả 1 phần"
                || st == "đang sử dụng")
            {
                return (
                    Color.FromArgb(29, 78, 216),
                    Color.FromArgb(219, 234, 254),
                    Color.FromArgb(191, 219, 254)
                );
            }

            if (st == "đang dọn" || st == "hoàn thành")
            {
                return (
                    Color.FromArgb(107, 33, 168),
                    Color.FromArgb(243, 232, 255),
                    Color.FromArgb(233, 213, 255)
                );
            }

            return (
                Color.FromArgb(51, 65, 85),
                Color.FromArgb(241, 245, 249),
                Color.FromArgb(226, 232, 240)
            );
        }

        public static bool IsStatusCell(DataGridView dgv, int colIndex, string cellValue)
        {
            if (dgv == null || colIndex < 0 || colIndex >= dgv.Columns.Count) return false;
            if (string.IsNullOrWhiteSpace(cellValue)) return false;

            string colName = (dgv.Columns[colIndex].Name ?? "").ToLowerInvariant();
            string header = (dgv.Columns[colIndex].HeaderText ?? "").ToLowerInvariant();

            if (colName.Contains("trangthai") || colName.Contains("trạng thái") ||
                header.Contains("trạng thái") || header.Contains("tình trạng") ||
                colName.Contains("tinhtrang") || colName == "status" || header == "status" ||
                header.Contains("hiệu lực") || colName.Contains("hieuluc"))
            {
                return true;
            }

            string v = cellValue.Trim().ToLowerInvariant();
            return v == "hoạt động" || v == "ngưng hoạt động" || v == "ngừng hoạt động"
                || v == "ngưng cung cấp" || v == "ngưng áp dụng" || v == "đang áp dụng"
                || v == "trống" || v == "đang ở" || v == "đã đặt" || v == "đang dọn" || v == "bảo trì"
                || v == "sắp diễn ra" || v == "sắp tới" || v == "hết hạn"
                || v == "chờ xác nhận" || v == "đã xác nhận" || v == "đã nhận phòng"
                || v == "hoàn thành" || v == "đã hủy" || v == "no-show"
                || v == "đã thanh toán" || v == "chưa thanh toán" || v == "thanh toán một phần"
                || v == "trả 1 phần" || v == "đang lưu trú" || v == "đang sử dụng";
        }

        public static void ApplyStatusBadge(Label lbl, string trangThai)
        {
            if (lbl == null) return;
            var (textColor, bgColor, borderColor) = GetStatusColors(trangThai);
            lbl.Text = "  " + (trangThai ?? "") + "  ";
            lbl.ForeColor = textColor;
            lbl.BackColor = bgColor;
            lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static void VeLuoiVaBadgeTrangThai(DataGridView dgv, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string valStr = e.Value?.ToString()?.Trim() ?? "";
            if (string.IsNullOrEmpty(valStr) || !IsStatusCell(dgv, e.ColumnIndex, valStr)) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);

            var (textColor, bgColor, borderColor) = GetStatusColors(valStr);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using Font fontBadge = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            Size textSize = TextRenderer.MeasureText(valStr, fontBadge);
            int badgeHeight = 24;
            int badgeWidth = textSize.Width + 18;

            if (badgeWidth > e.CellBounds.Width - 8)
                badgeWidth = Math.Max(20, e.CellBounds.Width - 8);

            int badgeX = e.CellBounds.Left + (e.CellBounds.Width - badgeWidth) / 2;
            if (badgeX < e.CellBounds.Left + 4) badgeX = e.CellBounds.Left + 4;
            int badgeY = e.CellBounds.Top + (e.CellBounds.Height - badgeHeight) / 2;

            Rectangle badgeRect = new Rectangle(badgeX, badgeY, badgeWidth, badgeHeight);

            using (GraphicsPath path = CreateRectPath(badgeRect))
            {
                using (SolidBrush brushBg = new SolidBrush(bgColor))
                    e.Graphics.FillPath(brushBg, path);

                using (Pen penBorder = new Pen(borderColor, 1f))
                    e.Graphics.DrawPath(penBorder, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                valStr,
                fontBadge,
                badgeRect,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
            );

            e.Handled = true;
        }

        public static Color MauTrangThai(string trangThai)
        {
            return GetStatusColors(trangThai).TextColor;
        }

        private static Image VeKinhLup(Color mau)
        {
            Bitmap bmp = new Bitmap(36, 36);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using Pen pen = new Pen(mau, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawEllipse(pen, 6.5f, 5.5f, 17f, 17f);
                g.DrawLine(pen, 22f, 20.5f, 29.5f, 28f);
            }
            return bmp;
        }

        private static Image VeDauX(Color mau)
        {
            Bitmap bmp = new Bitmap(28, 28);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using Pen pen = new Pen(mau, 3.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(pen, 8.5f, 8.5f, 19.5f, 19.5f);
                g.DrawLine(pen, 19.5f, 8.5f, 8.5f, 19.5f);
            }
            return bmp;
        }

        public static Panel CreateDialogHeader(string title, string subtitle, int width, int height = 80)
        {
            Panel pnl = new Panel();
            pnl.Dock = DockStyle.Top;
            pnl.BackColor = Forest;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(26, 12);
            pnl.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = subtitle;
            lblSub.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSub.ForeColor = HeaderSubText;
            lblSub.BackColor = Color.Transparent;
            lblSub.AutoSize = true;

            Size szTitle = lblTitle.GetPreferredSize(Size.Empty);
            Size szSub = lblSub.GetPreferredSize(Size.Empty);
            lblSub.Location = new Point(27, 12 + szTitle.Height + 2);
            pnl.Controls.Add(lblSub);

            pnl.Height = Math.Max(height, 12 + szTitle.Height + 2 + szSub.Height + 10);

            Panel pnlAccent = new Panel();
            pnlAccent.BackColor = Primary;
            pnlAccent.Width = 4;
            pnlAccent.Dock = DockStyle.Left;
            pnl.Controls.Add(pnlAccent);

            pnl.Paint += (s, e) =>
            {
                using (var brush = new LinearGradientBrush(
                    pnl.ClientRectangle,
                    ForestDark,
                    SidebarBg,
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, pnl.ClientRectangle);
                }

                using (var pen = new Pen(Primary, 2))
                {
                    e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
                }
            };

            return pnl;
        }

        private static readonly System.Globalization.NumberFormatInfo VnCurrencyFormat = new()
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        public static void DinhDangTienKhiNhap(Guna2TextBox txt)
        {
            if (txt == null) return;
            bool dangDinhDang = false;

            txt.TextChanged += (s, e) =>
            {
                if (dangDinhDang) return;
                if (TryDinhDangChuoiTien(txt.Text, txt.SelectionStart, out string formatted, out int viTriMoi) && formatted != txt.Text)
                {
                    dangDinhDang = true;
                    txt.Text = formatted;
                    txt.SelectionStart = viTriMoi;
                    dangDinhDang = false;
                }
            };
        }

        public static void DinhDangTienKhiNhap(TextBox txt)
        {
            if (txt == null) return;
            bool dangDinhDang = false;

            txt.TextChanged += (s, e) =>
            {
                if (dangDinhDang) return;
                if (TryDinhDangChuoiTien(txt.Text, txt.SelectionStart, out string formatted, out int viTriMoi) && formatted != txt.Text)
                {
                    dangDinhDang = true;
                    txt.Text = formatted;
                    txt.SelectionStart = viTriMoi;
                    dangDinhDang = false;
                }
            };
        }

        private static bool TryDinhDangChuoiTien(string text, int selectionStart, out string formatted, out int newSelectionStart)
        {
            formatted = text;
            newSelectionStart = selectionStart;

            string raw = text.Trim();
            if (string.IsNullOrEmpty(raw)) return false;

            int viTriCu = Math.Max(0, Math.Min(selectionStart, raw.Length));
            int chuSoBenTrai = 0;
            for (int i = 0; i < viTriCu; i++)
            {
                if (char.IsDigit(raw[i])) chuSoBenTrai++;
            }

            string chiChuSo = System.Text.RegularExpressions.Regex.Replace(raw, @"[^\d]", "");
            if (string.IsNullOrEmpty(chiChuSo))
            {
                formatted = "";
                newSelectionStart = 0;
                return true;
            }

            if (chiChuSo.Length > 14) chiChuSo = chiChuSo.Substring(0, 14);

            if (!long.TryParse(chiChuSo, out long giaTri)) return false;

            formatted = giaTri.ToString("#,##0", VnCurrencyFormat);
            int viTriMoi = 0;
            int demSo = 0;
            for (int i = 0; i < formatted.Length; i++)
            {
                if (char.IsDigit(formatted[i])) demSo++;
                viTriMoi = i + 1;
                if (demSo == chuSoBenTrai) break;
            }
            newSelectionStart = Math.Max(0, Math.Min(formatted.Length, viTriMoi));
            return true;
        }
    }
}
