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
    public partial class FrmAddComplaint : Form
    {

        SqlConnection connection;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlCommandBuilder cmdBuilder;
        SqlDataAdapter adapter;
        DataTable dt = new DataTable();
        DataSet ds;
        int i = 0;

        public FrmAddComplaint()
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
            IsValid(txtMoney, lblMoney);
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

            if (cmbN.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbN, "ادخل رقم المركبة");
                errorProvider1.SetIconAlignment(cmbN, ErrorIconAlignment.MiddleLeft);
                cmbN.Focus();
                f = false;
            }
            else if (cmbCNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCNum, "ادخل المحافظة");
                errorProvider1.SetIconAlignment(cmbCNum, ErrorIconAlignment.MiddleLeft);
                cmbCNum.Focus();
                f = false;
            }


            else if (cmbComplaintType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbComplaintType, "ادخل نوع المخالفة");
                errorProvider1.SetIconAlignment(cmbComplaintType, ErrorIconAlignment.MiddleLeft);
                cmbComplaintType.Focus();
                f = false;
            }

            else if ( dateTimeComplaint.Value.ToString()=="")
            {
                errorProvider1.SetError(dateTimeComplaint, "ادخل التاريخ");
                errorProvider1.SetIconAlignment(dateTimeComplaint, ErrorIconAlignment.MiddleLeft);
                dateTimeComplaint.Focus();
                f = false;

            }


            else if (txtMoney.Text.Length == 0)
            {
                errorProvider1.SetError(txtMoney, "ادخل المبلغ المستحق");
                errorProvider1.SetIconAlignment(txtMoney, ErrorIconAlignment.MiddleLeft);
                txtMoney.Focus();
                f = false;

            }

            else if (txtComplaint.Text.Length == 0)
            {
                errorProvider1.SetError(txtComplaint, "ادخل الشكوى");
                errorProvider1.SetIconAlignment(txtComplaint, ErrorIconAlignment.MiddleLeft);
                txtComplaint.Focus();
                f = false;

            }

            else
            {
                f = true;

                gbProcess.Enabled = true;
                btnVeiw.Enabled = false;
                gbData.Enabled = false;

            }

        }

        private void txtDate_Leave(object sender, EventArgs e)
        {
            lblDate.Text = "";
            try
            {
                Convert.ToDateTime(dateTimeComplaint.Text);
            }
            catch
            {

                lblDate.Text = "ادخل صيغة تاريخ ";
                dateTimeComplaint.Focus();
                //dateTimeComplaint.SelectAll();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmAddComplaint_Load(object sender, EventArgs e)
        {
            ds = new DataSet();
            
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            string Query = "select DISTINCT Vehicle_Id from Vehicle where Vehicle_Stop=0";
            SqlCommand cmd1 = new SqlCommand(Query, connection);
            SqlDataReader reader = cmd1.ExecuteReader();
            while (reader.Read())
            {
                cmbN.Items.Add(reader["Vehicle_Id"].ToString());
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

            string Query3 = "select ComplaintType from ComplaintType";
            SqlCommand cmd2 = new SqlCommand(Query3, connection);
            SqlDataReader reader1 = cmd2.ExecuteReader();
            while (reader1.Read())
            {
                cmbComplaintType.Items.Add(reader1["ComplaintType"].ToString());
            }
            reader1.Close();
         
        }

        private void txtDate_Enter(object sender, EventArgs e)
        {
            //dateTimeComplaint.Text = DateTime.Now.ToString();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        string CId = null;
        DateTime dti;
        private void btnVeiw_Click(object sender, EventArgs e)
        {
            dti = dateTimeComplaint.Value;

            if (cmbN.SelectedIndex < 0)
            {
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
                cmbN.Focus();
            }

            else
            {
                try
                {
                    ds.Clear();
                    i = 0;
                    string Qury = "select Complaint.Complaint_Id,ComplaintType.ComplaintType,Complaint.ComplainantName,Complaint.ComplaintDateTime,Complaint.Complaint, Province.ProvinceName,Complaint.PaymentMoney from Complaint,ComplaintType,Province where Complaint.ComplaintType_Id=ComplaintType.ComplaintType_Id and Complaint.Province_Id=Province.Province_Id and Complaint.Vehicle_Id=" + cmbN.Text + " and Complaint_Stop=" + 0;
                    cmd = new SqlCommand(Qury, connection);
                    if (connection.State != ConnectionState.Open)
                        connection.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        CId = dr["Complaint_Id"].ToString();
                        cmbComplaintType.Text = dr["ComplaintType"].ToString();
                        txtName.Text = dr["ComplainantName"].ToString();
                        dateTimeComplaint.Text = dr["ComplaintDateTime"].ToString();
                        txtComplaint.Text = dr["Complaint"].ToString();
                        cmbCNum.Text = dr["ProvinceName"].ToString();
                        txtMoney.Text = dr["PaymentMoney"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("لا يوجد شكاوى على هذه المركبة");
                    }
                    dr.Close();
                }
                catch
                {
                    MessageBox.Show("لا يوجد شكاوى على هذه المركبة");
                }

                string Q = "select Complaint.Complaint_Id,ComplaintType.ComplaintType,Complaint.ComplainantName,Complaint.ComplaintDateTime,Complaint.Complaint, Province.ProvinceName,Complaint.PaymentMoney from Complaint,ComplaintType,Province where Complaint.ComplaintType_Id=ComplaintType.ComplaintType_Id and Complaint.Province_Id=Province.Province_Id and Vehicle_Id=" + cmbN.Text + " and Complaint_Stop=" + 0;
                if (connection.State==ConnectionState.Closed)
                    connection.Open();
                cmd = new SqlCommand(Q, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds, "Complaint");
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;

            }
         
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            //try
            //{
                string Qury = "insert into Complaint (ComplaintType_Id,Vehicle_Id,ComplainantName,ComplaintDateTime,Complaint,Province_Id,PaymentMoney,Complaint_Stop) select ComplaintType_Id,'" + cmbN.Text + "','" + txtName.Text + "','" + dateTimeComplaint.Text + "','" + txtComplaint.Text + "',Province_Id,'" + txtMoney.Text + "',0 from ComplaintType,Province where ComplaintType='" + cmbComplaintType.Text + "' and ProvinceName='" + cmbCNum.Text + "'";
                //values('" + cmbN.Text + "','" + cmbComplaintType.Text + "','" + txtName.Text + "','" + dateTimeComplaint.Text + "','" + txtComplaint.Text + "','" + cmbCNum.Text + "','" + txtMoney.Text + "','" + 0 + "')";
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                cmd = new SqlCommand(Qury, connection);
                cmd.ExecuteNonQuery();
                int x;
                if (cmbComplaintType.SelectedIndex == 0)
                    x = 4;
                else
                    x = 5;
                string Q = "insert into Checkup (Vehicle_Id,CheckupType_Id,Checkup_Stop) values (" + cmbN.Text + "," + x + " ,0)"; 
                cmd = new SqlCommand(Q, connection);
                cmd.ExecuteNonQuery();
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;


                string query = "select * from Complaint";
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
                    var qruery = dt.Compute("MAX(Complaint_Id)", null);
                    Id = int.Parse(qruery.ToString());
                    //txtLNum.Text = Id.ToString();
                    //a = int.Parse(Id.ToString());
                }
                string qu = "set dateformat dmy insert into log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + Id + "','Complaint','" +  Properties.Settings.Default.b+ "','" + DateTime.Now.ToShortDateString()+ "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();
            //}
            //catch
            //{
            //    MessageBox.Show("تاكد من ادخال البيانات وخصوصا الوقت");
            //    gbProcess.Enabled = false;
            //    btnVeiw.Enabled = true;
            //    gbData.Enabled = true;
            //}
        }

       
        private void btnUpdate_Click(object sender, EventArgs e)
        {

            try
            {
              
                string Qury = "update Complaint set ComplaintType_Id=(select ComplaintType_Id from ComplaintType where ComplaintType='" + cmbComplaintType.Text + "'),ComplainantName='" + txtName.Text + "',ComplaintDateTime='" + dateTimeComplaint.Text + "',Complaint='" + txtComplaint.Text + "',Province_Id=(select  Province_Id from Province where  ProvinceName='" + cmbCNum.Text + "'),PaymentMoney='" + txtMoney.Text + "'Where  Complaint_Id=" + CId;
               
                cmd = new SqlCommand(Qury, connection);
                cmd.ExecuteNonQuery();

                string qu = "set dateformat dmy insert into log (Device_Id,UpdatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + CId + "','Complaint','" +  Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
            }
            catch
            {
                MessageBox.Show("تاكد من ادخال البيانات وخصوصا الوقت");
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
            }
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
           
            string Qury = "update Complaint set Complaint_Stop=" + 1 + " where Complaint_Id=" + CId;
            cmd = new SqlCommand(Qury, connection);
            cmd.ExecuteNonQuery();


            string qu = "set dateformat dmy insert into log (Device_Id,DeletedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + CId + "','Complaint','" +  Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
            cmd = new SqlCommand(qu, connection);
            cmd.ExecuteNonQuery();


            cmbN.Text = "";
            cmbComplaintType.Text = "";
            txtName.Text = "";
            dateTimeComplaint.Text = "";
            txtComplaint.Text = "";
            cmbCNum.Text = "";
            txtMoney.Text = "";

            gbProcess.Enabled = false;
            btnVeiw.Enabled = true;
            gbData.Enabled = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            gbProcess.Enabled = false;
            btnVeiw.Enabled = true;
            gbData.Enabled = true;
            cmbN.Text = null;
            cmbComplaintType.Text = null;
            txtName.Text = null;
            dateTimeComplaint.Text = null;
            txtComplaint.Text = null;
            cmbCNum.Text = null;
            txtMoney.Text = null;
        }

        private void btnBefore_Click(object sender, EventArgs e)
        {try{
            if (cmbN.Text != "" && cmbComplaintType.Text != "")
            {
                if (i != 0)
                {
                    i--;
                    CId = ds.Tables[0].Rows[i][0].ToString();
                    cmbComplaintType.Text = ds.Tables[0].Rows[i][1].ToString();
                    txtName.Text = ds.Tables[0].Rows[i][2].ToString();
                    dateTimeComplaint.Text = ds.Tables[0].Rows[i][3].ToString();
                    txtComplaint.Text = ds.Tables[0].Rows[i][4].ToString();
                    cmbCNum.Text = ds.Tables[0].Rows[i][5].ToString();
                    txtMoney.Text = ds.Tables[0].Rows[i][6].ToString();
                }
            }
            else
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
        }
        catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }

        }

        private void btnAfter_Click(object sender, EventArgs e)
        {try{
              if (cmbN.Text != "" && cmbComplaintType.Text != "")
            {
                if (i < ds.Tables[0].Rows.Count - 1)
                {
                    i++;
                    CId = ds.Tables[0].Rows[i][0].ToString();
                    cmbComplaintType.Text = ds.Tables[0].Rows[i][1].ToString();
                    txtName.Text = ds.Tables[0].Rows[i][2].ToString();
                    dateTimeComplaint.Text = ds.Tables[0].Rows[i][3].ToString();
                    txtComplaint.Text = ds.Tables[0].Rows[i][4].ToString();
                    cmbCNum.Text = ds.Tables[0].Rows[i][5].ToString();
                    txtMoney.Text = ds.Tables[0].Rows[i][6].ToString();
                }
            }
              else
                  MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
        }
        catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }

        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
              try{if (cmbN.Text != ""&&cmbComplaintType.Text!="")
            {
                i = 0;
                CId = ds.Tables[0].Rows[i][0].ToString();
                cmbComplaintType.Text = ds.Tables[0].Rows[i][1].ToString();
                txtName.Text = ds.Tables[0].Rows[i][2].ToString();
                dateTimeComplaint.Text = ds.Tables[0].Rows[i][3].ToString();
                txtComplaint.Text = ds.Tables[0].Rows[i][4].ToString();
                cmbCNum.Text = ds.Tables[0].Rows[i][5].ToString();
                txtMoney.Text = ds.Tables[0].Rows[i][6].ToString();
            }
              else
                  MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
              }
              catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {try{
            if (cmbN.Text != "" && cmbComplaintType.Text != "")
            {
                i = ds.Tables[0].Rows.Count - 1;
                CId = ds.Tables[0].Rows[i][0].ToString();
                cmbComplaintType.Text = ds.Tables[0].Rows[i][1].ToString();
                txtName.Text = ds.Tables[0].Rows[i][2].ToString();
                dateTimeComplaint.Text = ds.Tables[0].Rows[i][3].ToString();
                txtComplaint.Text = ds.Tables[0].Rows[i][4].ToString();
                cmbCNum.Text = ds.Tables[0].Rows[i][5].ToString();
                txtMoney.Text = ds.Tables[0].Rows[i][6].ToString();
            }
            else
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
        }
        catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }
        }
    }
}
