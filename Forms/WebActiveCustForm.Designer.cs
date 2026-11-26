using System.Drawing;
using System.Windows.Forms;

namespace KiemTraDongHoNuoc.Forms
{
    partial class WebActiveCustForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controls ─────────────────────────────────────────────────────────
        private Button         btnKetNoi;

        private GroupBox       grpSearch;
        private Label          lblChiNhanh;
        private ComboBox       cboChiNhanh;
        private Label          lblNgayLap;
        private DateTimePicker dtpNgayLap;
        private Label          lblLoaiKH;
        private ComboBox       cboLoaiKH;

        private GroupBox       grpLog;
        private TextBox        txtLog;
        private ProgressBar    prgBar;
        private Label          lblProgress;

        private Panel          pnlBottom;
        private Button         btnTaiBaoCao;
        private Button         btnHuyTai;
        private Button         btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text            = "🌐 Tải Danh Sách Khách Hàng Còn Hiệu Lực Từ Web (EOS-CRM)";
            this.Size            = new Size(680, 560);
            this.MinimumSize     = new Size(620, 500);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Font            = new Font("Segoe UI", 9.5F);
            this.BackColor       = Color.White;

            // ══════════════════════════════════════════════════════════════
            // GroupBox: Tiêu chí tìm kiếm báo cáo
            // ══════════════════════════════════════════════════════════════
            grpSearch = new GroupBox
            {
                Text     = "Tiêu chí tìm kiếm khách hàng hiệu lực (DanhSachKhachHang.aspx)",
                Location = new Point(12, 10),
                Size     = new Size(640, 120),
                Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Enabled  = false,
                Font     = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            // Hàng 1: Chi nhánh & Ngày lập
            lblChiNhanh = new Label { Text = "Chi nhánh:", Location = new Point(14, 30), Size = new Size(85, 20), Font = new Font("Segoe UI", 9.5F) };
            cboChiNhanh = new ComboBox
            {
                Location      = new Point(105, 27),
                Size          = new Size(220, 24),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9.5F)
            };

            lblNgayLap = new Label { Text = "Ngày lập:", Location = new Point(345, 30), Size = new Size(70, 20), Font = new Font("Segoe UI", 9.5F) };
            dtpNgayLap = new DateTimePicker
            {
                Location      = new Point(425, 27),
                Size          = new Size(195, 24),
                Format        = DateTimePickerFormat.Custom,
                CustomFormat  = "dd/MM/yyyy",
                Font          = new Font("Segoe UI", 9.5F)
            };

            // Hàng 2: Loại khách hàng
            lblLoaiKH = new Label { Text = "Loại KH:", Location = new Point(14, 70), Size = new Size(85, 20), Font = new Font("Segoe UI", 9.5F) };
            cboLoaiKH = new ComboBox
            {
                Location      = new Point(105, 67),
                Size          = new Size(220, 24),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9.5F)
            };

            grpSearch.Controls.AddRange(new Control[] {
                lblChiNhanh, cboChiNhanh, lblNgayLap, dtpNgayLap,
                lblLoaiKH, cboLoaiKH
            });

            // ══════════════════════════════════════════════════════════════
            // GroupBox: Nhật ký & Tiến trình tải
            // ══════════════════════════════════════════════════════════════
            grpLog = new GroupBox
            {
                Text     = "Nhật ký hoạt động & Trạng thái kết nối",
                Location = new Point(12, 140),
                Size     = new Size(640, 320),
                Anchor   = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font     = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            prgBar = new ProgressBar
            {
                Location = new Point(14, 25),
                Size     = new Size(500, 16),
                Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Style    = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30,
                Visible  = false
            };

            lblProgress = new Label
            {
                Text      = "Đang kết nối...",
                Location  = new Point(520, 24),
                Size      = new Size(105, 18),
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
                Font      = new Font("Segoe UI", 8.5F),
                TextAlign = ContentAlignment.MiddleRight,
                Visible   = false
            };

            txtLog = new TextBox
            {
                Multiline   = true,
                ReadOnly    = true,
                ScrollBars  = ScrollBars.Both,
                Location    = new Point(14, 48),
                Size        = new Size(612, 260),
                Anchor      = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font        = new Font("Consolas", 9F),
                BackColor   = Color.FromArgb(248, 249, 250),
                ForeColor   = Color.FromArgb(33, 37, 41)
            };

            grpLog.Controls.AddRange(new Control[] { prgBar, lblProgress, txtLog });

            // ══════════════════════════════════════════════════════════════
            // Panel dưới cùng: Nút chức năng
            // ══════════════════════════════════════════════════════════════
            pnlBottom = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 55,
                BackColor = Color.FromArgb(245, 245, 248),
                Padding   = new Padding(12, 8, 12, 8)
            };

            btnTaiBaoCao = new Button
            {
                Text      = "⬇ Bắt Đầu Tải Danh Sách",
                Location  = new Point(12, 10),
                Size      = new Size(210, 35),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Enabled   = false,
                Cursor    = Cursors.Hand
            };
            btnTaiBaoCao.Click += new System.EventHandler(this.btnTaiBaoCao_Click);

            btnHuyTai = new Button
            {
                Text      = "⏹ Dừng",
                Location  = new Point(230, 10),
                Size      = new Size(95, 35),
                FlatStyle = FlatStyle.Flat,
                Enabled   = false,
                Visible   = false
            };
            btnHuyTai.Click += new System.EventHandler(this.btnHuyTai_Click);

            btnKetNoi = new Button
            {
                Text      = "🔌 Kết nối lại",
                Location  = new Point(335, 10),
                Size      = new Size(120, 35),
                Font      = new Font("Segoe UI", 9F)
            };
            btnKetNoi.Click += new System.EventHandler(this.btnKetNoi_Click);

            btnDong = new Button
            {
                Text     = "Đóng",
                Location = new Point(530, 10),
                Size     = new Size(110, 35)
            };
            btnDong.Click += new System.EventHandler(this.btnDong_Click);

            pnlBottom.Controls.AddRange(new Control[] { btnTaiBaoCao, btnHuyTai, btnKetNoi, btnDong });

            this.Controls.AddRange(new Control[] { grpSearch, grpLog, pnlBottom });
        }
    }
}
