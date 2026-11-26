using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using KiemTraDongHoNuoc.Models;
using KiemTraDongHoNuoc.Services;

namespace KiemTraDongHoNuoc.Forms
{
    public partial class MainForm : Form
    {
        private List<VerificationResult> _allResults = new List<VerificationResult>();
        private ThongKeKetQua _currentStats = new ThongKeKetQua();
        private List<string> _khongTangFilePaths = new List<string>();
        private string _activeCustFilePath = string.Empty;
        private ContextMenuStrip _cmsTable = new ContextMenuStrip();
        private CancellationTokenSource? _scanCts;
        private WebCrawlerService? _sharedCrawler;

        public MainForm()
        {
            InitializeComponent();
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch {}
            // Mặc định lọc & sắp xếp
            cboFilter.SelectedIndex = 1;
            cboSort.SelectedIndex = 0;
            cboPhuong.Items.Add("-- Tất cả Phường (Xã) --");
            cboPhuong.SelectedIndex = 0;
            cboKhoi.Items.Add("-- Tất cả Tổ, Khu, Xóm --");
            cboKhoi.SelectedIndex = 0;
            dtpNgayKiemTra.Value = DateTime.Today;

            // Khởi tạo cột cho DataGridView
            CauHinhDataGridView();

            // Cho phép nhấp trực tiếp vào các thẻ KPI để lọc nhanh
            pnlCard1.Cursor = Cursors.Hand; lblTotalTitle.Cursor = Cursors.Hand; lblTotalVal.Cursor = Cursors.Hand;
            pnlCard2.Cursor = Cursors.Hand; lblEligibleTitle.Cursor = Cursors.Hand; lblEligibleVal.Cursor = Cursors.Hand;
            pnlCard3.Cursor = Cursors.Hand; lblNotYetTitle.Cursor = Cursors.Hand; lblNotYetVal.Cursor = Cursors.Hand;
            pnlCard4.Cursor = Cursors.Hand; lblCutTitle.Cursor = Cursors.Hand; lblCutVal.Cursor = Cursors.Hand;

            Action<Control, int> ganClick = (c, idx) =>
            {
                c.Click += (s, e) => { cboFilter.SelectedIndex = idx; };
            };

            ganClick(pnlCard1, 0); ganClick(lblTotalTitle, 0); ganClick(lblTotalVal, 0);
            ganClick(pnlCard2, 1); ganClick(lblEligibleTitle, 1); ganClick(lblEligibleVal, 1);
            ganClick(pnlCard3, 5); ganClick(lblNotYetTitle, 5); ganClick(lblNotYetVal, 5);
            ganClick(pnlCard4, 4); ganClick(lblCutTitle, 4); ganClick(lblCutVal, 4);

            // Gợi ý tự động nếu file có trong thư mục Downloads của máy
            string downloadsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

            string defaultMeterPath1 = Path.Combine(downloadsDir, "DanhSachKhachHangDenHanTDHKD_CaoBang.xlsx");
            string defaultMeterPath2 = Path.Combine(downloadsDir, "DanhSachKhachHangDenHanTDHKD.xlsx");
            if (File.Exists(defaultMeterPath1))
            {
                txtFilePath.Text = defaultMeterPath1;
            }
            else if (File.Exists(defaultMeterPath2))
            {
                txtFilePath.Text = defaultMeterPath2;
            }

            string defaultActivePath = Path.Combine(downloadsDir, "DanhSachKhachHang.xlsx");
            if (File.Exists(defaultActivePath))
            {
                _activeCustFilePath = defaultActivePath;
                txtActiveCustPath.Text = defaultActivePath;
            }

            try
            {
                var filesKhongTang = Directory.GetFiles(downloadsDir, "DS_*KhongTang*.xlsx")
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .ToList();
                if (filesKhongTang.Count > 0)
                {
                    _khongTangFilePaths.Add(filesKhongTang[0]);
                    CapNhatHienThiFileKhongTang();
                }
            }
            catch {}
        }

        private void CauHinhDataGridView()
        {
            dgvResults.Columns.Clear();
            dgvResults.AutoGenerateColumns = false;
            // Bật chế độ Responsive Fill: tự động lấp đầy toàn bộ cửa sổ khi phóng to màn hình
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 1. CÁC CỘT CỐ ĐỊNH (Không bị kéo giãn méo mó khi phóng to màn hình)
            // STT: nhỏ gọn cố định 45px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "STT", 
                DataPropertyName = "STT", 
                Width = 45, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Resizable = DataGridViewTriState.False
            });

