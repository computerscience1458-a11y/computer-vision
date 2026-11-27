using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmRetrivelAccident : Form
    {
        public FrmRetrivelAccident()
        {
            InitializeComponent();
        }

        private void FrmRetrivelAccident_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }
        }
    }
}
