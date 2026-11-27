using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace النظام_المركزي_للمرور
{
    public partial class FrmLog : Form
    {

        SqlConnection connection;
        SqlCommand cmd;
        SqlCommandBuilder cmdBuilder;
        SqlDataAdapter adapter1;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmLog()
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

        private void FrmLog_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            string Query = "select 	VehicleOwnerName,VehicleViolation.Vehicle_Id,VehicleType,VehicleName,VehicleColor,Violation,ViolationDateTime,ViolationPlace,ProvinceName,ViolationMulct,PaymentDateTime,PaymentMoney,Remaining from VehicleViolation,Vehicle,Violation,VehicleOwner,Province where VehicleOwner.VehicleOwner_Id=Vehicle.VehicleOwner_Id and VehicleViolation.Violation_Id=Violation.Violation_Id and VehicleViolation.Vehicle_Id=Vehicle.Vehicle_Id and VehicleViolation.Province_Id=Province.Province_Id";
            cmd = new SqlCommand(Query, connection);
            adapter = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adapter.Fill(dt);
            dgvViolationLog.DataSource = dt;
            if (dgvViolationLog.Columns.Count >= 13)
            {
                dgvViolationLog.Columns[0].HeaderText = "اسم مالك المركبة المخالفة";
                dgvViolationLog.Columns[1].HeaderText = "رقم المركبة المخالفة";
                dgvViolationLog.Columns[2].HeaderText = "نوع المركبة";
                dgvViolationLog.Columns[3].HeaderText = "اسم المركبة";
                dgvViolationLog.Columns[4].HeaderText = "لون المركبة";
                dgvViolationLog.Columns[5].HeaderText = "المخالفة";
                dgvViolationLog.Columns[6].HeaderText = "تاريخ المخالفة";
                dgvViolationLog.Columns[7].HeaderText = "مكان المخالفة ";
                dgvViolationLog.Columns[8].HeaderText = "اسم المحافظة";
                dgvViolationLog.Columns[9].HeaderText = "غرامة المخالفة";
                dgvViolationLog.Columns[10].HeaderText = "تاريخ الدفع";
                dgvViolationLog.Columns[11].HeaderText = "المبلغ المدفوع";
                dgvViolationLog.Columns[12].HeaderText = "الباقي";
            }
        }
        void search()
        {
            string Query = "select 	VehicleOwnerName,VehicleViolation.Vehicle_Id,VehicleType,VehicleName,VehicleColor,Violation,ViolationDateTime,ViolationPlace,ProvinceName,ViolationMulct,PaymentDateTime,PaymentMoney,Remaining from VehicleViolation,Vehicle,Violation,VehicleOwner,Province where VehicleOwner.VehicleOwner_Id=Vehicle.VehicleOwner_Id and VehicleViolation.Violation_Id=Violation.Violation_Id and VehicleViolation.Vehicle_Id=Vehicle.Vehicle_Id and VehicleViolation.Province_Id=Province.Province_Id and Vehicle.Vehicle_Id like '%" + txtSearch.Text + "%'";
            cmd = new SqlCommand(Query, connection);
            adapter = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adapter.Fill(dt);
            dgvViolationLog.DataSource = dt;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            search();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            //string Querey=GetVehicleNum( "select VehicleViolation.Vehicle_id from VehicleViolation,Violation where  Violation.Violation_Id=VehicleViolation.Violation_Id and VehicleViolation.Violation_Stop='False' group by VehicleViolation.Vehicle_Id  Having sum(Violation.ViolationPoints)>"+50);

            string Query = "insert into Checkup(Vehicle_Id,CheckupType_Id,Checkup_Stop) select VehicleViolation.Vehicle_id,1,0 from VehicleViolation,Violation,Vehicle where  Violation.Violation_Id=VehicleViolation.Violation_Id and VehicleViolation.Vehicle_id=Vehicle.Vehicle_Id and VehicleViolation.Violation_Stop='False' and Vehicle.Vehicle_Stop=0 group by VehicleViolation.Vehicle_Id  Having sum(Violation.ViolationPoints)>" + 50;
            cmd = new SqlCommand(Query, connection);
            cmd.ExecuteNonQuery();


            string query = "select * from Checkup";
            cmd = new SqlCommand(query, connection);
            adapter1 = new SqlDataAdapter(cmd);
            cmdBuilder = new SqlCommandBuilder(adapter1);
            dt = new DataTable();
            adapter1.Fill(dt);
            int Id;
            if (dt.Rows.Count == 0)
            {
                Id = 1;
            }
            else
            {
                var qruery = dt.Compute("MAX(Checkup_Id)", null);
                Id = int.Parse(qruery.ToString());
                //txtLNum.Text = Id.ToString();
                //a = int.Parse(Id.ToString());
            }
            string qu = "set dateformat dmy insert into log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + Id + "','Checkup','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
            cmd = new SqlCommand(qu, connection);
            cmd.ExecuteNonQuery();

            MessageBox.Show("تم فحص المخالفات بنجاح");

            //string Qury = "update Checkup set CheckupType_Id=1 where Vehicle_Id=" + int.Parse(Querey);
            //cmd = new SqlCommand(Qury, connection);
            //cmd.ExecuteNonQuery();


        }


        private string GetVehicleNum(string SQL)
        {
            SqlCommand cmd = new SqlCommand(SQL, connection);
            cmd.ExecuteNonQuery();
            var x = cmd.ExecuteScalar();
            return x.ToString();
        }


     
    }
}
