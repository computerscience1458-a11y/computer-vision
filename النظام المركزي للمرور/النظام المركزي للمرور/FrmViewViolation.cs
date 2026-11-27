using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmViewViolation : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmViewViolation()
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

        private void FrmViewViolation_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            try
            {
                string Query = "select VehicleOwnerName,VehicleType,VehicleName,VehicleColor,ViolationDateTime,ViolationPlace,ProvinceName,Violation,ViolationMulct from VehicleViolation,Vehicle,Violation,VehicleOwner,Province where Vehicle_Stop=0 and VehicleViolation.Vehicle_Id=" + Properties.Settings.Default.x.ToString() + " and Violation_Stop=0 and VehicleOwner.VehicleOwner_Id=Vehicle.VehicleOwner_Id and VehicleViolation.Violation_Id=Violation.Violation_Id and VehicleViolation.Vehicle_Id=Vehicle.Vehicle_Id and VehicleViolation.Province_Id=Province.Province_Id";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvVehicleViolation.DataSource = dt;

                if (dgvVehicleViolation.Columns.Count >= 9)
                {
                    dgvVehicleViolation.Columns[0].HeaderText = "اسم مالك المركبة";
                    dgvVehicleViolation.Columns[1].HeaderText = "نوع المركبة";
                    dgvVehicleViolation.Columns[2].HeaderText = "اسم المركبة";
                    dgvVehicleViolation.Columns[3].HeaderText = "لون المركبة";
                    dgvVehicleViolation.Columns[4].HeaderText = "تاريخ المخالفة";
                    dgvVehicleViolation.Columns[5].HeaderText = "مكان المخالفة";
                    dgvVehicleViolation.Columns[6].HeaderText = "اسم المحافظة";
                    dgvVehicleViolation.Columns[7].HeaderText = "المخالفة";
                    dgvVehicleViolation.Columns[8].HeaderText = "غرامة المخالفة";
                }

                string Query1 = Sum("select sum(ViolationPoints) from Violation, VehicleViolation where Violation.Violation_Id=VehicleViolation.Violation_Id and VehicleViolation.Violation_Stop=0 and VehicleViolation.Vehicle_Id=" + Properties.Settings.Default.x.ToString());
                lblPoints.Text = "مجموع النقاط: " + Query1;

                string Query2 = Sum("select sum(ViolationMulct) from Violation, VehicleViolation where Violation.Violation_Id=VehicleViolation.Violation_Id and VehicleViolation.Violation_Stop=0 and VehicleViolation.Vehicle_Id=" + Properties.Settings.Default.x.ToString());
                lblMoney.Text = "المبلغ الإجمالي: " + Query2 + " ريال";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في عرض المخالفات:\n" + ex.Message);
            }
        }

        private string Sum(string SQL)
        {
            try
            {
                using (SqlCommand sCmd = new SqlCommand(SQL, connection))
                {
                    object x = sCmd.ExecuteScalar();
                    if (x == null || x == DBNull.Value || string.IsNullOrEmpty(x.ToString()))
                    {
                        return "0";
                    }
                    return x.ToString();
                }
            }
            catch
            {
                return "0";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
