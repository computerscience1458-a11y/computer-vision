using System;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show splash screen cleanly
            using (frmStrat splash = new frmStrat())
            {
                splash.ShowDialog();
            }

            Application.Run(new FrmLogIn());
        }
    }
}
