namespace النظام_المركزي_للمرور
{
    partial class FrmViolationAndPoints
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
            this.dgvViolationAndPoints = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViolationAndPoints)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvViolationAndPoints
            // 
            this.dgvViolationAndPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViolationAndPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvViolationAndPoints.Location = new System.Drawing.Point(0, 0);
            this.dgvViolationAndPoints.Name = "dgvViolationAndPoints";
            this.dgvViolationAndPoints.Size = new System.Drawing.Size(284, 261);
            this.dgvViolationAndPoints.TabIndex = 0;
            // 
            // FrmViolationAndPoints
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.dgvViolationAndPoints);
            this.Name = "FrmViolationAndPoints";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المخالفات والنقاط لكل مخالفة";
            this.Load += new System.EventHandler(this.FrmViolationAndPoints_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViolationAndPoints)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvViolationAndPoints;
    }
}