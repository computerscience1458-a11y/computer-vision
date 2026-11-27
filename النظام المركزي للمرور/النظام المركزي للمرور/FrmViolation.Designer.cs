namespace النظام_المركزي_للمرور
{
    partial class FrmViolation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.btnPrViolation = new System.Windows.Forms.Button();
            this.btnDeleteViolation = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.btnViolationAndPoints = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblHeaderSub);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(420, 75);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblHeaderSub.Location = new System.Drawing.Point(135, 42);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(250, 15);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "قيد وضبط وتسديد المخالفات واستعراض السجلات";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(170, 10);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(215, 28);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "🚨 إدارة المخالفات المرورية";
            // 
            // btnPrViolation
            // 
            this.btnPrViolation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnPrViolation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrViolation.FlatAppearance.BorderSize = 0;
            this.btnPrViolation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrViolation.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrViolation.ForeColor = System.Drawing.Color.White;
            this.btnPrViolation.Location = new System.Drawing.Point(35, 100);
            this.btnPrViolation.Name = "btnPrViolation";
            this.btnPrViolation.Size = new System.Drawing.Size(350, 48);
            this.btnPrViolation.TabIndex = 1;
            this.btnPrViolation.Text = "➕  تسجيل وضبط مخالفة جديدة";
            this.btnPrViolation.UseVisualStyleBackColor = false;
            this.btnPrViolation.Click += new System.EventHandler(this.btnPrViolation_Click_1);
            // 
            // btnDeleteViolation
            // 
            this.btnDeleteViolation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteViolation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteViolation.FlatAppearance.BorderSize = 0;
            this.btnDeleteViolation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteViolation.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteViolation.ForeColor = System.Drawing.Color.White;
            this.btnDeleteViolation.Location = new System.Drawing.Point(35, 160);
            this.btnDeleteViolation.Name = "btnDeleteViolation";
            this.btnDeleteViolation.Size = new System.Drawing.Size(350, 48);
            this.btnDeleteViolation.TabIndex = 2;
            this.btnDeleteViolation.Text = "💳  تسديد وحذف مخالفة مركبة";
            this.btnDeleteViolation.UseVisualStyleBackColor = false;
            this.btnDeleteViolation.Click += new System.EventHandler(this.btnDeleteViolation_Click);
            // 
            // btnLog
            // 
            this.btnLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLog.FlatAppearance.BorderSize = 0;
            this.btnLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLog.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLog.ForeColor = System.Drawing.Color.White;
            this.btnLog.Location = new System.Drawing.Point(35, 220);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(350, 48);
            this.btnLog.TabIndex = 3;
            this.btnLog.Text = "📋  سجل المخالفين والبيانات التاريخية";
            this.btnLog.UseVisualStyleBackColor = false;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // btnViolationAndPoints
            // 
            this.btnViolationAndPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnViolationAndPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViolationAndPoints.FlatAppearance.BorderSize = 0;
            this.btnViolationAndPoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViolationAndPoints.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViolationAndPoints.ForeColor = System.Drawing.Color.White;
            this.btnViolationAndPoints.Location = new System.Drawing.Point(35, 280);
            this.btnViolationAndPoints.Name = "btnViolationAndPoints";
            this.btnViolationAndPoints.Size = new System.Drawing.Size(350, 48);
            this.btnViolationAndPoints.TabIndex = 4;
            this.btnViolationAndPoints.Text = "📊  لائحة جدول المخالفات ونقاط الجزاء";
            this.btnViolationAndPoints.UseVisualStyleBackColor = false;
            this.btnViolationAndPoints.Click += new System.EventHandler(this.btnViolationAndPoints_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClose.Location = new System.Drawing.Point(35, 345);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(350, 36);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "رجوع إلى القائمة الرئيسية";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmViolation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(420, 400);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnViolationAndPoints);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.btnDeleteViolation);
            this.Controls.Add(this.btnPrViolation);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmViolation";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة المخالفات المرورية";
            this.Load += new System.EventHandler(this.FrmViolation_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Button btnPrViolation;
        private System.Windows.Forms.Button btnDeleteViolation;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Button btnViolationAndPoints;
        private System.Windows.Forms.Button btnClose;
    }
}
