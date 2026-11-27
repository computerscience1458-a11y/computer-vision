namespace النظام_المركزي_للمرور
{
    partial class FrmViewViolation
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
            this.dgvVehicleViolation = new System.Windows.Forms.DataGridView();
            this.lblMoney = new System.Windows.Forms.Label();
            this.lblPoints = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicleViolation)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvVehicleViolation
            // 
            this.dgvVehicleViolation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehicleViolation.Location = new System.Drawing.Point(0, 1);
            this.dgvVehicleViolation.Name = "dgvVehicleViolation";
            this.dgvVehicleViolation.Size = new System.Drawing.Size(285, 206);
            this.dgvVehicleViolation.TabIndex = 0;
            // 
            // lblMoney
            // 
            this.lblMoney.AutoSize = true;
            this.lblMoney.Location = new System.Drawing.Point(-3, 210);
            this.lblMoney.Name = "lblMoney";
            this.lblMoney.Size = new System.Drawing.Size(73, 13);
            this.lblMoney.TabIndex = 1;
            this.lblMoney.Text = "المبلغ الاجمالي";
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.Location = new System.Drawing.Point(177, 210);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(105, 13);
            this.lblPoints.TabIndex = 2;
            this.lblPoints.Text = "مجموع نقاط المخالفات";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(0, 237);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "موافق";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(209, 237);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 4;
            this.button2.Text = "الغاء";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // FrmViewViolation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 260);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.lblMoney);
            this.Controls.Add(this.dgvVehicleViolation);
            this.Name = "FrmViewViolation";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مخالفات المركبة";
            this.Load += new System.EventHandler(this.FrmViewViolation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicleViolation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvVehicleViolation;
        private System.Windows.Forms.Label lblMoney;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}