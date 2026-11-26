using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using KiemTraDongHoNuoc.Services;

namespace KiemTraDongHoNuoc.Forms
{
    /// <summary>
    /// Dialog tự động tải danh sách khách hàng còn hiệu lực từ web EOS-CRM (DanhSachKhachHang.aspx)
    /// </summary>
    public partial class WebActiveCustForm : Form
    {
        private WebCrawlerService? _crawler;
        private CancellationTokenSource? _cts;

        /// <summary>
        /// Đường dẫn file Excel đã tải về
        /// </summary>
        public string DownloadedFilePath { get; private set; } = string.Empty;

        /// <summary>
        /// Tổng số khách hàng đọc được từ file
        /// </summary>
        public int CustomerCount { get; private set; }

        private const string DEFAULT_USER = "nhandt";
        private const string DEFAULT_PASS = "1";

        public WebActiveCustForm()
        {
            InitializeComponent();
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch {}

            dtpNgayLap.Value = DateTime.Today;

            this.Shown += async (s, e) =>
            {
                await ThucHienKetNoiAsync();
            };
        }

        // ════════════════════════════════════════════════════════════════════
        // 1. KẾT NỐI & TẢI DANH SÁCH THAM SỐ
        // ════════════════════════════════════════════════════════════════════
        private async void btnKetNoi_Click(object sender, EventArgs e)
        {
            await ThucHienKetNoiAsync();
        }

