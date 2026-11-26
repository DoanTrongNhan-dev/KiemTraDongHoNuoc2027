namespace KiemTraDongHoNuoc.Forms
{
    partial class MainForm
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

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpFile = new System.Windows.Forms.GroupBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.dtpNgayKiemTra = new System.Windows.Forms.DateTimePicker();
            this.lblNgay = new System.Windows.Forms.Label();
            this.lblKhongTangFiles = new System.Windows.Forms.Label();
            this.txtKhongTangFiles = new System.Windows.Forms.TextBox();
            this.btnBrowseKhongTang = new System.Windows.Forms.Button();
            this.btnExportKhongTang = new System.Windows.Forms.Button();
            this.btnClearKhongTang = new System.Windows.Forms.Button();
            this.btnClearActiveCust = new System.Windows.Forms.Button();
            this.btnTaiTuWebActiveCust = new System.Windows.Forms.Button();
            this.btnBrowseActiveCust = new System.Windows.Forms.Button();
            this.txtActiveCustPath = new System.Windows.Forms.TextBox();
            this.lblActiveCust = new System.Windows.Forms.Label();
            this.btnClearMeter = new System.Windows.Forms.Button();
            this.btnTaiTuWebMeter = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.lblFile = new System.Windows.Forms.Label();
            this.pnlKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblEligibleVal = new System.Windows.Forms.Label();
            this.lblEligibleTitle = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblNotYetVal = new System.Windows.Forms.Label();
            this.lblNotYetTitle = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblCutVal = new System.Windows.Forms.Label();
            this.lblCutTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblPhuong = new System.Windows.Forms.Label();
            this.cboPhuong = new System.Windows.Forms.ComboBox();
            this.lblKhoi = new System.Windows.Forms.Label();
            this.cboKhoi = new System.Windows.Forms.ComboBox();
            this.lblSort = new System.Windows.Forms.Label();
            this.cboSort = new System.Windows.Forms.ComboBox();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.btnKiemTra6Thang = new System.Windows.Forms.Button();
            this.lblFilterCount = new System.Windows.Forms.Label();
            this.btnCopyMenu = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblProgressText = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgBar = new System.Windows.Forms.ToolStripProgressBar();
            this.pnlHeader.SuspendLayout();
            this.grpFile.SuspendLayout();
            this.pnlKpi.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.LightCyan;
            this.lblSubTitle.Location = new System.Drawing.Point(20, 40);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(530, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "CÔNG TY TNHH MTV CẤP NƯỚC CAO BẰNG — Bộ lọc dữ liệu chuẩn kiểm định định kỳ 5 năm";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(650, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CÔNG CỤ RÀ SOÁT & KIỂM TRA ĐỒNG HỒ NƯỚC CẦN THAY NĂM 2027";
            // 
            // grpFile
            // 
            this.grpFile.Controls.Add(this.btnClearKhongTang);
            this.grpFile.Controls.Add(this.btnExportKhongTang);
            this.grpFile.Controls.Add(this.btnBrowseKhongTang);
            this.grpFile.Controls.Add(this.txtKhongTangFiles);
            this.grpFile.Controls.Add(this.lblKhongTangFiles);
            this.grpFile.Controls.Add(this.btnExport);
            this.grpFile.Controls.Add(this.btnKiemTra6Thang);
            this.grpFile.Controls.Add(this.btnCheck);
            this.grpFile.Controls.Add(this.dtpNgayKiemTra);
            this.grpFile.Controls.Add(this.lblNgay);
            this.grpFile.Controls.Add(this.btnClearActiveCust);
            this.grpFile.Controls.Add(this.btnTaiTuWebActiveCust);
            this.grpFile.Controls.Add(this.btnBrowseActiveCust);
            this.grpFile.Controls.Add(this.txtActiveCustPath);
            this.grpFile.Controls.Add(this.lblActiveCust);
            this.grpFile.Controls.Add(this.btnClearMeter);
            this.grpFile.Controls.Add(this.btnTaiTuWebMeter);
            this.grpFile.Controls.Add(this.btnBrowse);
            this.grpFile.Controls.Add(this.txtFilePath);
            this.grpFile.Controls.Add(this.lblFile);
            this.grpFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFile.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpFile.Location = new System.Drawing.Point(0, 70);
            this.grpFile.Name = "grpFile";
            this.grpFile.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.grpFile.Size = new System.Drawing.Size(1184, 180);
            this.grpFile.TabIndex = 1;
            this.grpFile.TabStop = false;
            this.grpFile.Text = "Cấu hình đầu vào & Tiêu chí rà soát năm 2027";
            // 
            // lblKhongTangFiles
            // 
            this.lblKhongTangFiles.AutoSize = true;
            this.lblKhongTangFiles.Location = new System.Drawing.Point(15, 95);
            this.lblKhongTangFiles.Name = "lblKhongTangFiles";
            this.lblKhongTangFiles.Size = new System.Drawing.Size(210, 17);
            this.lblKhongTangFiles.TabIndex = 11;
            this.lblKhongTangFiles.Text = "3. File KH không tăng 6T / Đã thay mới:";
            // 
            // txtKhongTangFiles
            // 
            this.txtKhongTangFiles.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKhongTangFiles.BackColor = System.Drawing.Color.White;
            this.txtKhongTangFiles.Location = new System.Drawing.Point(235, 92);
            this.txtKhongTangFiles.Name = "txtKhongTangFiles";
            this.txtKhongTangFiles.PlaceholderText = "Chưa chọn — nạp file để không cần quét lại hoặc bỏ qua nếu muốn quét web";
            this.txtKhongTangFiles.ReadOnly = true;
            this.txtKhongTangFiles.Size = new System.Drawing.Size(585, 24);
            this.txtKhongTangFiles.TabIndex = 12;
            // 
            // btnBrowseKhongTang
            // 
            this.btnBrowseKhongTang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseKhongTang.Location = new System.Drawing.Point(830, 90);
            this.btnBrowseKhongTang.Name = "btnBrowseKhongTang";
            this.btnBrowseKhongTang.Size = new System.Drawing.Size(115, 28);
            this.btnBrowseKhongTang.TabIndex = 13;
            this.btnBrowseKhongTang.Text = "📁 Nạp file...";
            this.btnBrowseKhongTang.UseVisualStyleBackColor = true;
            this.btnBrowseKhongTang.Click += new System.EventHandler(this.btnBrowseKhongTang_Click);
            // 
            // btnExportKhongTang
            // 
            this.btnExportKhongTang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportKhongTang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnExportKhongTang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportKhongTang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportKhongTang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportKhongTang.ForeColor = System.Drawing.Color.White;
            this.btnExportKhongTang.Location = new System.Drawing.Point(955, 90);
            this.btnExportKhongTang.Name = "btnExportKhongTang";
            this.btnExportKhongTang.Size = new System.Drawing.Size(115, 28);
            this.btnExportKhongTang.TabIndex = 14;
            this.btnExportKhongTang.Text = "💾 Xuất file 6T...";
            this.btnExportKhongTang.UseVisualStyleBackColor = false;
            this.btnExportKhongTang.Click += new System.EventHandler(this.btnExportKhongTang_Click);
            // 
            // btnClearKhongTang
            // 
            this.btnClearKhongTang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearKhongTang.Location = new System.Drawing.Point(1075, 90);
            this.btnClearKhongTang.Name = "btnClearKhongTang";
            this.btnClearKhongTang.Size = new System.Drawing.Size(95, 28);
            this.btnClearKhongTang.TabIndex = 15;
            this.btnClearKhongTang.Text = "✕ Xóa";
            this.btnClearKhongTang.UseVisualStyleBackColor = true;
            this.btnClearKhongTang.Click += new System.EventHandler(this.btnClearKhongTang_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheck.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCheck.ForeColor = System.Drawing.Color.White;
            this.btnCheck.Location = new System.Drawing.Point(510, 130);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(205, 36);
            this.btnCheck.TabIndex = 18;
            this.btnCheck.Text = "🔍 Bắt Đầu Rà Soát";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnKiemTra6Thang
            // 
            this.btnKiemTra6Thang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKiemTra6Thang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnKiemTra6Thang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKiemTra6Thang.Enabled = false;
            this.btnKiemTra6Thang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiemTra6Thang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKiemTra6Thang.ForeColor = System.Drawing.Color.White;
            this.btnKiemTra6Thang.Location = new System.Drawing.Point(725, 130);
            this.btnKiemTra6Thang.Name = "btnKiemTra6Thang";
            this.btnKiemTra6Thang.Size = new System.Drawing.Size(220, 36);
            this.btnKiemTra6Thang.TabIndex = 19;
            this.btnKiemTra6Thang.Text = "📊 Quét Tiêu Thụ (Đủ ĐK)";
            this.btnKiemTra6Thang.UseVisualStyleBackColor = false;
            this.btnKiemTra6Thang.Click += new System.EventHandler(this.btnKiemTra6Thang_Click);
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.Enabled = false;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(955, 130);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(215, 36);
            this.btnExport.TabIndex = 20;
            this.btnExport.Text = "💾 Xuất Excel Theo Đang Lọc";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // dtpNgayKiemTra
            // 
            this.dtpNgayKiemTra.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayKiemTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayKiemTra.Location = new System.Drawing.Point(235, 135);
            this.dtpNgayKiemTra.Name = "dtpNgayKiemTra";
            this.dtpNgayKiemTra.Size = new System.Drawing.Size(140, 24);
            this.dtpNgayKiemTra.TabIndex = 17;
            // 
            // lblNgay
            // 
            this.lblNgay.AutoSize = true;
            this.lblNgay.Location = new System.Drawing.Point(15, 138);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Size = new System.Drawing.Size(125, 17);
            this.lblNgay.TabIndex = 16;
            this.lblNgay.Text = "Mốc ngày kiểm tra:";
            // 
            // btnClearActiveCust
            // 
            this.btnClearActiveCust.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearActiveCust.Location = new System.Drawing.Point(1075, 55);
            this.btnClearActiveCust.Name = "btnClearActiveCust";
            this.btnClearActiveCust.Size = new System.Drawing.Size(95, 28);
            this.btnClearActiveCust.TabIndex = 2;
            this.btnClearActiveCust.Text = "✕ Xóa";
            this.btnClearActiveCust.UseVisualStyleBackColor = true;
            this.btnClearActiveCust.Click += new System.EventHandler(this.btnClearActiveCust_Click);
            // 
            // btnTaiTuWebActiveCust
            // 
            this.btnTaiTuWebActiveCust.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTaiTuWebActiveCust.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnTaiTuWebActiveCust.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaiTuWebActiveCust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiTuWebActiveCust.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTaiTuWebActiveCust.ForeColor = System.Drawing.Color.White;
            this.btnTaiTuWebActiveCust.Location = new System.Drawing.Point(955, 55);
            this.btnTaiTuWebActiveCust.Name = "btnTaiTuWebActiveCust";
            this.btnTaiTuWebActiveCust.Size = new System.Drawing.Size(115, 28);
            this.btnTaiTuWebActiveCust.TabIndex = 1;
            this.btnTaiTuWebActiveCust.Text = "🌐 Tải từ web...";
            this.btnTaiTuWebActiveCust.UseVisualStyleBackColor = false;
            this.btnTaiTuWebActiveCust.Click += new System.EventHandler(this.btnTaiTuWebActiveCust_Click);
            // 
            // btnBrowseActiveCust
            // 
            this.btnBrowseActiveCust.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseActiveCust.Location = new System.Drawing.Point(830, 55);
            this.btnBrowseActiveCust.Name = "btnBrowseActiveCust";
            this.btnBrowseActiveCust.Size = new System.Drawing.Size(115, 28);
            this.btnBrowseActiveCust.TabIndex = 0;
            this.btnBrowseActiveCust.Text = "📁 Chọn file...";
            this.btnBrowseActiveCust.UseVisualStyleBackColor = true;
            this.btnBrowseActiveCust.Click += new System.EventHandler(this.btnBrowseActiveCust_Click);
            // 
            // txtActiveCustPath
            // 
            this.txtActiveCustPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtActiveCustPath.Location = new System.Drawing.Point(235, 57);
            this.txtActiveCustPath.Name = "txtActiveCustPath";
            this.txtActiveCustPath.PlaceholderText = "Chọn file DanhSachKhachHang.xlsx hoặc bấm '🌐 Tải từ web...' (đây là file khách hàng gốc để đối soát)";
            this.txtActiveCustPath.Size = new System.Drawing.Size(585, 24);
            this.txtActiveCustPath.TabIndex = 0;
            // 
            // lblActiveCust
            // 
            this.lblActiveCust.AutoSize = true;
            this.lblActiveCust.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblActiveCust.Location = new System.Drawing.Point(15, 60);
            this.lblActiveCust.Name = "lblActiveCust";
            this.lblActiveCust.Size = new System.Drawing.Size(215, 17);
            this.lblActiveCust.TabIndex = 0;
            this.lblActiveCust.Text = "2. File KH còn hiệu lực (File gốc):";
            // 
            // btnClearMeter
            // 
            this.btnClearMeter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearMeter.Location = new System.Drawing.Point(1075, 20);
            this.btnClearMeter.Name = "btnClearMeter";
            this.btnClearMeter.Size = new System.Drawing.Size(95, 28);
            this.btnClearMeter.TabIndex = 5;
            this.btnClearMeter.Text = "✕ Xóa";
            this.btnClearMeter.UseVisualStyleBackColor = true;
            this.btnClearMeter.Click += new System.EventHandler(this.btnClearMeter_Click);
            // 
            // btnTaiTuWebMeter
            // 
            this.btnTaiTuWebMeter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTaiTuWebMeter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnTaiTuWebMeter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaiTuWebMeter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiTuWebMeter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTaiTuWebMeter.ForeColor = System.Drawing.Color.White;
            this.btnTaiTuWebMeter.Location = new System.Drawing.Point(955, 20);
            this.btnTaiTuWebMeter.Name = "btnTaiTuWebMeter";
            this.btnTaiTuWebMeter.Size = new System.Drawing.Size(115, 28);
            this.btnTaiTuWebMeter.TabIndex = 4;
            this.btnTaiTuWebMeter.Text = "🌐 Tải từ web...";
            this.btnTaiTuWebMeter.UseVisualStyleBackColor = false;
            this.btnTaiTuWebMeter.Click += new System.EventHandler(this.btnTaiTuWebMeter_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowse.Location = new System.Drawing.Point(830, 20);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(115, 28);
            this.btnBrowse.TabIndex = 3;
            this.btnBrowse.Text = "📁 Chọn file...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFilePath.Location = new System.Drawing.Point(235, 22);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.PlaceholderText = "Chọn file hoặc bấm '🌐 Tải từ web...' để quét các tháng năm 2027 từ DanhSachKHDenHanKiemDinhTrongThang.aspx";
            this.txtFilePath.Size = new System.Drawing.Size(585, 24);
            this.txtFilePath.TabIndex = 2;
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = true;
            this.lblFile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFile.Location = new System.Drawing.Point(15, 25);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(215, 17);
            this.lblFile.TabIndex = 1;
            this.lblFile.Text = "1. File KH cần thay ĐH năm 2027:";
            // 
            // pnlKpi
            // 
            this.pnlKpi.ColumnCount = 4;
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.Controls.Add(this.pnlCard1, 0, 0);
            this.pnlKpi.Controls.Add(this.pnlCard2, 1, 0);
            this.pnlKpi.Controls.Add(this.pnlCard3, 2, 0);
            this.pnlKpi.Controls.Add(this.pnlCard4, 3, 0);
            this.pnlKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpi.Location = new System.Drawing.Point(0, 250);
            this.pnlKpi.Name = "pnlKpi";
            this.pnlKpi.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pnlKpi.RowCount = 1;
            this.pnlKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlKpi.Size = new System.Drawing.Size(1184, 85);
            this.pnlKpi.TabIndex = 2;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.pnlCard1.Controls.Add(this.lblTotalVal);
            this.pnlCard1.Controls.Add(this.lblTotalTitle);
            this.pnlCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard1.Location = new System.Drawing.Point(13, 8);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(285, 69);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblTotalVal
            // 
            this.lblTotalVal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalVal.ForeColor = System.Drawing.Color.White;
            this.lblTotalVal.Location = new System.Drawing.Point(0, 27);
            this.lblTotalVal.Name = "lblTotalVal";
            this.lblTotalVal.Padding = new System.Windows.Forms.Padding(10, 0, 0, 5);
            this.lblTotalVal.Size = new System.Drawing.Size(285, 42);
            this.lblTotalVal.TabIndex = 1;
            this.lblTotalVal.Text = "0";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalTitle.Location = new System.Drawing.Point(10, 8);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(149, 17);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "TỔNG SỐ ĐỒNG HỒ";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.pnlCard2.Controls.Add(this.lblEligibleVal);
            this.pnlCard2.Controls.Add(this.lblEligibleTitle);
            this.pnlCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard2.Location = new System.Drawing.Point(304, 8);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(285, 69);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblEligibleVal
            // 
            this.lblEligibleVal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblEligibleVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblEligibleVal.ForeColor = System.Drawing.Color.White;
            this.lblEligibleVal.Location = new System.Drawing.Point(0, 27);
            this.lblEligibleVal.Name = "lblEligibleVal";
            this.lblEligibleVal.Padding = new System.Windows.Forms.Padding(10, 0, 0, 5);
            this.lblEligibleVal.Size = new System.Drawing.Size(285, 42);
            this.lblEligibleVal.TabIndex = 1;
            this.lblEligibleVal.Text = "0";
            // 
            // lblEligibleTitle
            // 
            this.lblEligibleTitle.AutoSize = true;
            this.lblEligibleTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEligibleTitle.ForeColor = System.Drawing.Color.White;
            this.lblEligibleTitle.Location = new System.Drawing.Point(10, 8);
            this.lblEligibleTitle.Name = "lblEligibleTitle";
            this.lblEligibleTitle.Size = new System.Drawing.Size(193, 17);
            this.lblEligibleTitle.TabIndex = 0;
            this.lblEligibleTitle.Text = "ĐỦ ĐIỀU KIỆN (>= 5 NĂM)";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.pnlCard3.Controls.Add(this.lblNotYetVal);
            this.pnlCard3.Controls.Add(this.lblNotYetTitle);
            this.pnlCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard3.Location = new System.Drawing.Point(595, 8);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(285, 69);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblNotYetVal
            // 
            this.lblNotYetVal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblNotYetVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNotYetVal.ForeColor = System.Drawing.Color.White;
            this.lblNotYetVal.Location = new System.Drawing.Point(0, 27);
            this.lblNotYetVal.Name = "lblNotYetVal";
            this.lblNotYetVal.Padding = new System.Windows.Forms.Padding(10, 0, 0, 5);
            this.lblNotYetVal.Size = new System.Drawing.Size(285, 42);
            this.lblNotYetVal.TabIndex = 1;
            this.lblNotYetVal.Text = "0";
            // 
            // lblNotYetTitle
            // 
            this.lblNotYetTitle.AutoSize = true;
            this.lblNotYetTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNotYetTitle.ForeColor = System.Drawing.Color.White;
            this.lblNotYetTitle.Location = new System.Drawing.Point(10, 8);
            this.lblNotYetTitle.Name = "lblNotYetTitle";
            this.lblNotYetTitle.Size = new System.Drawing.Size(130, 17);
            this.lblNotYetTitle.TabIndex = 0;
            this.lblNotYetTitle.Text = "CHƯA ĐỦ 5 NĂM";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.pnlCard4.Controls.Add(this.lblCutVal);
            this.pnlCard4.Controls.Add(this.lblCutTitle);
            this.pnlCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard4.Location = new System.Drawing.Point(886, 8);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(285, 69);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblCutVal
            // 
            this.lblCutVal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCutVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCutVal.ForeColor = System.Drawing.Color.White;
            this.lblCutVal.Location = new System.Drawing.Point(0, 27);
            this.lblCutVal.Name = "lblCutVal";
            this.lblCutVal.Padding = new System.Windows.Forms.Padding(10, 0, 0, 5);
            this.lblCutVal.Size = new System.Drawing.Size(285, 42);
            this.lblCutVal.TabIndex = 1;
            this.lblCutVal.Text = "0";
            // 
            // lblCutTitle
            // 
            this.lblCutTitle.AutoSize = true;
            this.lblCutTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCutTitle.ForeColor = System.Drawing.Color.White;
            this.lblCutTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCutTitle.Name = "lblCutTitle";
            this.lblCutTitle.Size = new System.Drawing.Size(185, 17);
            this.lblCutTitle.TabIndex = 0;
            this.lblCutTitle.Text = "ĐÃ HỦY / CẮT / BẤT THƯỜNG";
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblFilterCount);
            this.pnlFilter.Controls.Add(this.btnResetFilter);
            this.pnlFilter.Controls.Add(this.cboKhoi);
            this.pnlFilter.Controls.Add(this.lblKhoi);
            this.pnlFilter.Controls.Add(this.cboPhuong);
            this.pnlFilter.Controls.Add(this.lblPhuong);
            this.pnlFilter.Controls.Add(this.cboSort);
            this.pnlFilter.Controls.Add(this.lblSort);
            this.pnlFilter.Controls.Add(this.btnCopyMenu);
            this.pnlFilter.Controls.Add(this.cboFilter);
            this.pnlFilter.Controls.Add(this.lblFilterStatus);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.lblSearch);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pnlFilter.Location = new System.Drawing.Point(0, 297);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1184, 78);
            this.pnlFilter.TabIndex = 3;
            // 
            // btnCopyMenu
            // 
            this.btnCopyMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopyMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.btnCopyMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCopyMenu.Location = new System.Drawing.Point(995, 8);
            this.btnCopyMenu.Name = "btnCopyMenu";
            this.btnCopyMenu.Size = new System.Drawing.Size(175, 28);
            this.btnCopyMenu.TabIndex = 6;
            this.btnCopyMenu.Text = "📋 Tiện ích Sao chép ▾";
            this.btnCopyMenu.UseVisualStyleBackColor = false;
            this.btnCopyMenu.Click += new System.EventHandler(this.btnCopyMenu_Click);
            // 
            // cboSort
            // 
            this.cboSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSort.FormattingEnabled = true;
            this.cboSort.Items.AddRange(new object[] {
            "Tuổi ĐH: Thấp ➔ Cao (gần 5 năm)",
            "Tuổi ĐH: Cao ➔ Thấp (lâu nhất)",
            "Theo Phường/Xã ➔ Tổ/Khu/Xóm",
            "Theo Tên KH (A ➔ Z)",
            "Theo Mã KH (A ➔ Z)"});
            this.cboSort.Location = new System.Drawing.Point(745, 9);
            this.cboSort.Name = "cboSort";
            this.cboSort.Size = new System.Drawing.Size(235, 24);
            this.cboSort.TabIndex = 5;
            this.cboSort.SelectedIndexChanged += new System.EventHandler(this.cboSort_SelectedIndexChanged);
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.Location = new System.Drawing.Point(680, 12);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(59, 17);
            this.lblSort.TabIndex = 4;
            this.lblSort.Text = "Sắp xếp:";
            // 
            // cboFilter
            // 
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.FormattingEnabled = true;
            this.cboFilter.Items.AddRange(new object[] {
            "Tất cả danh sách",
            "Đủ điều kiện (>= 5 năm)",
            "Không tăng CS 6 tháng (0 m³)",
            "Khách hàng đã Hủy hợp đồng",
            "Khách hàng đã Cắt nước",
            "Chưa đủ 5 năm",
            "Cảnh báo mới thay"});
            this.cboFilter.Location = new System.Drawing.Point(435, 9);
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.Size = new System.Drawing.Size(235, 24);
            this.cboFilter.TabIndex = 3;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Location = new System.Drawing.Point(348, 12);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(71, 17);
            this.lblFilterStatus.TabIndex = 2;
            this.lblFilterStatus.Text = "Trạng thái:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(105, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Mã KH, Tên, Số ĐH...";
            this.txtSearch.Size = new System.Drawing.Size(235, 24);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(15, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(81, 17);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "🔍 Tìm kiếm:";
            // 
            // lblPhuong
            // 
            this.lblPhuong.AutoSize = true;
            this.lblPhuong.Location = new System.Drawing.Point(15, 45);
            this.lblPhuong.Name = "lblPhuong";
            this.lblPhuong.Size = new System.Drawing.Size(91, 17);
            this.lblPhuong.TabIndex = 7;
            this.lblPhuong.Text = "🏘️ Phường/Xã:";
            // 
            // cboPhuong
            // 
            this.cboPhuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhuong.FormattingEnabled = true;
            this.cboPhuong.Location = new System.Drawing.Point(105, 42);
            this.cboPhuong.Name = "cboPhuong";
            this.cboPhuong.Size = new System.Drawing.Size(235, 24);
            this.cboPhuong.TabIndex = 8;
            this.cboPhuong.SelectedIndexChanged += new System.EventHandler(this.cboPhuong_SelectedIndexChanged);
            // 
            // lblKhoi
            // 
            this.lblKhoi.AutoSize = true;
            this.lblKhoi.Location = new System.Drawing.Point(348, 45);
            this.lblKhoi.Name = "lblKhoi";
            this.lblKhoi.Size = new System.Drawing.Size(84, 17);
            this.lblKhoi.TabIndex = 9;
            this.lblKhoi.Text = "🏡 Tổ/Khu/Xóm:";
            // 
            // cboKhoi
            // 
            this.cboKhoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoi.FormattingEnabled = true;
            this.cboKhoi.Location = new System.Drawing.Point(435, 42);
            this.cboKhoi.Name = "cboKhoi";
            this.cboKhoi.Size = new System.Drawing.Size(235, 24);
            this.cboKhoi.TabIndex = 10;
            this.cboKhoi.SelectedIndexChanged += new System.EventHandler(this.cboKhoi_SelectedIndexChanged);
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnResetFilter.Location = new System.Drawing.Point(680, 40);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(120, 28);
            this.btnResetFilter.TabIndex = 11;
            this.btnResetFilter.Text = "↺ Đặt lại lọc";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // lblFilterCount
            // 
            this.lblFilterCount.AutoSize = true;
            this.lblFilterCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblFilterCount.Location = new System.Drawing.Point(1002, 45);
            this.lblFilterCount.Name = "lblFilterCount";
            this.lblFilterCount.Size = new System.Drawing.Size(120, 17);
            this.lblFilterCount.TabIndex = 13;
            this.lblFilterCount.Text = "Hiển thị: 0 / 0 ĐH";
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResults.Location = new System.Drawing.Point(0, 305);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.Size = new System.Drawing.Size(1184, 336);
            this.dgvResults.TabIndex = 4;
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblProgressText,
            this.prgBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 637);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1184, 26);
            this.statusStrip.TabIndex = 5;
            this.statusStrip.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(867, 21);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Sẵn sàng. Vui lòng chọn file Excel để bắt đầu kiểm tra.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressText
            // 
            this.lblProgressText.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProgressText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.lblProgressText.Name = "lblProgressText";
            this.lblProgressText.Size = new System.Drawing.Size(0, 21);
            this.lblProgressText.Visible = false;
            // 
            // prgBar
            // 
            this.prgBar.Name = "prgBar";
            this.prgBar.Size = new System.Drawing.Size(250, 20);
            this.prgBar.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
            this.prgBar.Visible = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 663);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlKpi);
            this.Controls.Add(this.grpFile);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CÔNG CỤ KIỂM ĐỊNH ĐỒNG HỒ NƯỚC TRÊN 5 NĂM - CẤP NƯỚC CAO BẰNG";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFile.ResumeLayout(false);
            this.grpFile.PerformLayout();
            this.pnlKpi.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpFile;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.DateTimePicker dtpNgayKiemTra;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.Label lblActiveCust;
        private System.Windows.Forms.TextBox txtActiveCustPath;
        private System.Windows.Forms.Button btnBrowseActiveCust;
        private System.Windows.Forms.Button btnTaiTuWebActiveCust;
        private System.Windows.Forms.Button btnClearActiveCust;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnTaiTuWebMeter;
        private System.Windows.Forms.Button btnClearMeter;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.TableLayoutPanel pnlKpi;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblTotalVal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblEligibleVal;
        private System.Windows.Forms.Label lblEligibleTitle;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblNotYetVal;
        private System.Windows.Forms.Label lblNotYetTitle;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblCutVal;
        private System.Windows.Forms.Label lblCutTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblPhuong;
        private System.Windows.Forms.ComboBox cboPhuong;
        private System.Windows.Forms.Label lblKhoi;
        private System.Windows.Forms.ComboBox cboKhoi;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.ComboBox cboSort;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Button btnKiemTra6Thang;
        private System.Windows.Forms.Label lblFilterCount;
        private System.Windows.Forms.Button btnCopyMenu;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblProgressText;
        private System.Windows.Forms.ToolStripProgressBar prgBar;
        private System.Windows.Forms.Label lblKhongTangFiles;
        private System.Windows.Forms.TextBox txtKhongTangFiles;
        private System.Windows.Forms.Button btnBrowseKhongTang;
        private System.Windows.Forms.Button btnExportKhongTang;
        private System.Windows.Forms.Button btnClearKhongTang;
    }
}
