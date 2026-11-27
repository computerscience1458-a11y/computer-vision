using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmLogComplaints : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmLogComplaints()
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

        private void FrmLogComplaints_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            try
            {
                string Query = "select ComplaintType.ComplaintType,ComplainantName,ComplaintDateTime,Complaint,ProvinceName,VehicleOwnerName,Complaint.Vehicle_Id,VehicleType,VehicleName,VehicleColor,CASE WHEN Complaint_Stop=0 THEN 'نشطة ومسجلة' ELSE 'تمت المعالجة/ملغية' END AS StatusText from Complaint,VehicleOwner,Province,Vehicle,ComplaintType Where Complaint.Vehicle_Id=Vehicle.Vehicle_Id and Vehicle.VehicleOwner_Id=VehicleOwner.VehicleOwner_Id and Complaint.Province_Id=Province.Province_Id and Complaint.ComplaintType_Id=ComplaintType.ComplaintType_Id";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvLogComplaint.DataSource = dt;

                if (dgvLogComplaint.Columns.Count >= 11)
                {
                    dgvLogComplaint.Columns[0].HeaderText = "نوع الشكوى";
                    dgvLogComplaint.Columns[1].HeaderText = "اسم المشتكي";
                    dgvLogComplaint.Columns[2].HeaderText = "تاريخ الشكوى";
                    dgvLogComplaint.Columns[3].HeaderText = "نص الشكوى";
                    dgvLogComplaint.Columns[4].HeaderText = "اسم المحافظة";
                    dgvLogComplaint.Columns[5].HeaderText = "اسم مالك المركبة";
                    dgvLogComplaint.Columns[6].HeaderText = "رقم المركبة";
                    dgvLogComplaint.Columns[7].HeaderText = "نوع المركبة";
                    dgvLogComplaint.Columns[8].HeaderText = "اسم المركبة";
                    dgvLogComplaint.Columns[9].HeaderText = "لون المركبة";
                    dgvLogComplaint.Columns[10].HeaderText = "حالة الشكوى";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في جلب سجل الشكاوى:\n" + ex.Message);
            }
        }

        void search1()
        {
            try
            {
                string Query = "select ComplaintType.ComplaintType,ComplainantName,ComplaintDateTime,Complaint,ProvinceName,VehicleOwnerName,Complaint.Vehicle_Id,VehicleType,VehicleName,VehicleColor,CASE WHEN Complaint_Stop=0 THEN 'نشطة ومسجلة' ELSE 'تمت المعالجة/ملغية' END AS StatusText from Complaint,VehicleOwner,Province,Vehicle,ComplaintType Where Complaint.Vehicle_Id=Vehicle.Vehicle_Id and Vehicle.VehicleOwner_Id=VehicleOwner.VehicleOwner_Id and Complaint.Province_Id=Province.Province_Id and Complaint.ComplaintType_Id=ComplaintType.ComplaintType_Id and Vehicle.Vehicle_Id like '%" + txtSearchVNum.Text + "%'";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvLogComplaint.DataSource = dt;
            }
            catch
            {
            }
        }

        void search2()
        {
            try
            {
                string Query = "select ComplaintType.ComplaintType,ComplainantName,ComplaintDateTime,Complaint,ProvinceName,VehicleOwnerName,Complaint.Vehicle_Id,VehicleType,VehicleName,VehicleColor,CASE WHEN Complaint_Stop=0 THEN 'نشطة ومسجلة' ELSE 'تمت المعالجة/ملغية' END AS StatusText from Complaint,VehicleOwner,Province,Vehicle,ComplaintType Where Complaint.Vehicle_Id=Vehicle.Vehicle_Id and Vehicle.VehicleOwner_Id=VehicleOwner.VehicleOwner_Id and Complaint.Province_Id=Province.Province_Id and Complaint.ComplaintType_Id=ComplaintType.ComplaintType_Id and Complaint.ComplainantName like '%" + txtSearchName.Text + "%'";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvLogComplaint.DataSource = dt;
            }
            catch
            {
            }
        }

        private void txtSearchVNum_TextChanged(object sender, EventArgs e)
        {
            search1();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            search1();
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            search2();
        }
    }
}
