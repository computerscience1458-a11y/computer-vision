using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmViolationAndPoints : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmViolationAndPoints()
        {
            InitializeComponent();
            connection = DbHelper.GetConnection();
            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmViolationAndPoints_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            try
            {
                string Query = "select Violation_Id, Violation, ViolationPoints, ViolationMulct from Violation";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvViolationAndPoints.DataSource = dt;

                if (dgvViolationAndPoints.Columns.Count >= 4)
                {
                    dgvViolationAndPoints.Columns[0].HeaderText = "رقم المخالفة";
                    dgvViolationAndPoints.Columns[1].HeaderText = "المخالفة";
                    dgvViolationAndPoints.Columns[2].HeaderText = "نقاط الجزاء";
                    dgvViolationAndPoints.Columns[3].HeaderText = "الغرامة المالية (ريال)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل جدول المخالفات:\n" + ex.Message);
            }
        }
    }
}
