using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public partial class FrmLogIn : Form
    {
        private SqlConnection connection;
        private int failedAttempts = 0;

        public FrmLogIn()
        {
            InitializeComponent();
            connection = DbHelper.GetConnection();
        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1.5f))
            {
                Rectangle rect = new Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
                e.Graphics.DrawRectangle(p, rect);
            }
        }

        private void FrmLogIn_Load(object sender, EventArgs e)
        {
            failedAttempts = 0;

            if (Properties.Settings.Default.intc != 0)
            {
                this.BackColor = Properties.Settings.Default.c;
            }

            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                lblDbStatus.Text = "🟢 متصل بقاعدة البيانات المحلية (" + DbHelper.DetectedInstance + ")";
                lblDbStatus.ForeColor = Color.FromArgb(22, 101, 52);
                lblDbStatus.BackColor = Color.FromArgb(240, 253, 244);

                // Load Provinces
                string query = "SELECT ProvinceName FROM Province ORDER BY Province_Id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    cmbCNum.Items.Clear();
                    while (reader.Read())
                    {
                        cmbCNum.Items.Add(reader["ProvinceName"].ToString());
                    }
                }

                if (cmbCNum.Items.Count > 0)
                {
                    cmbCNum.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = "🔴 تعذر الاتصال بقاعدة البيانات: " + ex.Message;
                lblDbStatus.ForeColor = Color.FromArgb(185, 28, 28);
                lblDbStatus.BackColor = Color.FromArgb(254, 242, 242);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(userName))
            {
                errorProvider1.SetError(txtUserName, "يرجى إدخال اسم المستخدم");
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                errorProvider1.SetError(txtPassword, "يرجى إدخال كلمة المرور");
                txtPassword.Focus();
                return;
            }

            if (cmbCNum.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCNum, "يرجى اختيار المحافظة");
                cmbCNum.Focus();
                return;
            }

            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                // 1- Verify username and password
                string sql = "SELECT Password, Device_Id FROM LoginData WHERE DeviceType = @DeviceType AND UserName = @UserName AND Device_Stop = 0 AND (IsDeleted = 0 OR IsDeleted IS NULL)";
                string dbPassword = null;
                object deviceResult = null;

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@DeviceType", "لمكتب المرور(النظام المركزي)");
                    cmd.Parameters.AddWithValue("@UserName", userName);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            dbPassword = dr["Password"].ToString();
                            deviceResult = dr["Device_Id"];
                        }
                    }
                }

                // Fallback: check any matching user in LoginData regardless of device type if not found
                if (dbPassword == null)
                {
                    string fallbackSql = "SELECT Password, Device_Id FROM LoginData WHERE UserName = @UserName AND Device_Stop = 0 AND (IsDeleted = 0 OR IsDeleted IS NULL)";
                    using (SqlCommand fCmd = new SqlCommand(fallbackSql, connection))
                    {
                        fCmd.Parameters.AddWithValue("@UserName", userName);
                        using (SqlDataReader dr = fCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                dbPassword = dr["Password"].ToString();
                                deviceResult = dr["Device_Id"];
                            }
                        }
                    }
                }

                if (dbPassword == null || dbPassword != password)
                {
                    failedAttempts++;
                    errorProvider1.SetError(txtPassword, "اسم المستخدم أو كلمة المرور غير صحيحة");
                    txtPassword.SelectAll();
                    txtPassword.Focus();

                    if (failedAttempts >= 3)
                    {
                        MessageBox.Show("تم تجاوز الحد الأقصى لمحاولات تسجيل الدخول الخاطئة (3 محاولات).\nيرجى مراجعة مسؤول النظام للتحقق من بيانات حسابك.", "تنبيه أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                // 2- Get Province Id
                int provinceId = 1;
                string provQuery = "SELECT Province_Id FROM Province WHERE ProvinceName = @ProvinceName";
                using (SqlCommand pCmd = new SqlCommand(provQuery, connection))
                {
                    pCmd.Parameters.AddWithValue("@ProvinceName", cmbCNum.Text);
                    object res = pCmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                    {
                        provinceId = Convert.ToInt32(res);
                    }
                }

                // Save session & settings
                int deviceId = 1;
                if (deviceResult != null && deviceResult != DBNull.Value)
                {
                    deviceId = Convert.ToInt32(deviceResult);
                }

                Properties.Settings.Default.a = deviceId;
                Properties.Settings.Default.b = provinceId;
                Properties.Settings.Default.Save();

                UserSession.CurrentUserName = userName;
                UserSession.DeviceId = deviceId;
                UserSession.ProvinceId = provinceId;
                UserSession.ProvinceName = cmbCNum.Text;
                UserSession.LoginDateTime = DateTime.Now;

                // 3- Log successful login
                try
                {
                    string insertQuery = "INSERT INTO Login1 (InputUserName, InputPassword, Province_Id, Device_Id, LoginDateTime) VALUES (@UserName, @Password, @ProvinceId, @DeviceId, @LoginDateTime)";
                    using (SqlCommand inCmd = new SqlCommand(insertQuery, connection))
                    {
                        inCmd.Parameters.AddWithValue("@UserName", userName);
                        inCmd.Parameters.AddWithValue("@Password", password);
                        inCmd.Parameters.AddWithValue("@ProvinceId", provinceId);
                        inCmd.Parameters.AddWithValue("@DeviceId", deviceId.ToString());
                        inCmd.Parameters.AddWithValue("@LoginDateTime", DateTime.Now);
                        inCmd.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // Non-fatal if logging table has different schema
                }

                // Open Main Dashboard
                this.Hide();
                using (frmServices mainDashboard = new frmServices())
                {
                    mainDashboard.ShowDialog();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تسجيل الدخول:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
