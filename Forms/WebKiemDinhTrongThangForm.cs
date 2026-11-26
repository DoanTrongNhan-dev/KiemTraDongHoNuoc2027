using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using KiemTraDongHoNuoc.Models;
using KiemTraDongHoNuoc.Services;

namespace KiemTraDongHoNuoc.Forms
{
    /// <summary>
    /// Dialog tự động quét và tải danh sách đồng hồ đến hạn kiểm định theo từng tháng (Năm 2027)
    /// Đường dẫn web: https://cb_qlkh.vector.com.vn/Forms/DongHo/BaoCao/DanhSachKHDenHanKiemDinhTrongThang.aspx
    /// </summary>
    public partial class WebKiemDinhTrongThangForm : Form
    {
        private WebCrawlerService? _crawler;
        private CancellationTokenSource? _cts;

        /// <summary>
        /// Đường dẫn file Excel gộp đã tải về
        /// </summary>
        public string DownloadedFilePath { get; private set; } = string.Empty;

        /// <summary>
        /// Tổng số đồng hồ đọc được từ tất cả các tháng
        /// </summary>
        public int TotalMeters { get; private set; }

        /// <summary>
        /// Danh sách toàn bộ đồng hồ đọc được
        /// </summary>
        public List<CustomerMeter> AllMeters { get; private set; } = new();

        /// <summary>
        /// Ngày lập báo cáo được chọn
        /// </summary>
        public DateTime? NgayLapBaoCao { get; private set; }

        private const string DEFAULT_USER = "nhandt";
        private const string DEFAULT_PASS = "1";

        public WebKiemDinhTrongThangForm()
        {
            InitializeComponent();
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch {}

            KhoiTaoKhoangKy2027();

            this.Shown += async (s, e) =>
            {
                await ThucHienKetNoiAsync();
            };
        }

        private void KhoiTaoKhoangKy2027()
        {
            cboKyTu.Items.Clear();
            cboKyDen.Items.Clear();

            // Gợi ý từ cuối năm 2026 (12/2026) đến hết năm 2027 (12/2027) và sang đầu 2028
            for (int y = 2026; y <= 2028; y++)
            {
                for (int m = 1; m <= 12; m++)
                {
                    string kyStr = $"{m:D2}/{y}";
                    cboKyTu.Items.Add(kyStr);
                    cboKyDen.Items.Add(kyStr);
                }
            }

            // Mặc định: Từ cuối tháng 12/2026 đến tháng 12/2027 của năm 2027
            cboKyTu.Text = "12/2026";
            cboKyDen.Text = "12/2027";

            CapNhatSoKyQuet();
        }

