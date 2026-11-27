namespace النظام_المركزي_للمرور
{
    partial class FrmAddLicense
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
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtLNum = new System.Windows.Forms.TextBox();
            this.txtPhon = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbLType = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblEDate = new System.Windows.Forms.Label();
            this.lblRDate = new System.Windows.Forms.Label();
            this.lblBDate = new System.Windows.Forms.Label();
            this.lblPhon = new System.Windows.Forms.Label();
            this.lblLNum = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbSex = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbCNum = new System.Windows.Forms.ComboBox();
            this.dateTimeB = new System.Windows.Forms.DateTimePicker();
            this.dateTimeRel = new System.Windows.Forms.DateTimePicker();
            this.dateTimeRef = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtLName
            // 
            this.txtLName.Location = new System.Drawing.Point(97, 32);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(121, 20);
            this.txtLName.TabIndex = 31;
            // 
            // txtLNum
            // 
            this.txtLNum.Enabled = false;
            this.txtLNum.Location = new System.Drawing.Point(97, 12);
            this.txtLNum.Name = "txtLNum";
            this.txtLNum.Size = new System.Drawing.Size(121, 20);
            this.txtLNum.TabIndex = 30;
            this.txtLNum.TextChanged += new System.EventHandler(this.txtLNum_TextChanged);
            // 
            // txtPhon
            // 
            this.txtPhon.Location = new System.Drawing.Point(97, 175);
            this.txtPhon.Name = "txtPhon";
            this.txtPhon.Size = new System.Drawing.Size(121, 20);
            this.txtPhon.TabIndex = 38;
            this.txtPhon.TextChanged += new System.EventHandler(this.txtPhon_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 182);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 13);
            this.label7.TabIndex = 29;
            this.label7.Text = "الهاتف:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1, 158);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 13);
            this.label8.TabIndex = 28;
            this.label8.Text = " المحافظة:";
            // 
            // cmbLType
            // 
            this.cmbLType.FormattingEnabled = true;
            this.cmbLType.Location = new System.Drawing.Point(97, 73);
            this.cmbLType.Name = "cmbLType";
            this.cmbLType.Size = new System.Drawing.Size(121, 21);
            this.cmbLType.TabIndex = 32;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(3, 136);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(98, 13);
            this.label13.TabIndex = 27;
            this.label13.Text = "تاريخ تجديد الرخصة:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(3, 117);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(69, 13);
            this.label14.TabIndex = 26;
            this.label14.Text = "تاريخ الاصدار:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(3, 97);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 13);
            this.label15.TabIndex = 25;
            this.label15.Text = "تاريخ الميلاد:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(3, 76);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(62, 13);
            this.label16.TabIndex = 24;
            this.label16.Text = "نوع الرخصة:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(2, 35);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(93, 13);
            this.label17.TabIndex = 23;
            this.label17.Text = "اسم صاحب الرخصة:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(3, 16);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(88, 13);
            this.label18.TabIndex = 22;
            this.label18.Text = "رقم رخصة القيادة:";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(0, 230);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 44;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(246, 230);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 45;
            this.btnCancel.Text = "الغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lblEDate
            // 
            this.lblEDate.AutoSize = true;
            this.lblEDate.Location = new System.Drawing.Point(225, 157);
            this.lblEDate.Name = "lblEDate";
            this.lblEDate.Size = new System.Drawing.Size(0, 13);
            this.lblEDate.TabIndex = 49;
            // 
            // lblRDate
            // 
            this.lblRDate.AutoSize = true;
            this.lblRDate.Location = new System.Drawing.Point(225, 138);
            this.lblRDate.Name = "lblRDate";
            this.lblRDate.Size = new System.Drawing.Size(0, 13);
            this.lblRDate.TabIndex = 48;
            // 
            // lblBDate
            // 
            this.lblBDate.AutoSize = true;
            this.lblBDate.Location = new System.Drawing.Point(225, 118);
            this.lblBDate.Name = "lblBDate";
            this.lblBDate.Size = new System.Drawing.Size(0, 13);
            this.lblBDate.TabIndex = 47;
            // 
            // lblPhon
            // 
            this.lblPhon.AutoSize = true;
            this.lblPhon.Location = new System.Drawing.Point(228, 203);
            this.lblPhon.Name = "lblPhon";
            this.lblPhon.Size = new System.Drawing.Size(0, 13);
            this.lblPhon.TabIndex = 50;
            // 
            // lblLNum
            // 
            this.lblLNum.AutoSize = true;
            this.lblLNum.Location = new System.Drawing.Point(226, 16);
            this.lblLNum.Name = "lblLNum";
            this.lblLNum.Size = new System.Drawing.Size(0, 13);
            this.lblLNum.TabIndex = 46;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(97, 195);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(121, 20);
            this.txtAddress.TabIndex = 54;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 53;
            this.label2.Text = "العنوان:";
            // 
            // cmbSex
            // 
            this.cmbSex.FormattingEnabled = true;
            this.cmbSex.Location = new System.Drawing.Point(97, 52);
            this.cmbSex.Name = "cmbSex";
            this.cmbSex.Size = new System.Drawing.Size(121, 21);
            this.cmbSex.TabIndex = 56;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 55;
            this.label3.Text = "الجنس:";
            // 
            // cmbCNum
            // 
            this.cmbCNum.FormattingEnabled = true;
            this.cmbCNum.Location = new System.Drawing.Point(97, 154);
            this.cmbCNum.Name = "cmbCNum";
            this.cmbCNum.Size = new System.Drawing.Size(121, 21);
            this.cmbCNum.TabIndex = 57;
            // 
            // dateTimeB
            // 
            this.dateTimeB.CustomFormat = "yyyy-MM-dd";
            this.dateTimeB.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeB.Location = new System.Drawing.Point(97, 94);
            this.dateTimeB.Name = "dateTimeB";
            this.dateTimeB.RightToLeftLayout = true;
            this.dateTimeB.Size = new System.Drawing.Size(121, 20);
            this.dateTimeB.TabIndex = 58;
            // 
            // dateTimeRel
            // 
            this.dateTimeRel.CustomFormat = "yyyy-MM-dd";
            this.dateTimeRel.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeRel.Location = new System.Drawing.Point(97, 114);
            this.dateTimeRel.Name = "dateTimeRel";
            this.dateTimeRel.RightToLeftLayout = true;
            this.dateTimeRel.Size = new System.Drawing.Size(121, 20);
            this.dateTimeRel.TabIndex = 59;
            // 
            // dateTimeRef
            // 
            this.dateTimeRef.CustomFormat = "yyyy-MM-dd";
            this.dateTimeRef.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeRef.Location = new System.Drawing.Point(97, 134);
            this.dateTimeRef.Name = "dateTimeRef";
            this.dateTimeRef.RightToLeftLayout = true;
            this.dateTimeRef.Size = new System.Drawing.Size(121, 20);
            this.dateTimeRef.TabIndex = 60;
            // 
            // FrmAddLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(321, 253);
            this.Controls.Add(this.dateTimeRef);
            this.Controls.Add(this.dateTimeRel);
            this.Controls.Add(this.dateTimeB);
            this.Controls.Add(this.cmbCNum);
            this.Controls.Add(this.cmbSex);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblEDate);
            this.Controls.Add(this.lblRDate);
            this.Controls.Add(this.lblBDate);
            this.Controls.Add(this.lblPhon);
            this.Controls.Add(this.lblLNum);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtLName);
            this.Controls.Add(this.txtLNum);
            this.Controls.Add(this.txtPhon);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmbLType);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Name = "FrmAddLicense";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اظافة بيانات رخصة";
            this.Load += new System.EventHandler(this.FrmAddLicense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtLNum;
        private System.Windows.Forms.TextBox txtPhon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbLType;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblEDate;
        private System.Windows.Forms.Label lblRDate;
        private System.Windows.Forms.Label lblBDate;
        private System.Windows.Forms.Label lblPhon;
        private System.Windows.Forms.Label lblLNum;
        private System.Windows.Forms.ComboBox cmbCNum;
        private System.Windows.Forms.ComboBox cmbSex;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimeRef;
        private System.Windows.Forms.DateTimePicker dateTimeRel;
        private System.Windows.Forms.DateTimePicker dateTimeB;

    }
}