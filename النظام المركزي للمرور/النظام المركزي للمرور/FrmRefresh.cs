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
    public partial class FrmRefresh : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;
        SqlDataReader dr;

        public FrmRefresh()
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

        private void FrmRefresh_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            string Query = "select DISTINCT Vehicle_Id from Vehicle where Vehicle_Stop=0";
            SqlCommand cmd1 = new SqlCommand(Query, connection);
            SqlDataReader reader = cmd1.ExecuteReader();
            cmbVNum1.Items.Clear();
            while (reader.Read())
            {
                cmbVNum1.Items.Add(reader["Vehicle_Id"].ToString());
            }
            reader.Close();

            string Query1 = "select DISTINCT DriverLicense_Id from DriverLicenses1";
            SqlCommand cmd2 = new SqlCommand(Query1, connection);
            SqlDataReader reader1 = cmd2.ExecuteReader();
            cmbVNum2.Items.Clear();
            while (reader1.Read())
            {
                cmbVNum2.Items.Add(reader1["DriverLicense_Id"].ToString());
            }
            reader1.Close();
        }
        bool f;
        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (cmbLicenseType.SelectedIndex == 0 && cmbVNum1.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbVNum1, "ادخل رقم المركبة");
                errorProvider1.SetIconAlignment(cmbVNum1, ErrorIconAlignment.MiddleLeft);
                cmbVNum1.Focus();
                f = false;
            }
            else if (cmbLicenseType.SelectedIndex == 0 && dateTimeEndPasRef.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeEndPasRef, "ادخل التاريخ");
                errorProvider1.SetIconAlignment(dateTimeEndPasRef, ErrorIconAlignment.MiddleLeft);
                dateTimeEndPasRef.Focus();
                f = false;
            }


            else if (cmbLicenseType.SelectedIndex == 1 && cmbVNum2.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbVNum2, "ادخل نوع الرخصة");
                errorProvider1.SetIconAlignment(cmbVNum2, ErrorIconAlignment.MiddleLeft);
                cmbVNum2.Focus();
                f = false;
            }
            else if (cmbLicenseType.SelectedIndex == 1 && dateTimePasRef.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimePasRef, "ادخل التاريخ");
                errorProvider1.SetIconAlignment(dateTimePasRef, ErrorIconAlignment.MiddleLeft);
                dateTimePasRef.Focus();
                f = false;
            }
            else
                f = true;
           
            if (cmbLicenseType.SelectedIndex == 0&& f==true) 
            {
                string Query1 = "update Vehicle set PassableLicenseRefrshDate='" + dateTimePasRef.Text + "'Where Vehicle_Id=" + cmbVNum1.Text;
                cmd = new SqlCommand(Query1, connection);
                cmd.ExecuteNonQuery();

                string qu = "set dateformat dmy insert into log (Device_Id,UpdatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + cmbVNum1.Text + "','Vehicle(RefreshPassableLicense)','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();
            }

            else if (cmbLicenseType.SelectedIndex == 1&& f==true)
                {
                    string Qury = "update DriverLicenses1 set LicenseRefreshDate='" + dateTimeLicRef.Text + "'Where DriverLicense_Id=" + cmbVNum2.Text;
                    cmd = new SqlCommand(Qury, connection);
                    cmd.ExecuteNonQuery();
                    string qu = "set dateformat dmy insert into log (Device_Id,UpdatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + cmbVNum2.Text + "','DriverLicenses1(RefreshLicense)','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                    cmd = new SqlCommand(qu, connection);
                    cmd.ExecuteNonQuery();
                }
            MessageBox.Show("تم الحفظ");


        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     

        private void txtRDate1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbVNum1.Text)) return;
            try
            {
                string Query = "select PassableLicenseType.LicenseValidityType,Vehicle.PassableLicenseRefrshDate,PassableLicenseType.RefrshDrawings from PassableLicenseType,Vehicle where Vehicle.PassableLicenseType_Id=PassableLicenseType.PassableLicenseType_Id and Vehicle.Vehicle_Id=" + cmbVNum1.Text;
                cmd = new SqlCommand(Query, connection);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtLType1.Text = dr["LicenseValidityType"].ToString();
                    dateTimeEndPasRef.Text = dr["PassableLicenseRefrshDate"].ToString();
                    txtMoney1.Text = dr["RefrshDrawings"].ToString();
                }
                dr.Close();

                dateTimeEndPasRef.Text = DateTime.Now.ToShortDateString();
            }
            catch
            {
                if (dr != null && !dr.IsClosed) dr.Close();
            }
        }

        private void txtRDate2_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbVNum2.Text)) return;
            try
            {
                string Query = "select DriverLicense.LicenseValidityType,DriverLicenses1.LicenseRefreshDate,DriverLicense.RefrshDrawings from DriverLicense,DriverLicenses1 where DriverLicense.DriverLicense_Id=DriverLicenses1.License_Id and DriverLicenses1.DriverLicense_Id=" + cmbVNum2.Text;
                cmd = new SqlCommand(Query, connection);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtLType2.Text = dr["LicenseValidityType"].ToString();
                    dateTimeEndLicRef.Text = dr["LicenseRefreshDate"].ToString();
                    txtMoney2.Text = dr["RefrshDrawings"].ToString();
                }
                dr.Close();
                dateTimeEndLicRef.Text = DateTime.Now.ToShortDateString();
            }
            catch
            {
                if (dr != null && !dr.IsClosed) dr.Close();
            }
        }

        private void btndetermine_Click(object sender, EventArgs e)
        {
            if (cmbLicenseType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbLicenseType, "ادخل نوع الرخصة");
                errorProvider1.SetIconAlignment(cmbLicenseType, ErrorIconAlignment.MiddleRight);
                cmbLicenseType.Focus();
                f = false;
            }
            else
            {
                if (cmbLicenseType.SelectedIndex == 0)
                {
                    gbPassableLicense.Enabled = true;
                    gbDriverLicenses.Enabled = false;
                }
                else
                {
                    gbPassableLicense.Enabled = false;
                    gbDriverLicenses.Enabled = true;
                }
            }
        }

        private void cmbVNum1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLicenseType.SelectedIndex == 0)
            {
                string Query = "select PassableLicenseType.LicenseValidityType,Vehicle.PassableLicenseRefrshDate,PassableLicenseType.RefrshDrawings from PassableLicenseType,Vehicle where Vehicle.PassableLicenseType_Id=PassableLicenseType.PassableLicenseType_Id and Vehicle.Vehicle_Id =" + cmbVNum1.Text;
                cmd = new SqlCommand(Query, connection);
                dr = cmd.ExecuteReader();
                dr.Read();
                txtLType1.Text = dr["LicenseValidityType"].ToString();
                dateTimeEndPasRef.Text = dr["PassableLicenseRefrshDate"].ToString();
                txtMoney1.Text = dr["RefrshDrawings"].ToString();
                dr.Close();
            }
           
        }

        private void cmbVNum2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLicenseType.SelectedIndex == 1)
           
            {
                string Query0 = "select DriverLicense.LicenseValidityType,DriverLicenses1.LicenseRefreshDate,DriverLicense.RefrshDrawings from DriverLicense,DriverLicenses1 where DriverLicense.DriverLicense_Id=DriverLicenses1.License_Id and DriverLicenses1.DriverLicense_Id =" + cmbVNum2.Text;
                cmd = new SqlCommand(Query0, connection);
                dr = cmd.ExecuteReader();
                dr.Read();
                txtLType2.Text = dr["LicenseValidityType"].ToString();
                dateTimeEndLicRef.Text = dr["LicenseRefreshDate"].ToString();
                txtMoney2.Text = dr["RefrshDrawings"].ToString();
                dr.Close();
            }
        }

       

      
       
    }
}