        private async Task ThucHienKetNoiAsync()
        {
            SetUiDangKetNoi(true);
            AppendLog("🔌 Đang tự động kết nối tới máy chủ EOS-CRM: https://cb_qlkh.vector.com.vn...");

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

                AppendLog("✅ Đăng nhập thành công! Đang tải các tiêu chí từ DanhSachKHDenHanKiemDinhTrongThang.aspx...");

                var (chiNhanhList, loaiDHList, duongKinhList, defaultNgayLap, defaultKy) = 
                    await _crawler.LayThamSoKiemDinhTrongThangAsync();

                // 1. Nạp danh sách Chi nhánh (ctl00$mainCPH$ddlKHUVUC)
                cboChiNhanh.Items.Clear();
                foreach (var cn in chiNhanhList)
                    cboChiNhanh.Items.Add(cn);
                if (cboChiNhanh.Items.Count > 0)
                    cboChiNhanh.SelectedIndex = 0;

                // 2. Nạp danh sách Loại ĐH (ctl00$mainCPH$ddlLoaiDH)
                cboLoaiDH.Items.Clear();
                foreach (var l in loaiDHList)
                    cboLoaiDH.Items.Add(l);
                if (cboLoaiDH.Items.Count > 0)
                    cboLoaiDH.SelectedIndex = 0;

                // 3. Nạp danh sách Đường kính (ctl00$mainCPH$ddlDuongKinh)
                cboDuongKinh.Items.Clear();
                foreach (var dk in duongKinhList)
                    cboDuongKinh.Items.Add(dk);
                if (cboDuongKinh.Items.Count > 0)
                    cboDuongKinh.SelectedIndex = 0;

                // 4. Ngày lập
                if (!string.IsNullOrEmpty(defaultNgayLap) &&
                    DateTime.TryParseExact(defaultNgayLap, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    dtpNgayLap.Value = parsedDate;
                }

                AppendLog($"📋 Đã tải thành công các thông số lọc:");
                AppendLog($"   • {chiNhanhList.Count} chi nhánh khu vực");
                AppendLog($"   • {loaiDHList.Count} loại đồng hồ");
                AppendLog($"   • {duongKinhList.Count} cỡ đường kính");
                AppendLog($"   • Ngày lập mặc định: {dtpNgayLap.Value:dd/MM/yyyy}");
                AppendLog($"👉 Bạn có thể chọn khoảng kỳ (mặc định: 12/2026 ➔ 12/2027) rồi bấm '⬇ Bắt Đầu Quét Tải Các Tháng'.");

                grpThamSo.Enabled = true;
                btnTaiDuLieu.Enabled = true;
                btnTaiDuLieu.Focus();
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

        private void btnChonNam2027_Click(object sender, EventArgs e)
        {
            cboKyTu.Text = "12/2026";
            cboKyDen.Text = "12/2027";
            CapNhatSoKyQuet();
        }

        private void btnChonCaNam2027_Click(object sender, EventArgs e)
        {
            cboKyTu.Text = "01/2027";
            cboKyDen.Text = "12/2027";
            CapNhatSoKyQuet();
        }

        private void cboKy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatSoKyQuet();
        }

        private void cboKy_TextChanged(object? sender, EventArgs e)
        {
            CapNhatSoKyQuet();
        }

        public List<string> LayDanhSachKyCanQuet()
        {
            string strTu = cboKyTu.Text.Trim();
            string strDen = cboKyDen.Text.Trim();

            var (mFrom, yFrom) = WebCrawlerService.TrichXuatThangNam(strTu, "");
            var (mTo, yTo) = WebCrawlerService.TrichXuatThangNam(strDen, "");

            var list = new List<string>();

            if (mFrom <= 0 || yFrom <= 0 || mTo <= 0 || yTo <= 0)
            {
                return list;
            }

            int fromVal = yFrom * 100 + mFrom;
            int toVal = yTo * 100 + mTo;

            int startY = yFrom, startM = mFrom;
            int endY = yTo, endM = mTo;

            if (fromVal > toVal)
            {
                startY = yTo; startM = mTo;
                endY = yFrom; endM = mFrom;
            }

            var cur = new DateTime(startY, startM, 1);
            var end = new DateTime(endY, endM, 1);

            while (cur <= end)
            {
                string kyText = cur.ToString("MM/yyyy");
                list.Add(kyText);
                cur = cur.AddMonths(1);
            }

            return list;
        }

        private void CapNhatSoKyQuet()
        {
            var list = LayDanhSachKyCanQuet();
            if (list.Count == 0)
            {
                lblSoKyQuet.ForeColor = Color.FromArgb(198, 40, 40);
                lblSoKyQuet.Text = "👉 Nhập dạng: MM/yyyy (VD: 12/2026, 01/2027)";
                return;
            }

            lblSoKyQuet.ForeColor = Color.FromArgb(0, 121, 107);
            lblSoKyQuet.Text = $"👉 Sẽ quét: {list.Count} tháng ({list.First()} ➔ {list.Last()})";
        }

        private async void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            if (_crawler == null || !_crawler.IsLoggedIn)
            {
                MessageBox.Show("Bạn cần kết nối đăng nhập trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kyList = LayDanhSachKyCanQuet();
            if (kyList.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khoảng tháng hợp lệ cần quét!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string chiNhanhVal = (cboChiNhanh.SelectedItem as ChiNhanhOption)?.Value ?? "%";
            string chiNhanhText = (cboChiNhanh.SelectedItem as ChiNhanhOption)?.Text ?? "Tất cả";

            string loaiDHVal = (cboLoaiDH.SelectedItem as OptionItem)?.Value ?? "%";
            string loaiDHText = (cboLoaiDH.SelectedItem as OptionItem)?.Text ?? "Tất cả";

            string duongKinhVal = (cboDuongKinh.SelectedItem as OptionItem)?.Value ?? "%";
            string duongKinhText = (cboDuongKinh.SelectedItem as OptionItem)?.Text ?? "Tất cả";

            DateTime ngayLap = dtpNgayLap.Value;

            _cts = new CancellationTokenSource();
            SetUiDangTai(true);

            AppendLog("════════════════════════════════════════════════════════════");
            AppendLog($"▶ BẮT ĐẦU QUÉT TẢI DANH SÁCH ĐỒNG HỒ NĂM 2027");
            AppendLog($"• Khoảng thời gian: {kyList.Count} tháng ({kyList.First()} ➔ {kyList.Last()})");
            AppendLog($"• Chi nhánh: {chiNhanhText} ({chiNhanhVal})");
            AppendLog($"• Loại ĐH:   {loaiDHText} ({loaiDHVal})");
            AppendLog($"• Đường kính: {duongKinhText} ({duongKinhVal})");
            AppendLog($"• Ngày lập:  {ngayLap:dd/MM/yyyy}");

            try
            {
                prgBar.Maximum = kyList.Count;
                prgBar.Value = 0;

                var progress = new Progress<(int Current, int Total, string Message, int MeterCount)>(p =>
                {
                    if (p.Current <= prgBar.Maximum) prgBar.Value = p.Current;
                    lblProgress.Text = $"Tiến trình: [{p.Current}/{p.Total}] - Đã thu thập {p.MeterCount:N0} ĐH...";
                    AppendLog(p.Message);
                });

                var (filePath, meterCount, allMeters) = await _crawler.TaiBaoCaoKiemDinhNhieuThangAsync(
                    kyList, chiNhanhVal, loaiDHVal, duongKinhVal, ngayLap, progress, _cts.Token);

                DownloadedFilePath = filePath;
                TotalMeters = meterCount;
                AllMeters = allMeters;
                NgayLapBaoCao = ngayLap;

                AppendLog("════════════════════════════════════════════════════════════");
                AppendLog($"🎉 HOÀN TẤT QUÉT {kyList.Count} THÁNG!");
                AppendLog($"📊 Tổng số đồng hồ thu thập được: {meterCount:N0} ĐH (đã loại trừ trùng lặp).");
                AppendLog($"📁 File Excel gộp đã được lưu tại: {filePath}");

                lblProgress.Text = $"✅ Hoàn tất quét {kyList.Count} tháng! Tổng {meterCount:N0} đồng hồ.";

                var ask = MessageBox.Show(
                    $"Đã quét và tải thành công danh sách đồng hồ năm 2027 từ web EOS-CRM!\n\n" +
                    $"• Khoảng thời gian: {kyList.First()} ➔ {kyList.Last()} ({kyList.Count} tháng)\n" +
                    $"• Tổng số đồng hồ: {meterCount:N0} ĐH\n" +
                    $"• Chi nhánh: {chiNhanhText}\n" +
                    $"• File gộp lưu tại: {filePath}\n\n" +
                    $"Bạn có muốn nạp file này vào phần mềm và bắt đầu đối soát ngay?",
                    "Quét thành công", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (ask == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (OperationCanceledException)
            {
                AppendLog("⏹ Người dùng đã hủy quá trình quét tải báo cáo.");
                lblProgress.Text = "Đã dừng quét.";
            }
            catch (Exception ex)
            {
                AppendLog($"❌ Lỗi: {ex.Message}");
                MessageBox.Show($"Lỗi khi quét báo cáo:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblProgress.Text = "Gặp lỗi trong quá trình quét.";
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
            AppendLog("⏹ Đang yêu cầu dừng quét...");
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
            if (connecting)
            {
                grpThamSo.Enabled = false;
                btnTaiDuLieu.Enabled = false;
                btnHuyTai.Enabled = false;
                lblProgress.Text = "Đang kết nối tới máy chủ EOS-CRM...";
            }
        }

        private void SetUiDangTai(bool downloading)
        {
            grpThamSo.Enabled = !downloading;
            btnTaiDuLieu.Enabled = !downloading;
            btnHuyTai.Enabled = downloading;
        }
    }
}
