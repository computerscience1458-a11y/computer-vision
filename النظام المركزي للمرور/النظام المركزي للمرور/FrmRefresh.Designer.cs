namespace النظام_المركزي_للمرور
{
    partial class FrmRefresh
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
            this.cmbLicenseType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbPassableLicense = new System.Windows.Forms.GroupBox();
            this.dateTimePasRef = new System.Windows.Forms.DateTimePicker();
            this.dateTimeEndPasRef = new System.Windows.Forms.DateTimePicker();
            this.txtMoney1 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtLType1 = new System.Windows.Forms.TextBox();
            this.cmbVNum1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gbDriverLicenses = new System.Windows.Forms.GroupBox();
            this.dateTimeLicRef = new System.Windows.Forms.DateTimePicker();
            this.dateTimeEndLicRef = new System.Windows.Forms.DateTimePicker();
            this.txtMoney2 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbVNum2 = new System.Windows.Forms.ComboBox();
            this.txtLType2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancle = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btndetermine = new System.Windows.Forms.Button();
            this.gbPassableLicense.SuspendLayout();
            this.gbDriverLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbLicenseType
            // 
            this.cmbLicenseType.FormattingEnabled = true;
            this.cmbLicenseType.Items.AddRange(new object[] {
            "رخصة سير المركبة",
            "رخصة القيادة"});
            this.cmbLicenseType.Location = new System.Drawing.Point(133, 11);
            this.cmbLicenseType.Name = "cmbLicenseType";
            this.cmbLicenseType.Size = new System.Drawing.Size(91, 21);
            this.cmbLicenseType.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "نوع الرخصة المراد تجديدها:";
            // 
            // gbPassableLicense
            // 
            this.gbPassableLicense.Controls.Add(this.dateTimePasRef);
            this.gbPassableLicense.Controls.Add(this.dateTimeEndPasRef);
            this.gbPassableLicense.Controls.Add(this.txtMoney1);
            this.gbPassableLicense.Controls.Add(this.label8);
            this.gbPassableLicense.Controls.Add(this.label9);
            this.gbPassableLicense.Controls.Add(this.txtLType1);
            this.gbPassableLicense.Controls.Add(this.cmbVNum1);
            this.gbPassableLicense.Controls.Add(this.label4);
            this.gbPassableLicense.Controls.Add(this.label2);
            this.gbPassableLicense.Controls.Add(this.label3);
            this.gbPassableLicense.Enabled = false;
            this.gbPassableLicense.Location = new System.Drawing.Point(3, 38);
            this.gbPassableLicense.Name = "gbPassableLicense";
            this.gbPassableLicense.Size = new System.Drawing.Size(279, 137);
            this.gbPassableLicense.TabIndex = 2;
            this.gbPassableLicense.TabStop = false;
            this.gbPassableLicense.Text = "رخصة السير";
            // 
            // dateTimePasRef
            // 
            this.dateTimePasRef.CustomFormat = "yyyy-MM-dd";
            this.dateTimePasRef.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePasRef.Location = new System.Drawing.Point(58, 111);
            this.dateTimePasRef.Name = "dateTimePasRef";
            this.dateTimePasRef.RightToLeftLayout = true;
            this.dateTimePasRef.Size = new System.Drawing.Size(100, 20);
            this.dateTimePasRef.TabIndex = 54;
            // 
            // dateTimeEndPasRef
            // 
            this.dateTimeEndPasRef.CustomFormat = "yyyy-MM-dd";
            this.dateTimeEndPasRef.Enabled = false;
            this.dateTimeEndPasRef.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeEndPasRef.Location = new System.Drawing.Point(58, 64);
            this.dateTimeEndPasRef.Name = "dateTimeEndPasRef";
            this.dateTimeEndPasRef.RightToLeftLayout = true;
            this.dateTimeEndPasRef.Size = new System.Drawing.Size(100, 20);
            this.dateTimeEndPasRef.TabIndex = 53;
            // 
            // txtMoney1
            // 
            this.txtMoney1.Enabled = false;
            this.txtMoney1.Location = new System.Drawing.Point(58, 87);
            this.txtMoney1.Name = "txtMoney1";
            this.txtMoney1.Size = new System.Drawing.Size(100, 20);
            this.txtMoney1.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(177, 115);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "تاريخ تجديد الرخصة:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(177, 91);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(98, 13);
            this.label9.TabIndex = 12;
            this.label9.Text = "رسوم تجديد الرخصة:";
            // 
            // txtLType1
            // 
            this.txtLType1.Enabled = false;
            this.txtLType1.Location = new System.Drawing.Point(58, 41);
            this.txtLType1.Name = "txtLType1";
            this.txtLType1.Size = new System.Drawing.Size(100, 20);
            this.txtLType1.TabIndex = 6;
            // 
            // cmbVNum1
            // 
            this.cmbVNum1.FormattingEnabled = true;
            this.cmbVNum1.Location = new System.Drawing.Point(58, 17);
            this.cmbVNum1.Name = "cmbVNum1";
            this.cmbVNum1.Size = new System.Drawing.Size(100, 21);
            this.cmbVNum1.TabIndex = 11;
            this.cmbVNum1.SelectedIndexChanged += new System.EventHandler(this.cmbVNum1_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(160, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "تاريخ اخر تجديد للرخصة:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(214, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "رقم المركبة:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(177, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "نوع صلاحية الرخصة:";
            // 
            // gbDriverLicenses
            // 
            this.gbDriverLicenses.Controls.Add(this.dateTimeLicRef);
            this.gbDriverLicenses.Controls.Add(this.dateTimeEndLicRef);
            this.gbDriverLicenses.Controls.Add(this.txtMoney2);
            this.gbDriverLicenses.Controls.Add(this.label10);
            this.gbDriverLicenses.Controls.Add(this.label11);
            this.gbDriverLicenses.Controls.Add(this.cmbVNum2);
            this.gbDriverLicenses.Controls.Add(this.txtLType2);
            this.gbDriverLicenses.Controls.Add(this.label5);
            this.gbDriverLicenses.Controls.Add(this.label6);
            this.gbDriverLicenses.Controls.Add(this.label7);
            this.gbDriverLicenses.Enabled = false;
            this.gbDriverLicenses.Location = new System.Drawing.Point(3, 177);
            this.gbDriverLicenses.Name = "gbDriverLicenses";
            this.gbDriverLicenses.Size = new System.Drawing.Size(279, 142);
            this.gbDriverLicenses.TabIndex = 3;
            this.gbDriverLicenses.TabStop = false;
            this.gbDriverLicenses.Text = "رخصة القيادة";
            // 
            // dateTimeLicRef
            // 
            this.dateTimeLicRef.CustomFormat = "yyyy-MM-dd";
            this.dateTimeLicRef.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeLicRef.Location = new System.Drawing.Point(58, 112);
            this.dateTimeLicRef.Name = "dateTimeLicRef";
            this.dateTimeLicRef.RightToLeftLayout = true;
            this.dateTimeLicRef.Size = new System.Drawing.Size(100, 20);
            this.dateTimeLicRef.TabIndex = 54;
            // 
            // dateTimeEndLicRef
            // 
            this.dateTimeEndLicRef.CustomFormat = "yyyy-MM-dd";
            this.dateTimeEndLicRef.Enabled = false;
            this.dateTimeEndLicRef.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeEndLicRef.Location = new System.Drawing.Point(58, 65);
            this.dateTimeEndLicRef.Name = "dateTimeEndLicRef";
            this.dateTimeEndLicRef.RightToLeftLayout = true;
            this.dateTimeEndLicRef.Size = new System.Drawing.Size(100, 20);
            this.dateTimeEndLicRef.TabIndex = 53;
            // 
            // txtMoney2
            // 
            this.txtMoney2.Enabled = false;
            this.txtMoney2.Location = new System.Drawing.Point(58, 88);
            this.txtMoney2.Name = "txtMoney2";
            this.txtMoney2.Size = new System.Drawing.Size(100, 20);
            this.txtMoney2.TabIndex = 18;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(178, 118);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(98, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "تاريخ تجديد الرخصة:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(178, 94);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 13);
            this.label11.TabIndex = 16;
            this.label11.Text = "رسوم تجديد الرخصة:";
            // 
            // cmbVNum2
            // 
            this.cmbVNum2.FormattingEnabled = true;
            this.cmbVNum2.Location = new System.Drawing.Point(58, 18);
            this.cmbVNum2.Name = "cmbVNum2";
            this.cmbVNum2.Size = new System.Drawing.Size(100, 21);
            this.cmbVNum2.TabIndex = 12;
            this.cmbVNum2.SelectedIndexChanged += new System.EventHandler(this.cmbVNum2_SelectedIndexChanged);
            // 
            // txtLType2
            // 
            this.txtLType2.Enabled = false;
            this.txtLType2.Location = new System.Drawing.Point(58, 42);
            this.txtLType2.Name = "txtLType2";
            this.txtLType2.Size = new System.Drawing.Size(100, 20);
            this.txtLType2.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(160, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "تاريخ اخر تجديد الرخصة:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(188, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "رقم رخصة القيادة:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(177, 46);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "نوع صلاحية الرخصة:";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(0, 323);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancle
            // 
            this.btnCancle.Location = new System.Drawing.Point(209, 323);
            this.btnCancle.Name = "btnCancle";
            this.btnCancle.Size = new System.Drawing.Size(75, 23);
            this.btnCancle.TabIndex = 5;
            this.btnCancle.Text = "الغاء";
            this.btnCancle.UseVisualStyleBackColor = true;
            this.btnCancle.Click += new System.EventHandler(this.btnCancle_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btndetermine
            // 
            this.btndetermine.Location = new System.Drawing.Point(234, 11);
            this.btndetermine.Name = "btndetermine";
            this.btndetermine.Size = new System.Drawing.Size(51, 21);
            this.btndetermine.TabIndex = 55;
            this.btndetermine.Text = "تحديد";
            this.btndetermine.UseVisualStyleBackColor = true;
            this.btndetermine.Click += new System.EventHandler(this.btndetermine_Click);
            // 
            // FrmRefresh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(285, 348);
            this.Controls.Add(this.btndetermine);
            this.Controls.Add(this.btnCancle);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.gbDriverLicenses);
            this.Controls.Add(this.gbPassableLicense);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLicenseType);
            this.Name = "FrmRefresh";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تجديد الرخص";
            this.Load += new System.EventHandler(this.FrmRefresh_Load);
            this.gbPassableLicense.ResumeLayout(false);
            this.gbPassableLicense.PerformLayout();
            this.gbDriverLicenses.ResumeLayout(false);
            this.gbDriverLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbLicenseType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbPassableLicense;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbDriverLicenses;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancle;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox txtLType1;
        private System.Windows.Forms.ComboBox cmbVNum1;
        private System.Windows.Forms.ComboBox cmbVNum2;
        private System.Windows.Forms.TextBox txtLType2;
        private System.Windows.Forms.TextBox txtMoney1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMoney2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dateTimePasRef;
        private System.Windows.Forms.DateTimePicker dateTimeEndPasRef;
        private System.Windows.Forms.DateTimePicker dateTimeLicRef;
        private System.Windows.Forms.DateTimePicker dateTimeEndLicRef;
        private System.Windows.Forms.Button btndetermine;

    }
}