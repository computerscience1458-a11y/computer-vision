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
    public partial class FrmAddViolation : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        SqlDataReader dr; 
        SqlCommandBuilder cmdBuilder;
        SqlDataAdapter adapter;
        DataTable dt = new DataTable();
        DataSet ds;
        int i = 0;

        public FrmAddViolation()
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
     

      

        private void FrmAddViolation_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }
            ds = new DataSet();

            string Query = "select DISTINCT Vehicle_Id from Vehicle where Vehicle_Stop=0";
            SqlCommand cmd1 = new SqlCommand(Query, connection);
            SqlDataReader reader = cmd1.ExecuteReader();
            while (reader.Read())
            {
                cmbN.Items.Add(reader["Vehicle_Id"].ToString());
            }
            reader.Close();

            string Query1 = "select Violation from Violation";
            SqlCommand cmd2 = new SqlCommand(Query1, connection);
            SqlDataReader reader1 = cmd2.ExecuteReader();
            while (reader1.Read())
            {
                cmbVNum.Items.Add(reader1["Violation"].ToString());
            }
            reader1.Close();

            string Query2 = "select ProvinceName from Province";
            SqlCommand cmd3 = new SqlCommand(Query2, connection);
            SqlDataReader reader2 = cmd3.ExecuteReader();
            while (reader2.Read())
            {
                cmbCNum.Items.Add(reader2["ProvinceName"].ToString());
            }
            reader2.Close();

         
        }


        string VId=null;
        private void btnVeiw_Click_1(object sender, EventArgs e)
        {
          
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
                    string Qury = "select VehicleViolation.VehicleViolation_Id, Violation.Violation,VehicleViolation.ViolationDateTime,VehicleViolation.ViolationPlace,Province.ProvinceName from VehicleViolation,Violation,Province where VehicleViolation.Violation_Id=Violation.Violation_Id and VehicleViolation.Province_Id=Province.Province_Id and Vehicle_Id=" + cmbN.Text + " and Violation_Stop!=" + 1;
                    cmd = new SqlCommand(Qury, connection);
                    if (connection.State != ConnectionState.Open)
                          connection.Open();
                    dr = cmd.ExecuteReader();
                    dr.Read();
                    VId = dr["VehicleViolation_Id"].ToString();
                    cmbVNum.Text = dr["Violation"].ToString();
                    dateTimeViolation.Text = dr["ViolationDateTime"].ToString();
                    txtPlace.Text = dr["ViolationPlace"].ToString();
                    cmbCNum.Text = dr["ProvinceName"].ToString();
                    dr.Close();
                    //connection.Close();
                }
                catch
                {
                    connection.Close();
                    MessageBox.Show("لا يوجد مخالفات لهذه المركبة");
                }

                string Q = "select VehicleViolation.VehicleViolation_Id, Violation.Violation,VehicleViolation.ViolationDateTime,VehicleViolation.ViolationPlace,Province.ProvinceName from VehicleViolation,Violation,Province where VehicleViolation.Violation_Id=Violation.Violation_Id and VehicleViolation.Province_Id=Province.Province_Id and Vehicle_Id=" + cmbN.Text + " and Violation_Stop!=" + 1;
                cmd = new SqlCommand(Q, connection);
                // connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds, "Violation");
                // connection.Close();

                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
            }
         
        }
        

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                string Qury = "insert into VehicleViolation (Violation_Id,Vehicle_Id,ViolationDateTime,ViolationPlace,Province_Id,Violation_Stop)select Violation_Id,'" + cmbN.Text + "','" + dateTimeViolation.Text + "','" + txtPlace.Text + "',Province_Id,0 from Violation,Province where Violation='" + cmbVNum.Text + "' and ProvinceName='" + cmbCNum.Text +"'";
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                cmd = new SqlCommand(Qury, connection);
                cmd.ExecuteNonQuery();

                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;

                string query = "select * from VehicleViolation";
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
                    var qruery = dt.Compute("MAX(VehicleViolation_Id)", null);
                    Id = int.Parse(qruery.ToString());
                    //txtLNum.Text = Id.ToString();
                    //a = int.Parse(Id.ToString());
                }
                string qu = "set dateformat dmy insert into log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + Id + "','VehicleViolation','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("تاكد من  صحة ادخال البيانات وخصوصا التاريخ و الوقت");
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                string Qury = "update VehicleViolation set Violation_Id=(select Violation_Id from Violation where Violation='" + cmbVNum.Text + "'), ViolationDateTime='" + dateTimeViolation.Text + "',ViolationPlace='" + txtPlace.Text + "',Province_Id=(select  Province_Id from Province where  ProvinceName='" + cmbCNum.Text + "')where VehicleViolation_Id="+VId;
                //update VehicleViolation set Violation_Id=" + cmbVNum.Text + ",ViolationDateTime='" + dateTimeViolation.Text + "',ViolationPlace='" + txtPlace.Text + "',Province_Id=" + cmbCNum.Text + "Where  VehicleViolation_Id=" + VId;
                cmd = new SqlCommand(Qury, connection);
               // connection.Open();
                cmd.ExecuteNonQuery();
               // connection.Close();


                string qu = "set dateformat dmy insert into log (Device_Id,UpdatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + VId + "','VehicleViolation','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();

                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
            }
            catch
            {
                MessageBox.Show("تاكد من صحة ادخال البيانات وخصوصا التاريخ و الوقت");
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
            }
       
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            string Qury = "update VehicleViolation set Violation_Stop="+1+" where VehicleViolation_Id="+VId;
            cmd = new SqlCommand(Qury, connection);
            cmd.ExecuteNonQuery();
            string qu = "set dateformat dmy insert into log (Device_Id,DeletedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + VId + "','VehicleViolation','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
            cmd = new SqlCommand(qu, connection);
           // connection.Open();
            cmd.ExecuteNonQuery();
            //connection.Close();
            dateTimeViolation.Text = "";
            txtPlace.Text = "";
            cmbN.Text="";
            cmbVNum.Text = "";
            cmbCNum.Text = "";

            gbProcess.Enabled = false;
            btnVeiw.Enabled = true;
            gbData.Enabled = true;
        }

        bool f;
        private void btnOk_Click_1(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (cmbN.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbN, "ادخل رقم المركبة");
                errorProvider1.SetIconAlignment(cmbN, ErrorIconAlignment.MiddleLeft);
                cmbN.Focus();
                f = false;
            }
            else if (cmbVNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbVNum, "ادخل مخالفة المركبة");
                errorProvider1.SetIconAlignment(cmbVNum, ErrorIconAlignment.MiddleLeft);
                cmbVNum.Focus();
                f = false;
            }
            else if (cmbCNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCNum, "ادخل المحافظة");
                errorProvider1.SetIconAlignment(cmbCNum, ErrorIconAlignment.MiddleLeft);
                cmbCNum.Focus();
                f = false;
            }

            else if (dateTimeViolation.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeViolation, "ادخل التاريخ والوقت");
                errorProvider1.SetIconAlignment(dateTimeViolation, ErrorIconAlignment.MiddleLeft);
                dateTimeViolation.Focus();
                f = false;

            }


            else if (txtPlace.Text.Length == 0)
            {
                errorProvider1.SetError(txtPlace, "ادخل مكان المخالفة");
                errorProvider1.SetIconAlignment(txtPlace, ErrorIconAlignment.MiddleLeft);
                txtPlace.Focus();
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

        private void txtDate_Leave_1(object sender, EventArgs e)
        {

            lblDate.Text = "";
            try
            {
                Convert.ToDateTime(dateTimeViolation.Text);
            }
            catch
            {

                lblDate.Text = "ادخل صيغة تاريخ ";
                dateTimeViolation.Focus();
                //dateTimeViolation.SelectAll();

            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDate_Enter_1(object sender, EventArgs e)
        {
            //txtDate.Text = DateTime.Now.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            gbProcess.Enabled = false;
            btnVeiw.Enabled = true;
            gbData.Enabled = true;
            dateTimeViolation.Text = null;
            txtPlace.Text = null;
            cmbN.Text = null;
            cmbVNum.Text = null;
            cmbCNum.Text = null;
            cmbN.Enabled = true;
            errorProvider1.Clear();
        }


        private void btnBefore_Click(object sender, EventArgs e)
        {try{
            if (cmbN.Text != "" && cmbVNum.Text != "")
            {
                if (i != 0)
                {
                    i--;
                    VId = ds.Tables[0].Rows[i][0].ToString();
                    cmbVNum.Text = ds.Tables[0].Rows[i][1].ToString();
                    dateTimeViolation.Text = ds.Tables[0].Rows[i][2].ToString();
                    txtPlace.Text = ds.Tables[0].Rows[i][3].ToString();
                    cmbCNum.Text = ds.Tables[0].Rows[i][4].ToString();
                }
            }
            else
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
        }
        catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }
        }
      
        private void btnAfter_Click(object sender, EventArgs e)
        {try{
            if (cmbN.Text != "" && cmbVNum.Text != "")
            {
                if (i < ds.Tables[0].Rows.Count - 1)
                {
                    i++;
                    VId = ds.Tables[0].Rows[i][0].ToString();
                    cmbVNum.Text = ds.Tables[0].Rows[i][1].ToString();
                    dateTimeViolation.Text = ds.Tables[0].Rows[i][2].ToString();
                    txtPlace.Text = ds.Tables[0].Rows[i][3].ToString();
                    cmbCNum.Text = ds.Tables[0].Rows[i][4].ToString();
                }
            }
            else
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها"); }
            catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {try{
            if (cmbN.Text != ""&&cmbVNum.Text!="")
            {
                i = 0;
                VId = ds.Tables[0].Rows[i][0].ToString();
                cmbVNum.Text = ds.Tables[0].Rows[i][1].ToString();
                dateTimeViolation.Text = ds.Tables[0].Rows[i][2].ToString();
                txtPlace.Text = ds.Tables[0].Rows[i][3].ToString();
                cmbCNum.Text = ds.Tables[0].Rows[i][4].ToString();
            }
            else
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
        }
        catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            try{if (cmbN.Text != "" && cmbVNum.Text != "")
            {
                i = ds.Tables[0].Rows.Count - 1;
                VId = ds.Tables[0].Rows[i][0].ToString();
                cmbVNum.Text = ds.Tables[0].Rows[i][1].ToString();
                dateTimeViolation.Text = ds.Tables[0].Rows[i][2].ToString();
                txtPlace.Text = ds.Tables[0].Rows[i][3].ToString();
                cmbCNum.Text = ds.Tables[0].Rows[i][4].ToString();
            } 
            else
                MessageBox.Show("ادخل رقم المركبة المراد استجاعها");
            }
            catch { MessageBox.Show("يجب عليك الضغط على زر استعراض"); }
        }


 
        
       
    }

}
