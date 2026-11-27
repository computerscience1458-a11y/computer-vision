namespace النظام_المركزي_للمرور
{
    partial class FrmDeletViolation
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
            this.txtTotalMoney = new System.Windows.Forms.TextBox();
            this.txtMoney = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRemain = new System.Windows.Forms.TextBox();
            this.cmbVNum = new System.Windows.Forms.ComboBox();
            this.cmbCNum = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblPaidMoney = new System.Windows.Forms.Label();
            this.lblTotalMoney = new System.Windows.Forms.Label();
            this.lblRemain = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnView = new System.Windows.Forms.Button();
            this.dateTimePayment = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTotalMoney
            // 
            this.txtTotalMoney.Location = new System.Drawing.Point(130, 125);
            this.txtTotalMoney.Name = "txtTotalMoney";
            this.txtTotalMoney.Size = new System.Drawing.Size(121, 20);
            this.txtTotalMoney.TabIndex = 14;
            this.txtTotalMoney.TextChanged += new System.EventHandler(this.txtTotalMoney_TextChanged);
            // 
            // txtMoney
            // 
            this.txtMoney.Location = new System.Drawing.Point(130, 96);
            this.txtMoney.Name = "txtMoney";
            this.txtMoney.Size = new System.Drawing.Size(121, 20);
            this.txtMoney.TabIndex = 13;
            this.txtMoney.TextChanged += new System.EventHandler(this.txtMoney_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(4, 123);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(121, 13);
            this.label10.TabIndex = 6;
            this.label10.Text = "المبلغ الاجمالي للمخالفات:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(4, 94);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 13);
            this.label9.TabIndex = 5;
            this.label9.Text = "المبلغ المدفوع:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "رقم المحافظة:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "تاريخ الدفع:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "رقم المركبة:";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(2, 199);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 20;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(263, 199);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "الغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "الباقي:";
            // 
            // txtRemain
            // 
            this.txtRemain.Location = new System.Drawing.Point(130, 154);
            this.txtRemain.Name = "txtRemain";
            this.txtRemain.Size = new System.Drawing.Size(121, 20);
            this.txtRemain.TabIndex = 15;
            this.txtRemain.TextChanged += new System.EventHandler(this.txtRemain_TextChanged);
            // 
            // cmbVNum
            // 
            this.cmbVNum.FormattingEnabled = true;
            this.cmbVNum.Location = new System.Drawing.Point(130, 7);
            this.cmbVNum.Name = "cmbVNum";
            this.cmbVNum.Size = new System.Drawing.Size(121, 21);
            this.cmbVNum.TabIndex = 8;
            this.cmbVNum.SelectedIndexChanged += new System.EventHandler(this.cmbVNum_SelectedIndexChanged);
            this.cmbVNum.Leave += new System.EventHandler(this.cmbVNum_Leave);
            // 
            // cmbCNum
            // 
            this.cmbCNum.FormattingEnabled = true;
            this.cmbCNum.Location = new System.Drawing.Point(130, 66);
            this.cmbCNum.Name = "cmbCNum";
            this.cmbCNum.Size = new System.Drawing.Size(121, 21);
            this.cmbCNum.TabIndex = 11;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(255, 40);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 13);
            this.lblDate.TabIndex = 16;
            // 
            // lblPaidMoney
            // 
            this.lblPaidMoney.AutoSize = true;
            this.lblPaidMoney.Location = new System.Drawing.Point(255, 99);
            this.lblPaidMoney.Name = "lblPaidMoney";
            this.lblPaidMoney.Size = new System.Drawing.Size(0, 13);
            this.lblPaidMoney.TabIndex = 17;
            // 
            // lblTotalMoney
            // 
            this.lblTotalMoney.AutoSize = true;
            this.lblTotalMoney.Location = new System.Drawing.Point(256, 129);
            this.lblTotalMoney.Name = "lblTotalMoney";
            this.lblTotalMoney.Size = new System.Drawing.Size(0, 13);
            this.lblTotalMoney.TabIndex = 18;
            // 
            // lblRemain
            // 
            this.lblRemain.AutoSize = true;
            this.lblRemain.Location = new System.Drawing.Point(255, 156);
            this.lblRemain.Name = "lblRemain";
            this.lblRemain.Size = new System.Drawing.Size(0, 13);
            this.lblRemain.TabIndex = 19;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnView
            // 
            this.btnView.Enabled = false;
            this.btnView.Location = new System.Drawing.Point(118, 199);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(133, 23);
            this.btnView.TabIndex = 22;
            this.btnView.Text = "عرض مخالفات المركبة";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // dateTimePayment
            // 
            this.dateTimePayment.CustomFormat = "yyyy-MM-dd hh:mm:ss.000";
            this.dateTimePayment.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePayment.Location = new System.Drawing.Point(129, 37);
            this.dateTimePayment.Name = "dateTimePayment";
            this.dateTimePayment.RightToLeftLayout = true;
            this.dateTimePayment.Size = new System.Drawing.Size(121, 20);
            this.dateTimePayment.TabIndex = 52;
            // 
            // FrmDeletViolation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(339, 226);
            this.Controls.Add(this.dateTimePayment);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.lblRemain);
            this.Controls.Add(this.lblTotalMoney);
            this.Controls.Add(this.lblPaidMoney);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbVNum);
            this.Controls.Add(this.cmbCNum);
            this.Controls.Add(this.txtRemain);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtTotalMoney);
            this.Controls.Add(this.txtMoney);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Name = "FrmDeletViolation";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "حذف المخالفات";
            this.Load += new System.EventHandler(this.FrmDeletViolation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTotalMoney;
        private System.Windows.Forms.TextBox txtMoney;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRemain;
        private System.Windows.Forms.ComboBox cmbCNum;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblPaidMoney;
        private System.Windows.Forms.Label lblTotalMoney;
        private System.Windows.Forms.Label lblRemain;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnView;
        public System.Windows.Forms.ComboBox cmbVNum;
        private System.Windows.Forms.DateTimePicker dateTimePayment;
    }
}