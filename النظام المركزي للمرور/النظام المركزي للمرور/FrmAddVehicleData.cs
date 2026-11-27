using System;
using System.IO;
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
    public partial class FrmAddVehicleData : Form
    {

        SqlConnection connection;
        SqlCommand cmd;
        SqlCommandBuilder cmdBuilder;
        SqlDataReader dr;
        SqlDataAdapter adapter;
        DataTable dt = new DataTable();

        public FrmAddVehicleData()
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

        private void txtVNum_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtVNum, lblVNum);
        }

        private void txtNum_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtNum, lblNum);


        }


        void IsValid(TextBox a, Label b)
        {

            b.Text = "";
            try
            {
                Convert.ToInt32(a.Text);
            }
            catch
            {

                b.Text = "ادخل ارقام فقط";
                a.Focus();
                a.SelectAll();

            }
        }

        private void txtLDate_Leave(object sender, EventArgs e)
        {
            isDate(dateTimeRel, lblBLDate);
        }

        void isDate(DateTimePicker a, Label b)
        {
            b.Text = "";
            try
            {
                Convert.ToDateTime(a.Text);
            }
            catch
            {

                b.Text = "ادخل صيغة تاريخ ";
                a.Focus();
                //a.SelectAll();

            }
        }

        bool f;
        int a;
        int OwnerId;
        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (cmbVType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbVType, "ادخل نوع المركبة");
                errorProvider1.SetIconAlignment(cmbVType, ErrorIconAlignment.MiddleLeft);
                cmbVType.Focus();
                f = false;
            }

            else if (cmbMType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbMType, "ادخل نوع صناعة المركبة");
                errorProvider1.SetIconAlignment(cmbMType, ErrorIconAlignment.MiddleLeft);
                cmbMType.Focus();
                f = false;
            }

            else if (txtVName.Text=="")
            {
                errorProvider1.SetError(txtVName, "ادخل اسم المركبة");
                errorProvider1.SetIconAlignment(txtVName, ErrorIconAlignment.MiddleLeft);
                txtVName.Focus();
                f = false;
            }

            else if (cmbBType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbBType, "ادخل نوع لوحةالمركبة");
                errorProvider1.SetIconAlignment(cmbBType, ErrorIconAlignment.MiddleLeft);
                cmbBType.Focus();
                f = false;
            }

            else if (cmbColor.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbColor, "ادخل لون المركبة");
                errorProvider1.SetIconAlignment(cmbColor, ErrorIconAlignment.MiddleLeft);
                cmbColor.Focus();
                f = false;
            }

            else if (cmbLicnseNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbLicnseNum, "ادخل رقم رخصة القيادة");
                errorProvider1.SetIconAlignment(cmbLicnseNum, ErrorIconAlignment.MiddleLeft);
                cmbLicnseNum.Focus();
                f = false;
            }


            else if (cmbCNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCNum, "ادخل المحافظة");
                errorProvider1.SetIconAlignment(cmbCNum, ErrorIconAlignment.MiddleLeft);
                cmbCNum.Focus();
                f = false;
            }

            //else if (txtVNum.Text.Length == 0)
            //{
            //    errorProvider1.SetError(txtVNum, "ادخل رقم المركبة");
            //    errorProvider1.SetIconAlignment(txtVNum, ErrorIconAlignment.MiddleLeft);
            //    txtVNum.Focus();
            //    f = false;

            //}

            else if (dateTimeRel.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeRel, "ادخل تاريخ اصدار رخصة السير");
                errorProvider1.SetIconAlignment(dateTimeRel, ErrorIconAlignment.MiddleLeft);
                dateTimeRel.Focus();
                f = false;

            }


            else if (cmbPType.SelectedIndex <0)
            {
                errorProvider1.SetError(cmbPType, "ادخل نوع رخصة السير");
                errorProvider1.SetIconAlignment(cmbPType, ErrorIconAlignment.MiddleLeft);
                cmbPType.Focus();
                f = false;

            }

            else if (dateTimeRef.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeRef, "ادخل تاريخ تجديد رخصة السير");
                errorProvider1.SetIconAlignment(dateTimeRef, ErrorIconAlignment.MiddleLeft);
                dateTimeRef.Focus();
                f = false;

            }

            //else if (txtNum.Text.Length == 0)
            //{
            //    errorProvider1.SetError(txtNum, "ادخل رقم المالك");
            //    errorProvider1.SetIconAlignment(txtNum, ErrorIconAlignment.MiddleLeft);
            //    txtNum.Focus();
            //    f = false;

            //}

            else if (cmbSex.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbSex, "ادخل الجنس");
                errorProvider1.SetIconAlignment(cmbSex, ErrorIconAlignment.MiddleLeft);
                cmbSex.Focus();
                f = false;

            }

            else if (txtName.Text.Length == 0)
            {
                errorProvider1.SetError(txtName, "ادخل اسم المالك");
                errorProvider1.SetIconAlignment(txtName, ErrorIconAlignment.MiddleLeft);
                txtName.Focus();
                f = false;

            }

            else if (txtAddress.Text.Length == 0)
            {
                errorProvider1.SetError(txtAddress, "ادخل عنوان المالك");
                errorProvider1.SetIconAlignment(txtAddress, ErrorIconAlignment.MiddleLeft);
                txtAddress.Focus();
                f = false;

            }

            else if (txtPhon.Text.Length == 0)
            {
                errorProvider1.SetError(txtPhon, "ادخل رقم الهاتف");
                errorProvider1.SetIconAlignment(txtPhon, ErrorIconAlignment.MiddleLeft);
                txtPhon.Focus();
                f = false;

            }



            else
                f = true;

            if (f && lblVNum.Text.Length == 0 && lblBLDate.Text.Length == 0 && lblBLDate.Text.Length == 0 && lblNum.Text.Length == 0)
            {
                try
                {
                    byte[] img = ReadImageBytes(ownerImgLoc);

                    string Qury1 = "insert into VehicleOwner (VehicleOwnerName,DriverLicense_Id,Province_Id,Gender_Id,Phone,Address,VehicleOwnerImage)select '" + txtName.Text + "'," + cmbLicnseNum.Text + ",Province_Id,Gender_Id,'" + txtPhon.Text + "','" + txtAddress.Text + "',@img from Province,Gender where Province.ProvinceName='" + cmbCNum.Text + "'and Gender.Gender='" + cmbSex.Text + "'"; 
 
                cmd = new SqlCommand(Qury1, connection);
                cmd.Parameters.Add(new SqlParameter("@img", img));
                cmd.ExecuteNonQuery();

                string query1 = "select * from VehicleOwner";
                cmd = new SqlCommand(query1, connection);
                adapter = new SqlDataAdapter(cmd);
                cmdBuilder = new SqlCommandBuilder(adapter);
                dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count == 0)
                {
                    OwnerId = 1;
                }
                else
                {
                    var qruery = dt.Compute("MAX(VehicleOwner_Id)", null);
                    OwnerId = int.Parse(qruery.ToString());
                    txtNum.Text = OwnerId.ToString();
                    a = int.Parse(OwnerId.ToString());
                }}
                     catch
                {
                    MessageBox.Show("تاكد من ادخال البيانات وخصوصا الوقت");
                }
                  
                  try
                {
                    byte[] img = ReadImageBytes(vehicleImgLoc);

                    string Qury = "insert into Vehicle(VehicleType,VehicleManufactureType,VehicleName,VehiclePainting_Id,VehicleColor,PassableLicenseReleasingDate,PassableLicenseType_Id,PassableLicenseRefrshDate,VehicleOwner_Id,License_Id,VehicleImage,Vehicle_Stop)select '" + cmbVType.Text + "','" + cmbMType.Text + "','" + txtVName.Text + "',VehiclePainting_Id,'" + cmbColor.Text + "','" + dateTimeRel.Text + "',PassableLicenseType_Id,'" + dateTimeRef.Text + "','" + a + "'," + cmbLicnseNum.Text + ",@img,0 from PassableLicenseType,VehiclePainting where VehiclePainting.VehiclePaintingType='" + cmbBType.Text + "' and PassableLicenseType.PassableLicenseType='" + cmbPType.Text + "'";

                      
                      //values('" + cmbVType.Text + "','" + cmbMType.Text + "','" + txtVName.Text + "','" + cmbBType.Text + "','" + cmbColor.Text + "','" + dateTimeRel.Text + "','" + cmbPType.Text + "','" + dateTimeRef.Text + "','" + a + "','" + cmbLicnseNum.Text + "')";

                cmd = new SqlCommand(Qury, connection);
                cmd.Parameters.Add(new SqlParameter("@img",img));
                cmd.ExecuteNonQuery();

                    string query = "select * from Vehicle";
                    cmd = new SqlCommand(query, connection);
                    adapter = new SqlDataAdapter(cmd);
                    cmdBuilder = new SqlCommandBuilder(adapter);
                    dt = new DataTable();
                    adapter.Fill(dt);
                    int Id;
                    if (dt.Rows.Count == 0)
                    {
                        Id = 1;
                    }
                    else
                    {
                        var qruery = dt.Compute("MAX(Vehicle_Id)", null);
                        Id = int.Parse(qruery.ToString()) ;
                        txtVNum.Text = Id.ToString();
                        a = int.Parse(Id.ToString());
                    }
                    string qu = "set dateformat dmy insert into log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + Id + "/" + OwnerId + "','Vehicle/VehicleOwner','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                    cmd = new SqlCommand(qu, connection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم الحفظ");

                }
                  catch
                  {
                      MessageBox.Show("تاكد من ادخال البيانات وخصوصا الوقت");
                  }
            }


        }

        private void FrmAddVehicleData_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }


            string Query = "select VehiclePaintingType from VehiclePainting";
            SqlCommand cmd = new SqlCommand(Query, connection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cmbBType.Items.Add(reader["VehiclePaintingType"].ToString());
            }
            reader.Close();

            string Query1 = "select ProvinceName from Province";
            SqlCommand cmd1 = new SqlCommand(Query1, connection);
            SqlDataReader reader1 = cmd1.ExecuteReader();
            while (reader1.Read())
            {
                cmbCNum.Items.Add(reader1["ProvinceName"].ToString());
            }
            reader1.Close();

            string Query2 = "select DriverLicense_Id from DriverLicenses1";
            SqlCommand cmd2 = new SqlCommand(Query2, connection);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                cmbLicnseNum.Items.Add(reader2["DriverLicense_Id"].ToString());
            }
            reader2.Close();

            string Query3 = "select PassableLicenseType from PassableLicenseType";
            SqlCommand cmd3 = new SqlCommand(Query3, connection);
            SqlDataReader reader3 = cmd3.ExecuteReader();
            while (reader3.Read())
            {
                cmbPType.Items.Add(reader3["PassableLicenseType"].ToString());
            }
            reader3.Close();

            string Query4 = "select Gender from Gender";
            SqlCommand cmd4 = new SqlCommand(Query4, connection);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                cmbSex.Items.Add(reader4["Gender"].ToString());
            }
            reader4.Close();


        }


        private void txtELDate_Leave(object sender, EventArgs e)
        {
            isDate(dateTimeRel, lblELDate);

        }

        private string max(string SQL)
        {
            int x = 0;
            SqlCommand cmd = new SqlCommand(SQL, connection);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (x < Int32.Parse(dr[0].ToString()))
                    x = Int32.Parse(dr[0].ToString());
            }
            x++;
            return x.ToString();
        }

        private void cmbVType_SelectedIndexChanged(object sender, EventArgs e)
        {

            //string[] a = { "سنتافي", "توسان" };
            //string[] b = { "رافور", "برادو" };
            //if (cmbMType.SelectedIndex == 0 && cmbVType.SelectedIndex == 0)
            //{
            //    cmbName.Items.AddRange(a);

            //    if (cmbMType.SelectedIndex == 1 && cmbVType.SelectedIndex == 0)
            //    {
            //        cmbName.Items.AddRange(b);

            //    }




            //}
        }
        string vehicleImgLoc = "";
        string ownerImgLoc = "";

        private byte[] ReadImageBytes(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return new byte[0];
            }
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    return br.ReadBytes((int)fs.Length);
                }
            }
            catch
            {
                return new byte[0];
            }
        }

        private void btnBrows_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "JPG Files(*.jpg)|*.jpg|PNG Files (*.png)|*.png|All Files (*.*)|*.*";
                dlg.Title = "Choose Vehicle Picture";
                if (dlg.ShowDialog() == DialogResult.OK) 
                {
                    vehicleImgLoc = dlg.FileName;
                    picVehicle.ImageLocation = vehicleImgLoc;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBrowse1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "JPG Files(*.jpg)|*.jpg|PNG Files (*.png)|*.png|All Files (*.*)|*.*";
                dlg.Title = "Choose VehicleOwner Picture";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ownerImgLoc = dlg.FileName;
                    picOwner.ImageLocation = ownerImgLoc;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtPhon_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtPhon, lblNum);
        }
    }
}

