namespace النظام_المركزي_للمرور
{
    partial class FrmUsersProcesses
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnVeiw = new System.Windows.Forms.Button();
            this.gbProcess = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnAfter = new System.Windows.Forms.Button();
            this.btnBefore = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.gbAll = new System.Windows.Forms.GroupBox();
            this.gbData = new System.Windows.Forms.GroupBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.rdoNo = new System.Windows.Forms.RadioButton();
            this.rdoYes = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimeLogin = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gbPersonalInformation = new System.Windows.Forms.GroupBox();
            this.txtCard = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.cmbSex = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbCNum = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtQualifatction = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.dateTimeBirthdate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dateTimeWork = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblCard = new System.Windows.Forms.Label();
            this.picWorker = new System.Windows.Forms.PictureBox();
            this.btnBrows = new System.Windows.Forms.Button();
            this.gbProcess.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.gbAll.SuspendLayout();
            this.gbData.SuspendLayout();
            this.gbPersonalInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWorker)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(361, 251);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 49;
            this.btnClear.Text = "مسح الحقول";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnVeiw
            // 
            this.btnVeiw.Location = new System.Drawing.Point(435, 14);
            this.btnVeiw.Name = "btnVeiw";
            this.btnVeiw.Size = new System.Drawing.Size(72, 23);
            this.btnVeiw.TabIndex = 48;
            this.btnVeiw.Text = "استعراض";
            this.btnVeiw.UseVisualStyleBackColor = true;
            this.btnVeiw.Click += new System.EventHandler(this.btnVeiw_Click);
            // 
            // gbProcess
            // 
            this.gbProcess.Controls.Add(this.btnDelete);
            this.gbProcess.Controls.Add(this.btnUpdate);
            this.gbProcess.Controls.Add(this.btnAdd);
            this.gbProcess.Enabled = false;
            this.gbProcess.Location = new System.Drawing.Point(435, 63);
            this.gbProcess.Name = "gbProcess";
            this.gbProcess.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbProcess.Size = new System.Drawing.Size(160, 170);
            this.gbProcess.TabIndex = 46;
            this.gbProcess.TabStop = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(0, 74);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(161, 23);
            this.btnDelete.TabIndex = 34;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(0, 128);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(161, 23);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "تعديل";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(0, 21);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(161, 23);
            this.btnAdd.TabIndex = 32;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnFirst
            // 
            this.btnFirst.Location = new System.Drawing.Point(438, 251);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(34, 23);
            this.btnFirst.TabIndex = 56;
            this.btnFirst.Text = "<<";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnLast
            // 
            this.btnLast.Location = new System.Drawing.Point(571, 251);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(28, 23);
            this.btnLast.TabIndex = 55;
            this.btnLast.Text = ">>";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnAfter
            // 
            this.btnAfter.Location = new System.Drawing.Point(526, 251);
            this.btnAfter.Name = "btnAfter";
            this.btnAfter.Size = new System.Drawing.Size(35, 23);
            this.btnAfter.TabIndex = 54;
            this.btnAfter.Text = ">";
            this.btnAfter.UseVisualStyleBackColor = true;
            this.btnAfter.Click += new System.EventHandler(this.btnAfter_Click);
            // 
            // btnBefore
            // 
            this.btnBefore.Location = new System.Drawing.Point(482, 251);
            this.btnBefore.Name = "btnBefore";
            this.btnBefore.Size = new System.Drawing.Size(34, 23);
            this.btnBefore.TabIndex = 53;
            this.btnBefore.Text = "<";
            this.btnBefore.UseVisualStyleBackColor = true;
            this.btnBefore.Click += new System.EventHandler(this.btnBefore_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(517, 14);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(72, 23);
            this.btnSearch.TabIndex = 57;
            this.btnSearch.Text = "بحث";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // gbAll
            // 
            this.gbAll.Controls.Add(this.gbData);
            this.gbAll.Controls.Add(this.gbPersonalInformation);
            this.gbAll.Controls.Add(this.btnOk);
            this.gbAll.Controls.Add(this.btnCancel);
            this.gbAll.Location = new System.Drawing.Point(0, -3);
            this.gbAll.Name = "gbAll";
            this.gbAll.Size = new System.Drawing.Size(361, 433);
            this.gbAll.TabIndex = 61;
            this.gbAll.TabStop = false;
            // 
            // gbData
            // 
            this.gbData.Controls.Add(this.txtEmail);
            this.gbData.Controls.Add(this.label14);
            this.gbData.Controls.Add(this.rdoNo);
            this.gbData.Controls.Add(this.rdoYes);
            this.gbData.Controls.Add(this.label2);
            this.gbData.Controls.Add(this.txtUsername);
            this.gbData.Controls.Add(this.label1);
            this.gbData.Controls.Add(this.dateTimeLogin);
            this.gbData.Controls.Add(this.lblDate);
            this.gbData.Controls.Add(this.cmbType);
            this.gbData.Controls.Add(this.txtPassword);
            this.gbData.Controls.Add(this.label6);
            this.gbData.Controls.Add(this.label4);
            this.gbData.Controls.Add(this.label3);
            this.gbData.Location = new System.Drawing.Point(4, 8);
            this.gbData.Name = "gbData";
            this.gbData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbData.Size = new System.Drawing.Size(354, 176);
            this.gbData.TabIndex = 64;
            this.gbData.TabStop = false;
            this.gbData.Text = "بيانات التسجيل";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(51, 94);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 20);
            this.txtEmail.TabIndex = 59;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(307, 97);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(42, 13);
            this.label14.TabIndex = 58;
            this.label14.Text = "االايميل:";
            // 
            // rdoNo
            // 
            this.rdoNo.AutoSize = true;
            this.rdoNo.Location = new System.Drawing.Point(114, 153);
            this.rdoNo.Name = "rdoNo";
            this.rdoNo.Size = new System.Drawing.Size(31, 17);
            this.rdoNo.TabIndex = 57;
            this.rdoNo.TabStop = true;
            this.rdoNo.Text = "لا";
            this.rdoNo.UseVisualStyleBackColor = true;
            // 
            // rdoYes
            // 
            this.rdoYes.AutoSize = true;
            this.rdoYes.Location = new System.Drawing.Point(206, 154);
            this.rdoYes.Name = "rdoYes";
            this.rdoYes.Size = new System.Drawing.Size(40, 17);
            this.rdoYes.TabIndex = 56;
            this.rdoYes.TabStop = true;
            this.rdoYes.Text = "نعم";
            this.rdoYes.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(276, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 55;
            this.label2.Text = "ايقاف المستخدم:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(51, 42);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(200, 20);
            this.txtUsername.TabIndex = 54;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(280, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 53;
            this.label1.Text = "اسم المستخدم :";
            // 
            // dateTimeLogin
            // 
            this.dateTimeLogin.CustomFormat = "yyyy-MM-dd hh:mm:ss.000";
            this.dateTimeLogin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeLogin.Location = new System.Drawing.Point(51, 120);
            this.dateTimeLogin.Name = "dateTimeLogin";
            this.dateTimeLogin.RightToLeftLayout = true;
            this.dateTimeLogin.Size = new System.Drawing.Size(200, 20);
            this.dateTimeLogin.TabIndex = 52;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(44, 127);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 13);
            this.lblDate.TabIndex = 34;
            // 
            // cmbType
            // 
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "الكل",
            "لمكتب المرور(النظام المركزي)",
            "لرجل المرور(للنظام المروري)",
            "للمستخدمين(الموقع الالكتروني)"});
            this.cmbType.Location = new System.Drawing.Point(51, 15);
            this.cmbType.Name = "cmbType";
            this.cmbType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbType.Size = new System.Drawing.Size(200, 21);
            this.cmbType.TabIndex = 29;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(51, 68);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(200, 20);
            this.txtPassword.TabIndex = 32;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(290, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "كلمة المرور :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(250, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "تاريخ ووقت التسجيل:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(291, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "نوع الجهاز :";
            // 
            // gbPersonalInformation
            // 
            this.gbPersonalInformation.Controls.Add(this.btnBrows);
            this.gbPersonalInformation.Controls.Add(this.picWorker);
            this.gbPersonalInformation.Controls.Add(this.lblCard);
            this.gbPersonalInformation.Controls.Add(this.txtCard);
            this.gbPersonalInformation.Controls.Add(this.label16);
            this.gbPersonalInformation.Controls.Add(this.label15);
            this.gbPersonalInformation.Controls.Add(this.cmbSex);
            this.gbPersonalInformation.Controls.Add(this.label13);
            this.gbPersonalInformation.Controls.Add(this.cmbCNum);
            this.gbPersonalInformation.Controls.Add(this.label12);
            this.gbPersonalInformation.Controls.Add(this.txtQualifatction);
            this.gbPersonalInformation.Controls.Add(this.label11);
            this.gbPersonalInformation.Controls.Add(this.dateTimeBirthdate);
            this.gbPersonalInformation.Controls.Add(this.label9);
            this.gbPersonalInformation.Controls.Add(this.label10);
            this.gbPersonalInformation.Controls.Add(this.dateTimeWork);
            this.gbPersonalInformation.Controls.Add(this.label7);
            this.gbPersonalInformation.Controls.Add(this.label8);
            this.gbPersonalInformation.Controls.Add(this.txtName);
            this.gbPersonalInformation.Controls.Add(this.label5);
            this.gbPersonalInformation.Enabled = false;
            this.gbPersonalInformation.Location = new System.Drawing.Point(7, 185);
            this.gbPersonalInformation.Name = "gbPersonalInformation";
            this.gbPersonalInformation.Size = new System.Drawing.Size(348, 224);
            this.gbPersonalInformation.TabIndex = 63;
            this.gbPersonalInformation.TabStop = false;
            this.gbPersonalInformation.Text = "بيانات شخصية";
            // 
            // txtCard
            // 
            this.txtCard.Location = new System.Drawing.Point(46, 35);
            this.txtCard.Name = "txtCard";
            this.txtCard.Size = new System.Drawing.Size(200, 20);
            this.txtCard.TabIndex = 88;
            this.txtCard.TextChanged += new System.EventHandler(this.txtCard_TextChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(243, 39);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(107, 13);
            this.label16.TabIndex = 87;
            this.label16.Text = "رقم البطاقة الشخصية :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(299, 175);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(45, 13);
            this.label15.TabIndex = 86;
            this.label15.Text = "الصورة :";
            // 
            // cmbSex
            // 
            this.cmbSex.FormattingEnabled = true;
            this.cmbSex.Location = new System.Drawing.Point(46, 124);
            this.cmbSex.Name = "cmbSex";
            this.cmbSex.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbSex.Size = new System.Drawing.Size(200, 21);
            this.cmbSex.TabIndex = 85;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(308, 128);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(39, 13);
            this.label13.TabIndex = 84;
            this.label13.Text = "الجنس :";
            // 
            // cmbCNum
            // 
            this.cmbCNum.FormattingEnabled = true;
            this.cmbCNum.Location = new System.Drawing.Point(46, 147);
            this.cmbCNum.Name = "cmbCNum";
            this.cmbCNum.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbCNum.Size = new System.Drawing.Size(200, 21);
            this.cmbCNum.TabIndex = 83;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(294, 151);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(53, 13);
            this.label12.TabIndex = 82;
            this.label12.Text = "المحافظة :";
            // 
            // txtQualifatction
            // 
            this.txtQualifatction.Location = new System.Drawing.Point(46, 80);
            this.txtQualifatction.Name = "txtQualifatction";
            this.txtQualifatction.Size = new System.Drawing.Size(200, 20);
            this.txtQualifatction.TabIndex = 81;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(295, 84);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 80;
            this.label11.Text = "المؤهلات :";
            // 
            // dateTimeBirthdate
            // 
            this.dateTimeBirthdate.CustomFormat = "yyyy-MM-dd ";
            this.dateTimeBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeBirthdate.Location = new System.Drawing.Point(46, 58);
            this.dateTimeBirthdate.Name = "dateTimeBirthdate";
            this.dateTimeBirthdate.RightToLeftLayout = true;
            this.dateTimeBirthdate.Size = new System.Drawing.Size(200, 20);
            this.dateTimeBirthdate.TabIndex = 79;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 65);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 13);
            this.label9.TabIndex = 78;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(282, 62);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 13);
            this.label10.TabIndex = 77;
            this.label10.Text = "تاريخ الميلاد:";
            // 
            // dateTimeWork
            // 
            this.dateTimeWork.CustomFormat = "yyyy-MM-dd";
            this.dateTimeWork.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeWork.Location = new System.Drawing.Point(46, 102);
            this.dateTimeWork.Name = "dateTimeWork";
            this.dateTimeWork.RightToLeftLayout = true;
            this.dateTimeWork.Size = new System.Drawing.Size(200, 20);
            this.dateTimeWork.TabIndex = 76;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 87);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 13);
            this.label7.TabIndex = 75;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(285, 106);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 13);
            this.label8.TabIndex = 74;
            this.label8.Text = "تاريخ العمل:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(46, 12);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 20);
            this.txtName.TabIndex = 73;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(279, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 72;
            this.label5.Text = "الاسم الكامل :";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(279, 408);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 61;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(7, 407);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 62;
            this.btnCancel.Text = "الغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblCard
            // 
            this.lblCard.AutoSize = true;
            this.lblCard.Location = new System.Drawing.Point(0, 41);
            this.lblCard.Name = "lblCard";
            this.lblCard.Size = new System.Drawing.Size(0, 13);
            this.lblCard.TabIndex = 89;
            // 
            // picWorker
            // 
            this.picWorker.Location = new System.Drawing.Point(125, 169);
            this.picWorker.Name = "picWorker";
            this.picWorker.Size = new System.Drawing.Size(121, 50);
            this.picWorker.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picWorker.TabIndex = 90;
            this.picWorker.TabStop = false;
            // 
            // btnBrows
            // 
            this.btnBrows.Location = new System.Drawing.Point(46, 184);
            this.btnBrows.Name = "btnBrows";
            this.btnBrows.Size = new System.Drawing.Size(75, 23);
            this.btnBrows.TabIndex = 91;
            this.btnBrows.Text = "تصفح";
            this.btnBrows.UseVisualStyleBackColor = true;
            this.btnBrows.Click += new System.EventHandler(this.btnBrows_Click);
            // 
            // FrmUsersProcesses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 430);
            this.Controls.Add(this.gbAll);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnFirst);
            this.Controls.Add(this.btnLast);
            this.Controls.Add(this.btnAfter);
            this.Controls.Add(this.btnBefore);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnVeiw);
            this.Controls.Add(this.gbProcess);
            this.Name = "FrmUsersProcesses";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "عمليات على المستخدمين";
            this.Load += new System.EventHandler(this.FrmUsersProcesses_Load);
            this.gbProcess.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.gbAll.ResumeLayout(false);
            this.gbData.ResumeLayout(false);
            this.gbData.PerformLayout();
            this.gbPersonalInformation.ResumeLayout(false);
            this.gbPersonalInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWorker)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnVeiw;
        private System.Windows.Forms.GroupBox gbProcess;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnAfter;
        private System.Windows.Forms.Button btnBefore;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.GroupBox gbAll;
        private System.Windows.Forms.GroupBox gbData;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.RadioButton rdoNo;
        private System.Windows.Forms.RadioButton rdoYes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimeLogin;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbPersonalInformation;
        private System.Windows.Forms.ComboBox cmbSex;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbCNum;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtQualifatction;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dateTimeBirthdate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dateTimeWork;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtCard;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblCard;
        private System.Windows.Forms.PictureBox picWorker;
        private System.Windows.Forms.Button btnBrows;
    }
}