        private async Task ThucHienKetNoiAsync()
        {
            SetUiDangKetNoi(true);
            AppendLog("🔌 Đang tự động kết nối tới https://cb_qlkh.vector.com.vn...");

            try
            {
                _crawler?.Dispose();
                _crawler = new WebCrawlerService();

                var (ok, errMsg) = await _crawler.DangNhapAsync(DEFAULT_USER, DEFAULT_PASS);
                if (!ok)
                {
                    AppendLog($"❌ Đăng nhập không thành công: {errMsg}");
                    MessageBox.Show(errMsg, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetUiDangKetNoi(false);
                    return;
                }

                AppendLog("✅ Đăng nhập thành công! Đang tải tiêu chí tìm kiếm từ trang DanhSachKhachHang.aspx...");

                var (chiNhanhList, loaiKHList, defaultNgayLap) = await _crawler.LayThamSoDanhSachKHAsync();

                // 1. Nạp danh sách Chi nhánh (ctl00$mainCPH$ddlKHUVUC)
                cboChiNhanh.Items.Clear();
                foreach (var cn in chiNhanhList)
                    cboChiNhanh.Items.Add(cn);
                if (cboChiNhanh.Items.Count > 0)
                    cboChiNhanh.SelectedIndex = 0;

                // 2. Nạp danh sách Loại KH (ctl00$mainCPH$ddlLKH)
                cboLoaiKH.Items.Clear();
                foreach (var l in loaiKHList)
                    cboLoaiKH.Items.Add(l);
                if (cboLoaiKH.Items.Count > 0)
                    cboLoaiKH.SelectedIndex = 0;

                // 3. Ngày lập
                if (!string.IsNullOrEmpty(defaultNgayLap) &&
                    DateTime.TryParseExact(defaultNgayLap, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    dtpNgayLap.Value = parsedDate;
                }

                AppendLog($"📋 Đã tải thành công tiêu chí:");
                AppendLog($"   • {chiNhanhList.Count} chi nhánh khu vực");
                AppendLog($"   • {loaiKHList.Count} nhóm loại khách hàng");
                AppendLog($"   • Ngày lập mặc định: {dtpNgayLap.Value:dd/MM/yyyy}");
                AppendLog("👉 Bạn có thể chọn tiêu chí và bấm '⬇ Bắt Đầu Tải Danh Sách' để tải file Excel về.");

                grpSearch.Enabled    = true;
                btnTaiBaoCao.Enabled = true;
                btnTaiBaoCao.Focus();
            }
            catch (Exception ex)
            {
                AppendLog($"❌ Lỗi: {ex.Message}");
                MessageBox.Show($"Lỗi kết nối:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiDangKetNoi(false);
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // 2. TẢI FILE BÁO CÁO TỪ WEB
        // ════════════════════════════════════════════════════════════════════
        private async void btnTaiBaoCao_Click(object sender, EventArgs e)
        {
            if (_crawler == null || !_crawler.IsLoggedIn)
            {
                MessageBox.Show("Bạn cần kết nối đăng nhập trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string chiNhanhVal = (cboChiNhanh.SelectedItem as ChiNhanhOption)?.Value ?? "%";
            string chiNhanhText = (cboChiNhanh.SelectedItem as ChiNhanhOption)?.Text ?? "Tất cả";

            string loaiKHVal = (cboLoaiKH.SelectedItem as OptionItem)?.Value ?? "%";
            string loaiKHText = (cboLoaiKH.SelectedItem as OptionItem)?.Text ?? "Tất cả";

            DateTime ngayLap = dtpNgayLap.Value;

            _cts = new CancellationTokenSource();
            SetUiDangTai(true);

            AppendLog("════════════════════════════════════════════════════════════");
            AppendLog($"▶ BẮT ĐẦU TẢI DANH SÁCH KHÁCH HÀNG CÒN HIỆU LỰC");
            AppendLog($"• Chi nhánh: {chiNhanhText} ({chiNhanhVal})");
            AppendLog($"• Loại KH:   {loaiKHText} ({loaiKHVal})");
            AppendLog($"• Ngày lập:  {ngayLap:dd/MM/yyyy}");

            try
            {
                var progress = new Progress<string>(msg =>
                {
                    AppendLog(msg);
                });

                var (filePath, count) = await _crawler.TaiBaoCaoDanhSachKHAsync(
                    chiNhanhVal, loaiKHVal, ngayLap, progress, _cts.Token);

                DownloadedFilePath = filePath;
                CustomerCount = count;

                AppendLog("════════════════════════════════════════════════════════════");
                AppendLog($"🎉 TẢI THÀNH CÔNG {count:N0} KHÁCH HÀNG HIỆU LỰC!");
                AppendLog($"📁 File đã lưu tại: {filePath}");

                var ask = MessageBox.Show(
                    $"Đã tải thành công danh sách khách hàng hiệu lực từ web EOS-CRM!\n\n" +
                    $"• Số lượng khách hàng: {count:N0}\n" +
                    $"• Chi nhánh: {chiNhanhText}\n" +
                    $"• Loại KH: {loaiKHText}\n" +
                    $"• Ngày lập: {ngayLap:dd/MM/yyyy}\n" +
                    $"• File lưu tại: {filePath}\n\n" +
                    $"Bạn có muốn nạp file này vào ô 'File KH còn hiệu lực' để đối chiếu?",
                    "Tải danh sách khách hàng thành công", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (ask == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (OperationCanceledException)
            {
                AppendLog("⏹ Người dùng đã hủy quá trình tải báo cáo.");
            }
            catch (Exception ex)
            {
                AppendLog($"❌ Lỗi: {ex.Message}");
                MessageBox.Show($"Lỗi khi tải báo cáo:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiDangTai(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void btnHuyTai_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            btnHuyTai.Enabled = false;
            AppendLog("⏹ Đang yêu cầu dừng tải...");
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            _crawler?.Dispose();
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void AppendLog(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(() => AppendLog(msg));
                return;
            }
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            txtLog.AppendText($"[{timestamp}] {msg}{Environment.NewLine}");
            txtLog.ScrollToCaret();
        }

        private void SetUiDangKetNoi(bool connecting)
        {
            if (InvokeRequired) { Invoke(() => SetUiDangKetNoi(connecting)); return; }
            btnKetNoi.Enabled = !connecting;
            btnKetNoi.Text    = connecting ? "⏳ Đang kết nối..." : "🔌 Kết nối lại";
        }

        private void SetUiDangTai(bool loading)
        {
            if (InvokeRequired) { Invoke(() => SetUiDangTai(loading)); return; }
            btnTaiBaoCao.Enabled = !loading;
            btnHuyTai.Enabled    =  loading;
            btnHuyTai.Visible    =  loading;
            btnKetNoi.Enabled    = !loading;
            grpSearch.Enabled    = !loading;
            prgBar.Visible       =  loading;
            lblProgress.Visible  =  loading;
            lblProgress.Text     = loading ? "Đang xử lý..." : "";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _crawler?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
