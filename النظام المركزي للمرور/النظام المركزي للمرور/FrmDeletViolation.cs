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
    public partial class FrmDeletViolation : Form
    {

        SqlConnection connection;
        SqlCommand cmd;
        SqlDataReader dr;
        DataTable dt = new DataTable();
        DataSet ds;
        int i = 0;

        public FrmDeletViolation()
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

        private void txtMoney_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtMoney, lblPaidMoney);
        }

        private void txtTotalMoney_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtTotalMoney, lblTotalMoney);
        }

        private void txtRemain_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            IsValid(txtRemain, lblRemain);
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
        bool f;
        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (cmbVNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbVNum, "ادخل رقم المركبة");
                errorProvider1.SetIconAlignment(cmbVNum, ErrorIconAlignment.MiddleRight);
                cmbVNum.Focus();
                f = false;
            }

            
            else if (cmbCNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCNum, "ادخل رقم المحافظة");
                errorProvider1.SetIconAlignment(cmbCNum, ErrorIconAlignment.MiddleRight);
                cmbCNum.Focus();
                f = false;
            }

          
            else if (dateTimePayment.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimePayment, "ادخل التاريخ");
                errorProvider1.SetIconAlignment(dateTimePayment, ErrorIconAlignment.MiddleRight);
                dateTimePayment.Focus();
                f = false;

            }

            else if (txtMoney.Text.Length == 0)
            {
                errorProvider1.SetError(txtMoney, "ادخل المبلغ المستحق");
                errorProvider1.SetIconAlignment(txtMoney, ErrorIconAlignment.MiddleRight);
                txtMoney.Focus();
                f = false;

            }

            else if (txtTotalMoney.Text.Length == 0)
            {
                errorProvider1.SetError(txtTotalMoney, "ادخل المبلغ الاجمالي");
                errorProvider1.SetIconAlignment(txtTotalMoney, ErrorIconAlignment.MiddleRight);
                txtTotalMoney.Focus();
                f = false;

            }
            else if (txtRemain.Text.Length == 0)
            {
                errorProvider1.SetError(txtRemain, "ادخل الباقي");
                errorProvider1.SetIconAlignment(txtRemain, ErrorIconAlignment.MiddleRight);
                txtRemain.Focus();
                f = false;

            }

            else
                f = true;

            if (f && lblDate.Text.Length == 0 && lblPaidMoney.Text.Length == 0 && lblRemain.Text.Length == 0 && lblTotalMoney.Text.Length == 0)
            {
                try{
                    string Qury = "update VehicleViolation set  PaymentDateTime='" + dateTimePayment.Text + "',PaymentProvince_Id=(select  Province_Id from Province where  ProvinceName='" + cmbCNum.Text + "'),PaymentMoney='" + txtMoney.Text + "',Remaining='" + txtRemain.Text + "',Violation_Stop=" + 1 + " where Vehicle_Id=" + cmbVNum.Text + " and Violation_Stop=" + 0;
                    cmd = new SqlCommand(Qury, connection);
                    cmd.ExecuteNonQuery();

                    string Q = "update Checkup set Checkup_Stop=" + 1 + " where CheckupType_Id=1 and Vehicle_Id=" + cmbVNum.Text;
                    cmd = new SqlCommand(Q, connection);
                    cmd.ExecuteNonQuery();

                    string qu = "set dateformat dmy insert into log (Device_Id,DeletedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + cmbVNum.Text + "','VehicleViolation*','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                    cmd = new SqlCommand(qu, connection);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم الحذف بنجاح");



                }
                catch
                {
                    MessageBox.Show("تاكد من ادخال البيانات وخصوصا الوقت");
                }
            }
        }

        private void txtDate_Leave(object sender, EventArgs e)
        {
            lblDate.Text = "";
            try
            {
                Convert.ToDateTime(dateTimePayment.Text);
            }
            catch
            {

                lblDate.Text = "ادخل صيغة تاريخ ";
                dateTimePayment.Focus();
                //dateTimePayment.SelectAll();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmDeletViolation_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            string Query = "select DISTINCT VehicleViolation.Vehicle_Id from Vehicle,VehicleViolation where VehicleViolation.Vehicle_Id=Vehicle.Vehicle_Id and Vehicle.Vehicle_Stop=0 and  Violation_Stop=" + 0;
            SqlCommand cmd1 = new SqlCommand(Query, connection);
            SqlDataReader reader = cmd1.ExecuteReader();
            while (reader.Read())
            {
                cmbVNum.Items.Add(reader["Vehicle_Id"].ToString());
            }
            reader.Close();

            string Query2 = "select ProvinceName from Province";
            SqlCommand cmd3 = new SqlCommand(Query2, connection);
            SqlDataReader reader2 = cmd3.ExecuteReader();
            while (reader2.Read())
            {
                cmbCNum.Items.Add(reader2["ProvinceName"].ToString());
            }
            reader2.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            FrmViewViolation ob = new FrmViewViolation();
            ob.ShowDialog();

        }

        private void cmbVNum_SelectedIndexChanged(object sender, EventArgs e)
        {
            int vId;
            if (int.TryParse(cmbVNum.Text, out vId))
            {
                Properties.Settings.Default.x = vId;
            }
            btnView.Enabled = true;
        }

        private void cmbVNum_Leave(object sender, EventArgs e)
        {
            if (cmbVNum.Text != "")
            {
                btnView.Enabled = true;
            }
            else
            {
                btnView.Enabled = false;
            }
            
        }

        private void txtDate_Enter(object sender, EventArgs e)
        {
            //txtDate.Text = DateTime.Now.ToString();
        }

  

     


     

        
    }
}
