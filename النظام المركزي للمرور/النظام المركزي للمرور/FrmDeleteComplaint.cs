using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmDeleteComplaint : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmDeleteComplaint()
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

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbVNum.Text))
            {
                MessageBox.Show("يرجى اختيار رقم المركبة أولاً");
                return;
            }

            try
            {
                string Query = "select Complaint.Complaint_Id,ComplaintType.ComplaintType,ComplainantName,ComplaintDateTime,Complaint,ProvinceName,VehicleOwnerName,Vehicle.Vehicle_Id,VehicleType,VehicleName,VehicleColor from Complaint,ComplaintType,VehicleOwner,Province,Vehicle Where Complaint.Vehicle_Id=Vehicle.Vehicle_Id and Vehicle.VehicleOwner_Id=VehicleOwner.VehicleOwner_Id and Complaint.Province_Id=Province.Province_Id and Complaint.Complaint_Stop=0 and Complaint.ComplaintType_Id=ComplaintType.ComplaintType_Id and Complaint.Vehicle_Id=" + cmbVNum.Text;
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvComplaintData.DataSource = dt;

                if (dgvComplaintData.Columns.Count >= 11)
                {
                    dgvComplaintData.Columns[0].HeaderText = "رقم الشكوى";
                    dgvComplaintData.Columns[1].HeaderText = "نوع الشكوى";
                    dgvComplaintData.Columns[2].HeaderText = "اسم المشتكي";
                    dgvComplaintData.Columns[3].HeaderText = "تاريخ الشكوى";
                    dgvComplaintData.Columns[4].HeaderText = "نص الشكوى";
                    dgvComplaintData.Columns[5].HeaderText = "اسم المحافظة";
                    dgvComplaintData.Columns[6].HeaderText = "اسم المشتكى عليه";
                    dgvComplaintData.Columns[7].HeaderText = "رقم المركبة";
                    dgvComplaintData.Columns[8].HeaderText = "نوع المركبة";
                    dgvComplaintData.Columns[9].HeaderText = "اسم المركبة";
                    dgvComplaintData.Columns[10].HeaderText = "لون المركبة";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في جلب بيانات الشكوى:\n" + ex.Message);
            }
        }

        private void FrmDeleteComplaint_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            try
            {
                string Query = "select DISTINCT Complaint.Vehicle_Id from Complaint,Vehicle where Complaint.Vehicle_Id=Vehicle.Vehicle_Id and Vehicle_Stop=0 and Complaint_Stop=0";
                SqlCommand cmd1 = new SqlCommand(Query, connection);
                SqlDataReader reader = cmd1.ExecuteReader();
                cmbVNum.Items.Clear();
                while (reader.Read())
                {
                    cmbVNum.Items.Add(reader["Vehicle_Id"].ToString());
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المركبات المشكو عليها:\n" + ex.Message);
            }
        }

        private void btndelet_Click(object sender, EventArgs e)
        {
            if (dgvComplaintData.CurrentRow == null)
            {
                MessageBox.Show("يرجى تحديد الشكوى المراد حذفها من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من معالجة وحذف هذه الشكوى؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int complaintId = Convert.ToInt32(dgvComplaintData.CurrentRow.Cells[0].Value);
                int vehicleId = Convert.ToInt32(dgvComplaintData.CurrentRow.Cells[7].Value);

                cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "update Complaint set Complaint_Stop=1 where Complaint_Id=" + complaintId;
                cmd.ExecuteNonQuery();

                cmd.CommandText = "update Checkup set Checkup_Stop=1 where Vehicle_Id=" + vehicleId + " and CheckupType_Id=5";
                cmd.ExecuteNonQuery();

                string qu = "set dateformat dmy insert into log (Device_Id,DeletedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + complaintId + "','Complaint*','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd.CommandText = qu;
                cmd.ExecuteNonQuery();

                MessageBox.Show("تم حذف ومعالجة الشكوى بنجاح.", "تم الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh data
                btnOk_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حذف الشكوى:\n" + ex.Message);
            }
        }

        private void cmbVNum_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
