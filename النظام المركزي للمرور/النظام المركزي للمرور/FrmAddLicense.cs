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
    public partial class FrmAddLicense : Form
    {


        SqlConnection connection;
        SqlCommand cmd;
        SqlCommandBuilder cmdBuilder;
        SqlDataAdapter adapter;
        SqlDataReader dr;
        DataTable dt = new DataTable();

        public FrmAddLicense()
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

        private void txtBDate_Leave(object sender, EventArgs e)
        {
            isDate(dateTimeB, lblBDate);
        }

        private void txtRDate_Leave(object sender, EventArgs e)
        {
            isDate(dateTimeRel, lblRDate);
        }

        private void txtEDate_Leave(object sender, EventArgs e)
        {
            isDate(dateTimeRef, lblEDate);
        }
        bool f;
        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (cmbLType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbLType, "ادخل نوع رخصة القيادة");
                errorProvider1.SetIconAlignment(cmbLType, ErrorIconAlignment.MiddleRight);
                cmbLType.Focus();
                f = false;
            }

            //else if (cmbNum.SelectedIndex < 0)
            //{
            //    errorProvider1.SetError(cmbNum, "ادخل رقم المركبة");
            //    errorProvider1.SetIconAlignment(cmbNum, ErrorIconAlignment.MiddleRight);
            //    cmbNum.Focus();
            //    f = false;
            //}

            else if (cmbCNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCNum, "ادخل رقم المحافظة");
                errorProvider1.SetIconAlignment(cmbCNum, ErrorIconAlignment.MiddleRight);
                cmbCNum.Focus();
                f = false;
            }

            // else if (txtLNum.Text.Length == 0)
            //{
            //    errorProvider1.SetError(txtLNum, "ادخل رقم رخصة القيادة");
            //    errorProvider1.SetIconAlignment(txtLNum, ErrorIconAlignment.MiddleRight);
            //    txtLNum.Focus();
            //    f = false;

            //}

            else if (txtLName.Text.Length == 0)
            {
                errorProvider1.SetError(txtLName, "ادخل اسم صاحب الرخصة");
                errorProvider1.SetIconAlignment(txtLName, ErrorIconAlignment.MiddleRight);
                txtLName.Focus();
                f = false;

            }

            else if (dateTimeB.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeB, " ادخل تاريخ الميلاد");
                errorProvider1.SetIconAlignment(dateTimeB, ErrorIconAlignment.MiddleRight);
                dateTimeB.Focus();
                f = false;

            }

            else if (dateTimeRel.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeRel, "ادخل تاريخ الاصدار");
                errorProvider1.SetIconAlignment(dateTimeRel, ErrorIconAlignment.MiddleRight);
                dateTimeRel.Focus();
                f = false;

            }

            else if (dateTimeRef.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeRef, "ادخل تاريخ التجديد");
                errorProvider1.SetIconAlignment(dateTimeRef, ErrorIconAlignment.MiddleRight);
                dateTimeRef.Focus();
                f = false;

            }

            else if (txtPhon.Text.Length == 0)
            {
                errorProvider1.SetError(txtPhon, "ادخل رقم الهاتف");
                errorProvider1.SetIconAlignment(txtPhon, ErrorIconAlignment.MiddleRight);
                txtPhon.Focus();
                f = false;

            }

            else if (cmbSex.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbSex, "ادخل الجنس");
                errorProvider1.SetIconAlignment(cmbSex, ErrorIconAlignment.MiddleRight);
                cmbSex.Focus();
                f = false;
            }
            else if (txtAddress.Text.Length == 0)
            {
                errorProvider1.SetError(txtAddress, "ادخل العنوان");
                errorProvider1.SetIconAlignment(txtAddress, ErrorIconAlignment.MiddleRight);
                txtAddress.Focus();
                f = false;

            }
            
            else
                f = true;

            if (f && lblLNum.Text.Length == 0 && lblBDate.Text.Length == 0 && lblRDate.Text.Length == 0 && lblEDate.Text.Length == 0 && lblPhon.Text.Length == 0)
            {
                try
                {
                    string Qury = "insert into DriverLicenses1(LicenseOwnerName,Gender_Id,Address,License_Id,LicenseOwnerBirthDate,LicenseReleasingDate,LicenseRefreshDate,Phone,Province_Id)select '" + txtLName.Text + "',Gender_Id,'" + txtAddress.Text + "',DriverLicense_Id,'" + dateTimeB.Text + "','" + dateTimeRel.Text + "','" + dateTimeRef.Text + "','" + txtPhon.Text + "',Province_Id from Gender,DriverLicense,Province where Gender.Gender='" + cmbSex.Text + "'and DriverLicense.DriverLicenseType='" + cmbLType.Text + "' and Province.ProvinceName='" + cmbCNum.Text + "'";
                    
                    
                    //values('" + txtLName.Text + "','" + cmbSex.Text + "','" + txtAddress.Text + "','" + cmbLType.Text + "','" + dateTimeB.Text + "','" + dateTimeRel.Text + "','" + dateTimeRef.Text + "','" + txtPhon.Text + "','" + cmbCNum.Text + "')";
                    cmd = new SqlCommand(Qury, connection);
                    cmd.ExecuteNonQuery();

                    string query = "select * from DriverLicenses1";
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
                        var qruery = dt.Compute("MAX(DriverLicense_Id)", null);
                        Id = int.Parse(qruery.ToString());
                        txtLNum.Text = Id.ToString();
                        //a = int.Parse(Id.ToString());
                    }

                    string qu = "set dateformat ymd insert into log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + Id + "','DriverLicenses1','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                    cmd = new SqlCommand(qu, connection);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("تم الحفظ");


                }
                catch
                {
                    MessageBox.Show("تاكد من ادخال البيانات وخصوصا التاريخ");
                }

            }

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

        private void txtLNum_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtLNum, lblLNum);
        }

        private void txtPhon_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtPhon, lblPhon);
        }

        private void FrmAddLicense_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }


            string Query4 = "select Gender from Gender";
            SqlCommand cmd4 = new SqlCommand(Query4, connection);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                cmbSex.Items.Add(reader4["Gender"].ToString());
            }
            reader4.Close();


            string Query2 = "select ProvinceName from Province";
            SqlCommand cmd3 = new SqlCommand(Query2, connection);
            SqlDataReader reader2 = cmd3.ExecuteReader();
            while (reader2.Read())
            {
                cmbCNum.Items.Add(reader2["ProvinceName"].ToString());
            }
            reader2.Close();

            //string Query1 = "select Vehicle_Id from Vehicle";
            //SqlCommand cmd2 = new SqlCommand(Query1, connection);
            //SqlDataReader reader3 = cmd2.ExecuteReader();
            //while (reader3.Read())
            //{
            //    cmbNum.Items.Add(reader3["Vehicle_Id"].ToString());
            //}
            //reader3.Close();

            string Query3 = "select DriverLicenseType from DriverLicense";
            SqlCommand cmd1 = new SqlCommand(Query3, connection);
            SqlDataReader reader1 = cmd1.ExecuteReader();
            while (reader1.Read())
            {
                cmbLType.Items.Add(reader1["DriverLicenseType"].ToString());
            }
            reader1.Close();


        }

      

    }
}
