using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmRetrievalData : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmRetrievalData()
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

        private const string MainQuery = "select Vehicle.Vehicle_Id, Vehicle.VehicleType, Vehicle.VehicleManufactureType, Vehicle.VehicleName, Vehicle.VehicleColor, VehiclePainting.VehiclePaintingType, PassableLicenseType.PassableLicenseType, PassableLicenseType.LicenseValidityType, PassableLicenseType.RefrshDrawings, Vehicle.PassableLicenseReleasingDate, Vehicle.PassableLicenseRefrshDate, Vehicle.VehicleOwner_Id, VehicleOwner.VehicleOwnerName, Gender.Gender, Province.ProvinceName, VehicleOwner.Phone, VehicleOwner.Address, DriverLicenses1.DriverLicense_Id, DriverLicenses1.LicenseOwnerName from Vehicle, VehicleOwner, VehiclePainting, PassableLicenseType, Gender, Province, DriverLicenses1 where Vehicle.Vehicle_Stop=0 and Vehicle.VehiclePainting_Id=VehiclePainting.VehiclePainting_Id and Vehicle.PassableLicenseType_Id=PassableLicenseType.PassableLicenseType_Id and Vehicle.VehicleOwner_Id=VehicleOwner.VehicleOwner_Id and VehicleOwner.Province_Id=Province.Province_Id and VehicleOwner.Gender_Id=Gender.Gender_Id and VehicleOwner.DriverLicense_Id=DriverLicenses1.DriverLicense_Id";

        private void FrmRetrievalData_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            LoadData(MainQuery);
        }

        private void LoadData(string sql)
        {
            try
            {
                cmd = new SqlCommand(sql, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvRData.DataSource = dt;

                if (dgvRData.Columns.Count >= 19)
                {
                    dgvRData.Columns[0].HeaderText = "رقم المركبة";
                    dgvRData.Columns[1].HeaderText = "نوع المركبة";
                    dgvRData.Columns[2].HeaderText = "نوع صناعة المركبة";
                    dgvRData.Columns[3].HeaderText = "اسم المركبة";
                    dgvRData.Columns[4].HeaderText = "لون المركبة";
                    dgvRData.Columns[5].HeaderText = "نوع لوحة المركبة";
                    dgvRData.Columns[6].HeaderText = "نوع رخصة السير";
                    dgvRData.Columns[7].HeaderText = "صلاحية رخصة السير";
                    dgvRData.Columns[8].HeaderText = "رسوم التجديد";
                    dgvRData.Columns[9].HeaderText = "تاريخ إصدار السير";
                    dgvRData.Columns[10].HeaderText = "تاريخ تجديد السير";
                    dgvRData.Columns[11].HeaderText = "رقم المالك";
                    dgvRData.Columns[12].HeaderText = "اسم مالك المركبة";
                    dgvRData.Columns[13].HeaderText = "جنس المالك";
                    dgvRData.Columns[14].HeaderText = "المحافظة";
                    dgvRData.Columns[15].HeaderText = "هاتف المالك";
                    dgvRData.Columns[16].HeaderText = "عنوان المالك";
                    dgvRData.Columns[17].HeaderText = "رقم رخصة القيادة";
                    dgvRData.Columns[18].HeaderText = "اسم صاحب الرخصة";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في جلب البيانات:\n" + ex.Message);
            }
        }

        void search()
        {
            string searchVal = txtSearch.Text.Trim();
            string query = MainQuery + " and (CAST(Vehicle.Vehicle_Id as varchar) like '%" + searchVal + "%' or VehicleOwner.VehicleOwnerName like '%" + searchVal + "%')";
            LoadData(query);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            search();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "insert into Checkup(Vehicle_Id,CheckupType_Id,Checkup_Stop) select Vehicle_Id,2,0 from Vehicle,PassableLicenseType where Vehicle.Vehicle_Stop=0 and Vehicle.PassableLicenseType_Id=PassableLicenseType.PassableLicenseType_Id and DATEDIFF(YYYY,Vehicle.PassableLicenseRefrshDate,GETDATE())>cast(PassableLicenseType.LicenseValidityType as int)";
                cmd = new SqlCommand(query, connection);
                int r1 = cmd.ExecuteNonQuery();

                string Query = "insert into Checkup(Vehicle_Id,CheckupType_Id,Checkup_Stop) select Vehicle_Id,3,0 from Vehicle,DriverLicenses1,DriverLicense where Vehicle.Vehicle_Stop=0 and Vehicle.License_Id=DriverLicenses1.DriverLicense_Id and DriverLicenses1.License_Id = DriverLicense.DriverLicense_Id and DATEDIFF(YYYY,DriverLicenses1.LicenseRefreshDate,GETDATE())>cast(DriverLicense.LicenseValidityType as int)";
                cmd = new SqlCommand(Query, connection);
                int r2 = cmd.ExecuteNonQuery();

                MessageBox.Show(string.Format("تم فحص رخص سير المركبات ورخص القيادة بنجاح.\nتم رصد وتسجيل {0} رخصة سير منتهية و {1} رخصة قيادة منتهية.", r1, r2), "اكتمال الفحص الآلي", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إجراء الفحص الآلي:\n" + ex.Message);
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            try
            {
                if (adapter != null && dt != null)
                {
                    SqlCommandBuilder cb = new SqlCommandBuilder(adapter);
                    adapter.Update(dt);
                    MessageBox.Show("تم حفظ التعديلات بنجاح", "تم التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تعديل البيانات:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRData.CurrentRow == null)
            {
                MessageBox.Show("يرجى تحديد السجل المراد حذفه أولاً");
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا السجل للمركبة؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int vehicleId = Convert.ToInt32(dgvRData.CurrentRow.Cells[0].Value);
                    using (SqlCommand delCmd = new SqlCommand("UPDATE Vehicle SET Vehicle_Stop=1 WHERE Vehicle_Id=" + vehicleId, connection))
                    {
                        delCmd.ExecuteNonQuery();
                    }
                    dgvRData.Rows.RemoveAt(dgvRData.CurrentRow.Index);
                    MessageBox.Show("تم حذف السجل بنجاح", "تم الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء الحذف:\n" + ex.Message);
                }
            }
        }
    }
}
