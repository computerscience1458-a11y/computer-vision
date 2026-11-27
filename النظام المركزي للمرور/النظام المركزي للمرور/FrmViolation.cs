using System;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmViolation : Form
    {
        public FrmViolation()
        {
            InitializeComponent();
        }

        private void FrmViolation_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }
        }

        private void btnPrViolation_Click_1(object sender, EventArgs e)
        {
            using (FrmAddViolation ob1 = new FrmAddViolation())
            {
                ob1.ShowDialog();
            }
        }

        private void btnDeleteViolation_Click(object sender, EventArgs e)
        {
            using (FrmDeletViolation ob2 = new FrmDeletViolation())
            {
                ob2.ShowDialog();
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            // Bug fixed: FrmSecure was previously called twice!
            using (FrmSecure sec = new FrmSecure())
            {
                if (sec.ShowDialog() == DialogResult.OK)
                {
                    using (FrmLog ob5 = new FrmLog())
                    {
                        ob5.ShowDialog();
                    }
                }
            }
        }

        private void btnViolationAndPoints_Click(object sender, EventArgs e)
        {
            using (FrmViolationAndPoints ob4 = new FrmViolationAndPoints())
            {
                ob4.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