            // Mã KH: cố định 85px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Mã KH", 
                DataPropertyName = "MaKH", 
                Width = 85, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // Mã ĐH: cố định 85px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Mã ĐH", 
                DataPropertyName = "MaDH", 
                Width = 85, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // Ngày Lắp: cố định 90px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Ngày Lắp", 
                DataPropertyName = "NgayLap", 
                Width = 90, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // Thời Gian Dùng: cố định 165px để hiển thị đẹp "X năm (X năm Y tháng)"
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Thời Gian Dùng", 
                DataPropertyName = "ThoiGianDung", 
                Width = 165, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // ĐK: nhỏ gọn 45px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "ĐK", 
                DataPropertyName = "DKDH", 
                Width = 45, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // Chỉ Số: nhỏ gọn 55px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Chỉ Số", 
                DataPropertyName = "ChiSo", 
                Width = 55, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // 2. CÁC CỘT CO DÃN THÔNG MINH (Responsive theo tỷ lệ % khi phóng to toàn màn hình)
            // Tên KH: co dãn (tỷ lệ 18)
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Tên Khách Hàng", 
                DataPropertyName = "TenKH", 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18,
                MinimumWidth = 140
            });

            // Địa Chỉ: co dãn rộng (tỷ lệ 24)
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Địa Chỉ", 
                DataPropertyName = "DiaChi", 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 24,
                MinimumWidth = 160
            });

            // Phường / Xã: cố định 140px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Phường / Xã", 
                DataPropertyName = "PhuongXa", 
                Width = 140, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // Tổ / Khu / Xóm: cố định 135px
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Tổ / Khu / Xóm", 
                DataPropertyName = "ToKhuXom", 
                Width = 135, 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None 
            });

            // Trạng Thái Kiểm Định: co dãn lớn (tỷ lệ 24)
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Trạng Thái Kiểm Định", 
                DataPropertyName = "TenTrangThai", 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 24,
                MinimumWidth = 190
            });

            // Ghi Chú Chi Tiết: chiếm tỷ trọng lớn nhất (tỷ lệ 30) để hiển thị trọn vẹn
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Ghi Chú Chi Tiết", 
                DataPropertyName = "GhiChu", 
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30,
                MinimumWidth = 250
            });

            dgvResults.RowPrePaint += DgvResults_RowPrePaint;

            // Khởi tạo tiện ích sao chép (Chuột phải, phím tắt Ctrl+C, nhấp đúp)
            KhoiTaoMenuSaoChep();
        }

        private void DgvResults_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvResults.Rows.Count) return;

            var row = dgvResults.Rows[e.RowIndex];
            if (row.DataBoundItem is ViewRowItem item)
            {
                switch (item.KetQua)
                {
                    case TrangThaiKiemTra.DuDieuKienThayThe:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233); // Xanh lá nhạt
                        break;
                    case TrangThaiKiemTra.KhongTangChiSo6Thang:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(235, 238, 242); // Xám bạc (không tăng chỉ số)
                        break;
                    case TrangThaiKiemTra.KhachHangDaHuy:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 178); // Cam nhạt / Hổ phách
                        break;
                    case TrangThaiKiemTra.KhachHangDaCat:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238); // Đỏ nhạt
                        break;
                    case TrangThaiKiemTra.ChuaDu5Nam:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225); // Vàng nhạt
                        break;
                    case TrangThaiKiemTra.CanhBaoMoiThay:
                        row.DefaultCellStyle.BackColor = Color.FromArgb(243, 229, 245); // Tím nhạt
                        break;
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "File Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Tất cả file (*.*)|*.*";
                ofd.Title = "Chọn file danh sách đồng hồ từ phần mềm EOS-CRM";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                }
            }
        }

        private void btnTaiTuWebMeter_Click(object sender, EventArgs e)
        {
            using (var form = new WebKiemDinhTrongThangForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    if (!string.IsNullOrWhiteSpace(form.DownloadedFilePath) && File.Exists(form.DownloadedFilePath))
                    {
                        txtFilePath.Text = form.DownloadedFilePath;
                        if (form.NgayLapBaoCao.HasValue)
                        {
                            dtpNgayKiemTra.Value = form.NgayLapBaoCao.Value;
                        }

                        if (!string.IsNullOrWhiteSpace(txtActiveCustPath.Text) && File.Exists(txtActiveCustPath.Text))
                        {
                            lblStatus.Text = $"Đã tải {form.TotalMeters:N0} KH cần thay ĐH năm 2027 từ Web. Đang tự động rà soát đối chiếu với File gốc...";
                            btnCheck_Click(btnCheck, EventArgs.Empty);
                        }
                        else
                        {
                            lblStatus.Text = $"Đã tải {form.TotalMeters:N0} KH cần thay ĐH năm 2027 từ Web. Vui lòng chọn File KH còn hiệu lực (File gốc) rồi bấm '🔍 Bắt Đầu Rà Soát'.";
                        }
                    }
                }
            }
        }

        private void btnClearMeter_Click(object sender, EventArgs e)
        {
            txtFilePath.Text = string.Empty;
            _allResults.Clear();
            CapNhatBangDuLieu();
            lblStatus.Text = "Đã xóa chọn file đồng hồ.";
        }

        private void btnBrowseActiveCust_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "File Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Tất cả file (*.*)|*.*";
                ofd.Title = "Chọn file danh sách khách hàng còn hiệu lực (DanhSachKhachHang.xlsx)";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _activeCustFilePath = ofd.FileName;
                    txtActiveCustPath.Text = ofd.FileName;
                }
            }
        }

        private void btnTaiTuWebActiveCust_Click(object sender, EventArgs e)
        {
            using (var form = new WebActiveCustForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    if (!string.IsNullOrWhiteSpace(form.DownloadedFilePath) && File.Exists(form.DownloadedFilePath))
                    {
                        _activeCustFilePath = form.DownloadedFilePath;
                        txtActiveCustPath.Text = form.DownloadedFilePath;
                        lblStatus.Text = $"Đã tải {form.CustomerCount:N0} KH còn hiệu lực từ Web ({Path.GetFileName(form.DownloadedFilePath)}).";
                    }
                }
            }
        }

        private void btnClearActiveCust_Click(object sender, EventArgs e)
        {
            _activeCustFilePath = string.Empty;
            txtActiveCustPath.Text = string.Empty;
        }

        private void btnBrowseKhongTang_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "File dữ liệu (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|Tất cả các file (*.*)|*.*";
                ofd.Title = "Chọn file danh sách KH không tăng 6 tháng / Đã quét từ trước";
                ofd.Multiselect = true;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (var f in ofd.FileNames)
                    {
                        if (!_khongTangFilePaths.Contains(f, StringComparer.OrdinalIgnoreCase))
                        {
                            _khongTangFilePaths.Add(f);
                        }
                    }
                    CapNhatHienThiFileKhongTang();
                }
            }
        }

        private void btnClearKhongTang_Click(object sender, EventArgs e)
        {
            _khongTangFilePaths.Clear();
            CapNhatHienThiFileKhongTang();
        }

        private void CapNhatHienThiFileKhongTang()
        {
            if (_khongTangFilePaths.Count == 0)
            {
                txtKhongTangFiles.Text = string.Empty;
                return;
            }
            if (_khongTangFilePaths.Count == 1)
            {
                txtKhongTangFiles.Text = _khongTangFilePaths[0];
            }
            else
            {
                txtKhongTangFiles.Text = $"{_khongTangFilePaths.Count} file: " + string.Join("; ", _khongTangFilePaths.Select(Path.GetFileName));
            }
        }

        private void btnExportKhongTang_Click(object sender, EventArgs e)
        {
            if (_allResults == null || _allResults.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu rà soát. Vui lòng bấm '🔍 Bắt Đầu Rà Soát' hoặc '📊 Quét Tiêu Thụ' trước khi xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dsKhongTang = _allResults
                .Where(x => x.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang || x.KetQua == TrangThaiKiemTra.CanhBaoMoiThay)
                .ToList();

            if (dsKhongTang.Count == 0)
            {
                MessageBox.Show("Hiện không có khách hàng nào thuộc diện '6 tháng không tăng (0 m³)' hoặc 'Đã thay mới' để xuất file.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = $"DS_KhachHang_KhongTang_ThayMoi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                sfd.Title = "Xuất danh sách KH không tăng 6 tháng & Đã thay mới";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExcelService.XuatFileKhachHangKhongTang(sfd.FileName, dsKhongTang, dtpNgayKiemTra.Value);

                        int so0m3 = dsKhongTang.Count(x => x.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang);
                        int soThayMoi = dsKhongTang.Count(x => x.KetQua == TrangThaiKiemTra.CanhBaoMoiThay);

                        var res = MessageBox.Show(
                            $"Xuất file thành công!\n\n" +
                            $"• Tổng số KH: {dsKhongTang.Count:N0}\n" +
                            $"  - Không tăng 6 tháng (0 m³): {so0m3:N0}\n" +
                            $"  - Đã thay đồng hồ mới: {soThayMoi:N0}\n\n" +
                            $"• Đường dẫn: {sfd.FileName}\n\n" +
                            $"File này có thể gửi sang máy khác hoặc nạp lại ở ô '5. File KH không tăng 6T' để không cần quét lại trên Web.\n\n" +
                            $"Bạn có muốn mở thư mục chứa file vừa xuất không?",
                            "Xuất file hoàn tất",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (res == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = Path.GetDirectoryName(sfd.FileName) ?? "",
                                UseShellExecute = true
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Có lỗi khi xuất file Excel:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            string activeCustPath = txtActiveCustPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(activeCustPath) || !File.Exists(activeCustPath))
            {
                MessageBox.Show("Vui lòng chọn File Khách Hàng Còn Hiệu Lực (File gốc: DanhSachKhachHang.xlsx) trước khi rà soát!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = txtFilePath.Text.Trim();
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("Vui lòng chọn hoặc tải File danh sách KH cần thay ĐH năm 2027 trước khi rà soát!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayKiemTra = dtpNgayKiemTra.Value;

            btnCheck.Enabled = false;
            btnExport.Enabled = false;
            btnKiemTra6Thang.Enabled = false;
            prgBar.Visible = true;
            lblStatus.Text = "Đang đối chiếu File KH gốc và rà soát ngày lắp đặt từ danh sách năm 2027...";

            try
            {
                // Chạy trên Background Task để giao diện không bị đơ
                var (results, stats, totalActiveLoaded, totalLoaiKhongHieuLuc, totalKhongTangLoaded) = await Task.Run(() =>
                {
                    // 1. Nạp danh sách khách hàng còn hiệu lực từ File Gốc
                    var activeCustDict = ExcelService.DocDanhSachKhachHangHieuLuc(activeCustPath);

                    // 2. Nạp danh sách KH không tăng 6 tháng / đã thay mới từ file lưu trữ (nếu có)
                    var dictKhongTang = ExcelService.DocDanhSachKhachHangKhongTang(_khongTangFilePaths);

                    // 3. Đọc file Excel danh sách ĐH năm 2027 (xuất từ web hoặc tải theo tháng)
                    var rawMeters = ExcelService.DocFileExcel(filePath);

                    // 4. Rà soát làm sạch: Đối chiếu File KH gốc (ai không có trong file gốc thì coi là đã hủy HĐ)
                    var (res, st) = MeterValidator.KiemTraDanhSach(
                        rawMeters, 
                        ngayKiemTra, 
                        null, 
                        activeCustDict, 
                        null, 
                        null,
                        dictKhongTang);

                    int loaiKhongHieuLuc = res.Count(x => x.GhiChu != null && x.GhiChu.Contains("Không có trong danh sách KH còn hiệu lực"));

                    return (res, st, activeCustDict.Count, loaiKhongHieuLuc, dictKhongTang.Count);
                });

                _allResults = results;
                _currentStats = stats;

                // Cập nhật số liệu KPI Cards
                lblTotalVal.Text = stats.TongSoDongHo.ToString("N0");
                lblEligibleVal.Text = stats.DuDieuKien.ToString("N0");
                lblNotYetVal.Text = stats.ChuaDu5Nam.ToString("N0");
                lblCutVal.Text = (stats.DaHuyHopDong + stats.DaCatNuoc + stats.BatThuongMoiThay + stats.KhongTangChiSo6Thang).ToString("N0");

                // Cập nhật danh sách Phường/Xã và Tổ/Khu/Xóm vào các bộ lọc
                CapNhatDanhSachPhuongVaKhoi();

                // Hiển thị dữ liệu lên bảng
                CapNhatBangDuLieu();

                btnExport.Enabled = true;
                btnKiemTra6Thang.Enabled = stats.DuDieuKien > 0;
                lblStatus.Text = $"Rà soát hoàn tất! Đọc {totalActiveLoaded:N0} KH gốc. Đối chiếu {stats.TongSoDongHo:N0} ĐH năm 2027 ➔ {stats.DuDieuKien:N0} ĐH đủ điều kiện thay thế.";

                var partsNguonHuy = new List<string>();
                if (totalActiveLoaded > 0)
                {
                    partsNguonHuy.Add($"File KH gốc hiệu lực ({totalActiveLoaded:N0} KH, loại {totalLoaiKhongHieuLuc:N0} KH hết hiệu lực/đã hủy)");
                }
                if (totalKhongTangLoaded > 0)
                {
                    partsNguonHuy.Add($"File KH không tăng nạp vào ({totalKhongTangLoaded:N0} KH nạp ➔ Loại {stats.KhongTangChiSo6Thang:N0} KH 0 m³, {stats.BatThuongMoiThay:N0} KH thay mới)");
                }

                string nguonText = partsNguonHuy.Count > 0 ? string.Join("\n• ", partsNguonHuy) : "Không có";

                MessageBox.Show(
                    $"RÀ SOÁT DANH SÁCH ĐỒNG HỒ NĂM 2027 HOÀN TẤT!\n\n" +
                    $"• Tổng số đồng hồ rà soát: {stats.TongSoDongHo:N0}\n" +
                    $"• ĐỦ ĐIỀU KIỆN THAY THẾ (>= 5 NĂM): {stats.DuDieuKien:N0}\n" +
                    $"  - Không tăng chỉ số 6 tháng (0 m³): {stats.KhongTangChiSo6Thang:N0}\n" +
                    $"  - Đã hủy hợp đồng (không có trong File gốc): {stats.DaHuyHopDong:N0}\n" +
                    $"  - Đang bị Cắt nước (Ưu tiên loại): {stats.DaCatNuoc:N0}\n" +
                    $"  - Chưa đủ 5 năm tròn: {stats.ChuaDu5Nam:N0}\n" +
                    $"  - Bất thường: Vừa thay mới: {stats.BatThuongMoiThay:N0}\n" +
                    $"  - Ngày không hợp lệ: {stats.NgayKhongHopLe:N0}\n\n" +
                    $"Nguồn đối chiếu làm sạch:\n• {nguonText}",
                    "Kết quả rà soát đồng hồ năm 2027", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi xử lý file:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xử lý thất bại.";
            }
            finally
            {
                btnCheck.Enabled = true;
                btnKiemTra6Thang.Enabled = _allResults != null && _allResults.Any(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe);
                prgBar.Visible = false;
            }
        }

        private List<VerificationResult> LayDanhSachDangLoc()
        {
            if (_allResults == null || _allResults.Count == 0)
            {
                if (lblFilterCount != null) lblFilterCount.Text = "Hiển thị: 0 / 0 ĐH";
                return new List<VerificationResult>();
            }

            string keyword = txtSearch.Text.Trim().ToLower();
            int filterIndex = cboFilter.SelectedIndex;

            var filtered = _allResults.AsEnumerable();

            // 1. Lọc theo nhóm trạng thái
            switch (filterIndex)
            {
                case 1: // Đủ điều kiện (>= 5 năm)
                    filtered = filtered.Where(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe);
                    break;
                case 2: // Không tăng chỉ số 6 tháng (0 m³)
                    filtered = filtered.Where(x => x.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang);
                    break;
                case 3: // Đã hủy hợp đồng
                    filtered = filtered.Where(x => x.KetQua == TrangThaiKiemTra.KhachHangDaHuy);
                    break;
                case 4: // Đã cắt nước
                    filtered = filtered.Where(x => x.KetQua == TrangThaiKiemTra.KhachHangDaCat);
                    break;
                case 5: // Chưa đủ 5 năm
                    filtered = filtered.Where(x => x.KetQua == TrangThaiKiemTra.ChuaDu5Nam);
                    break;
                case 6: // Mới thay
                    filtered = filtered.Where(x => x.KetQua == TrangThaiKiemTra.CanhBaoMoiThay);
                    break;
            }

            // 2. Lọc theo Phường/Xã (nếu có chọn)
            if (cboPhuong.SelectedIndex > 0)
            {
                string selectedPhuong = cboPhuong.SelectedItem?.ToString() ?? "";
                if (!string.IsNullOrEmpty(selectedPhuong))
                {
                    filtered = filtered.Where(x => 
                        (!string.IsNullOrEmpty(x.Meter.PhuongXa) && x.Meter.PhuongXa.Equals(selectedPhuong, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(x.Meter.DiaChi) && x.Meter.DiaChi.IndexOf(selectedPhuong, StringComparison.OrdinalIgnoreCase) >= 0));
                }
            }

            // 3. Lọc theo Tổ/Khu/Xóm (nếu có chọn)
            if (cboKhoi.SelectedIndex > 0)
            {
                string selectedKhoi = cboKhoi.SelectedItem?.ToString() ?? "";
                if (!string.IsNullOrEmpty(selectedKhoi))
                {
                    filtered = filtered.Where(x => 
                        (!string.IsNullOrEmpty(x.Meter.ToKhuXom) && x.Meter.ToKhuXom.Equals(selectedKhoi, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(x.Meter.DiaChi) && x.Meter.DiaChi.IndexOf(selectedKhoi, StringComparison.OrdinalIgnoreCase) >= 0));
                }
            }

            // 4. Tìm kiếm từ khóa Mã KH hoặc Tên KH hoặc Địa chỉ hoặc Mã ĐH
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filtered = filtered.Where(x => 
                    x.Meter.MaKH.ToLower().Contains(keyword) || 
                    x.Meter.TenKH.ToLower().Contains(keyword) ||
                    x.Meter.DiaChi.ToLower().Contains(keyword) ||
                    x.Meter.MaDH.ToLower().Contains(keyword));
            }

            // 5. Sắp xếp theo tiêu chí
            int sortIndex = cboSort.SelectedIndex;
            filtered = sortIndex switch
            {
                // Tuổi ĐH: Thấp ➔ Cao (gần 5 năm nhất: xếp theo ngày lắp từ mới nhất đến cũ nhất)
                0 => filtered.OrderBy(x => x.Meter.NgayLap.HasValue ? 0 : 1)
                             .ThenByDescending(x => x.Meter.NgayLap),

                // Tuổi ĐH: Cao ➔ Thấp (lâu năm nhất trước: xếp theo ngày lắp từ cũ nhất đến mới nhất)
                1 => filtered.OrderBy(x => x.Meter.NgayLap.HasValue ? 0 : 1)
                             .ThenBy(x => x.Meter.NgayLap),

                // Theo Phường/Xã ➔ Tổ/Khu/Xóm
                2 => filtered.OrderBy(x => x.Meter.PhuongXa)
                             .ThenBy(x => x.Meter.ToKhuXom)
                             .ThenByDescending(x => x.Meter.NgayLap),

                // Theo Tên KH (A ➔ Z)
                3 => filtered.OrderBy(x => x.Meter.TenKH),

                // Theo Mã KH (A ➔ Z)
                4 => filtered.OrderBy(x => x.Meter.MaKH),

                _ => filtered
            };

            var list = filtered.ToList();
            if (lblFilterCount != null)
            {
                lblFilterCount.Text = $"Hiển thị: {list.Count:N0} / {_allResults.Count:N0} ĐH";
            }
            return list;
        }

        private void CapNhatBangDuLieu()
        {
            var filtered = LayDanhSachDangLoc();

            var viewList = filtered.Select((x, idx) => new ViewRowItem
            {
                STT = idx + 1,
                MaKH = x.Meter.MaKH,
                TenKH = x.Meter.TenKH,
                DiaChi = x.Meter.DiaChi,
                PhuongXa = x.Meter.PhuongXa,
                ToKhuXom = x.Meter.ToKhuXom,
                MaDH = x.Meter.MaDH,
                NgayLap = x.Meter.NgayLap.HasValue ? x.Meter.NgayLap.Value.ToString("dd/MM/yyyy") : x.Meter.NgayLapText,
                ThoiGianDung = x.ThoiGianSuDungText,
                DKDH = x.Meter.DKDH.HasValue ? x.Meter.DKDH.Value.ToString() : "",
                ChiSo = x.Meter.ChiSo.HasValue ? x.Meter.ChiSo.Value.ToString() : "",
                TenTrangThai = x.TenTrangThai,
                GhiChu = x.GhiChu,
                KetQua = x.KetQua
            }).ToList();

            dgvResults.DataSource = viewList;
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            var dataToExport = LayDanhSachDangLoc();
            if (dataToExport == null || dataToExport.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu phù hợp với điều kiện lọc hiện tại để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filterName = cboFilter.SelectedItem?.ToString() ?? "Danh Sách Lọc";
            string keyword = txtSearch.Text.Trim();
            string selectedPhuong = cboPhuong.SelectedIndex > 0 ? cboPhuong.SelectedItem?.ToString() ?? "" : "";
            string selectedKhoi = cboKhoi.SelectedIndex > 0 ? cboKhoi.SelectedItem?.ToString() ?? "" : "";

            var moTaParts = new List<string> { filterName };
            if (!string.IsNullOrEmpty(selectedPhuong)) moTaParts.Add(selectedPhuong);
            if (!string.IsNullOrEmpty(selectedKhoi)) moTaParts.Add(selectedKhoi);
            if (!string.IsNullOrEmpty(keyword)) moTaParts.Add($"Tìm '{keyword}'");
            string moTaBoLoc = string.Join(" - ", moTaParts);

            // Tên gợi ý file theo điều kiện lọc
            string safeFilterCode = cboFilter.SelectedIndex switch
            {
                1 => "DuDieuKien",
                2 => "KhongTangCS6Thang",
                3 => "DaHuyHD",
                4 => "DaCatNuoc",
                5 => "ChuaDu5Nam",
                6 => "MoiThay",
                _ => "TatCa"
            };

            if (!string.IsNullOrEmpty(selectedPhuong))
            {
                safeFilterCode += "_" + selectedPhuong.Replace(" ", "").Replace("Phường", "P").Replace("Xã", "X");
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "File Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"DanhSachDongHo_{safeFilterCode}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
                sfd.Title = "Chọn nơi lưu file Excel kết quả";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string savePath = sfd.FileName;
                    btnExport.Enabled = false;
                    prgBar.Visible = true;
                    lblStatus.Text = "Đang xuất file Excel theo điều kiện lọc hiện tại (1 Sheet)...";

                    try
                    {
                        DateTime ngayKiemTra = dtpNgayKiemTra.Value;
                        await Task.Run(() =>
                        {
                            ExcelService.XuatFileExcelDonSheet(savePath, dataToExport, moTaBoLoc, ngayKiemTra);
                        });

                        lblStatus.Text = $"Xuất thành công {dataToExport.Count:N0} dòng: " + Path.GetFileName(savePath);

                        var ask = MessageBox.Show($"Xuất file Excel thành công!\n\n" +
                            $"• Điều kiện lọc: {moTaBoLoc}\n" +
                            $"• Số lượng xuất: {dataToExport.Count:N0} đồng hồ (1 Sheet duy nhất)\n" +
                            $"• Đường dẫn: {savePath}\n\nBạn có muốn mở file ngay không?", 
                            "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (ask == DialogResult.Yes)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = savePath,
                                    UseShellExecute = true
                                });
                            }
                            catch
                            {
                                // Bỏ qua nếu máy không gán ứng dụng mặc định mở .xlsx
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string msg = ex.InnerException != null ? $"{ex.Message}\n({ex.InnerException.Message})" : ex.Message;
                        MessageBox.Show("Lỗi khi xuất file Excel:\n" + msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Xuất file thất bại: " + ex.Message;
                    }
                    finally
                    {
                        btnExport.Enabled = true;
                        prgBar.Visible = false;
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            CapNhatBangDuLieu();
        }

        private void cboFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatBangDuLieu();
        }

        private void cboSort_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatBangDuLieu();
        }

        private void cboPhuong_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatDanhSachKhoi();
            CapNhatBangDuLieu();
        }

        private void cboKhoi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatBangDuLieu();
        }

        private void btnResetFilter_Click(object? sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            cboFilter.SelectedIndex = 1; // Mặc định Đủ điều kiện (>= 5 năm)
            if (cboPhuong.Items.Count > 0) cboPhuong.SelectedIndex = 0;
            if (cboKhoi.Items.Count > 0) cboKhoi.SelectedIndex = 0;
            cboSort.SelectedIndex = 0;
            CapNhatBangDuLieu();
        }

        private void CapNhatDanhSachPhuongVaKhoi()
        {
            var dsPhuong = _allResults
                .Select(x => x.Meter.PhuongXa)
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(p => p)
                .ToList();

            cboPhuong.SelectedIndexChanged -= cboPhuong_SelectedIndexChanged;
            cboPhuong.Items.Clear();
            cboPhuong.Items.Add("-- Tất cả Phường (Xã) --");
            foreach (var p in dsPhuong)
            {
                cboPhuong.Items.Add(p);
            }
            cboPhuong.SelectedIndex = 0;
            cboPhuong.SelectedIndexChanged += cboPhuong_SelectedIndexChanged;

            CapNhatDanhSachKhoi();
        }

        private void CapNhatDanhSachKhoi()
        {
            string selectedPhuong = cboPhuong.SelectedIndex > 0 ? cboPhuong.SelectedItem?.ToString() ?? "" : "";

            var query = _allResults.AsEnumerable();
            if (!string.IsNullOrEmpty(selectedPhuong))
            {
                query = query.Where(x => 
                    (!string.IsNullOrEmpty(x.Meter.PhuongXa) && x.Meter.PhuongXa.Equals(selectedPhuong, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(x.Meter.DiaChi) && x.Meter.DiaChi.IndexOf(selectedPhuong, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            var dsKhoi = query
                .Select(x => x.Meter.ToKhuXom)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(t => t)
                .ToList();

            cboKhoi.SelectedIndexChanged -= cboKhoi_SelectedIndexChanged;
            cboKhoi.Items.Clear();
            cboKhoi.Items.Add("-- Tất cả Tổ, Khu, Xóm --");
            foreach (var k in dsKhoi)
            {
                cboKhoi.Items.Add(k);
            }
            cboKhoi.SelectedIndex = 0;
            cboKhoi.SelectedIndexChanged += cboKhoi_SelectedIndexChanged;
        }

        #region Tiện ích sao chép (Chuột phải, Ctrl+C, Nhấp đúp)

        private void KhoiTaoMenuSaoChep()
        {
            _cmsTable = new ContextMenuStrip();
            _cmsTable.Font = new Font("Segoe UI", 9.5F);

            var miCopyCell = new ToolStripMenuItem("📋 Sao chép ô đang chọn (Ctrl+C)");
            miCopyCell.Click += (s, e) => CopyCurrentCell();
            _cmsTable.Items.Add(miCopyCell);

            var miCopyMaKH = new ToolStripMenuItem("🆔 Sao chép Mã khách hàng");
            miCopyMaKH.Click += (s, e) => CopyCurrentMaKH();
            _cmsTable.Items.Add(miCopyMaKH);

            var miCopyTenKH = new ToolStripMenuItem("👤 Sao chép Tên khách hàng");
            miCopyTenKH.Click += (s, e) => CopyCurrentTenKH();
            _cmsTable.Items.Add(miCopyTenKH);

            var miCopyRow = new ToolStripMenuItem("📄 Sao chép toàn bộ dòng này");
            miCopyRow.Click += (s, e) => CopyCurrentRow();
            _cmsTable.Items.Add(miCopyRow);

            var miCopySelected = new ToolStripMenuItem("📑 Sao chép tất cả dòng đang chọn");
            miCopySelected.Click += (s, e) => CopySelectedRows();
            _cmsTable.Items.Add(miCopySelected);

            _cmsTable.Items.Add(new ToolStripSeparator());

            var miFilterMaKH = new ToolStripMenuItem("🔍 Lọc nhanh theo Mã KH này");
            miFilterMaKH.Click += (s, e) =>
            {
                if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item && !string.IsNullOrWhiteSpace(item.MaKH))
                {
                    txtSearch.Text = item.MaKH;
                }
            };
            _cmsTable.Items.Add(miFilterMaKH);

            var miFilterTenKH = new ToolStripMenuItem("🔍 Lọc nhanh theo Tên KH này");
            miFilterTenKH.Click += (s, e) =>
            {
                if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item && !string.IsNullOrWhiteSpace(item.TenKH))
                {
                    txtSearch.Text = item.TenKH;
                }
            };
            _cmsTable.Items.Add(miFilterTenKH);

            _cmsTable.Items.Add(new ToolStripSeparator());

            var miKiemTra6Thang = new ToolStripMenuItem("📊 Kiểm tra tiêu thụ 6 tháng (Web)");
            miKiemTra6Thang.Click += async (s, e) =>
            {
                if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item && !string.IsNullOrWhiteSpace(item.MaKH))
                {
                    await KiemTraTieuThuKhachHangHienTaiAsync(item.MaKH);
                }
            };
            _cmsTable.Items.Add(miKiemTra6Thang);

            var miOpenWeb = new ToolStripMenuItem("🌐 Mở tra cứu khách hàng trên Web");
            miOpenWeb.Click += (s, e) =>
            {
                if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item && !string.IsNullOrWhiteSpace(item.MaKH))
                {
                    string url = $"https://cb_qlkh.vector.com.vn/Forms/KhachHang/TraCuuKhachHang.aspx?filtered=true&txtIDKH={Uri.EscapeDataString(item.MaKH)}";
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = url,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Không thể mở trình duyệt: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            };
            _cmsTable.Items.Add(miOpenWeb);

            // Gán ContextMenuStrip vào dgvResults
            dgvResults.ContextMenuStrip = _cmsTable;

            // Xử lý chuột phải để chọn ô ngay tại vị trí click chuột
            dgvResults.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    if (e.ColumnIndex >= 0 && !dgvResults.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected)
                    {
                        dgvResults.ClearSelection();
                        dgvResults.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;
                        dgvResults.CurrentCell = dgvResults.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    }
                    else if (e.ColumnIndex >= 0)
                    {
                        dgvResults.CurrentCell = dgvResults.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    }
                }
            };

            // Nhấp đúp chuột vào ô bất kỳ để sao chép nhanh giá trị ô
            dgvResults.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var cellVal = dgvResults.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
                    if (!string.IsNullOrEmpty(cellVal))
                    {
                        string colName = dgvResults.Columns[e.ColumnIndex].HeaderText;
                        SafeSetClipboard(cellVal, $"ô [{colName}]");
                    }
                }
            };

            // Bắt phím tắt Ctrl+C
            dgvResults.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    CopyCurrentSelection();
                    e.Handled = true;
                }
            };
        }

        private void btnCopyMenu_Click(object sender, EventArgs e)
        {
            if (dgvResults.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu trong bảng để sao chép!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _cmsTable.Show(btnCopyMenu, 0, btnCopyMenu.Height);
        }

        private void CopyCurrentCell()
        {
            if (dgvResults.CurrentCell != null && dgvResults.CurrentCell.Value != null)
            {
                string text = dgvResults.CurrentCell.Value.ToString() ?? "";
                string colName = dgvResults.Columns[dgvResults.CurrentCell.ColumnIndex].HeaderText;
                SafeSetClipboard(text, $"ô [{colName}]");
            }
        }

        private void CopyCurrentMaKH()
        {
            if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item)
            {
                SafeSetClipboard(item.MaKH, "Mã khách hàng");
            }
        }

        private void CopyCurrentTenKH()
        {
            if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item)
            {
                SafeSetClipboard(item.TenKH, "Tên khách hàng");
            }
        }

        private void CopyCurrentRow()
        {
            if (dgvResults.CurrentRow?.DataBoundItem is ViewRowItem item)
            {
                string line = $"{item.STT}\t{item.MaKH}\t{item.TenKH}\t{item.DiaChi}\t{item.MaDH}\t{item.NgayLap}\t{item.ThoiGianDung}\t{item.DKDH}\t{item.ChiSo}\t{item.TenTrangThai}\t{item.GhiChu}";
                SafeSetClipboard(line, "toàn bộ dòng");
            }
        }

        private void CopySelectedRows()
        {
            var rows = dgvResults.SelectedRows.Cast<DataGridViewRow>()
                .Concat(dgvResults.SelectedCells.Cast<DataGridViewCell>().Select(c => c.OwningRow)!)
                .Where(r => r is not null)
                .Distinct()
                .OrderBy(r => r!.Index)
                .Select(r => r!.DataBoundItem as ViewRowItem)
                .Where(x => x != null)
                .Select(x => x!)
                .ToList();

            if (rows.Count == 0)
            {
                CopyCurrentCell();
                return;
            }

            if (rows.Count == 1)
            {
                CopyCurrentRow();
                return;
            }

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("STT\tMã KH\tTên Khách Hàng\tĐịa Chỉ\tMã ĐH\tNgày Lắp\tThời Gian Dùng\tĐK\tChỉ Số\tTrạng Thái Kiểm Định\tGhi Chú");
            foreach (var r in rows)
            {
                sb.AppendLine($"{r!.STT}\t{r.MaKH}\t{r.TenKH}\t{r.DiaChi}\t{r.MaDH}\t{r.NgayLap}\t{r.ThoiGianDung}\t{r.DKDH}\t{r.ChiSo}\t{r.TenTrangThai}\t{r.GhiChu}");
            }
            SafeSetClipboard(sb.ToString(), $"{rows.Count} dòng");
        }

        private void CopyCurrentSelection()
        {
            if (dgvResults.SelectedRows.Count > 1 || dgvResults.SelectedCells.Count > 1)
            {
                CopySelectedRows();
            }
            else
            {
                CopyCurrentCell();
            }
        }

        private void SafeSetClipboard(string text, string description = "")
        {
            if (string.IsNullOrEmpty(text)) return;
            try
            {
                Clipboard.SetDataObject(text, true, 5, 100);
                string shortText = text.Length > 60 ? text.Substring(0, 57) + "..." : text;
                lblStatus.Text = string.IsNullOrEmpty(description)
                    ? $"✓ Đã sao chép: \"{shortText}\""
                    : $"✓ Đã sao chép {description}: \"{shortText}\"";
            }
            catch
            {
                try 
                { 
                    Clipboard.SetText(text);
                    lblStatus.Text = $"✓ Đã sao chép vào bộ nhớ tạm (Clipboard)";
                } 
                catch {}
            }
        }

        private void CapNhatLaiThongKeKPI()
        {
            if (_allResults == null) return;
            int total = _allResults.Count;
            int duDieuKien = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe);
            int chuaDu = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.ChuaDu5Nam);
            int khongTang = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang);
            int daHuy = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.KhachHangDaHuy);
            int daCat = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.KhachHangDaCat);
            int moiThay = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.CanhBaoMoiThay);
            int ngayKoHopLe = _allResults.Count(x => x.KetQua == TrangThaiKiemTra.NgayKhongHopLe);

            _currentStats.TongSoDongHo = total;
            _currentStats.DuDieuKien = duDieuKien;
            _currentStats.ChuaDu5Nam = chuaDu;
            _currentStats.KhongTangChiSo6Thang = khongTang;
            _currentStats.DaHuyHopDong = daHuy;
            _currentStats.DaCatNuoc = daCat;
            _currentStats.BatThuongMoiThay = moiThay;
            _currentStats.NgayKhongHopLe = ngayKoHopLe;

            lblTotalVal.Text = total.ToString("N0");
            lblEligibleVal.Text = duDieuKien.ToString("N0");
            lblNotYetVal.Text = chuaDu.ToString("N0");
            lblCutVal.Text = (daHuy + daCat + moiThay + khongTang).ToString("N0");
        }

        private async Task KiemTraTieuThuKhachHangHienTaiAsync(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH)) return;

            prgBar.Visible = true;
            lblStatus.Text = $"Đang kết nối web tra cứu lịch sử tiêu thụ khách hàng {maKH}...";

            try
            {
                _sharedCrawler ??= new WebCrawlerService();
                if (!_sharedCrawler.IsLoggedIn)
                {
                    lblStatus.Text = "Đang đăng nhập hệ thống web EOS-CRM...";
                    var (ok, err) = await _sharedCrawler.DangNhapAsync("nhandt", "1");
                    if (!ok)
                    {
                        MessageBox.Show($"Đăng nhập web thất bại:\n{err}", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        lblStatus.Text = "Đăng nhập web thất bại.";
                        return;
                    }
                }

                var foundItem = _allResults.FirstOrDefault(x => x.Meter.MaKH.Equals(maKH, StringComparison.OrdinalIgnoreCase));
                lblStatus.Text = $"Đang tải quá trình sử dụng nước của KH {maKH}...";
                var res = await _sharedCrawler.KiemTraTieuThu6ThangAsync(maKH, dtpNgayKiemTra.Value, foundItem?.Meter.NgayLap);

                if (!res.Success)
                {
                    MessageBox.Show($"Không kiểm tra được khách hàng {maKH}:\n{res.ErrorMessage}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblStatus.Text = $"Kiểm tra thất bại: {res.ErrorMessage}";
                    return;
                }

                // Cập nhật vào danh sách kết quả
                if (foundItem != null)
                {
                    foundItem.Meter.KhongTangChiSo6Thang = res.KhongTangChiSo6Thang;
                    foundItem.Meter.DaThayMoiDongHo = res.DaThayMoiDongHo;
                    foundItem.Meter.ChiTietTieuThu6Thang = res.ChiTiet;

                    if (res.DaThayMoiDongHo)
                    {
                        foundItem.KetQua = TrangThaiKiemTra.CanhBaoMoiThay;
                        foundItem.GhiChu = $"Bị loại: {res.ChiTiet}";
                    }
                    else if (res.KhongTangChiSo6Thang)
                    {
                        foundItem.KetQua = TrangThaiKiemTra.KhongTangChiSo6Thang;
                        foundItem.GhiChu = $"Bị loại: Chỉ số 6 tháng không tăng (sản lượng 0 m³). {res.ChiTiet}";
                    }
                    else
                    {
                        // Có tiêu thụ bình thường
                        if (foundItem.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang || foundItem.KetQua == TrangThaiKiemTra.CanhBaoMoiThay)
                        {
                            foundItem.KetQua = TrangThaiKiemTra.DuDieuKienThayThe;
                            foundItem.GhiChu = $"Đủ điều kiện thay thế. {res.ChiTiet}";
                        }
                        else
                        {
                            foundItem.GhiChu += $" [{res.ChiTiet}]";
                        }
                    }

                    CapNhatLaiThongKeKPI();
                    CapNhatBangDuLieu();
                }

                string thongBao = res.DaThayMoiDongHo
                    ? $"⚠️ PHÁT HIỆN: Khách hàng {maKH} ĐÃ ĐƯỢC THAY MỚI ĐỒNG HỒ!\n\n" +
                      $"• Tên KH: {foundItem?.Meter.TenKH}\n" +
                      $"• Chi tiết: {res.ChiTiet}\n\n" +
                      $"➔ Đã tự động phân loại vào nhóm 'BẤT THƯỜNG: Vừa thay mới' và LOẠI BỎ khỏi danh sách Đủ điều kiện thay thế!"
                    : (res.KhongTangChiSo6Thang
                        ? $"⚠️ PHÁT HIỆN: Khách hàng {maKH} CÓ CHỈ SỐ 6 THÁNG KHÔNG TĂNG (Sản lượng 0 m³ / không dùng nước)!\n\n" +
                          $"• Tên KH: {foundItem?.Meter.TenKH}\n" +
                          $"• Chi tiết: {res.ChiTiet}\n\n" +
                          $"➔ Đã tự động phân loại vào nhóm 'Không tăng CS 6 tháng' và LOẠI BỎ khỏi danh sách Đủ điều kiện thay thế!"
                        : $"✅ Khách hàng {maKH} có sử dụng nước bình thường:\n\n" +
                          $"• Tên KH: {foundItem?.Meter.TenKH}\n" +
                          $"• Chi tiết: {res.ChiTiet}");

                MessageBox.Show(thongBao, "Kết quả kiểm tra tiêu thụ từ Web", MessageBoxButtons.OK, 
                    (res.DaThayMoiDongHo || res.KhongTangChiSo6Thang) ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                lblStatus.Text = $"Kiểm tra xong KH {maKH}: {(res.DaThayMoiDongHo ? "Đã thay đồng hồ mới (chỉ số giảm)" : (res.KhongTangChiSo6Thang ? "Chỉ số 6 tháng không tăng (0 m³)" : "Có tiêu thụ nước"))}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trong quá trình kiểm tra KH {maKH}:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Kiểm tra thất bại: " + ex.Message;
            }
            finally
            {
                prgBar.Visible = false;
            }
        }

        private async void btnKiemTra6Thang_Click(object? sender, EventArgs e)
        {
            // Nếu đang chạy quét thì hỗ trợ dừng
            if (_scanCts != null)
            {
                var askStop = MessageBox.Show("Đang quét dữ liệu từ Web. Bạn có muốn dừng lại không?", "Xác nhận dừng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (askStop == DialogResult.Yes)
                {
                    _scanCts.Cancel();
                    btnKiemTra6Thang.Text = "📊 Quét Tiêu Thụ (Đủ ĐK)";
                    btnKiemTra6Thang.BackColor = Color.FromArgb(0, 121, 107);
                }
                return;
            }

            if (_allResults == null || _allResults.Count == 0)
            {
                MessageBox.Show("Chưa có danh sách đồng hồ nào để quét. Vui lòng bấm '🔍 Bắt Đầu Rà Soát' trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // QUY TẮC NGHIỆP VỤ: CHỈ QUÉT CÁC KHÁCH HÀNG ĐANG Ở TRẠNG THÁI "ĐỦ ĐIỀU KIỆN"
            var dsCanQuet = _allResults
                .Where(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe)
                .ToList();

            // Nếu người dùng đang lọc theo Phường/Xã hoặc Tổ/Khu/Xóm cụ thể trên giao diện
            if (cboPhuong.SelectedIndex > 0 && cboPhuong.SelectedItem is string phuong && !string.IsNullOrWhiteSpace(phuong))
            {
                dsCanQuet = dsCanQuet.Where(x => x.Meter.PhuongXa.Equals(phuong, StringComparison.OrdinalIgnoreCase)).ToList();
                if (cboKhoi.SelectedIndex > 0 && cboKhoi.SelectedItem is string khoi && !string.IsNullOrWhiteSpace(khoi))
                {
                    dsCanQuet = dsCanQuet.Where(x => x.Meter.ToKhuXom.Equals(khoi, StringComparison.OrdinalIgnoreCase)).ToList();
                }
            }

            if (dsCanQuet.Count == 0)
            {
                MessageBox.Show("Hiện không có khách hàng nào ở trạng thái 'Đủ điều kiện (>= 5 năm)' trong phạm vi đang chọn để quét.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string moTaPhamVi = cboPhuong.SelectedIndex > 0 
                ? $"Phường/Xã: {cboPhuong.SelectedItem}" + (cboKhoi.SelectedIndex > 0 ? $" - {cboKhoi.SelectedItem}" : "")
                : "Toàn bộ danh sách ĐỦ ĐIỀU KIỆN";

            var ask = MessageBox.Show(
                $"HỆ THỐNG SẼ QUÉT KIỂM TRA LỊCH SỬ TIÊU THỤ TỪ WEB CRM:\n\n" +
                $"• Phạm vi: {moTaPhamVi}\n" +
                $"• Số lượng khách hàng ĐỦ ĐIỀU KIỆN cần quét: {dsCanQuet.Count:N0} khách hàng\n" +
                $"• Tốc độ ước tính: ~1.2 giây / khách hàng\n\n" +
                $"Hệ thống sẽ tự động LOẠI BỎ khỏi danh sách Đủ điều kiện nếu:\n" +
                $" 1. ĐÃ THAY ĐỒNG HỒ MỚI: Chỉ số gần nhất < chỉ số trước đó trong 5 năm (như TP019389)\n" +
                $" 2. 6 THÁNG KHÔNG TĂNG CHỈ SỐ: Sản lượng 0 m³ hoặc không phát sinh dùng nước định kỳ (như TP022405, TP025563)\n\n" +
                $"Bạn có muốn bắt đầu quét ngay bây giờ không?",
                "Xác nhận quét tiêu thụ Web cho KH Đủ điều kiện",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ask != DialogResult.Yes) return;

            _scanCts = new CancellationTokenSource();
            var ct = _scanCts.Token;

            btnKiemTra6Thang.Text = $"⏹ Dừng [0/{dsCanQuet.Count:N0}] (0%)";
            btnKiemTra6Thang.BackColor = Color.FromArgb(211, 47, 47); // Đỏ
            prgBar.Visible = true;
            prgBar.Style = ProgressBarStyle.Blocks;
            prgBar.Value = 0;
            prgBar.Maximum = dsCanQuet.Count;
            lblProgressText.Visible = true;
            lblProgressText.Text = $"[ 0 / {dsCanQuet.Count:N0} KH - 0% ]";

            int countThayMoi = 0;
            int countKhongTang = 0;
            int countLoi = 0;
            string originalTitle = this.Text;

            try
            {
                _sharedCrawler ??= new WebCrawlerService();
                if (!_sharedCrawler.IsLoggedIn)
                {
                    lblStatus.Text = "Đang đăng nhập hệ thống web EOS-CRM...";
                    var (ok, err) = await _sharedCrawler.DangNhapAsync("nhandt", "1");
                    if (!ok)
                    {
                        MessageBox.Show($"Đăng nhập web thất bại:\n{err}", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                for (int i = 0; i < dsCanQuet.Count; i++)
                {
                    if (ct.IsCancellationRequested) break;

                    int current = i + 1;
                    int percent = (int)Math.Round((double)current * 100 / dsCanQuet.Count);
                    var item = dsCanQuet[i];

                    // Cập nhật text nút, thanh tiến trình, label số lượng/% và tiêu đề Form
                    btnKiemTra6Thang.Text = $"⏹ Dừng [{current:N0}/{dsCanQuet.Count:N0}] ({percent}%)";
                    prgBar.Value = current;
                    lblProgressText.Text = $"[ {current:N0} / {dsCanQuet.Count:N0} KH - {percent}% ]";
                    lblStatus.Text = $"Đang quét [{current:N0}/{dsCanQuet.Count:N0}]: {item.Meter.MaKH} - {item.Meter.TenKH} | Đã loại: {countThayMoi} thay mới, {countKhongTang} 0 m³";
                    this.Text = $"[{percent}%] Đang quét tiêu thụ Web CRM ({current:N0}/{dsCanQuet.Count:N0}) - KiemTraDongHoNuoc";

                    var res = await _sharedCrawler.KiemTraTieuThu6ThangAsync(item.Meter.MaKH, dtpNgayKiemTra.Value, item.Meter.NgayLap, ct);
                    if (res.Success)
                    {
                        item.Meter.KhongTangChiSo6Thang = res.KhongTangChiSo6Thang;
                        item.Meter.DaThayMoiDongHo = res.DaThayMoiDongHo;
                        item.Meter.ChiTietTieuThu6Thang = res.ChiTiet;

                        if (res.DaThayMoiDongHo)
                        {
                            countThayMoi++;
                            item.KetQua = TrangThaiKiemTra.CanhBaoMoiThay;
                            item.GhiChu = $"Bị loại: {res.ChiTiet}";
                        }
                        else if (res.KhongTangChiSo6Thang)
                        {
                            countKhongTang++;
                            item.KetQua = TrangThaiKiemTra.KhongTangChiSo6Thang;
                            item.GhiChu = $"Bị loại: Chỉ số 6 tháng không tăng (sản lượng 0 m³). {res.ChiTiet}";
                        }
                    }
                    else
                    {
                        countLoi++;
                    }

                    // Cập nhật giao diện khi phát hiện khách hàng bị loại hoặc định kỳ mỗi 20 khách hàng / khi hoàn tất
                    if (res.DaThayMoiDongHo || res.KhongTangChiSo6Thang || current % 20 == 0 || i == dsCanQuet.Count - 1)
                    {
                        CapNhatLaiThongKeKPI();
                        CapNhatBangDuLieu();
                    }

                    // Khoảng nghỉ nhẹ 40ms giữa mỗi khách hàng để vừa phản hồi mượt mà vừa không làm quá tải CPU máy chủ
                    await Task.Delay(40, ct);
                }

                CapNhatLaiThongKeKPI();
                CapNhatBangDuLieu();

                string msgKetQua = ct.IsCancellationRequested
                    ? $"Đã dừng quét theo yêu cầu của bạn!\n\n• Đã kiểm tra: {prgBar.Value}/{dsCanQuet.Count} khách hàng\n• Phát hiện loại bỏ:\n   + {countThayMoi} ĐH đã thay mới (chỉ số giảm)\n   + {countKhongTang} KH 6 tháng không tăng chỉ số (0 m³)"
                    : $"Đã hoàn thành quét kiểm tra lịch sử tiêu thụ từ Web cho khách hàng ĐỦ ĐIỀU KIỆN!\n\n" +
                      $"• Tổng số đã kiểm tra: {dsCanQuet.Count:N0} khách hàng Đủ ĐK\n" +
                      $"• Đã loại bỏ do ĐÃ THAY ĐỒNG HỒ MỚI: {countThayMoi:N0} KH\n" +
                      $"• Đã loại bỏ do KHÔNG TĂNG CHỈ SỐ 6 THÁNG: {countKhongTang:N0} KH\n" +
                      (countLoi > 0 ? $"• Lỗi kết nối / không tìm thấy: {countLoi} KH\n" : "") +
                      $"\nDanh sách đã được làm sạch và tự động cập nhật lại các chỉ số KPI!";

                MessageBox.Show(msgKetQua, "Kết quả quét từ Web", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = $"Quét hoàn tất: Kiểm tra {prgBar.Value} KH Đủ ĐK (Loại: {countThayMoi} thay mới, {countKhongTang} 0 m³).";

                if ((countThayMoi + countKhongTang) > 0)
                {
                    var askExport = MessageBox.Show(
                        $"Phát hiện {(countThayMoi + countKhongTang):N0} khách hàng (gồm {countThayMoi} KH thay mới và {countKhongTang} KH 0 m³).\n\n" +
                        "Bạn có muốn XUẤT NGAY FILE EXCEL danh sách này để lưu trữ và gửi sang máy khác (không cần quét lại) không?",
                        "Xuất file kết quả quét",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (askExport == DialogResult.Yes)
                    {
                        btnExportKhongTang_Click(btnExportKhongTang, EventArgs.Empty);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Đã dừng quét.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi trong quá trình quét dữ liệu:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi khi quét: " + ex.Message;
            }
            finally
            {
                _scanCts?.Dispose();
                _scanCts = null;
                btnKiemTra6Thang.Text = "📊 Quét Tiêu Thụ (Đủ ĐK)";
                btnKiemTra6Thang.BackColor = Color.FromArgb(0, 121, 107);
                prgBar.Visible = false;
                lblProgressText.Visible = false;
                this.Text = originalTitle;
            }
        }

        #endregion
    }

    public class ViewRowItem
    {
        public int STT { get; set; }
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string PhuongXa { get; set; } = string.Empty;
        public string ToKhuXom { get; set; } = string.Empty;
        public string MaDH { get; set; } = string.Empty;
        public string NgayLap { get; set; } = string.Empty;
        public string ThoiGianDung { get; set; } = string.Empty;
        public string DKDH { get; set; } = string.Empty;
        public string ChiSo { get; set; } = string.Empty;
        public string TenTrangThai { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
        public TrangThaiKiemTra KetQua { get; set; }
    }
}
