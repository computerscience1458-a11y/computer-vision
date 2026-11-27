using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;

namespace النظام_المركزي_للمرور
{
    public partial class FrmUsersProcesses : Form
    {
        SqlConnection connection;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlCommandBuilder cmdBuilder;
        SqlDataAdapter adapter;
        DataTable dt = new DataTable();
        DataSet ds;
        int i = 0;
        public FrmUsersProcesses()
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

        private void SetWorkerImage(object imgObj)
        {
            if (imgObj != null && imgObj != DBNull.Value)
            {
                try
                {
                    byte[] img = (byte[])imgObj;
                    if (img.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(img))
                        {
                            picWorker.Image = Image.FromStream(ms);
                            return;
                        }
                    }
                }
                catch
                {
                }
            }
            picWorker.Image = null;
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

        private void FrmUsersProcesses_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);
            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }
            ds = new DataSet();

            string Query1 = "select ProvinceName from Province";
            SqlCommand cmd1 = new SqlCommand(Query1, connection);
            SqlDataReader reader1 = cmd1.ExecuteReader();
            while (reader1.Read())
            {
                cmbCNum.Items.Add(reader1["ProvinceName"].ToString());
            }
            reader1.Close();

            string Query4 = "select Gender from Gender";
            SqlCommand cmd4 = new SqlCommand(Query4, connection);
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                cmbSex.Items.Add(reader4["Gender"].ToString());
            }
            reader4.Close();
        
        }
        string DId = null;
        string Qury = null;
        bool flag = false;
        int x = 0;
        private void btnVeiw_Click(object sender, EventArgs e)
        {
            bool f = false;
            x = cmbType.SelectedIndex;
            if (cmbType.SelectedIndex < 0)
            {
                MessageBox.Show("يجب عليك ادخال نوع الجهاز او نوع الدخول");

            }
            else
            {
                    try
                    {
                        ds.Clear();
                        i = 0;
                        if (x == 0)
                        {
                            Qury = "select Device_Id,UserName,Password,DeviceType,LoginDateTime,Device_Stop,Email from LoginData where IsDeleted=0 ";
                        }

                        else if (x == 3) 
                        {
                            Qury = "select Device_Id,UserName,Password,DeviceType,LoginDateTime,Device_Stop,Email from LoginData where IsDeleted=0 and DeviceType='" + cmbType.Text + "'";
                        }
                        else
                        {
                            Qury = "select LoginData.Device_Id,UserName,Password,DeviceType,LoginDateTime,Device_Stop,Email,Name,PersonalCard,Birthdate,Qualifications,WorkDate,Province.ProvinceName,Gender,Imag from LoginData, Personal_Information,Province,Gender where Personal_Information.Province_Id=Province.Province_Id and Personal_Information.Gender_Id= Gender.Gender_Id and IsDeleted=0 and LoginData.Device_Id=Personal_Information.Device_Id  and DeviceType='" + cmbType.Text + "'";
                            gbPersonalInformation.Enabled = true;
                            f = true;


                        }
                        cmd = new SqlCommand(Qury, connection);
                        if (connection.State != ConnectionState.Open)
                            connection.Open();
                       
                        if (f == true)
                        {
                            dr = cmd.ExecuteReader();
                            dr.Read();
                            DId = dr["Device_Id"].ToString();
                            cmbType.Text = dr["DeviceType"].ToString();
                            dateTimeLogin.Text = dr["LoginDateTime"].ToString();
                            txtUsername.Text = dr["UserName"].ToString();
                            txtPassword.Text = dr["Password"].ToString();
                            txtEmail.Text = dr["Email"].ToString();
                            txtName.Text = dr["Name"].ToString();
                            txtCard.Text = dr["PersonalCard"].ToString();
                            dateTimeBirthdate.Text = dr["Birthdate"].ToString();
                            txtQualifatction.Text = dr["Qualifications"].ToString();
                            dateTimeWork.Text = dr["WorkDate"].ToString();
                            cmbSex.Text = dr["Gender"].ToString();
                            cmbCNum.Text = dr["ProvinceName"].ToString();
                            if (dr["Imag"] != DBNull.Value && dr["Imag"] != null)
                            {
                                byte[] img = (byte[])(dr["Imag"]);
                                MemoryStream ms = new MemoryStream(img);
                                picWorker.Image = Image.FromStream(ms);
                            }
                            else
                            {
                                picWorker.Image = null;
                            }

                            if (dr["Device_Stop"].ToString() != "False")
                            {
                                rdoNo.Checked = false;
                                rdoYes.Checked = true;
                            }
                            else
                            {
                                rdoYes.Checked = false;
                                rdoNo.Checked = true;
                            }
                            dr.Close();

                        }
                        else
                        {
                            dr = cmd.ExecuteReader();
                            dr.Read();
                            DId = dr["Device_Id"].ToString();
                            cmbType.Text = dr["DeviceType"].ToString();
                            dateTimeLogin.Text = dr["LoginDateTime"].ToString();
                            txtUsername.Text = dr["UserName"].ToString();
                            txtPassword.Text = dr["Password"].ToString();
                            txtEmail.Text = dr["Email"].ToString();
                            if (dr["Device_Stop"].ToString() != "False")
                            {
                                rdoNo.Checked = false;
                                rdoYes.Checked = true;
                            }
                            else
                            {
                                rdoYes.Checked = false;
                                rdoNo.Checked = true;
                            }
                            dr.Close();

                        }

                        gbPersonalInformation.Enabled = false;

                        //connection.Close();
                    }
                    catch
                    {
                        connection.Close();
                        MessageBox.Show("لا يوجد بيانات تسجيل دخول");
                    }
                

                //string Q = "select Device_Id,UserName,Password,DeviceType,LoginDateTime,Device_Stop from LoginData where IsDeleted=0 and DeviceType='"+cmbType.Text+"'";
                cmd = new SqlCommand(Qury, connection);
                // connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds, "LoginData");
                // connection.Close();

                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
                gbAll.Enabled = true;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string Qury = "insert into LoginData (UserName,Password,DeviceType,LoginDateTime,Device_Stop,IsDeleted,Email) values ('" + txtUsername.Text + "','" + txtPassword.Text + "','" + cmbType.Text + "','" + dateTimeLogin.Text + "','" + signiture + "',0,'" + txtEmail.Text + "')";
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                cmd = new SqlCommand(Qury, connection);
                cmd.ExecuteNonQuery();



                string query = "select * from LoginData";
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
                    var qruery = dt.Compute("MAX(Device_Id)", null);
                    Id = int.Parse(qruery.ToString());
                    //txtLNum.Text = Id.ToString();
                    //a = int.Parse(Id.ToString());
                }
                if (cmbType.Text != "للمستخدمين(الموقع الالكتروني)")
                {
                    byte[] img = null;
                    FileStream fs = new FileStream(imgLoc, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fs);
                    img = br.ReadBytes((int)fs.Length);

                    gbPersonalInformation.Enabled = false;
                    string Q = "set dateformat dmy insert into Personal_Information (Name,Birthdate,Qualifications,WorkDate,Province_Id,Device_Id,Gender_Id,Imag) select '" + txtName.Text + "','" + dateTimeBirthdate.Text + "','" + txtQualifatction.Text + "','" + dateTimeWork.Text + "',Province_Id," + Id + ",Gender_Id,@img from Gender,Province where ProvinceName='" + cmbCNum.Text + "' and Gender='" + cmbSex.Text + "'";
                    cmd = new SqlCommand(Q, connection);
                    cmd.Parameters.Add(new SqlParameter("@img", img));
                    cmd.ExecuteNonQuery();
                }

                string qu = "set dateformat dmy insert into log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + Id + "','LoginData','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();
                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
                gbAll.Enabled = true;
            }
             catch
             {
                 MessageBox.Show("تاكد من صحة ادخال البيانات وخصوصا التاريخ و الوقت");
                 gbProcess.Enabled = false;
                 btnVeiw.Enabled = true;
                 gbData.Enabled = true;
                 gbAll.Enabled = true;
             }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //  try
            //{
                string Qury = "update LoginData set UserName='" + txtUsername.Text + "',Password='" + txtPassword.Text + "',Email='" + txtEmail.Text + "',DeviceType='" + cmbType.Text + "',LoginDateTime='" + dateTimeLogin.Text + "',Device_Stop='" + signiture + "' where Device_Id=" + DId;
               
                cmd = new SqlCommand(Qury, connection);
               // connection.Open();
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                cmd.ExecuteNonQuery();
               // connection.Close();
                byte[] img = null;
                if (imgLoc != "")
                {

                    FileStream fs = new FileStream(imgLoc, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fs);
                    img = br.ReadBytes((int)fs.Length);
                }
                else
                {
                    ImageConverter imageConverter = new ImageConverter();
                    img = (byte[])imageConverter.ConvertTo(picWorker.Image,typeof(byte[])) ;
                }
                string Q = "update Personal_Information set Name='" + txtName.Text + "', PersonalCard='" + txtCard.Text + "',Birthdate='" + dateTimeBirthdate.Text + "',Qualifications='" + txtQualifatction.Text + "',WorkDate='" + dateTimeWork.Text + "',Province_Id=(select  Province_Id from Province where  ProvinceName='" + cmbCNum.Text + "'),Imag=@img,Gender_Id=(select  Gender_Id from Gender where  Gender='" + cmbSex.Text + "') where Device_Id=" + DId;

                cmd = new SqlCommand(Q, connection);
                cmd.Parameters.Add(new SqlParameter("@img", img));
                cmd.ExecuteNonQuery();

                string qu = "set dateformat dmy insert into log (Device_Id,UpdatedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + DId + "','LoginData','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
                cmd = new SqlCommand(qu, connection);
                cmd.ExecuteNonQuery();

                gbProcess.Enabled = false;
                btnVeiw.Enabled = true;
                gbData.Enabled = true;
                gbAll.Enabled = true;

            //}
            //  catch
            //  {
            //      MessageBox.Show("تاكد من  صحةادخال البيانات وخصوصا التاريخ و الوقت");
            //      gbProcess.Enabled = false;
            //      btnVeiw.Enabled = true;
            //      gbData.Enabled = true;
            //      gbAll.Enabled = true;

            //  }
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string Qury = "update LoginData set IsDeleted=" + 1 + " where Device_Id=" + DId;
            cmd = new SqlCommand(Qury, connection);
           // connection.Open();
            cmd.ExecuteNonQuery();
            //connection.Close();

            string qu = "set dateformat dmy insert into log (Device_Id,DeletedRecord,TableName,Province_Id,LogDateTime) values (" + Properties.Settings.Default.a + ",'" + DId + "','LoginData','" + Properties.Settings.Default.b + "','" + DateTime.Now.ToShortDateString() + "') ";
            cmd = new SqlCommand(qu, connection);
            cmd.ExecuteNonQuery();

            cmbType.Text = "";
            txtUsername.Text = "";
            txtPassword.Text="";
            dateTimeLogin.Text = "";
            txtEmail.Text = "";
            
            gbProcess.Enabled = false;
            btnVeiw.Enabled = true;
            gbData.Enabled = true;
            gbAll.Enabled = true;
            gbPersonalInformation.Enabled = false;
            rdoYes.Checked = false;
            rdoNo.Checked = false;
            txtName.Text = "";
            dateTimeBirthdate.Text = "";
            dateTimeWork.Text = "";
            txtQualifatction.Text = "";
            cmbCNum.Text = "";
            cmbSex.Text = "";
            errorProvider1.Clear();

        }
        bool f;
        string signiture = null;
        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (cmbType.SelectedIndex == 1 || cmbType.SelectedIndex == 2) 
            {
                gbPersonalInformation.Enabled = true; 
            }

            if (cmbType.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbType, "ادخل نوع التسجيل");
                errorProvider1.SetIconAlignment(cmbType, ErrorIconAlignment.MiddleLeft);
                cmbType.Focus();
                f = false;
            }
           

            else if (dateTimeLogin.Text.Length == 0)
            {
                errorProvider1.SetError(dateTimeLogin, "ادخل التاريخ والوقت");
                errorProvider1.SetIconAlignment(dateTimeLogin, ErrorIconAlignment.MiddleLeft);
                dateTimeLogin.Focus();
                f = false;

            }


            else if (txtUsername.Text.Length == 0)
            {
                errorProvider1.SetError(txtUsername, "ادخل اسم المستخدم");
                errorProvider1.SetIconAlignment(txtUsername, ErrorIconAlignment.MiddleLeft);
                txtUsername.Focus();
                f = false;

            }
            else if (txtPassword.Text.Length == 0)
            {
                errorProvider1.SetError(txtPassword, "ادخل كلمة المرور");
                errorProvider1.SetIconAlignment(txtPassword, ErrorIconAlignment.MiddleLeft);
                txtPassword.Focus();
                f = false;

            }
            else if (txtEmail.Text.Length == 0)
            {
                errorProvider1.SetError(txtEmail, "ادخل الايميل");
                errorProvider1.SetIconAlignment(txtEmail, ErrorIconAlignment.MiddleLeft);
                txtEmail.Focus();
                f = false;

            }
            else if (rdoYes.Checked == false && rdoNo.Checked == false)
            {
                errorProvider1.SetError(rdoNo, "ادخل اذا سيتم ايقاف المستخدم او لا");
                errorProvider1.SetIconAlignment(rdoNo, ErrorIconAlignment.MiddleLeft);
                f = false;
            }

            else
            {
                f = true;
                signiture = (rdoYes.Checked == true) ? "True" : "False";
                gbProcess.Enabled = true;
                btnVeiw.Enabled = false;
                gbData.Enabled = false;
                gbAll.Enabled = false;



            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            gbProcess.Enabled = false;
            btnVeiw.Enabled = true;
            gbData.Enabled = true;
            gbPersonalInformation.Enabled = false;
            gbAll.Enabled = true;
            dateTimeLogin.Text = null;
            txtUsername.Text = null;
            txtPassword.Text = null;
            cmbType.Text = null;
            txtEmail.Text = null;
            txtName.Text = null;
            dateTimeBirthdate.Text = null;
            dateTimeWork.Text = null;
            txtQualifatction.Text = null;
            cmbCNum.Text = null;
            cmbSex.Text = null;
            rdoYes.Checked = false;
            rdoNo.Checked = false;
            picWorker.Image = null;
            errorProvider1.Clear();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
           // try{
            gbPersonalInformation.Enabled = false;
            i = 0;
            DId = ds.Tables[0].Rows[i][0].ToString();
            txtUsername.Text = ds.Tables[0].Rows[i][1].ToString();
            txtPassword.Text = ds.Tables[0].Rows[i][2].ToString();
            cmbType.Text = ds.Tables[0].Rows[i][3].ToString();
            dateTimeLogin.Text = ds.Tables[0].Rows[i][4].ToString();

            if (ds.Tables[0].Rows[i][5].ToString() != "False")
            {
                rdoNo.Checked = false;
                rdoYes.Checked = true;
            }
            else
            {
                rdoYes.Checked = false;
                rdoNo.Checked = true;
            }
            txtEmail.Text = ds.Tables[0].Rows[i][6].ToString();
            gbPersonalInformation.Enabled = false;

            if (x == 1 || x == 2)
            {
                gbPersonalInformation.Enabled = true;
                txtName.Text = ds.Tables[0].Rows[i][7].ToString();
                txtCard.Text = ds.Tables[0].Rows[i][8].ToString();
                dateTimeBirthdate.Text = ds.Tables[0].Rows[i][9].ToString();
                txtQualifatction.Text = ds.Tables[0].Rows[i][10].ToString();
                dateTimeWork.Text = ds.Tables[0].Rows[i][11].ToString();
                cmbCNum.Text = ds.Tables[0].Rows[i][12].ToString();
                cmbSex.Text = ds.Tables[0].Rows[i][13].ToString();
                SetWorkerImage(ds.Tables[0].Rows[i][14]);

            }



            //}
            //catch { MessageBox.Show(" لعرض البيانات الشخصية للمستخدمين يجب عليك الضغط على زر استعراض وعدم اختيار الكل او للمستخدمين لنوع الدخول "); }
        }

        private void btnBefore_Click(object sender, EventArgs e)
        {try{
            if (i != 0)
            {
                gbPersonalInformation.Enabled = false;
                i--;
                DId = ds.Tables[0].Rows[i][0].ToString();
                txtUsername.Text = ds.Tables[0].Rows[i][1].ToString();
                txtPassword.Text = ds.Tables[0].Rows[i][2].ToString();
                cmbType.Text = ds.Tables[0].Rows[i][3].ToString();
                dateTimeLogin.Text = ds.Tables[0].Rows[i][4].ToString();
                if (ds.Tables[0].Rows[i][5].ToString() != "False")
                {
                    rdoNo.Checked = false;
                    rdoYes.Checked = true;
                }
                else
                {
                    rdoYes.Checked = false;
                    rdoNo.Checked = true;
                }
                txtEmail.Text = ds.Tables[0].Rows[i][6].ToString();
                gbPersonalInformation.Enabled = false;

                if (x == 1 || x == 2)
                {
                    gbPersonalInformation.Enabled = true;
                    txtName.Text = ds.Tables[0].Rows[i][7].ToString();
                    txtCard.Text = ds.Tables[0].Rows[i][8].ToString();
                    dateTimeBirthdate.Text = ds.Tables[0].Rows[i][9].ToString();
                    txtQualifatction.Text = ds.Tables[0].Rows[i][10].ToString();
                    dateTimeWork.Text = ds.Tables[0].Rows[i][11].ToString();
                    cmbCNum.Text = ds.Tables[0].Rows[i][12].ToString();
                    cmbSex.Text = ds.Tables[0].Rows[i][13].ToString();
                    byte[] img = (byte[])(ds.Tables[0].Rows[i][14]);
                    if (img == null)
                        picWorker.Image = null;
                    else
                    {
                        MemoryStream ms = new MemoryStream(img);
                        picWorker.Image = Image.FromStream(ms);
                    }
                }

            }
        }
        catch { MessageBox.Show(" لعرض البيانات الشخصية للمستخدمين يجب عليك الضغط على زر استعراض وعدم اختيار الكل او للمستخدمين لنوع الدخول "); }

        }

        private void btnAfter_Click(object sender, EventArgs e)
        {
            try
            {
                if (i < ds.Tables[0].Rows.Count - 1)
                {
                    gbPersonalInformation.Enabled = false;                    
                    i++;
                    DId = ds.Tables[0].Rows[i][0].ToString();
                    txtUsername.Text = ds.Tables[0].Rows[i][1].ToString();
                    txtPassword.Text = ds.Tables[0].Rows[i][2].ToString();
                    cmbType.Text = ds.Tables[0].Rows[i][3].ToString();
                    dateTimeLogin.Text = ds.Tables[0].Rows[i][4].ToString();
                    if (ds.Tables[0].Rows[i][5].ToString() != "False")
                    {
                        rdoNo.Checked = false;
                        rdoYes.Checked = true;
                    }
                    else
                    {
                        rdoYes.Checked = false;
                        rdoNo.Checked = true;
                    }
                    txtEmail.Text = ds.Tables[0].Rows[i][6].ToString();
                    gbPersonalInformation.Enabled = false;

                    if (x == 1 || x == 2)
                    {
                        gbPersonalInformation.Enabled = true;
                        txtName.Text = ds.Tables[0].Rows[i][7].ToString();
                        txtCard.Text = ds.Tables[0].Rows[i][8].ToString();
                        dateTimeBirthdate.Text = ds.Tables[0].Rows[i][9].ToString();
                        txtQualifatction.Text = ds.Tables[0].Rows[i][10].ToString();
                        dateTimeWork.Text = ds.Tables[0].Rows[i][11].ToString();
                        cmbCNum.Text = ds.Tables[0].Rows[i][12].ToString();
                        cmbSex.Text = ds.Tables[0].Rows[i][13].ToString();
                        SetWorkerImage(ds.Tables[0].Rows[i][14]);

                    }


                }
            }
            catch { MessageBox.Show(" لعرض البيانات الشخصية للمستخدمين يجب عليك الضغط على زر استعراض وعدم اختيار الكل او للمستخدمين لنوع الدخول "); }

        }

        private void btnLast_Click(object sender, EventArgs e)
        {try{
            gbPersonalInformation.Enabled = false;
            i = ds.Tables[0].Rows.Count - 1;
            DId = ds.Tables[0].Rows[i][0].ToString();
            txtUsername.Text = ds.Tables[0].Rows[i][1].ToString();
            txtPassword.Text = ds.Tables[0].Rows[i][2].ToString();
            cmbType.Text = ds.Tables[0].Rows[i][3].ToString();
            dateTimeLogin.Text = ds.Tables[0].Rows[i][4].ToString();
            if (ds.Tables[0].Rows[i][5].ToString() != "False")
            {
                rdoNo.Checked = false;
                rdoYes.Checked = true;
            }
            else
            {
                rdoYes.Checked = false;
                rdoNo.Checked = true;
            }
            txtEmail.Text = ds.Tables[0].Rows[i][6].ToString();

            if (x == 1 || x == 2)
            {
                gbPersonalInformation.Enabled = true;
                txtName.Text = ds.Tables[0].Rows[i][7].ToString();
                txtCard.Text = ds.Tables[0].Rows[i][8].ToString();
                dateTimeBirthdate.Text = ds.Tables[0].Rows[i][9].ToString();
                txtQualifatction.Text = ds.Tables[0].Rows[i][10].ToString();
                dateTimeWork.Text = ds.Tables[0].Rows[i][11].ToString();
                cmbCNum.Text = ds.Tables[0].Rows[i][12].ToString();
                cmbSex.Text = ds.Tables[0].Rows[i][13].ToString();
                SetWorkerImage(ds.Tables[0].Rows[i][14]);

            }



        }
        catch { MessageBox.Show(" لعرض البيانات الشخصية للمستخدمين يجب عليك الضغط على زر استعراض وعدم اختيار الكل او للمستخدمين لنوع الدخول "); }

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            //Qury += "and UserName like '%" + txtUsername.Text + "%'";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text != "")
            {
                Qury = "select LoginData.Device_Id,UserName,Password,DeviceType,LoginDateTime,Device_Stop,Email,Name,Birthdate,Qualifications,WorkDate,Province.ProvinceName,Imag,Gender from LoginData, Personal_Information,Province,Gender where Personal_Information.Province_Id=Province.Province_Id and Personal_Information.Gender_Id= Gender.Gender_Id and IsDeleted=0 and LoginData.Device_Id=Personal_Information.Device_Id  and UserName ='" + txtUsername.Text + "'";

                cmd = new SqlCommand(Qury, connection);
                if (connection.State != ConnectionState.Open)
                    connection.Open();
                dr = cmd.ExecuteReader();
                dr.Read();
                DId = dr["Device_Id"].ToString();
                cmbType.Text = dr["DeviceType"].ToString();
                dateTimeLogin.Text = dr["LoginDateTime"].ToString();
                txtUsername.Text = dr["UserName"].ToString();
                txtPassword.Text = dr["Password"].ToString();
                txtEmail.Text = dr["Email"].ToString();
                txtName.Text = dr["Name"].ToString();
                dateTimeBirthdate.Text = dr["Birthdate"].ToString();
                txtQualifatction.Text = dr["Qualifications"].ToString();
                dateTimeWork.Text = dr["WorkDate"].ToString();
                cmbSex.Text = dr["ProvinceName"].ToString();
                cmbCNum.Text = dr["Gender"].ToString();
                SetWorkerImage(dr["Imag"]);

                if (dr["Device_Stop"].ToString() != "False")
                {
                    rdoNo.Checked = false;
                    rdoYes.Checked = true;
                }
                else
                {
                    rdoYes.Checked = false;
                    rdoNo.Checked = true;
                }
                dr.Close();
            }
            else
                MessageBox.Show("يجب عليك ادخال اسم المستخدم");
            //ImageConverter imageConverter = new ImageConverter();
           // byte[] img = (byte[])imageConverter.ConvertTo(picWorker.Image,typeof(byte[])) ;
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex == 1 || cmbType.SelectedIndex == 2)
            {
                gbPersonalInformation.Enabled = true;
            }
        }

        private void txtCard_TextChanged(object sender, EventArgs e)
        {
             errorProvider1.Clear();
            IsValid(txtCard, lblCard);


        }
        string imgLoc = "";
        private void btnBrows_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "JPG Files(*.jpg)|*.jpg|PNG Files (*.png)|*.png|All Files (*.*)|*.*";
                dlg.Title = "Choose Worker Picture";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    imgLoc = dlg.FileName.ToString();
                    picWorker.ImageLocation = imgLoc;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

         

        }

        }

      
}
