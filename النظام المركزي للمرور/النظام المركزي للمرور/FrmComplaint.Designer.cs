namespace النظام_المركزي_للمرور
{
    partial class FrmComplaint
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
            this.btnAddComplaint = new System.Windows.Forms.Button();
            this.btnDeletComplaint = new System.Windows.Forms.Button();
            this.btnComplaintLog = new System.Windows.Forms.Button();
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
            this.lblHeaderSub.Location = new System.Drawing.Point(140, 42);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(245, 15);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "قيد الشكاوى ومعالجتها وتسويتها القانونية وحفظها";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(180, 10);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(205, 28);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "📋 إدارة وتتبع الشكاوى";
            // 
            // btnAddComplaint
            // 
            this.btnAddComplaint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnAddComplaint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddComplaint.FlatAppearance.BorderSize = 0;
            this.btnAddComplaint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddComplaint.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddComplaint.ForeColor = System.Drawing.Color.White;
            this.btnAddComplaint.Location = new System.Drawing.Point(35, 105);
            this.btnAddComplaint.Name = "btnAddComplaint";
            this.btnAddComplaint.Size = new System.Drawing.Size(350, 48);
            this.btnAddComplaint.TabIndex = 1;
            this.btnAddComplaint.Text = "➕  تسجيل شكوى جديدة ضد مركبة";
            this.btnAddComplaint.UseVisualStyleBackColor = false;
            this.btnAddComplaint.Click += new System.EventHandler(this.btnAddComplaint_Click);
            // 
            // btnDeletComplaint
            // 
            this.btnDeletComplaint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeletComplaint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeletComplaint.FlatAppearance.BorderSize = 0;
            this.btnDeletComplaint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletComplaint.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletComplaint.ForeColor = System.Drawing.Color.White;
            this.btnDeletComplaint.Location = new System.Drawing.Point(35, 170);
            this.btnDeletComplaint.Name = "btnDeletComplaint";
            this.btnDeletComplaint.Size = new System.Drawing.Size(350, 48);
            this.btnDeletComplaint.TabIndex = 2;
            this.btnDeletComplaint.Text = "🗑️  معالجة وإلغاء/حذف شكوى";
            this.btnDeletComplaint.UseVisualStyleBackColor = false;
            this.btnDeletComplaint.Click += new System.EventHandler(this.btnDeletComplaint_Click);
            // 
            // btnComplaintLog
            // 
            this.btnComplaintLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnComplaintLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComplaintLog.FlatAppearance.BorderSize = 0;
            this.btnComplaintLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplaintLog.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComplaintLog.ForeColor = System.Drawing.Color.White;
            this.btnComplaintLog.Location = new System.Drawing.Point(35, 235);
            this.btnComplaintLog.Name = "btnComplaintLog";
            this.btnComplaintLog.Size = new System.Drawing.Size(350, 48);
            this.btnComplaintLog.TabIndex = 3;
            this.btnComplaintLog.Text = "📑  سجل وتاريخ جميع الشكاوى";
            this.btnComplaintLog.UseVisualStyleBackColor = false;
            this.btnComplaintLog.Click += new System.EventHandler(this.btnComplaintLog_Click);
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
            this.btnClose.Location = new System.Drawing.Point(35, 305);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(350, 36);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "رجوع إلى القائمة الرئيسية";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmComplaint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(420, 365);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnComplaintLog);
            this.Controls.Add(this.btnDeletComplaint);
            this.Controls.Add(this.btnAddComplaint);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmComplaint";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة الشكاوى";
            this.Load += new System.EventHandler(this.FrmComplaint_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Button btnAddComplaint;
        private System.Windows.Forms.Button btnDeletComplaint;
        private System.Windows.Forms.Button btnComplaintLog;
        private System.Windows.Forms.Button btnClose;
    }
}
