using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public enum ButtonRole
    {
        Primary,
        Secondary,
        Danger,
        Success,
        Warning
    }

    public static class UITheme
    {
        // Color Palette - Modern Executive Traffic Navy/Slate Theme
        public static readonly Color PrimaryDark = Color.FromArgb(15, 23, 42);      // Slate 900
        public static readonly Color Primary = Color.FromArgb(30, 58, 138);         // Navy 800
        public static readonly Color PrimaryLight = Color.FromArgb(37, 99, 235);     // Blue 600
        public static readonly Color AccentTeal = Color.FromArgb(13, 148, 136);      // Teal 600
        public static readonly Color AccentAmber = Color.FromArgb(217, 119, 6);      // Amber 600
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);          // Red 600
        public static readonly Color DangerDark = Color.FromArgb(185, 28, 28);      // Red 700
        public static readonly Color Success = Color.FromArgb(16, 185, 129);        // Emerald 500
        public static readonly Color FormBg = Color.FromArgb(248, 250, 252);        // Slate 50
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);    // Slate 200
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);       // Slate 900
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);  // Slate 500
        public static readonly Color RowAlternate = Color.FromArgb(241, 245, 249);   // Slate 100

        // Fonts
        public static readonly Font RegularFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 15f, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);

        public static void Apply(Form form)
        {
            if (form == null) return;

            form.Font = RegularFont;
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;

            if (Properties.Settings.Default.intc != 0)
            {
                form.BackColor = Properties.Settings.Default.c;
            }
            else
            {
                form.BackColor = FormBg;
            }

            ApplyRecursive(form.Controls);
        }

        private static void ApplyRecursive(Control.ControlCollection controls)
        {
            if (controls == null) return;

            foreach (Control c in controls)
            {
                if (c is Button)
                {
                    StyleButton((Button)c);
                }
                else if (c is DataGridView)
                {
                    StyleDataGridView((DataGridView)c);
                }
                else if (c is GroupBox)
                {
                    GroupBox gb = (GroupBox)c;
                    gb.Font = BoldFont;
                    gb.ForeColor = Primary;
                    ApplyRecursive(gb.Controls);
                }
                else if (c is Panel)
                {
                    ApplyRecursive(c.Controls);
                }
                else if (c is TextBox)
                {
                    TextBox tb = (TextBox)c;
                    tb.Font = RegularFont;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox)
                {
                    ComboBox cb = (ComboBox)c;
                    cb.Font = RegularFont;
                    cb.FlatStyle = FlatStyle.Popup;
                }
                else if (c is DateTimePicker)
                {
                    DateTimePicker dtp = (DateTimePicker)c;
                    dtp.Font = RegularFont;
                }
                else if (c is Label)
                {
                    Label lbl = (Label)c;
                    if (lbl.Name.StartsWith("lbl") && (lbl.Name.Contains("Date") || lbl.Name.Contains("Money") || lbl.Name.Contains("Num")))
                    {
                        lbl.ForeColor = Danger;
                        lbl.Font = SmallFont;
                    }
                }
            }
        }

        public static void StyleButton(Button btn, ButtonRole role = ButtonRole.Primary)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;

            string name = btn.Name != null ? btn.Name.ToLower() : "";
            string text = btn.Text != null ? btn.Text : "";

            if (name.Contains("cancel") || name.Contains("delete") || text.Contains("الغاء") || text.Contains("إلغاء") || text.Contains("حذف") || role == ButtonRole.Danger)
            {
                btn.BackColor = Danger;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = DangerDark;
            }
            else if (name.Contains("ok") || name.Contains("add") || name.Contains("save") || text.Contains("موافق") || text.Contains("اضافة") || text.Contains("إضافة") || text.Contains("حفظ") || role == ButtonRole.Success)
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = PrimaryLight;
            }
            else if (name.Contains("view") || name.Contains("check") || text.Contains("عرض") || text.Contains("فحص") || text.Contains("استرجاع") || role == ButtonRole.Secondary)
            {
                btn.BackColor = AccentTeal;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            }
            else
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = PrimaryLight;
            }
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = BorderColor;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Column Headers
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = RegularFont;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Primary;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.RowTemplate.Height = 30;

            // Alternate Rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor = RowAlternate;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Primary;
        }

        public static Panel CreateHeaderPanel(string title, string subtitle, int width)
        {
            Panel pnl = new Panel();
            pnl.Dock = DockStyle.Top;
            pnl.Height = 70;
            pnl.BackColor = PrimaryDark;
            pnl.RightToLeft = RightToLeft.Yes;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = HeaderFont;
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 12);
            pnl.Controls.Add(lblTitle);

            if (!string.IsNullOrEmpty(subtitle))
            {
                Label lblSub = new Label();
                lblSub.Text = subtitle;
                lblSub.Font = SmallFont;
                lblSub.ForeColor = Color.FromArgb(148, 163, 184);
                lblSub.AutoSize = true;
                lblSub.Location = new Point(22, 42);
                pnl.Controls.Add(lblSub);
            }

            return pnl;
        }
    }
}
