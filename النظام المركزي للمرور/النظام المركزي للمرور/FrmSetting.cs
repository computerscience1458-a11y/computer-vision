using System;
using System.Drawing;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmSetting : Form
    {
        public FrmSetting()
        {
            InitializeComponent();
        }

        private void FrmSetting_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }
        }

        private void btnUserName_Click(object sender, EventArgs e)
        {
            using (FrmSecure sec = new FrmSecure())
            {
                if (sec.ShowDialog() == DialogResult.OK)
                {
                    using (FrmUsersProcesses ob = new FrmUsersProcesses())
                    {
                        ob.ShowDialog();
                    }
                }
            }
        }

        private void btnBackColor_Click(object sender, EventArgs e)
        {
            if (cdChang.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.intc = 1;
                Properties.Settings.Default.c = cdChang.Color;
                Properties.Settings.Default.Save();
                this.BackColor = cdChang.Color;
                MessageBox.Show("تم تطبيق لون الواجهة الجديد بنجاح.", "تم التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnResetColor_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.intc = 0;
            Properties.Settings.Default.c = Color.White;
            Properties.Settings.Default.Save();
            this.BackColor = Color.White;
            MessageBox.Show("تمت استعادة نمط الألوان الافتراضي بنجاح.", "استعادة النمط", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
