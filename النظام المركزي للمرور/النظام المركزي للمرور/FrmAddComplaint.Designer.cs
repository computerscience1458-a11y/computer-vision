namespace النظام_المركزي_للمرور
{
    partial class FrmAddComplaint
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
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbData = new System.Windows.Forms.GroupBox();
            this.dateTimeComplaint = new System.Windows.Forms.DateTimePicker();
            this.lblMoney = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbComplaintType = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbN = new System.Windows.Forms.ComboBox();
            this.cmbCNum = new System.Windows.Forms.ComboBox();
            this.txtMoney = new System.Windows.Forms.TextBox();
            this.txtComplaint = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnVeiw = new System.Windows.Forms.Button();
            this.gbProcess = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnAfter = new System.Windows.Forms.Button();
            this.btnBefore = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.gbData.SuspendLayout();
            this.gbProcess.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // gbData
            // 
            this.gbData.Controls.Add(this.dateTimeComplaint);
            this.gbData.Controls.Add(this.lblMoney);
            this.gbData.Controls.Add(this.lblDate);
            this.gbData.Controls.Add(this.btnOk);
            this.gbData.Controls.Add(this.btnCancel);
            this.gbData.Controls.Add(this.label5);
            this.gbData.Controls.Add(this.label1);
            this.gbData.Controls.Add(this.label10);
            this.gbData.Controls.Add(this.label9);
            this.gbData.Controls.Add(this.label7);
            this.gbData.Controls.Add(this.label4);
            this.gbData.Controls.Add(this.label3);
            this.gbData.Controls.Add(this.cmbComplaintType);
            this.gbData.Controls.Add(this.txtName);
            this.gbData.Controls.Add(this.cmbN);
            this.gbData.Controls.Add(this.cmbCNum);
            this.gbData.Controls.Add(this.txtMoney);
            this.gbData.Controls.Add(this.txtComplaint);
            this.gbData.Location = new System.Drawing.Point(3, 1);
            this.gbData.Name = "gbData";
            this.gbData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbData.Size = new System.Drawing.Size(377, 226);
            this.gbData.TabIndex = 24;
            this.gbData.TabStop = false;
            this.gbData.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // dateTimeComplaint
            // 
            this.dateTimeComplaint.CustomFormat = "yyyy-MM-dd hh:mm:ss.000";
            this.dateTimeComplaint.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeComplaint.Location = new System.Drawing.Point(68, 94);
            this.dateTimeComplaint.Name = "dateTimeComplaint";
            this.dateTimeComplaint.RightToLeftLayout = true;
            this.dateTimeComplaint.Size = new System.Drawing.Size(200, 20);
            this.dateTimeComplaint.TabIndex = 51;
            // 
            // lblMoney
            // 
            this.lblMoney.AutoSize = true;
            this.lblMoney.Location = new System.Drawing.Point(68, 177);
            this.lblMoney.Name = "lblMoney";
            this.lblMoney.Size = new System.Drawing.Size(0, 13);
            this.lblMoney.TabIndex = 50;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(67, 98);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 13);
            this.lblDate.TabIndex = 49;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(302, 203);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 47;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(0, 203);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 48;
            this.btnCancel.Text = "الغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(302, 46);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 46;
            this.label5.Text = "نوع الشكوى:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(299, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 45;
            this.label1.Text = "اسم المشتكي:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(331, 181);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 13);
            this.label10.TabIndex = 44;
            this.label10.Text = "المبلغ :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(320, 155);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 13);
            this.label9.TabIndex = 43;
            this.label9.Text = " المحافظة:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(320, 127);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 13);
            this.label7.TabIndex = 42;
            this.label7.Text = "الشكوى:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(265, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 13);
            this.label4.TabIndex = 41;
            this.label4.Text = "تاريخ ووقت الشكوى:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(308, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 40;
            this.label3.Text = "رقم المركبة:";
            // 
            // cmbComplaintType
            // 
            this.cmbComplaintType.FormattingEnabled = true;
            this.cmbComplaintType.Location = new System.Drawing.Point(68, 41);
            this.cmbComplaintType.Name = "cmbComplaintType";
            this.cmbComplaintType.Size = new System.Drawing.Size(200, 21);
            this.cmbComplaintType.TabIndex = 39;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(68, 68);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 20);
            this.txtName.TabIndex = 37;
            // 
            // cmbN
            // 
            this.cmbN.FormattingEnabled = true;
            this.cmbN.Location = new System.Drawing.Point(68, 14);
            this.cmbN.Name = "cmbN";
            this.cmbN.Size = new System.Drawing.Size(200, 21);
            this.cmbN.TabIndex = 29;
            // 
            // cmbCNum
            // 
            this.cmbCNum.FormattingEnabled = true;
            this.cmbCNum.Location = new System.Drawing.Point(68, 146);
            this.cmbCNum.Name = "cmbCNum";
            this.cmbCNum.Size = new System.Drawing.Size(200, 21);
            this.cmbCNum.TabIndex = 32;
            // 
            // txtMoney
            // 
            this.txtMoney.Location = new System.Drawing.Point(68, 173);
            this.txtMoney.Name = "txtMoney";
            this.txtMoney.Size = new System.Drawing.Size(200, 20);
            this.txtMoney.TabIndex = 33;
            this.txtMoney.TextChanged += new System.EventHandler(this.txtMoney_TextChanged);
            // 
            // txtComplaint
            // 
            this.txtComplaint.Location = new System.Drawing.Point(68, 120);
            this.txtComplaint.Name = "txtComplaint";
            this.txtComplaint.Size = new System.Drawing.Size(200, 20);
            this.txtComplaint.TabIndex = 31;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(383, 204);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 48;
            this.btnClear.Text = "مسح الحقول";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnVeiw
            // 
            this.btnVeiw.Location = new System.Drawing.Point(459, 2);
            this.btnVeiw.Name = "btnVeiw";
            this.btnVeiw.Size = new System.Drawing.Size(161, 23);
            this.btnVeiw.TabIndex = 47;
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
            this.gbProcess.Location = new System.Drawing.Point(459, 36);
            this.gbProcess.Name = "gbProcess";
            this.gbProcess.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbProcess.Size = new System.Drawing.Size(161, 145);
            this.gbProcess.TabIndex = 46;
            this.gbProcess.TabStop = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(0, 63);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(161, 23);
            this.btnDelete.TabIndex = 34;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(0, 109);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(161, 23);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "تعديل";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(0, 18);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(161, 23);
            this.btnAdd.TabIndex = 32;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.Location = new System.Drawing.Point(461, 204);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(34, 23);
            this.btnFirst.TabIndex = 52;
            this.btnFirst.Text = "<<";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnLast
            // 
            this.btnLast.Location = new System.Drawing.Point(594, 204);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(28, 23);
            this.btnLast.TabIndex = 51;
            this.btnLast.Text = ">>";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnAfter
            // 
            this.btnAfter.Location = new System.Drawing.Point(549, 204);
            this.btnAfter.Name = "btnAfter";
            this.btnAfter.Size = new System.Drawing.Size(35, 23);
            this.btnAfter.TabIndex = 50;
            this.btnAfter.Text = ">";
            this.btnAfter.UseVisualStyleBackColor = true;
            this.btnAfter.Click += new System.EventHandler(this.btnAfter_Click);
            // 
            // btnBefore
            // 
            this.btnBefore.Location = new System.Drawing.Point(505, 204);
            this.btnBefore.Name = "btnBefore";
            this.btnBefore.Size = new System.Drawing.Size(34, 23);
            this.btnBefore.TabIndex = 49;
            this.btnBefore.Text = "<";
            this.btnBefore.UseVisualStyleBackColor = true;
            this.btnBefore.Click += new System.EventHandler(this.btnBefore_Click);
            // 
            // FrmAddComplaint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(623, 229);
            this.Controls.Add(this.btnFirst);
            this.Controls.Add(this.btnLast);
            this.Controls.Add(this.btnAfter);
            this.Controls.Add(this.btnBefore);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnVeiw);
            this.Controls.Add(this.gbProcess);
            this.Controls.Add(this.gbData);
            this.Name = "FrmAddComplaint";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "عمليات على الشكاوى";
            this.Load += new System.EventHandler(this.FrmAddComplaint_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.gbData.ResumeLayout(false);
            this.gbData.PerformLayout();
            this.gbProcess.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.GroupBox gbData;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbComplaintType;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbN;
        private System.Windows.Forms.ComboBox cmbCNum;
        private System.Windows.Forms.TextBox txtMoney;
        private System.Windows.Forms.TextBox txtComplaint;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblMoney;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnVeiw;
        private System.Windows.Forms.GroupBox gbProcess;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnAfter;
        private System.Windows.Forms.Button btnBefore;
        private System.Windows.Forms.DateTimePicker dateTimeComplaint;
    }
}