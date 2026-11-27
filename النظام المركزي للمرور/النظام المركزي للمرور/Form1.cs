using System;
using System.Drawing;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class frmStrat : Form
    {
        public frmStrat()
        {
            InitializeComponent();
        }

        private void frmStrat_Load(object sender, EventArgs e)
        {
            // Initialize database connection in background
            try
            {
                DbHelper.Initialize();
            }
            catch
            {
            }

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
