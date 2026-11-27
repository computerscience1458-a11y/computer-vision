using System;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmComplaint : Form
    {
        public FrmComplaint()
        {
            InitializeComponent();
        }

        private void FrmComplaint_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }
        }

        private void btnAddComplaint_Click(object sender, EventArgs e)
        {
            using (FrmAddComplaint ob1 = new FrmAddComplaint())
            {
                ob1.ShowDialog();
            }
        }

        private void btnDeletComplaint_Click(object sender, EventArgs e)
        {
            using (FrmDeleteComplaint ob2 = new FrmDeleteComplaint())
            {
                ob2.ShowDialog();
            }
        }

        private void btnComplaintLog_Click(object sender, EventArgs e)
        {
            // Bug fixed: FrmSecure was previously called twice!
            using (FrmSecure sec = new FrmSecure())
            {
                if (sec.ShowDialog() == DialogResult.OK)
                {
                    using (FrmLogComplaints ob3 = new FrmLogComplaints())
                    {
                        ob3.ShowDialog();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
