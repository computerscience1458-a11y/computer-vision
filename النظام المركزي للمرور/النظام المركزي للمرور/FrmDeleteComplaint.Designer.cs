namespace النظام_المركزي_للمرور
{
    partial class FrmDeleteComplaint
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
            this.label3 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.gb = new System.Windows.Forms.GroupBox();
            this.dgvComplaintData = new System.Windows.Forms.DataGridView();
            this.cmbVNum = new System.Windows.Forms.ComboBox();
            this.btndelet = new System.Windows.Forms.Button();
            this.gb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComplaintData)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "رقم المركبة:";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(1, 224);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "موافق";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(234, 227);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "الغاء";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // gb
            // 
            this.gb.Controls.Add(this.dgvComplaintData);
            this.gb.Location = new System.Drawing.Point(1, 50);
            this.gb.Name = "gb";
            this.gb.Size = new System.Drawing.Size(308, 168);
            this.gb.TabIndex = 2;
            this.gb.TabStop = false;
            this.gb.Text = "بيانات الشكوى";
            // 
            // dgvComplaintData
            // 
            this.dgvComplaintData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComplaintData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvComplaintData.Location = new System.Drawing.Point(3, 16);
            this.dgvComplaintData.Name = "dgvComplaintData";
            this.dgvComplaintData.Size = new System.Drawing.Size(302, 149);
            this.dgvComplaintData.TabIndex = 0;
            // 
            // cmbVNum
            // 
            this.cmbVNum.FormattingEnabled = true;
            this.cmbVNum.Location = new System.Drawing.Point(69, 14);
            this.cmbVNum.Name = "cmbVNum";
            this.cmbVNum.Size = new System.Drawing.Size(121, 21);
            this.cmbVNum.TabIndex = 1;
            this.cmbVNum.SelectedIndexChanged += new System.EventHandler(this.cmbVNum_SelectedIndexChanged);
            // 
            // btndelet
            // 
            this.btndelet.Location = new System.Drawing.Point(234, 32);
            this.btndelet.Name = "btndelet";
            this.btndelet.Size = new System.Drawing.Size(75, 23);
            this.btndelet.TabIndex = 5;
            this.btndelet.Text = "حذف";
            this.btndelet.UseVisualStyleBackColor = true;
            this.btndelet.Click += new System.EventHandler(this.btndelet_Click);
            // 
            // FrmDeleteComplaint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 250);
            this.Controls.Add(this.btndelet);
            this.Controls.Add(this.cmbVNum);
            this.Controls.Add(this.gb);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.label3);
            this.Name = "FrmDeleteComplaint";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "حذف شكوى";
            this.Load += new System.EventHandler(this.FrmDeleteComplaint_Load);
            this.gb.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComplaintData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox gb;
        private System.Windows.Forms.DataGridView dgvComplaintData;
        private System.Windows.Forms.ComboBox cmbVNum;
        private System.Windows.Forms.Button btndelet;
    }
}