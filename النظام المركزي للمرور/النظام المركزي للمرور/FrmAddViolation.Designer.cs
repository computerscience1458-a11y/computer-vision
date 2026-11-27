namespace النظام_المركزي_للمرور
{
    partial class FrmAddViolation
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
            this.gbProcess = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.gbData = new System.Windows.Forms.GroupBox();
            this.dateTimeViolation = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbN = new System.Windows.Forms.ComboBox();
            this.cmbVNum = new System.Windows.Forms.ComboBox();
            this.cmbCNum = new System.Windows.Forms.ComboBox();
            this.txtPlace = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnVeiw = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnBefore = new System.Windows.Forms.Button();
            this.btnAfter = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.gbProcess.SuspendLayout();
            this.gbData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbProcess
            // 
            this.gbProcess.Controls.Add(this.btnDelete);
            this.gbProcess.Controls.Add(this.btnUpdate);
            this.gbProcess.Controls.Add(this.btnAdd);
            this.gbProcess.Enabled = false;
            this.gbProcess.Location = new System.Drawing.Point(433, 29);
            this.gbProcess.Name = "gbProcess";
            this.gbProcess.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbProcess.Size = new System.Drawing.Size(161, 120);
            this.gbProcess.TabIndex = 31;
            this.gbProcess.TabStop = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(0, 49);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(161, 23);
            this.btnDelete.TabIndex = 34;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(0, 87);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(161, 23);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "تعديل";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click_1);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(0, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(161, 23);
            this.btnAdd.TabIndex = 32;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // gbData
            // 
            this.gbData.Controls.Add(this.dateTimeViolation);
            this.gbData.Controls.Add(this.lblDate);
            this.gbData.Controls.Add(this.cmbN);
            this.gbData.Controls.Add(this.cmbVNum);
            this.gbData.Controls.Add(this.cmbCNum);
            this.gbData.Controls.Add(this.txtPlace);
            this.gbData.Controls.Add(this.btnOk);
            this.gbData.Controls.Add(this.btnCancel);
            this.gbData.Controls.Add(this.label9);
            this.gbData.Controls.Add(this.label6);
            this.gbData.Controls.Add(this.label4);
            this.gbData.Controls.Add(this.label3);
            this.gbData.Controls.Add(this.label2);
            this.gbData.Location = new System.Drawing.Point(0, 0);
            this.gbData.Name = "gbData";
            this.gbData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbData.Size = new System.Drawing.Size(355, 180);
            this.gbData.TabIndex = 32;
            this.gbData.TabStop = false;
            // 
            // dateTimeViolation
            // 
            this.dateTimeViolation.CustomFormat = "yyyy-MM-dd hh:mm:ss.000";
            this.dateTimeViolation.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeViolation.Location = new System.Drawing.Point(54, 74);
            this.dateTimeViolation.Name = "dateTimeViolation";
            this.dateTimeViolation.RightToLeftLayout = true;
            this.dateTimeViolation.Size = new System.Drawing.Size(200, 20);
            this.dateTimeViolation.TabIndex = 52;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(54, 78);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 13);
            this.lblDate.TabIndex = 34;
            // 
            // cmbN
            // 
            this.cmbN.FormattingEnabled = true;
            this.cmbN.Location = new System.Drawing.Point(54, 18);
            this.cmbN.Name = "cmbN";
            this.cmbN.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbN.Size = new System.Drawing.Size(200, 21);
            this.cmbN.TabIndex = 29;
            // 
            // cmbVNum
            // 
            this.cmbVNum.FormattingEnabled = true;
            this.cmbVNum.Location = new System.Drawing.Point(54, 47);
            this.cmbVNum.Name = "cmbVNum";
            this.cmbVNum.Size = new System.Drawing.Size(200, 21);
            this.cmbVNum.TabIndex = 30;
            // 
            // cmbCNum
            // 
            this.cmbCNum.FormattingEnabled = true;
            this.cmbCNum.Location = new System.Drawing.Point(54, 132);
            this.cmbCNum.Name = "cmbCNum";
            this.cmbCNum.Size = new System.Drawing.Size(200, 21);
            this.cmbCNum.TabIndex = 33;
            // 
            // txtPlace
            // 
            this.txtPlace.Location = new System.Drawing.Point(54, 104);
            this.txtPlace.Name = "txtPlace";
            this.txtPlace.Size = new System.Drawing.Size(200, 20);
            this.txtPlace.TabIndex = 32;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(278, 155);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 35;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click_1);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(6, 155);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 36;
            this.btnCancel.Text = "الغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(299, 136);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 13);
            this.label9.TabIndex = 28;
            this.label9.Text = " المحافظة:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(281, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "مكان المخالفة:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(254, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "تاريخ ووقت المخالفة:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(291, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "رقم المركبة:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(304, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 24;
            this.label2.Text = " المخالفة:";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(357, 155);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 41;
            this.btnClear.Text = "مسح الحقول";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnVeiw
            // 
            this.btnVeiw.Location = new System.Drawing.Point(433, 0);
            this.btnVeiw.Name = "btnVeiw";
            this.btnVeiw.Size = new System.Drawing.Size(161, 23);
            this.btnVeiw.TabIndex = 40;
            this.btnVeiw.Text = "استعراض";
            this.btnVeiw.UseVisualStyleBackColor = true;
            this.btnVeiw.Click += new System.EventHandler(this.btnVeiw_Click_1);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnBefore
            // 
            this.btnBefore.Location = new System.Drawing.Point(516, 155);
            this.btnBefore.Name = "btnBefore";
            this.btnBefore.Size = new System.Drawing.Size(34, 23);
            this.btnBefore.TabIndex = 42;
            this.btnBefore.Text = ">";
            this.btnBefore.UseVisualStyleBackColor = true;
            this.btnBefore.Click += new System.EventHandler(this.btnAfter_Click);
            // 
            // btnAfter
            // 
            this.btnAfter.Location = new System.Drawing.Point(469, 155);
            this.btnAfter.Name = "btnAfter";
            this.btnAfter.Size = new System.Drawing.Size(35, 23);
            this.btnAfter.TabIndex = 43;
            this.btnAfter.Text = "<";
            this.btnAfter.UseVisualStyleBackColor = true;
            this.btnAfter.Click += new System.EventHandler(this.btnBefore_Click);
            // 
            // btnLast
            // 
            this.btnLast.Location = new System.Drawing.Point(433, 155);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(28, 23);
            this.btnLast.TabIndex = 44;
            this.btnLast.Text = "<<";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.Location = new System.Drawing.Point(560, 155);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(34, 23);
            this.btnFirst.TabIndex = 45;
            this.btnFirst.Text = ">>";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // FrmAddViolation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 179);
            this.Controls.Add(this.btnFirst);
            this.Controls.Add(this.btnLast);
            this.Controls.Add(this.btnAfter);
            this.Controls.Add(this.btnBefore);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnVeiw);
            this.Controls.Add(this.gbData);
            this.Controls.Add(this.gbProcess);
            this.Name = "FrmAddViolation";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "العمليات على المخالفة";
            this.Load += new System.EventHandler(this.FrmAddViolation_Load);
            this.gbProcess.ResumeLayout(false);
            this.gbData.ResumeLayout(false);
            this.gbData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbProcess;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox gbData;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbN;
        private System.Windows.Forms.ComboBox cmbVNum;
        private System.Windows.Forms.ComboBox cmbCNum;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnVeiw;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.DateTimePicker dateTimeViolation;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnAfter;
        private System.Windows.Forms.Button btnBefore;
    }
}