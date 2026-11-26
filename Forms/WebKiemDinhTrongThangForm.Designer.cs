using System.Drawing;
using System.Windows.Forms;

namespace KiemTraDongHoNuoc.Forms
{
    partial class WebKiemDinhTrongThangForm
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpThamSo;
        private Label lblChiNhanh;
        private ComboBox cboChiNhanh;
        private Label lblLoaiDH;
        private ComboBox cboLoaiDH;
        private Label lblDuongKinh;
        private ComboBox cboDuongKinh;
        private Label lblNgayLap;
        private DateTimePicker dtpNgayLap;

        private Label lblFrom;
        private ComboBox cboKyTu;
        private Label lblTo;
        private ComboBox cboKyDen;
        private Label lblSoKyQuet;
        private Button btnChonNam2027;
        private Button btnChonCaNam2027;

        private GroupBox grpLog;
        private TextBox txtLog;
        private ProgressBar prgBar;
        private Label lblProgress;

        private Panel pnlBottom;
        private Button btnTaiDuLieu;
        private Button btnHuyTai;
        private Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "🌐 Tải Danh Sách Đồng Hồ Cần Thay Năm 2027 (Quét Từng Tháng)";
            this.Size = new Size(720, 650);
            this.MinimumSize = new Size(680, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = Color.White;

            // ══════════════════════════════════════════════════════════════
            // GroupBox: Tham số lọc
            // ══════════════════════════════════════════════════════════════
            grpThamSo = new GroupBox
            {
                Text = "Tiêu chí tìm kiếm & Khoảng tháng quét năm 2027",
                Location = new Point(14, 12),
                Size = new Size(676, 175),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Enabled = false,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            // Dòng 1: Chi nhánh & Loại ĐH
            lblChiNhanh = new Label { Text = "Chi nhánh:", Location = new Point(16, 28), Size = new Size(80, 22), Font = new Font("Segoe UI", 9.5F) };
            cboChiNhanh = new ComboBox
            {
                Location = new Point(100, 25),
                Size = new Size(230, 24),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            lblLoaiDH = new Label { Text = "Loại ĐH:", Location = new Point(345, 28), Size = new Size(70, 22), Font = new Font("Segoe UI", 9.5F) };
            cboLoaiDH = new ComboBox
            {
                Location = new Point(420, 25),
                Size = new Size(240, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            // Dòng 2: Đường kính & Ngày lập
            lblDuongKinh = new Label { Text = "Đường kính:", Location = new Point(16, 62), Size = new Size(80, 22), Font = new Font("Segoe UI", 9.5F) };
            cboDuongKinh = new ComboBox
            {
                Location = new Point(100, 59),
                Size = new Size(230, 24),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            lblNgayLap = new Label { Text = "Ngày lập:", Location = new Point(345, 62), Size = new Size(70, 22), Font = new Font("Segoe UI", 9.5F) };
            dtpNgayLap = new DateTimePicker
            {
                Location = new Point(420, 59),
                Size = new Size(240, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 9.5F)
            };

            // Dòng 3: Khoảng kỳ quét (Từ kỳ -> Đến kỳ)
            lblFrom = new Label { Text = "Từ kỳ:", Location = new Point(16, 98), Size = new Size(80, 22), Font = new Font("Segoe UI", 9.5F) };
            cboKyTu = new ComboBox
            {
                Location = new Point(100, 95),
                Size = new Size(110, 24),
                DropDownStyle = ComboBoxStyle.DropDown,
                Font = new Font("Segoe UI", 9.5F)
            };
            cboKyTu.SelectedIndexChanged += new System.EventHandler(this.cboKy_SelectedIndexChanged);
            cboKyTu.TextChanged += new System.EventHandler(this.cboKy_TextChanged);

            lblTo = new Label { Text = "Đến kỳ:", Location = new Point(220, 98), Size = new Size(55, 22), Font = new Font("Segoe UI", 9.5F) };
            cboKyDen = new ComboBox
            {
                Location = new Point(275, 95),
                Size = new Size(110, 24),
                DropDownStyle = ComboBoxStyle.DropDown,
                Font = new Font("Segoe UI", 9.5F)
            };
            cboKyDen.SelectedIndexChanged += new System.EventHandler(this.cboKy_SelectedIndexChanged);
            cboKyDen.TextChanged += new System.EventHandler(this.cboKy_TextChanged);

            btnChonNam2027 = new Button
            {
                Text = "📅 12/2026 ➔ 12/2027",
                Location = new Point(400, 93),
                Size = new Size(130, 28),
                BackColor = Color.FromArgb(237, 247, 237),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Cursor = Cursors.Hand
            };
            btnChonNam2027.Click += new System.EventHandler(this.btnChonNam2027_Click);

            btnChonCaNam2027 = new Button
            {
                Text = "📅 Cả năm 2027",
                Location = new Point(535, 93),
                Size = new Size(125, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(240, 242, 245),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            btnChonCaNam2027.Click += new System.EventHandler(this.btnChonCaNam2027_Click);

            // Dòng 4: Thông báo số kỳ quét
            lblSoKyQuet = new Label
            {
                Text = "👉 Sẽ quét: 0 tháng",
                Location = new Point(100, 134),
                Size = new Size(560, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(0, 121, 107),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            grpThamSo.Controls.AddRange(new Control[] {
                lblChiNhanh, cboChiNhanh, lblLoaiDH, cboLoaiDH,
                lblDuongKinh, cboDuongKinh, lblNgayLap, dtpNgayLap,
                lblFrom, cboKyTu, lblTo, cboKyDen, btnChonNam2027, btnChonCaNam2027,
                lblSoKyQuet
            });

            // ══════════════════════════════════════════════════════════════
            // GroupBox: Nhật ký quét
            // ══════════════════════════════════════════════════════════════
            grpLog = new GroupBox
            {
                Text = "Nhật ký quét dữ liệu kiểm định theo tháng từ web EOS-CRM",
                Location = new Point(14, 195),
                Size = new Size(676, 320),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            txtLog = new TextBox
            {
                Location = new Point(14, 25),
                Size = new Size(648, 230),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(250, 250, 250),
                Font = new Font("Consolas", 9F)
            };

            lblProgress = new Label
            {
                Text = "Trạng thái: Đang sẵn sàng...",
                Location = new Point(14, 262),
                Size = new Size(648, 20),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(55, 71, 79)
            };

            prgBar = new ProgressBar
            {
                Location = new Point(14, 285),
                Size = new Size(648, 22),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Style = ProgressBarStyle.Blocks,
                Value = 0
            };

            grpLog.Controls.AddRange(new Control[] { txtLog, lblProgress, prgBar });

            // ══════════════════════════════════════════════════════════════
            // Panel Bottom: Nút bấm
            // ══════════════════════════════════════════════════════════════
            pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            btnTaiDuLieu = new Button
            {
                Text = "⬇ Bắt Đầu Quét Tải Các Tháng",
                Location = new Point(14, 14),
                Size = new Size(240, 38),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnTaiDuLieu.FlatAppearance.BorderSize = 0;
            btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);

            btnHuyTai = new Button
            {
                Text = "⏹ Dừng Quét",
                Location = new Point(265, 14),
                Size = new Size(130, 38),
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnHuyTai.FlatAppearance.BorderSize = 0;
            btnHuyTai.Click += new System.EventHandler(this.btnHuyTai_Click);

            btnDong = new Button
            {
                Text = "Đóng",
                Location = new Point(560, 14),
                Size = new Size(130, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };
            btnDong.Click += new System.EventHandler(this.btnDong_Click);

            pnlBottom.Controls.AddRange(new Control[] { btnTaiDuLieu, btnHuyTai, btnDong });

            this.Controls.AddRange(new Control[] { grpThamSo, grpLog, pnlBottom });
        }
    }
}
