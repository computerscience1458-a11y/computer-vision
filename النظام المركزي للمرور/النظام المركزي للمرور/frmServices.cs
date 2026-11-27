using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class frmServices : Form
    {
        public frmServices()
        {
            InitializeComponent();
        }

        private void frmServices_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = string.Format("👤 المستخدم: {0} | 📍 {1}", UserSession.CurrentUserName, UserSession.ProvinceName);
            lblFooterStatus.Text = string.Format("🟢 متصل بقاعدة البيانات المحلية ({0}) | بيئة العمل .NET Framework 4.0", DbHelper.DetectedInstance);
            
            UpdateClock();
            clockTimer.Start();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblTime.Text = DateTime.Now.ToString("dddd, yyyy/MM/dd  -  hh:mm:ss tt");
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel card = sender as Panel;
            if (card == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Border
            using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1.5f))
            {
                Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.DrawRectangle(p, rect);
            }

            // Top accent indicator line
            Color accentColor = Color.FromArgb(30, 58, 138);
            if (card == cardViolation) accentColor = Color.FromArgb(37, 99, 235);
            else if (card == cardComplaint) accentColor = Color.FromArgb(79, 70, 229);
            else if (card == cardAccident) accentColor = Color.FromArgb(220, 38, 38);
            else if (card == cardRetrieval) accentColor = Color.FromArgb(13, 148, 136);
            else if (card == cardVehicle) accentColor = Color.FromArgb(5, 150, 105);
            else if (card == cardLicense) accentColor = Color.FromArgb(2, 132, 199);
            else if (card == cardRefresh) accentColor = Color.FromArgb(124, 58, 237);
            else if (card == cardSetting) accentColor = Color.FromArgb(71, 85, 105);

            using (Brush b = new SolidBrush(accentColor))
            {
                e.Graphics.FillRectangle(b, 0, 0, card.Width, 4);
            }
        }

        private void btnViolation_Click(object sender, EventArgs e)
        {
            using (FrmViolation ob1 = new FrmViolation())
            {
                ob1.ShowDialog();
            }
        }

        private void btnComplaint_Click(object sender, EventArgs e)
        {
            using (FrmComplaint ob2 = new FrmComplaint())
            {
                ob2.ShowDialog();
            }
        }

        private void btnAccident_Click(object sender, EventArgs e)
        {
            // Bug fixed: FrmSecure was previously called twice!
            using (FrmSecure sec = new FrmSecure())
            {
                if (sec.ShowDialog() == DialogResult.OK)
                {
                    using (FrmLogAccident ob2 = new FrmLogAccident())
                    {
                        ob2.ShowDialog();
                    }
                }
            }
        }

        private void btnRetrievalData_Click(object sender, EventArgs e)
        {
            // Bug fixed: FrmSecure was previously called twice!
            using (FrmSecure sec = new FrmSecure())
            {
                if (sec.ShowDialog() == DialogResult.OK)
                {
                    using (FrmRetrievalData os = new FrmRetrievalData())
                    {
                        os.ShowDialog();
                    }
                }
            }
        }

        private void btnAdjustData_Click(object sender, EventArgs e)
        {
            using (FrmAddVehicleData ob5 = new FrmAddVehicleData())
            {
                ob5.ShowDialog();
            }
        }

        private void btnAddLicense_Click(object sender, EventArgs e)
        {
            using (FrmAddLicense ob10 = new FrmAddLicense())
            {
                ob10.ShowDialog();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            using (FrmRefresh ob3 = new FrmRefresh())
            {
                ob3.ShowDialog();
            }
        }

        private void PbSetting_Click(object sender, EventArgs e)
        {
            using (FrmSetting ob9 = new FrmSetting())
            {
                ob9.ShowDialog();
            }
        }

        private void frmServices_Activated(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.intc != 0)
            {
                pnlContent.BackColor = Properties.Settings.Default.c;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل أنت متأكد من رغبتك في تسجيل الخروج من النظام؟", "تأكيد تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
