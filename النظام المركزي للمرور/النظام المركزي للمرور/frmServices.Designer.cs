namespace النظام_المركزي_للمرور
{
    partial class frmServices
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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderIcon = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblFooterStatus = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.TableLayoutPanel();
            this.cardViolation = new System.Windows.Forms.Panel();
            this.btnViolation = new System.Windows.Forms.Button();
            this.lblCardVioDesc = new System.Windows.Forms.Label();
            this.lblCardVioTitle = new System.Windows.Forms.Label();
            this.lblCardVioIcon = new System.Windows.Forms.Label();
            this.cardComplaint = new System.Windows.Forms.Panel();
            this.btnComplaint = new System.Windows.Forms.Button();
            this.lblCardCompDesc = new System.Windows.Forms.Label();
            this.lblCardCompTitle = new System.Windows.Forms.Label();
            this.lblCardCompIcon = new System.Windows.Forms.Label();
            this.cardAccident = new System.Windows.Forms.Panel();
            this.btnAccident = new System.Windows.Forms.Button();
            this.lblCardAccDesc = new System.Windows.Forms.Label();
            this.lblCardAccTitle = new System.Windows.Forms.Label();
            this.lblCardAccIcon = new System.Windows.Forms.Label();
            this.cardRetrieval = new System.Windows.Forms.Panel();
            this.btnRetrievalData = new System.Windows.Forms.Button();
            this.lblCardRetDesc = new System.Windows.Forms.Label();
            this.lblCardRetTitle = new System.Windows.Forms.Label();
            this.lblCardRetIcon = new System.Windows.Forms.Label();
            this.cardVehicle = new System.Windows.Forms.Panel();
            this.btnAddData = new System.Windows.Forms.Button();
            this.lblCardVehDesc = new System.Windows.Forms.Label();
            this.lblCardVehTitle = new System.Windows.Forms.Label();
            this.lblCardVehIcon = new System.Windows.Forms.Label();
            this.cardLicense = new System.Windows.Forms.Panel();
            this.btnAddLicense = new System.Windows.Forms.Button();
            this.lblCardLicDesc = new System.Windows.Forms.Label();
            this.lblCardLicTitle = new System.Windows.Forms.Label();
            this.lblCardLicIcon = new System.Windows.Forms.Label();
            this.cardRefresh = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblCardRefDesc = new System.Windows.Forms.Label();
            this.lblCardRefTitle = new System.Windows.Forms.Label();
            this.lblCardRefIcon = new System.Windows.Forms.Label();
            this.cardSetting = new System.Windows.Forms.Panel();
            this.PbSetting = new System.Windows.Forms.Button();
            this.lblCardSetDesc = new System.Windows.Forms.Label();
            this.lblCardSetTitle = new System.Windows.Forms.Label();
            this.lblCardSetIcon = new System.Windows.Forms.Label();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.cardViolation.SuspendLayout();
            this.cardComplaint.SuspendLayout();
            this.cardAccident.SuspendLayout();
            this.cardRetrieval.SuspendLayout();
            this.cardVehicle.SuspendLayout();
            this.cardLicense.SuspendLayout();
            this.cardRefresh.SuspendLayout();
            this.cardSetting.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblTime);
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblHeaderSub);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Controls.Add(this.lblHeaderIcon);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(984, 85);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTime
            // 
            this.lblTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblTime.Location = new System.Drawing.Point(20, 48);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(260, 24);
            this.lblTime.TabIndex = 4;
            this.lblTime.Text = "التاريخ والوقت";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblUserInfo.Location = new System.Drawing.Point(20, 15);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(260, 26);
            this.lblUserInfo.TabIndex = 3;
            this.lblUserInfo.Text = "👤 المستخدم: مدير النظام | 📍 صنعاء";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblHeaderSub.Location = new System.Drawing.Point(540, 46);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(350, 17);
            this.lblHeaderSub.TabIndex = 2;
            this.lblHeaderSub.Text = "وزارة الداخلية - الإدارة العامة لشرطة السير | المنظومة المركزية الموحدة";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(620, 12);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(270, 30);
            this.lblHeaderTitle.TabIndex = 1;
            this.lblHeaderTitle.Text = "النظام المركزي الموحد للمرور";
            // 
            // lblHeaderIcon
            // 
            this.lblHeaderIcon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderIcon.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.lblHeaderIcon.Location = new System.Drawing.Point(905, 12);
            this.lblHeaderIcon.Name = "lblHeaderIcon";
            this.lblHeaderIcon.Size = new System.Drawing.Size(65, 60);
            this.lblHeaderIcon.TabIndex = 0;
            this.lblHeaderIcon.Text = "🚦";
            this.lblHeaderIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlFooter.Controls.Add(this.btnLogout);
            this.pnlFooter.Controls.Add(this.lblFooterStatus);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 620);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(984, 45);
            this.pnlFooter.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(15, 7);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 30);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblFooterStatus
            // 
            this.lblFooterStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFooterStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooterStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblFooterStatus.Location = new System.Drawing.Point(300, 10);
            this.lblFooterStatus.Name = "lblFooterStatus";
            this.lblFooterStatus.Size = new System.Drawing.Size(665, 25);
            this.lblFooterStatus.TabIndex = 0;
            this.lblFooterStatus.Text = "🟢 متصل بقاعدة البيانات المحلية | بيئة العمل .NET Framework 4.0";
            this.lblFooterStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlContent.Controls.Add(this.lblSectionTitle);
            this.pnlContent.Controls.Add(this.pnlGrid);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 85);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(25, 15, 25, 15);
            this.pnlContent.Size = new System.Drawing.Size(984, 535);
            this.pnlContent.TabIndex = 2;
            // 
            // lblSectionTitle
            // 
            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblSectionTitle.Location = new System.Drawing.Point(715, 12);
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(240, 21);
            this.lblSectionTitle.TabIndex = 1;
            this.lblSectionTitle.Text = "الخدمات والعمليات المركزية الرئيسية";
            // 
            // pnlGrid
            // 
            this.pnlGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGrid.ColumnCount = 4;
            this.pnlGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlGrid.Controls.Add(this.cardViolation, 0, 0);
            this.pnlGrid.Controls.Add(this.cardComplaint, 1, 0);
            this.pnlGrid.Controls.Add(this.cardAccident, 2, 0);
            this.pnlGrid.Controls.Add(this.cardRetrieval, 3, 0);
            this.pnlGrid.Controls.Add(this.cardVehicle, 0, 1);
            this.pnlGrid.Controls.Add(this.cardLicense, 1, 1);
            this.pnlGrid.Controls.Add(this.cardRefresh, 2, 1);
            this.pnlGrid.Controls.Add(this.cardSetting, 3, 1);
            this.pnlGrid.Location = new System.Drawing.Point(20, 42);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.RowCount = 2;
            this.pnlGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlGrid.Size = new System.Drawing.Size(944, 470);
            this.pnlGrid.TabIndex = 0;
            // 
            // cardViolation
            // 
            this.cardViolation.BackColor = System.Drawing.Color.White;
            this.cardViolation.Controls.Add(this.btnViolation);
            this.cardViolation.Controls.Add(this.lblCardVioDesc);
            this.cardViolation.Controls.Add(this.lblCardVioTitle);
            this.cardViolation.Controls.Add(this.lblCardVioIcon);
            this.cardViolation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardViolation.Location = new System.Drawing.Point(711, 8);
            this.cardViolation.Margin = new System.Windows.Forms.Padding(8);
            this.cardViolation.Name = "cardViolation";
            this.cardViolation.Padding = new System.Windows.Forms.Padding(12);
            this.cardViolation.Size = new System.Drawing.Size(225, 219);
            this.cardViolation.TabIndex = 0;
            this.cardViolation.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnViolation
            // 
            this.btnViolation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnViolation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViolation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnViolation.FlatAppearance.BorderSize = 0;
            this.btnViolation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViolation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViolation.ForeColor = System.Drawing.Color.White;
            this.btnViolation.Location = new System.Drawing.Point(12, 169);
            this.btnViolation.Name = "btnViolation";
            this.btnViolation.Size = new System.Drawing.Size(201, 38);
            this.btnViolation.TabIndex = 3;
            this.btnViolation.Text = "فتح إدارة المخالفات";
            this.btnViolation.UseVisualStyleBackColor = false;
            this.btnViolation.Click += new System.EventHandler(this.btnViolation_Click);
            // 
            // lblCardVioDesc
            // 
            this.lblCardVioDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardVioDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardVioDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardVioDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardVioDesc.Name = "lblCardVioDesc";
            this.lblCardVioDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardVioDesc.TabIndex = 2;
            this.lblCardVioDesc.Text = "قيد المخالفات، حذف وتسديد المخالفات، الاستعراض، وسجل النقاط والغرامات.";
            this.lblCardVioDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardVioTitle
            // 
            this.lblCardVioTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardVioTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardVioTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardVioTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardVioTitle.Name = "lblCardVioTitle";
            this.lblCardVioTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardVioTitle.TabIndex = 1;
            this.lblCardVioTitle.Text = "المخالفات المرورية";
            this.lblCardVioTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardVioIcon
            // 
            this.lblCardVioIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardVioIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardVioIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblCardVioIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardVioIcon.Name = "lblCardVioIcon";
            this.lblCardVioIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardVioIcon.TabIndex = 0;
            this.lblCardVioIcon.Text = "🚨";
            this.lblCardVioIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardComplaint
            // 
            this.cardComplaint.BackColor = System.Drawing.Color.White;
            this.cardComplaint.Controls.Add(this.btnComplaint);
            this.cardComplaint.Controls.Add(this.lblCardCompDesc);
            this.cardComplaint.Controls.Add(this.lblCardCompTitle);
            this.cardComplaint.Controls.Add(this.lblCardCompIcon);
            this.cardComplaint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardComplaint.Location = new System.Drawing.Point(475, 8);
            this.cardComplaint.Margin = new System.Windows.Forms.Padding(8);
            this.cardComplaint.Name = "cardComplaint";
            this.cardComplaint.Padding = new System.Windows.Forms.Padding(12);
            this.cardComplaint.Size = new System.Drawing.Size(225, 219);
            this.cardComplaint.TabIndex = 1;
            this.cardComplaint.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnComplaint
            // 
            this.btnComplaint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnComplaint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComplaint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnComplaint.FlatAppearance.BorderSize = 0;
            this.btnComplaint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplaint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComplaint.ForeColor = System.Drawing.Color.White;
            this.btnComplaint.Location = new System.Drawing.Point(12, 169);
            this.btnComplaint.Name = "btnComplaint";
            this.btnComplaint.Size = new System.Drawing.Size(201, 38);
            this.btnComplaint.TabIndex = 3;
            this.btnComplaint.Text = "فتح إدارة الشكاوى";
            this.btnComplaint.UseVisualStyleBackColor = false;
            this.btnComplaint.Click += new System.EventHandler(this.btnComplaint_Click);
            // 
            // lblCardCompDesc
            // 
            this.lblCardCompDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardCompDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardCompDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardCompDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardCompDesc.Name = "lblCardCompDesc";
            this.lblCardCompDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardCompDesc.TabIndex = 2;
            this.lblCardCompDesc.Text = "تسجيل ومتابعة شكاوى المواطنين ضد المركبات، وحذفها بعد التسوية القانونية.";
            this.lblCardCompDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardCompTitle
            // 
            this.lblCardCompTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardCompTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardCompTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardCompTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardCompTitle.Name = "lblCardCompTitle";
            this.lblCardCompTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardCompTitle.TabIndex = 1;
            this.lblCardCompTitle.Text = "إدارة الشكاوى";
            this.lblCardCompTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardCompIcon
            // 
            this.lblCardCompIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardCompIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardCompIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblCardCompIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardCompIcon.Name = "lblCardCompIcon";
            this.lblCardCompIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardCompIcon.TabIndex = 0;
            this.lblCardCompIcon.Text = "📋";
            this.lblCardCompIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardAccident
            // 
            this.cardAccident.BackColor = System.Drawing.Color.White;
            this.cardAccident.Controls.Add(this.btnAccident);
            this.cardAccident.Controls.Add(this.lblCardAccDesc);
            this.cardAccident.Controls.Add(this.lblCardAccTitle);
            this.cardAccident.Controls.Add(this.lblCardAccIcon);
            this.cardAccident.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAccident.Location = new System.Drawing.Point(239, 8);
            this.cardAccident.Margin = new System.Windows.Forms.Padding(8);
            this.cardAccident.Name = "cardAccident";
            this.cardAccident.Padding = new System.Windows.Forms.Padding(12);
            this.cardAccident.Size = new System.Drawing.Size(225, 219);
            this.cardAccident.TabIndex = 2;
            this.cardAccident.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnAccident
            // 
            this.btnAccident.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnAccident.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccident.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAccident.FlatAppearance.BorderSize = 0;
            this.btnAccident.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccident.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccident.ForeColor = System.Drawing.Color.White;
            this.btnAccident.Location = new System.Drawing.Point(12, 169);
            this.btnAccident.Name = "btnAccident";
            this.btnAccident.Size = new System.Drawing.Size(201, 38);
            this.btnAccident.TabIndex = 3;
            this.btnAccident.Text = "سجل الحوادث";
            this.btnAccident.UseVisualStyleBackColor = false;
            this.btnAccident.Click += new System.EventHandler(this.btnAccident_Click);
            // 
            // lblCardAccDesc
            // 
            this.lblCardAccDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardAccDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardAccDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardAccDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardAccDesc.Name = "lblCardAccDesc";
            this.lblCardAccDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardAccDesc.TabIndex = 2;
            this.lblCardAccDesc.Text = "توثيق تقارير الحوادث، حجم الأضرار بالمركبات، وحالة المصابين والملاحظات.";
            this.lblCardAccDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardAccTitle
            // 
            this.lblCardAccTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardAccTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardAccTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardAccTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardAccTitle.Name = "lblCardAccTitle";
            this.lblCardAccTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardAccTitle.TabIndex = 1;
            this.lblCardAccTitle.Text = "سجل الحوادث";
            this.lblCardAccTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardAccIcon
            // 
            this.lblCardAccIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardAccIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardAccIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblCardAccIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardAccIcon.Name = "lblCardAccIcon";
            this.lblCardAccIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardAccIcon.TabIndex = 0;
            this.lblCardAccIcon.Text = "⚠️";
            this.lblCardAccIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardRetrieval
            // 
            this.cardRetrieval.BackColor = System.Drawing.Color.White;
            this.cardRetrieval.Controls.Add(this.btnRetrievalData);
            this.cardRetrieval.Controls.Add(this.lblCardRetDesc);
            this.cardRetrieval.Controls.Add(this.lblCardRetTitle);
            this.cardRetrieval.Controls.Add(this.lblCardRetIcon);
            this.cardRetrieval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRetrieval.Location = new System.Drawing.Point(8, 8);
            this.cardRetrieval.Margin = new System.Windows.Forms.Padding(8);
            this.cardRetrieval.Name = "cardRetrieval";
            this.cardRetrieval.Padding = new System.Windows.Forms.Padding(12);
            this.cardRetrieval.Size = new System.Drawing.Size(225, 219);
            this.cardRetrieval.TabIndex = 3;
            this.cardRetrieval.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnRetrievalData
            // 
            this.btnRetrievalData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnRetrievalData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetrievalData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnRetrievalData.FlatAppearance.BorderSize = 0;
            this.btnRetrievalData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetrievalData.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetrievalData.ForeColor = System.Drawing.Color.White;
            this.btnRetrievalData.Location = new System.Drawing.Point(12, 169);
            this.btnRetrievalData.Name = "btnRetrievalData";
            this.btnRetrievalData.Size = new System.Drawing.Size(201, 38);
            this.btnRetrievalData.TabIndex = 3;
            this.btnRetrievalData.Text = "استرجاع وفحص";
            this.btnRetrievalData.UseVisualStyleBackColor = false;
            this.btnRetrievalData.Click += new System.EventHandler(this.btnRetrievalData_Click);
            // 
            // lblCardRetDesc
            // 
            this.lblCardRetDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRetDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRetDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardRetDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardRetDesc.Name = "lblCardRetDesc";
            this.lblCardRetDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardRetDesc.TabIndex = 2;
            this.lblCardRetDesc.Text = "استرجاع البيانات الشاملة، البحث المتقدم، وفحص الرخص منتهية الصلاحية آلياً.";
            this.lblCardRetDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardRetTitle
            // 
            this.lblCardRetTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRetTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRetTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardRetTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardRetTitle.Name = "lblCardRetTitle";
            this.lblCardRetTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardRetTitle.TabIndex = 1;
            this.lblCardRetTitle.Text = "استرجاع وفحص البيانات";
            this.lblCardRetTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardRetIcon
            // 
            this.lblCardRetIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRetIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRetIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.lblCardRetIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardRetIcon.Name = "lblCardRetIcon";
            this.lblCardRetIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardRetIcon.TabIndex = 0;
            this.lblCardRetIcon.Text = "🔍";
            this.lblCardRetIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardVehicle
            // 
            this.cardVehicle.BackColor = System.Drawing.Color.White;
            this.cardVehicle.Controls.Add(this.btnAddData);
            this.cardVehicle.Controls.Add(this.lblCardVehDesc);
            this.cardVehicle.Controls.Add(this.lblCardVehTitle);
            this.cardVehicle.Controls.Add(this.lblCardVehIcon);
            this.cardVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardVehicle.Location = new System.Drawing.Point(711, 243);
            this.cardVehicle.Margin = new System.Windows.Forms.Padding(8);
            this.cardVehicle.Name = "cardVehicle";
            this.cardVehicle.Padding = new System.Windows.Forms.Padding(12);
            this.cardVehicle.Size = new System.Drawing.Size(225, 219);
            this.cardVehicle.TabIndex = 4;
            this.cardVehicle.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnAddData
            // 
            this.btnAddData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnAddData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAddData.FlatAppearance.BorderSize = 0;
            this.btnAddData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddData.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddData.ForeColor = System.Drawing.Color.White;
            this.btnAddData.Location = new System.Drawing.Point(12, 169);
            this.btnAddData.Name = "btnAddData";
            this.btnAddData.Size = new System.Drawing.Size(201, 38);
            this.btnAddData.TabIndex = 3;
            this.btnAddData.Text = "تسجيل المركبات";
            this.btnAddData.UseVisualStyleBackColor = false;
            this.btnAddData.Click += new System.EventHandler(this.btnAdjustData_Click);
            // 
            // lblCardVehDesc
            // 
            this.lblCardVehDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardVehDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardVehDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardVehDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardVehDesc.Name = "lblCardVehDesc";
            this.lblCardVehDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardVehDesc.TabIndex = 2;
            this.lblCardVehDesc.Text = "تسجيل المركبات الجديدة، بيانات المالك، رخص السير، وإدراج صور المركبة والمالك.";
            this.lblCardVehDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardVehTitle
            // 
            this.lblCardVehTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardVehTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardVehTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardVehTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardVehTitle.Name = "lblCardVehTitle";
            this.lblCardVehTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardVehTitle.TabIndex = 1;
            this.lblCardVehTitle.Text = "بيانات المركبات والمالكين";
            this.lblCardVehTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardVehIcon
            // 
            this.lblCardVehIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardVehIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardVehIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblCardVehIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardVehIcon.Name = "lblCardVehIcon";
            this.lblCardVehIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardVehIcon.TabIndex = 0;
            this.lblCardVehIcon.Text = "🚗";
            this.lblCardVehIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardLicense
            // 
            this.cardLicense.BackColor = System.Drawing.Color.White;
            this.cardLicense.Controls.Add(this.btnAddLicense);
            this.cardLicense.Controls.Add(this.lblCardLicDesc);
            this.cardLicense.Controls.Add(this.lblCardLicTitle);
            this.cardLicense.Controls.Add(this.lblCardLicIcon);
            this.cardLicense.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLicense.Location = new System.Drawing.Point(475, 243);
            this.cardLicense.Margin = new System.Windows.Forms.Padding(8);
            this.cardLicense.Name = "cardLicense";
            this.cardLicense.Padding = new System.Windows.Forms.Padding(12);
            this.cardLicense.Size = new System.Drawing.Size(225, 219);
            this.cardLicense.TabIndex = 5;
            this.cardLicense.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnAddLicense
            // 
            this.btnAddLicense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnAddLicense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddLicense.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAddLicense.FlatAppearance.BorderSize = 0;
            this.btnAddLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddLicense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddLicense.ForeColor = System.Drawing.Color.White;
            this.btnAddLicense.Location = new System.Drawing.Point(12, 169);
            this.btnAddLicense.Name = "btnAddLicense";
            this.btnAddLicense.Size = new System.Drawing.Size(201, 38);
            this.btnAddLicense.TabIndex = 3;
            this.btnAddLicense.Text = "إصدار الرخص";
            this.btnAddLicense.UseVisualStyleBackColor = false;
            this.btnAddLicense.Click += new System.EventHandler(this.btnAddLicense_Click);
            // 
            // lblCardLicDesc
            // 
            this.lblCardLicDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardLicDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardLicDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardLicDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardLicDesc.Name = "lblCardLicDesc";
            this.lblCardLicDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardLicDesc.TabIndex = 2;
            this.lblCardLicDesc.Text = "إصدار وتوثيق رخص القيادة بأنواعها (خصوصي، عمومي، دراجات) وبيانات حامليها.";
            this.lblCardLicDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardLicTitle
            // 
            this.lblCardLicTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardLicTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardLicTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardLicTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardLicTitle.Name = "lblCardLicTitle";
            this.lblCardLicTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardLicTitle.TabIndex = 1;
            this.lblCardLicTitle.Text = "رخص القيادة";
            this.lblCardLicTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardLicIcon
            // 
            this.lblCardLicIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardLicIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardLicIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.lblCardLicIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardLicIcon.Name = "lblCardLicIcon";
            this.lblCardLicIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardLicIcon.TabIndex = 0;
            this.lblCardLicIcon.Text = "💳";
            this.lblCardLicIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardRefresh
            // 
            this.cardRefresh.BackColor = System.Drawing.Color.White;
            this.cardRefresh.Controls.Add(this.btnRefresh);
            this.cardRefresh.Controls.Add(this.lblCardRefDesc);
            this.cardRefresh.Controls.Add(this.lblCardRefTitle);
            this.cardRefresh.Controls.Add(this.lblCardRefIcon);
            this.cardRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRefresh.Location = new System.Drawing.Point(239, 243);
            this.cardRefresh.Margin = new System.Windows.Forms.Padding(8);
            this.cardRefresh.Name = "cardRefresh";
            this.cardRefresh.Padding = new System.Windows.Forms.Padding(12);
            this.cardRefresh.Size = new System.Drawing.Size(225, 219);
            this.cardRefresh.TabIndex = 6;
            this.cardRefresh.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(12, 169);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(201, 38);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "تجديد وتحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblCardRefDesc
            // 
            this.lblCardRefDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRefDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRefDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardRefDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardRefDesc.Name = "lblCardRefDesc";
            this.lblCardRefDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardRefDesc.TabIndex = 2;
            this.lblCardRefDesc.Text = "تجديد رخص السير ورخص القيادة المنتهية، واحتساب رسوم التجديد القانونية.";
            this.lblCardRefDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardRefTitle
            // 
            this.lblCardRefTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRefTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRefTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardRefTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardRefTitle.Name = "lblCardRefTitle";
            this.lblCardRefTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardRefTitle.TabIndex = 1;
            this.lblCardRefTitle.Text = "تجديد الرخص";
            this.lblCardRefTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardRefIcon
            // 
            this.lblCardRefIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRefIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRefIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.lblCardRefIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardRefIcon.Name = "lblCardRefIcon";
            this.lblCardRefIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardRefIcon.TabIndex = 0;
            this.lblCardRefIcon.Text = "🔄";
            this.lblCardRefIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardSetting
            // 
            this.cardSetting.BackColor = System.Drawing.Color.White;
            this.cardSetting.Controls.Add(this.PbSetting);
            this.cardSetting.Controls.Add(this.lblCardSetDesc);
            this.cardSetting.Controls.Add(this.lblCardSetTitle);
            this.cardSetting.Controls.Add(this.lblCardSetIcon);
            this.cardSetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSetting.Location = new System.Drawing.Point(8, 243);
            this.cardSetting.Margin = new System.Windows.Forms.Padding(8);
            this.cardSetting.Name = "cardSetting";
            this.cardSetting.Padding = new System.Windows.Forms.Padding(12);
            this.cardSetting.Size = new System.Drawing.Size(225, 219);
            this.cardSetting.TabIndex = 7;
            this.cardSetting.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // PbSetting
            // 
            this.PbSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.PbSetting.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PbSetting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PbSetting.FlatAppearance.BorderSize = 0;
            this.PbSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PbSetting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PbSetting.ForeColor = System.Drawing.Color.White;
            this.PbSetting.Location = new System.Drawing.Point(12, 169);
            this.PbSetting.Name = "PbSetting";
            this.PbSetting.Size = new System.Drawing.Size(201, 38);
            this.PbSetting.TabIndex = 3;
            this.PbSetting.Text = "إدارة النظام";
            this.PbSetting.UseVisualStyleBackColor = false;
            this.PbSetting.Click += new System.EventHandler(this.PbSetting_Click);
            // 
            // lblCardSetDesc
            // 
            this.lblCardSetDesc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardSetDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardSetDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardSetDesc.Location = new System.Drawing.Point(12, 90);
            this.lblCardSetDesc.Name = "lblCardSetDesc";
            this.lblCardSetDesc.Size = new System.Drawing.Size(201, 65);
            this.lblCardSetDesc.TabIndex = 2;
            this.lblCardSetDesc.Text = "إدارة حسابات الموظفين والصلاحيات، ومتابعة العمليات، وتخصيص مظهر النظام.";
            this.lblCardSetDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCardSetTitle
            // 
            this.lblCardSetTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardSetTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardSetTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardSetTitle.Location = new System.Drawing.Point(12, 60);
            this.lblCardSetTitle.Name = "lblCardSetTitle";
            this.lblCardSetTitle.Size = new System.Drawing.Size(201, 30);
            this.lblCardSetTitle.TabIndex = 1;
            this.lblCardSetTitle.Text = "النظام والمستخدمين";
            this.lblCardSetTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardSetIcon
            // 
            this.lblCardSetIcon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardSetIcon.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardSetIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCardSetIcon.Location = new System.Drawing.Point(12, 12);
            this.lblCardSetIcon.Name = "lblCardSetIcon";
            this.lblCardSetIcon.Size = new System.Drawing.Size(201, 48);
            this.lblCardSetIcon.TabIndex = 0;
            this.lblCardSetIcon.Text = "⚙️";
            this.lblCardSetIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clockTimer
            // 
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);
            // 
            // frmServices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(984, 665);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(900, 640);
            this.Name = "frmServices";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "النظام المركزي للمرور - لوحة التحكم والخدمات المركزية";
            this.Activated += new System.EventHandler(this.frmServices_Activated);
            this.Load += new System.EventHandler(this.frmServices_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.cardViolation.ResumeLayout(false);
            this.cardComplaint.ResumeLayout(false);
            this.cardAccident.ResumeLayout(false);
            this.cardRetrieval.ResumeLayout(false);
            this.cardVehicle.ResumeLayout(false);
            this.cardLicense.ResumeLayout(false);
            this.cardRefresh.ResumeLayout(false);
            this.cardSetting.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderIcon;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooterStatus;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.TableLayoutPanel pnlGrid;
        private System.Windows.Forms.Panel cardViolation;
        private System.Windows.Forms.Label lblCardVioIcon;
        private System.Windows.Forms.Label lblCardVioTitle;
        private System.Windows.Forms.Label lblCardVioDesc;
        private System.Windows.Forms.Button btnViolation;
        private System.Windows.Forms.Panel cardComplaint;
        private System.Windows.Forms.Label lblCardCompIcon;
        private System.Windows.Forms.Label lblCardCompTitle;
        private System.Windows.Forms.Label lblCardCompDesc;
        private System.Windows.Forms.Button btnComplaint;
        private System.Windows.Forms.Panel cardAccident;
        private System.Windows.Forms.Label lblCardAccIcon;
        private System.Windows.Forms.Label lblCardAccTitle;
        private System.Windows.Forms.Label lblCardAccDesc;
        private System.Windows.Forms.Button btnAccident;
        private System.Windows.Forms.Panel cardRetrieval;
        private System.Windows.Forms.Label lblCardRetIcon;
        private System.Windows.Forms.Label lblCardRetTitle;
        private System.Windows.Forms.Label lblCardRetDesc;
        private System.Windows.Forms.Button btnRetrievalData;
        private System.Windows.Forms.Panel cardVehicle;
        private System.Windows.Forms.Label lblCardVehIcon;
        private System.Windows.Forms.Label lblCardVehTitle;
        private System.Windows.Forms.Label lblCardVehDesc;
        private System.Windows.Forms.Button btnAddData;
        private System.Windows.Forms.Panel cardLicense;
        private System.Windows.Forms.Label lblCardLicIcon;
        private System.Windows.Forms.Label lblCardLicTitle;
        private System.Windows.Forms.Label lblCardLicDesc;
        private System.Windows.Forms.Button btnAddLicense;
        private System.Windows.Forms.Panel cardRefresh;
        private System.Windows.Forms.Label lblCardRefIcon;
        private System.Windows.Forms.Label lblCardRefTitle;
        private System.Windows.Forms.Label lblCardRefDesc;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel cardSetting;
        private System.Windows.Forms.Label lblCardSetIcon;
        private System.Windows.Forms.Label lblCardSetTitle;
        private System.Windows.Forms.Label lblCardSetDesc;
        private System.Windows.Forms.Button PbSetting;
        private System.Windows.Forms.Timer clockTimer;
    }
}
