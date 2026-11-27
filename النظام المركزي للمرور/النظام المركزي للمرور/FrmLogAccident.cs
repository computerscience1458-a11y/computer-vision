using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmLogAccident : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;

        public FrmLogAccident()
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

        private void FrmLogAccident_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            try
            {
                string Query = "select Accident.Accident_Id, ISNULL(Vehicle.Vehicle_Id, 0) as Vehicle_Id, ISNULL(Vehicle.VehicleName, '-') as VehicleName, ISNULL(Vehicle.VehicleType, '-') as VehicleType, ISNULL(Vehicle.VehicleColor, '-') as VehicleColor, ISNULL(VehicleOwner.VehicleOwnerName, '-') as VehicleOwnerName, ISNULL(DamagedVehicle.DamagedSize, '-') as DamagedSize, ISNULL(DamagedVehicle.Notice, '-') as DamagedNotice, ISNULL(DamagedPeople.DamagedName, 'لا يوجد إصابات') as DamagedName, ISNULL(DamagedPeople.HealthyState, '-') as HealthyState, ISNULL(CAST(DamagedPeople.Phone as varchar), '-') as Phone, ISNULL(DamagedPeople.Address, '-') as Address, ISNULL(DamagedPeople.Notice, '-') as PeopleNotice, AccidentType.AccidentType, Accident.AccidentDateTime, Accident.AccidentPlace, Province.ProvinceName, ISNULL(Personal_Information.Name, 'مأمور الضبط') as OfficerName, ISNULL(Accident.Notices, '-') as Notices from Accident LEFT JOIN AccidentType ON Accident.AccidentType_Id = AccidentType.AccidentType_Id LEFT JOIN Province ON Accident.Province_Id = Province.Province_Id LEFT JOIN Personal_Information ON Accident.Device_Id = Personal_Information.Device_Id LEFT JOIN DamagedVehicle ON Accident.Accident_Id = DamagedVehicle.Accident_Id LEFT JOIN Vehicle ON DamagedVehicle.Vehicle_Id = Vehicle.Vehicle_Id LEFT JOIN VehicleOwner ON Vehicle.VehicleOwner_Id = VehicleOwner.VehicleOwner_Id LEFT JOIN DamagedPeople ON Accident.Accident_Id = DamagedPeople.Accident_Id";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvLogAccident.DataSource = dt;

                if (dgvLogAccident.Columns.Count >= 19)
                {
                    dgvLogAccident.Columns[0].HeaderText = "رقم الحادث";
                    dgvLogAccident.Columns[1].HeaderText = "رقم المركبة";
                    dgvLogAccident.Columns[2].HeaderText = "اسم المركبة";
                    dgvLogAccident.Columns[3].HeaderText = "نوع المركبة";
                    dgvLogAccident.Columns[4].HeaderText = "لون المركبة";
                    dgvLogAccident.Columns[5].HeaderText = "مالك المركبة";
                    dgvLogAccident.Columns[6].HeaderText = "حجم الضرر";
                    dgvLogAccident.Columns[7].HeaderText = "ملاحظات الضرر";
                    dgvLogAccident.Columns[8].HeaderText = "اسم المتضرر";
                    dgvLogAccident.Columns[9].HeaderText = "الحالة الصحية";
                    dgvLogAccident.Columns[10].HeaderText = "هاتف المتضرر";
                    dgvLogAccident.Columns[11].HeaderText = "عنوان المتضرر";
                    dgvLogAccident.Columns[12].HeaderText = "ملاحظات الإصابة";
                    dgvLogAccident.Columns[13].HeaderText = "نوع الحادث";
                    dgvLogAccident.Columns[14].HeaderText = "تاريخ ووقت الحادث";
                    dgvLogAccident.Columns[15].HeaderText = "مكان الحادث";
                    dgvLogAccident.Columns[16].HeaderText = "المحافظة";
                    dgvLogAccident.Columns[17].HeaderText = "شرطي المرور";
                    dgvLogAccident.Columns[18].HeaderText = "ملاحظات عامة";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في جلب سجل الحوادث:\n" + ex.Message);
            }
        }

        void search1()
        {
            try
            {
                string searchVal = txtSearch.Text.Trim();
                string Query = "select Accident.Accident_Id, ISNULL(Vehicle.Vehicle_Id, 0) as Vehicle_Id, ISNULL(Vehicle.VehicleName, '-') as VehicleName, ISNULL(Vehicle.VehicleType, '-') as VehicleType, ISNULL(Vehicle.VehicleColor, '-') as VehicleColor, ISNULL(VehicleOwner.VehicleOwnerName, '-') as VehicleOwnerName, ISNULL(DamagedVehicle.DamagedSize, '-') as DamagedSize, ISNULL(DamagedVehicle.Notice, '-') as DamagedNotice, ISNULL(DamagedPeople.DamagedName, 'لا يوجد إصابات') as DamagedName, ISNULL(DamagedPeople.HealthyState, '-') as HealthyState, ISNULL(CAST(DamagedPeople.Phone as varchar), '-') as Phone, ISNULL(DamagedPeople.Address, '-') as Address, ISNULL(DamagedPeople.Notice, '-') as PeopleNotice, AccidentType.AccidentType, Accident.AccidentDateTime, Accident.AccidentPlace, Province.ProvinceName, ISNULL(Personal_Information.Name, 'مأمور الضبط') as OfficerName, ISNULL(Accident.Notices, '-') as Notices from Accident LEFT JOIN AccidentType ON Accident.AccidentType_Id = AccidentType.AccidentType_Id LEFT JOIN Province ON Accident.Province_Id = Province.Province_Id LEFT JOIN Personal_Information ON Accident.Device_Id = Personal_Information.Device_Id LEFT JOIN DamagedVehicle ON Accident.Accident_Id = DamagedVehicle.Accident_Id LEFT JOIN Vehicle ON DamagedVehicle.Vehicle_Id = Vehicle.Vehicle_Id LEFT JOIN VehicleOwner ON Vehicle.VehicleOwner_Id = VehicleOwner.VehicleOwner_Id LEFT JOIN DamagedPeople ON Accident.Accident_Id = DamagedPeople.Accident_Id WHERE CAST(Accident.Accident_Id as varchar) LIKE '%" + searchVal + "%' OR CAST(ISNULL(Vehicle.Vehicle_Id, 0) as varchar) LIKE '%" + searchVal + "%' OR ISNULL(Vehicle.VehicleName, '') LIKE '%" + searchVal + "%'";
                cmd = new SqlCommand(Query, connection);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dgvLogAccident.DataSource = dt;
            }
            catch
            {
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            search1();
        }

        private void txtDName_TextChanged(object sender, EventArgs e)
        {
            search1();
        }
    }
}
