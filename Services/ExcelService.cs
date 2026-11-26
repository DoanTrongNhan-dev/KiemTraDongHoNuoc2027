using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using KiemTraDongHoNuoc.Models;

namespace KiemTraDongHoNuoc.Services
{
    public class ExcelService
    {
        /// <summary>
        /// Đọc file Excel danh sách đồng hồ xuất từ phần mềm web EOS-CRM
        /// </summary>
        public static List<CustomerMeter> DocFileExcel(string filePath)
        {
            var list = new List<CustomerMeter>();

            // Dùng FileStream với FileShare.ReadWrite để đọc được file ngay cả khi người dùng đang mở xem trên Excel
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var workbook = new XLWorkbook(stream))
            {
                var worksheet = workbook.Worksheets.First();
                int totalRows = worksheet.LastRowUsed()?.RowNumber() ?? 0;
                string currentLoTrinh = string.Empty;

                int colMaKH = 3;
                int colTenKH = 4;
                int colDiaChi = 5;
                int colSDT = 7;
                int colMaDH = 8;
                int colNgayLap = 11;
                int colTT = 12;
                int colDK = 13;
                int colChiSo = 14;
                int foundHeaderRow = -1;

                // Quét 20 dòng đầu tìm tiêu đề cột chuẩn xác
                for (int r = 1; r <= Math.Min(20, totalRows); r++)
                {
                    var row = worksheet.Row(r);
                    for (int c = 1; c <= 20; c++)
                    {
                        string val = row.Cell(c).GetString().Trim().ToLowerInvariant();
                        if (string.IsNullOrEmpty(val)) continue;

                        if (val == "mã kh" || val == "makh") { colMaKH = c; foundHeaderRow = r; }
                        else if (val == "tên kh" || val.Contains("tên khách")) colTenKH = c;
                        else if (val.Contains("địa chỉ") || val.Contains("dia chi")) colDiaChi = c;
                        else if (val.Contains("sdt") || val.Contains("điện thoại") || val.Contains("sđt")) colSDT = c;
                        else if (val.Contains("mã đh") || val.Contains("số đh")) colMaDH = c;
                        else if (val.Contains("ngày lắp") || val.Contains("ngay lap")) colNgayLap = c;
                        else if (val == "tt" || val.Contains("trạng thái") || val == "trang thai") colTT = c;
                        else if (val.Contains("đk") || val.Contains("đường kính")) colDK = c;
                        else if (val.Contains("chỉ số") || val.Contains("chi so")) colChiSo = c;
                    }
                    if (foundHeaderRow != -1) break;
                }

                int startDataRow = foundHeaderRow > 0 ? foundHeaderRow + 1 : 13;

                for (int r = startDataRow; r <= totalRows; r++)
                {
                    var row = worksheet.Row(r);
                    string col1 = row.Cell(1).GetString().Trim();

                    // Kiểm tra nếu là dòng phân nhóm "Lộ trình ghi :..."
                    if (col1.StartsWith("Lộ trình ghi", StringComparison.OrdinalIgnoreCase) ||
                        row.Cell(1).GetString().Contains("Lộ trình", StringComparison.OrdinalIgnoreCase))
                    {
                        currentLoTrinh = col1;
                        continue;
                    }

                    // Nếu cột 1 là số thứ tự (STT) thì đây là dòng dữ liệu khách hàng
                    if (int.TryParse(col1, out int stt))
                    {
                        var m = new CustomerMeter
                        {
                            RowIndex = r,
                            STT = stt,
                            LoTrinh = currentLoTrinh,
                            MaKH = row.Cell(colMaKH).GetString().Trim(),
                            TenKH = row.Cell(colTenKH).GetString().Trim(),
                            DiaChi = row.Cell(colDiaChi).GetString().Trim(),
                            SDT = row.Cell(colSDT).GetString().Trim(),
                            MaDH = row.Cell(colMaDH).GetString().Trim(),
                            TrangThai = row.Cell(colTT).GetString().Trim()
                        };

                        // Đọc ngày lắp đặt từ file Excel xuất từ Web
                        var dateCell = row.Cell(colNgayLap);
                        if (dateCell.TryGetValue<DateTime>(out DateTime dt))
                        {
                            m.NgayLap = dt;
                            m.NgayLapText = dt.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            string s = dateCell.GetString().Trim();
                            m.NgayLapText = s;
                            if (DateTime.TryParseExact(s, new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                            {
                                m.NgayLap = parsed;
                            }
                            else if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double oaNum) && oaNum > 30000 && oaNum < 60000)
                            {
                                var dtOa = DateTime.FromOADate(oaNum);
                                m.NgayLap = dtOa;
                                m.NgayLapText = dtOa.ToString("dd/MM/yyyy");
                            }
                            else if (DateTime.TryParse(s, out DateTime dtFallback))
                            {
                                m.NgayLap = dtFallback;
                            }
                        }

                        // Đọc Đường kính ĐH
                        string dkStr = row.Cell(colDK).GetString().Trim();
                        if (int.TryParse(dkStr, out int dk))
                        {
                            m.DKDH = dk;
                        }

                        // Đọc Chỉ số
                        string csStr = row.Cell(colChiSo).GetString().Trim();
                        if (int.TryParse(csStr, out int cs))
                        {
                            m.ChiSo = cs;
                        }

                        var (p, t) = MeterValidator.ParseDiaChi(m.DiaChi);
                        m.PhuongXa = p;
                        m.ToKhuXom = t;

                        list.Add(m);
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Đọc danh sách các mã khách hàng đã hủy hợp đồng từ nhiều file Excel hoặc CSV
        /// </summary>
        public static HashSet<string> DocDanhSachMaKHHuy(IEnumerable<string> filePaths)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (filePaths == null) return set;

            var codeRegex = new Regex(@"^[A-Za-z]{2}\d{4,9}$", RegexOptions.Compiled);

            foreach (var filePath in filePaths)
            {
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    continue;

                try
                {
                    string ext = Path.GetExtension(filePath).ToLowerInvariant();
                    if (ext == ".csv")
                    {
                        foreach (var line in File.ReadLines(filePath))
                        {
                            var parts = line.Split(',', ';', '\t');
                            foreach (var p in parts)
                            {
                                string val = p.Trim().Trim('"', '\'');
                                if (codeRegex.IsMatch(val))
                                {
                                    set.Add(val);
                                }
                            }
                        }
                        continue;
                    }

                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var workbook = new XLWorkbook(stream))
                    {
                        foreach (var ws in workbook.Worksheets)
                        {
                            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
                            if (lastRow == 0) continue;
                            int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
                            if (lastCol == 0) continue;

                            int targetCol = -1;
                            int headerRow = -1;

                            // Quét 25 dòng đầu để tìm cột có tiêu đề Mã KH
                            for (int r = 1; r <= Math.Min(25, lastRow); r++)
                            {
                                for (int c = 1; c <= lastCol; c++)
                                {
                                    string header = ws.Row(r).Cell(c).GetString().Trim().ToLowerInvariant();
                                    if (header == "mã kh" || header == "makh" || header == "ma kh" || 
                                        header.Contains("mã kh") || header.Contains("mã khách") || 
                                        header.Contains("makh") || header.Contains("ma_kh") ||
                                        header == "mã số kh" || header == "mã đb" || header.Contains("customer"))
                                    {
                                        targetCol = c;
                                        headerRow = r;
                                        break;
                                    }
                                }
                                if (targetCol != -1) break;
                            }

                            if (targetCol != -1)
                            {
                                for (int r = headerRow + 1; r <= lastRow; r++)
                                {
                                    string code = ws.Row(r).Cell(targetCol).GetString().Trim();
                                    if (!string.IsNullOrEmpty(code) && codeRegex.IsMatch(code))
                                    {
                                        set.Add(code);
                                    }
                                }
                            }
                            else
                            {
                                // Fallback: Quét tất cả các ô trong bảng
                                for (int r = 1; r <= lastRow; r++)
                                {
                                    for (int c = 1; c <= lastCol; c++)
                                    {
                                        string val = ws.Row(r).Cell(c).GetString().Trim();
                                        if (codeRegex.IsMatch(val))
                                        {
                                            set.Add(val);
                                        }
                                        else if (lastCol == 1 && !string.IsNullOrEmpty(val) && !val.Contains(" ") && val.Length >= 4 && val.Length <= 15)
                                        {
                                            set.Add(val);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // Tiếp tục xử lý các file còn lại nếu 1 file lỗi định dạng
                }
            }

            return set;
        }

        /// <summary>
        /// Đọc danh sách sự kiện (Hủy hợp đồng hoặc Khôi phục lại nước) từ nhiều file Excel hoặc CSV
        /// Kèm trích xuất mốc Kỳ / Ngày để so sánh sự kiện nào xảy ra sau
        /// </summary>
        public static List<CustomerHistoryEvent> DocDanhSachSuKienFile(IEnumerable<string> filePaths, LoaiSuKienKhachHang loai)
        {
            var list = new List<CustomerHistoryEvent>();
            if (filePaths == null) return list;

            var codeRegex = new Regex(@"^[A-Za-z]{1,4}\d{4,9}$|^\d{6,10}$", RegexOptions.Compiled);

            foreach (var filePath in filePaths)
            {
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    continue;

                try
                {
                    string ext = Path.GetExtension(filePath).ToLowerInvariant();
                    if (ext == ".csv")
                    {
                        foreach (var line in File.ReadLines(filePath))
                        {
                            var parts = line.Split(',', ';', '\t');
                            foreach (var p in parts)
                            {
                                string val = p.Trim().Trim('"', '\'');
                                if (codeRegex.IsMatch(val))
                                {
                                    list.Add(new CustomerHistoryEvent
                                    {
                                        MaKH = val,
                                        Loai = loai
                                    });
                                }
                            }
                        }
                        continue;
                    }

                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var workbook = new XLWorkbook(stream))
                    {
                        foreach (var ws in workbook.Worksheets)
                        {
                            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
                            if (lastRow == 0) continue;
                            int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
                            if (lastCol == 0) continue;

                            int colMaKH = -1;
                            int colTenKH = -1;
                            int colDiaChi = -1;
                            int colKy = -1;
                            int colLyDo = -1;
                            int headerRow = -1;

                            // Quét 25 dòng đầu để tìm cột tiêu đề
                            for (int r = 1; r <= Math.Min(25, lastRow); r++)
                            {
                                for (int c = 1; c <= lastCol; c++)
                                {
                                    string header = ws.Row(r).Cell(c).GetString().Trim().ToLowerInvariant();
                                    if (header == "mã kh" || header == "makh" || header == "ma kh" || 
                                        header.Contains("mã kh") || header.Contains("mã khách") || 
                                        header.Contains("makh") || header.Contains("ma_kh") ||
                                        header == "mã số kh" || header == "mã đb" || header.Contains("customer"))
                                    {
                                        colMaKH = c;
                                        headerRow = r;
                                    }
                                    else if (header.Contains("tên khách") || header.Contains("tên kh") || header == "ten kh" || header == "họ và tên")
                                    {
                                        colTenKH = c;
                                    }
                                    else if (header.Contains("địa chỉ") || header.Contains("dia chi"))
                                    {
                                        colDiaChi = c;
                                    }
                                    else if (header.Contains("kỳ") || header.Contains("ky") || header.Contains("ngày") || header.Contains("ngay"))
                                    {
                                        colKy = c;
                                    }
                                    else if (header.Contains("lý do") || header.Contains("ly do") || header.Contains("nguyên nhân"))
                                    {
                                        colLyDo = c;
                                    }
                                }

                                if (colMaKH != -1) break;
                            }

                            if (colMaKH != -1)
                            {
                                for (int r = headerRow + 1; r <= lastRow; r++)
                                {
                                    var row = ws.Row(r);
                                    string val = row.Cell(colMaKH).GetString().Trim();
                                    if (string.IsNullOrWhiteSpace(val) || !codeRegex.IsMatch(val))
                                        continue;

                                    if (val.Contains("Tổng") || val.Contains("Cộng") || val.Contains("Số lượng"))
                                        continue;

                                    string kyStr = colKy > 0 ? row.Cell(colKy).GetString().Trim() : "";
                                    DateTime? dtKy = null;

                                    if (colKy > 0)
                                    {
                                        var cellKy = row.Cell(colKy);
                                        if (cellKy.TryGetValue<DateTime>(out DateTime dtCell))
                                        {
                                            dtKy = dtCell;
                                            kyStr = dtCell.ToString("dd/MM/yyyy");
                                        }
                                        else
                                        {
                                            dtKy = CustomerHistoryEvent.ParseKyOrDate(kyStr);
                                        }
                                    }

                                    list.Add(new CustomerHistoryEvent
                                    {
                                        MaKH = val,
                                        TenKH = colTenKH > 0 ? row.Cell(colTenKH).GetString().Trim() : "",
                                        DiaChi = colDiaChi > 0 ? row.Cell(colDiaChi).GetString().Trim() : "",
                                        Loai = loai,
                                        KyText = kyStr,
                                        NgayKy = dtKy,
                                        LyDo = colLyDo > 0 ? row.Cell(colLyDo).GetString().Trim() : ""
                                    });
                                }
                            }
                            else
                            {
                                // Không tìm thấy dòng tiêu đề -> Quét cột 1
                                for (int r = 1; r <= lastRow; r++)
                                {
                                    string val = ws.Row(r).Cell(1).GetString().Trim();
                                    if (codeRegex.IsMatch(val))
                                    {
                                        list.Add(new CustomerHistoryEvent
                                        {
                                            MaKH = val,
                                            Loai = loai
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // Tiếp tục các file khác nếu 1 file lỗi
                }
            }

            return list;
        }

        /// <summary>
        /// Đọc file Excel danh sách khách hàng còn hiệu lực (DanhSachKhachHang.xlsx)
        /// Trả về từ điển Mã KH -> ActiveCustomerInfo để đối chiếu thông tin chuẩn
        /// </summary>
        public static Dictionary<string, ActiveCustomerInfo> DocDanhSachKhachHangHieuLuc(string filePath)
        {
            var dict = new Dictionary<string, ActiveCustomerInfo>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return dict;

            var codeRegex = new Regex(@"^[A-Za-z]{2}\d{4,9}$", RegexOptions.Compiled);

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var workbook = new XLWorkbook(stream))
            {
                var ws = workbook.Worksheets.FirstOrDefault();
                if (ws == null) return dict;

                int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
                int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
                if (lastRow == 0 || lastCol == 0) return dict;

                int colMaKH = -1;
                int colTenKH = -1;
                int colDiaChi = -1;
                int colSDT = -1;
                int colMaDH = -1;
                int colNgayLap = -1;
                int colSoHD = -1;
                int headerRow = -1;

                // Quét 20 dòng đầu để tìm cột tiêu đề phù hợp
                for (int r = 1; r <= Math.Min(20, lastRow); r++)
                {
                    for (int c = 1; c <= lastCol; c++)
                    {
                        string val = ws.Row(r).Cell(c).GetString().Trim().ToLowerInvariant();
                        if (string.IsNullOrEmpty(val)) continue;

                        if (colMaKH == -1 && (val == "mã kh" || val == "makh" || val == "ma kh" || 
                                              val == "mã khách hàng" || val.Contains("mã kh") || val.Contains("mã khách")))
                        {
                            colMaKH = c;
                            headerRow = r;
                        }
                        else if (colTenKH == -1 && (val.Contains("tên khách") || val.Contains("tên kh") || val == "ten kh" || val == "họ và tên"))
                        {
                            colTenKH = c;
                        }
                        else if (colDiaChi == -1 && (val.Contains("địa chỉ") || val.Contains("dia chi")))
                        {
                            colDiaChi = c;
                        }
                        else if (colSDT == -1 && (val.Contains("điện thoại") || val.Contains("sđt") || val.Contains("sdt") || val.Contains("phone")))
                        {
                            colSDT = c;
                        }
                        else if (colMaDH == -1 && (val.Contains("mã đh") || val.Contains("ma dh") || val.Contains("số đh") || val.Contains("seri") || val.Contains("số đồng hồ")))
                        {
                            colMaDH = c;
                        }
                        else if (colNgayLap == -1 && (val.Contains("ngày lắp") || val.Contains("ngay lap")))
                        {
                            colNgayLap = c;
                        }
                        else if (colSoHD == -1 && (val.Contains("hợp đồng") || val.Contains("hop dong") || val.Contains("số hđ")))
                        {
                            colSoHD = c;
                        }
                    }

                    if (colMaKH != -1) break;
                }

                // Fallback nếu không quét được tiêu đề (theo chuẩn file xuất Cao Bằng)
                if (colMaKH == -1)
                {
                    colMaKH = 2;
                    colTenKH = 3;
                    colDiaChi = 4;
                    colSDT = 6;
                    colMaDH = 8;
                    colNgayLap = 9;
                    colSoHD = 10;
                    headerRow = 5;
                }

                int startRow = headerRow > 0 ? headerRow + 1 : 1;
                for (int r = startRow; r <= lastRow; r++)
                {
                    var row = ws.Row(r);
                    string rawCode = row.Cell(colMaKH).GetString().Trim();
                    if (string.IsNullOrEmpty(rawCode)) continue;

                    if (codeRegex.IsMatch(rawCode))
                    {
                        var info = new ActiveCustomerInfo
                        {
                            MaKH = rawCode,
                            TenKH = colTenKH > 0 ? row.Cell(colTenKH).GetString().Trim() : string.Empty,
                            DiaChi = colDiaChi > 0 ? row.Cell(colDiaChi).GetString().Trim() : string.Empty,
                            SDT = colSDT > 0 ? row.Cell(colSDT).GetString().Trim() : string.Empty,
                            MaDH = colMaDH > 0 ? row.Cell(colMaDH).GetString().Trim() : string.Empty,
                            SoHopDong = colSoHD > 0 ? row.Cell(colSoHD).GetString().Trim() : string.Empty
                        };

                        var (pInfo, tInfo) = MeterValidator.ParseDiaChi(info.DiaChi);
                        info.PhuongXa = pInfo;
                        info.ToKhuXom = tInfo;

                        if (colNgayLap > 0)
                        {
                            var dateCell = row.Cell(colNgayLap);
                            if (dateCell.TryGetValue<DateTime>(out DateTime dt))
                            {
                                info.NgayLap = dt;
                            }
                            else
                            {
                                string s = dateCell.GetString().Trim();
                                if (DateTime.TryParseExact(s, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime p))
                                {
                                    info.NgayLap = p;
                                }
                                else if (DateTime.TryParse(s, out DateTime dtFallback))
                                {
                                    info.NgayLap = dtFallback;
                                }
                            }
                        }

                        if (!dict.ContainsKey(rawCode))
                        {
                            dict[rawCode] = info;
                        }
                    }
                }
            }

            return dict;
        }

        /// <summary>
        /// Xuất file Excel chuẩn phân loại đa Sheet
        /// </summary>
        public static void XuatFileExcel(
            string outputPath, 
            List<VerificationResult> results, 
            ThongKeKetQua stats, 
            DateTime ngayKiemTra)
        {
            using (var wb = new XLWorkbook())
            {
                // 1. Sheet Báo Cáo Tổng Hợp (Dashboard)
                TaoSheetBaoCao(wb, stats, ngayKiemTra);

                // 2. Sheet Đủ điều kiện (Trên 5 năm) - Tránh ký tự '>' trong tên sheet
                TaoSheetChiTiet(wb, "Đủ Điều Kiện (Trên 5 năm)", 
                    results.Where(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe).ToList(), 
                    XLColor.FromHtml("#2E7D32"));

                // 2b. Sheet Không tăng chỉ số 6 tháng
                TaoSheetChiTiet(wb, "Không Tăng CS 6 Tháng", 
                    results.Where(x => x.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang).ToList(), 
                    XLColor.FromHtml("#546E7A"));

                // 3. Sheet Khách hàng đã Hủy hợp đồng
                TaoSheetChiTiet(wb, "Khách Hàng Đã Hủy HĐ", 
                    results.Where(x => x.KetQua == TrangThaiKiemTra.KhachHangDaHuy).ToList(), 
                    XLColor.FromHtml("#D84315"));

                // 4. Sheet Khách hàng Cắt nước
                TaoSheetChiTiet(wb, "Khách Hàng Đã Cắt", 
                    results.Where(x => x.KetQua == TrangThaiKiemTra.KhachHangDaCat).ToList(), 
                    XLColor.FromHtml("#C62828"));

                // 5. Sheet Chưa đủ 5 năm
                TaoSheetChiTiet(wb, "Chưa Đủ 5 Năm", 
                    results.Where(x => x.KetQua == TrangThaiKiemTra.ChuaDu5Nam).ToList(), 
                    XLColor.FromHtml("#E65100"), true);

                // 6. Sheet Cảnh báo Mới thay 2022-2024
                TaoSheetChiTiet(wb, "Cảnh Báo Mới Thay 2022-2024", 
                    results.Where(x => x.KetQua == TrangThaiKiemTra.CanhBaoMoiThay).ToList(), 
                    XLColor.FromHtml("#6A1B9A"));

                wb.SaveAs(outputPath);
            }
        }

        /// <summary>
        /// Xuất file Excel 1 Sheet duy nhất theo danh sách dữ liệu đã lọc và tìm kiếm hiện tại
        /// </summary>
        public static void XuatFileExcelDonSheet(
            string outputPath, 
            List<VerificationResult> results, 
            string tenBoLoc, 
            DateTime ngayKiemTra)
        {
            using (var wb = new XLWorkbook())
            {
                string sheetName = string.IsNullOrWhiteSpace(tenBoLoc) ? "Danh Sách Lọc" : tenBoLoc;
                // Loại bỏ các ký tự không hợp lệ trong tên Sheet Excel: \ / ? * : [ ]
                foreach (char c in new[] { '\\', '/', '?', '*', ':', '[', ']' })
                {
                    sheetName = sheetName.Replace(c, '_');
                }
                if (sheetName.Length > 31) sheetName = sheetName.Substring(0, 31);

                var ws = wb.Worksheets.Add(sheetName);

                // Tiêu đề báo cáo
                ws.Cell("A1").Value = "CÔNG TY TNHH MỘT THÀNH VIÊN CẤP NƯỚC CAO BẰNG";
                ws.Cell("A1").Style.Font.SetBold();

                ws.Cell("A2").Value = $"DANH SÁCH ĐỒNG HỒ NƯỚC - {tenBoLoc.ToUpperInvariant()}";
                ws.Cell("A2").Style.Font.SetBold().Font.SetFontSize(13).Font.SetFontColor(XLColor.FromHtml("#1565C0"));

                ws.Cell("A3").Value = $"Mốc ngày rà soát: {ngayKiemTra:dd/MM/yyyy} | Tổng số lượng: {results.Count:N0} đồng hồ";
                ws.Cell("A3").Style.Font.SetItalic();

                bool coCotNgayThieu = results.Any(x => x.SoNgayConThieu > 0);

                string[] headers = coCotNgayThieu ? 
                    new[] { "STT", "Lộ Trình Ghi", "Mã KH", "Tên Khách Hàng", "Địa Chỉ", "Phường / Xã", "Tổ / Khu / Xóm", "SĐT", "Mã ĐH", "Ngày Lắp", "Thời Gian Dùng", "Số Ngày Thiếu", "ĐK", "Chỉ Số", "Trạng Thái Kiểm Định", "Ghi Chú Chi Tiết" } :
                    new[] { "STT", "Lộ Trình Ghi", "Mã KH", "Tên Khách Hàng", "Địa Chỉ", "Phường / Xã", "Tổ / Khu / Xóm", "SĐT", "Mã ĐH", "Ngày Lắp", "Thời Gian Dùng", "ĐK", "Chỉ Số", "Trạng Thái Kiểm Định", "Ghi Chú Chi Tiết" };

                int startRow = 5;
                for (int c = 0; c < headers.Length; c++)
                {
                    ws.Cell(startRow, c + 1).Value = headers[c];
                }

                var hRange = ws.Range(startRow, 1, startRow, headers.Length);
                hRange.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#1565C0")).Font.SetFontColor(XLColor.White);
                hRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                int r = startRow + 1;
                for (int i = 0; i < results.Count; i++)
                {
                    var item = results[i];
                    var m = item.Meter;
                    int col = 1;
                    ws.Cell(r, col++).Value = i + 1;
                    ws.Cell(r, col++).Value = m.LoTrinh;
                    ws.Cell(r, col++).Value = m.MaKH;
                    ws.Cell(r, col++).Value = m.TenKH;
                    ws.Cell(r, col++).Value = m.DiaChi;
                    ws.Cell(r, col++).Value = m.PhuongXa;
                    ws.Cell(r, col++).Value = m.ToKhuXom;
                    ws.Cell(r, col++).Value = m.SDT;
                    ws.Cell(r, col++).Value = m.MaDH;
                    ws.Cell(r, col++).Value = m.NgayLap.HasValue ? m.NgayLap.Value.ToString("dd/MM/yyyy") : m.NgayLapText;
                    ws.Cell(r, col++).Value = item.ThoiGianSuDungText;

                    if (coCotNgayThieu)
                    {
                        ws.Cell(r, col++).Value = item.SoNgayConThieu > 0 ? item.SoNgayConThieu.ToString() : "";
                    }

                    ws.Cell(r, col++).Value = m.DKDH.HasValue ? m.DKDH.Value.ToString() : "";
                    ws.Cell(r, col++).Value = m.ChiSo.HasValue ? m.ChiSo.Value.ToString() : "";
                    ws.Cell(r, col++).Value = item.TenTrangThai;
                    ws.Cell(r, col++).Value = item.GhiChu;

                    r++;
                }

                if (results.Count > 0)
                {
                    var rangeAll = ws.Range(startRow, 1, r - 1, headers.Length);
                    rangeAll.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    rangeAll.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
                }

                ws.Column(1).Width = 6;   // STT
                ws.Column(2).Width = 30;  // Lộ trình
                ws.Column(3).Width = 13;  // Mã KH
                ws.Column(4).Width = 24;  // Tên KH
                ws.Column(5).Width = 35;  // Địa chỉ
                ws.Column(6).Width = 20;  // Phường / Xã
                ws.Column(7).Width = 22;  // Tổ / Khu / Xóm
                ws.Column(8).Width = 14;  // SĐT
                ws.Column(9).Width = 12;  // Mã ĐH
                ws.Column(10).Width = 13; // Ngày lắp
                ws.Column(11).Width = 24; // Thời Gian Dùng
                if (coCotNgayThieu)
                {
                    ws.Column(12).Width = 14; // Số ngày thiếu
                    ws.Column(13).Width = 6;  // ĐK
                    ws.Column(14).Width = 8;  // Chỉ số
                    ws.Column(15).Width = 22; // Trạng thái
                    ws.Column(16).Width = 55; // Ghi chú
                }
                else
                {
                    ws.Column(12).Width = 6;  // ĐK
                    ws.Column(13).Width = 8;  // Chỉ số
                    ws.Column(14).Width = 22; // Trạng thái
                    ws.Column(15).Width = 55; // Ghi chú
                }

                wb.SaveAs(outputPath);
            }
        }

        private static void TaoSheetBaoCao(XLWorkbook wb, ThongKeKetQua stats, DateTime ngayKiemTra)
        {
            var ws = wb.Worksheets.Add("Báo Cáo Tổng Hợp");
            ws.Cell("B2").Value = "CÔNG TY TNHH MỘT THÀNH VIÊN CẤP NƯỚC CAO BẰNG";
            ws.Cell("B2").Style.Font.Bold = true;

            ws.Cell("B4").Value = "BÁO CÁO RÀ SOÁT DANH SÁCH ĐỒNG HỒ NƯỚC ĐẾN HẠN THAY ĐỊNH KỲ";
            ws.Cell("B4").Style.Font.SetBold().Font.SetFontSize(14).Font.SetFontColor(XLColor.DarkBlue);

            ws.Cell("B5").Value = $"Mốc thời gian rà soát: Ngày {ngayKiemTra:dd/MM/yyyy} (Chu kỳ kiểm định định kỳ: 5 năm = 60 tháng)";
            ws.Cell("B5").Style.Font.Italic = true;

            // Bảng thống kê dữ liệu trực tiếp bằng số (tránh parse chuỗi)
            string[] titles = {
                "Tổng số đồng hồ kiểm tra từ hệ thống",
                "ĐỦ ĐIỀU KIỆN THAY THẾ (>= 5 năm, sạch, không Hủy/Cắt/Tăng CS)",
                "Khách hàng 6 THÁNG KHÔNG TĂNG CHỈ SỐ (Sản lượng 0 m³)",
                "Khách hàng đã HỦY HỢP ĐỒNG (Theo file danh sách hủy)",
                "Khách hàng đã CẮT NƯỚC (Trạng thái Cắt từ file web)",
                "CHƯA ĐỦ 5 NĂM (Thiếu ngày/tháng, hoãn đợt sau)",
                "BẤT THƯỜNG: Vừa thay mới 2022 - 2024 (Lọc sai từ phần mềm)"
            };

            int[] values = {
                stats.TongSoDongHo,
                stats.DuDieuKien,
                stats.KhongTangChiSo6Thang,
                stats.DaHuyHopDong,
                stats.DaCatNuoc,
                stats.ChuaDu5Nam,
                stats.BatThuongMoiThay
            };

            ws.Cell("B7").Value = "STT";
            ws.Cell("C7").Value = "Hạng Mục Phân Loại";
            ws.Cell("D7").Value = "Số Lượng (Đồng hồ)";
            ws.Cell("E7").Value = "Tỷ Lệ (%)";

            var headerRange = ws.Range("B7:E7");
            headerRange.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#1565C0")).Font.SetFontColor(XLColor.White);
            headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            for (int i = 0; i < titles.Length; i++)
            {
                int row = 8 + i;
                ws.Cell(row, 2).Value = i + 1;
                ws.Cell(row, 3).Value = titles[i];
                ws.Cell(row, 4).Value = values[i];
                
                double pct = stats.TongSoDongHo > 0 ? Math.Round((double)values[i] / stats.TongSoDongHo * 100, 1) : 0;
                ws.Cell(row, 5).Value = $"{pct}%";

                if (i == 1) ws.Row(row).Style.Font.Bold = true; // Dòng Đủ điều kiện in đậm
            }

            int endRow = 7 + titles.Length;
            var dataRange = ws.Range($"B7:E{endRow}");
            dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            dataRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

            ws.Column(2).Width = 8;
            ws.Column(3).Width = 58;
            ws.Column(4).Width = 22;
            ws.Column(5).Width = 15;
        }

        private static void TaoSheetChiTiet(XLWorkbook wb, string sheetName, List<VerificationResult> items, XLColor headerColor, bool showDaysRemaining = false)
        {
            var ws = wb.Worksheets.Add(sheetName);

            // Tiêu đề cột
            string[] headers = showDaysRemaining ? 
                new[] { "STT", "Lộ Trình Ghi", "Mã KH", "Tên Khách Hàng", "Địa Chỉ", "Phường / Xã", "Tổ / Khu / Xóm", "SĐT", "Mã ĐH", "Ngày Lắp", "Thời Gian Dùng", "Số Ngày Thiếu", "ĐK", "Chỉ Số", "Trạng Thái Kiểm Định", "Ghi Chú Chi Tiết" } :
                new[] { "STT", "Lộ Trình Ghi", "Mã KH", "Tên Khách Hàng", "Địa Chỉ", "Phường / Xã", "Tổ / Khu / Xóm", "SĐT", "Mã ĐH", "Ngày Lắp", "Thời Gian Dùng", "ĐK", "Chỉ Số", "Trạng Thái Kiểm Định", "Ghi Chú Chi Tiết" };

            for (int c = 0; c < headers.Length; c++)
            {
                ws.Cell(1, c + 1).Value = headers[c];
            }

            var hRange = ws.Range(1, 1, 1, headers.Length);
            hRange.Style.Font.SetBold().Fill.SetBackgroundColor(headerColor).Font.SetFontColor(XLColor.White);
            hRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            int r = 2;
            foreach (var item in items)
            {
                var m = item.Meter;
                int col = 1;
                ws.Cell(r, col++).Value = r - 1;
                ws.Cell(r, col++).Value = m.LoTrinh;
                ws.Cell(r, col++).Value = m.MaKH;
                ws.Cell(r, col++).Value = m.TenKH;
                ws.Cell(r, col++).Value = m.DiaChi;
                ws.Cell(r, col++).Value = m.PhuongXa;
                ws.Cell(r, col++).Value = m.ToKhuXom;
                ws.Cell(r, col++).Value = m.SDT;
                ws.Cell(r, col++).Value = m.MaDH;
                ws.Cell(r, col++).Value = m.NgayLap.HasValue ? m.NgayLap.Value.ToString("dd/MM/yyyy") : m.NgayLapText;
                ws.Cell(r, col++).Value = item.ThoiGianSuDungText;

                if (showDaysRemaining)
                {
                    ws.Cell(r, col++).Value = item.SoNgayConThieu;
                }

                ws.Cell(r, col++).Value = m.DKDH.HasValue ? m.DKDH.Value.ToString() : "";
                ws.Cell(r, col++).Value = m.ChiSo.HasValue ? m.ChiSo.Value.ToString() : "";
                ws.Cell(r, col++).Value = item.TenTrangThai;
                ws.Cell(r, col++).Value = item.GhiChu;

                r++;
            }

            if (items.Count > 0)
            {
                var rangeAll = ws.Range(1, 1, r - 1, headers.Length);
                rangeAll.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                rangeAll.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
            }

            // Đặt kích thước cột Excel: STT nhỏ hơn, Chỉ số nhỏ hơn, Thời gian dùng vừa vặn, Trạng thái & Ghi chú lớn hơn
            ws.Column(1).Width = 6;   // STT nhỏ
            ws.Column(2).Width = 30;  // Lộ trình
            ws.Column(3).Width = 13;  // Mã KH
            ws.Column(4).Width = 24;  // Tên KH
            ws.Column(5).Width = 35;  // Địa chỉ
            ws.Column(6).Width = 20;  // Phường / Xã
            ws.Column(7).Width = 22;  // Tổ / Khu / Xóm
            ws.Column(8).Width = 14;  // SĐT
            ws.Column(9).Width = 12;  // Mã ĐH
            ws.Column(10).Width = 13; // Ngày lắp
            ws.Column(11).Width = 24; // Thời Gian Dùng (vd: 4 năm (4 năm 11 tháng))
            if (showDaysRemaining)
            {
                ws.Column(12).Width = 14; // Số ngày thiếu
                ws.Column(13).Width = 6;  // ĐK
                ws.Column(14).Width = 8;  // Chỉ số nhỏ
                ws.Column(15).Width = 22; // Trạng thái lớn hơn
                ws.Column(16).Width = 55; // Ghi chú lớn hơn
            }
            else
            {
                ws.Column(12).Width = 6;  // ĐK
                ws.Column(13).Width = 8;  // Chỉ số nhỏ
                ws.Column(14).Width = 22; // Trạng thái lớn hơn
                ws.Column(15).Width = 55; // Ghi chú lớn hơn
            }
        }

        /// <summary>
        /// Đọc danh sách khách hàng không tăng chỉ số / đã thay mới từ một hoặc nhiều file Excel/CSV
        /// Hỗ trợ cả file do phần mềm xuất ra và các báo cáo xuất từ CRM (như Báo cáo KH không phát hành HĐ nhiều tháng, Báo cáo theo KL tiêu thụ...)
        /// </summary>
        public static Dictionary<string, ScannedCustomerRecord> DocDanhSachKhachHangKhongTang(IEnumerable<string> filePaths)
        {
            var dict = new Dictionary<string, ScannedCustomerRecord>(StringComparer.OrdinalIgnoreCase);
            if (filePaths == null) return dict;

            var codeRegex = new Regex(@"^[A-Za-z]{2}\d{4,9}$");

            foreach (var path in filePaths)
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) continue;

                try
                {
                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var wb = new XLWorkbook(stream))
                    {
                        foreach (var ws in wb.Worksheets)
                        {
                            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
                            int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
                            if (lastRow < 2) continue;

                            int colMaKH = -1;
                            int colTenKH = -1;
                            int colDiaChi = -1;
                            int colMaDH = -1;
                            int colTrangThai = -1;
                            int colChiTiet = -1;
                            int colCsMoi = -1;
                            int colCsCu = -1;
                            int colSanLuong = -1;
                            int headerRow = 1;

                            // Quét tối đa 20 dòng đầu tìm dòng tiêu đề
                            for (int r = 1; r <= Math.Min(20, lastRow); r++)
                            {
                                for (int c = 1; c <= lastCol; c++)
                                {
                                    string val = ws.Row(r).Cell(c).GetString().Trim().ToLowerInvariant();
                                    if (string.IsNullOrEmpty(val)) continue;

                                    if (val == "mã kh" || val == "makh" || val == "mã khách hàng" || val == "idkh" || val == "mã số kh" || val == "mã đb")
                                    {
                                        colMaKH = c;
                                        headerRow = r;
                                    }
                                    else if (val.Contains("tên kh") || val.Contains("tên khách")) colTenKH = c;
                                    else if (val.Contains("địa chỉ") || val.Contains("dia chi")) colDiaChi = c;
                                    else if (val.Contains("mã đh") || val.Contains("số đh")) colMaDH = c;
                                    else if (val.Contains("phân loại") || val.Contains("trạng thái") || val == "tt") colTrangThai = c;
                                    else if (val.Contains("chi tiết") || val.Contains("ghi chú")) colChiTiet = c;
                                    else if (val.Contains("chỉ số mới") || val.Contains("cs mới") || val == "cs_moi" || val.Contains("chỉ số gần nhất") || val.Contains("cs hiện tại")) colCsMoi = c;
                                    else if (val.Contains("chỉ số cũ") || val.Contains("cs cũ") || val == "cs_cu" || val.Contains("chỉ số trước") || val.Contains("cs trước")) colCsCu = c;
                                    else if (val.Contains("sản lượng") || val.Contains("tiêu thụ") || val == "sl") colSanLuong = c;
                                }
                                if (colMaKH != -1) break;
                            }

                            if (colMaKH != -1)
                            {
                                for (int r = headerRow + 1; r <= lastRow; r++)
                                {
                                    string ma = ws.Row(r).Cell(colMaKH).GetString().Trim();
                                    if (string.IsNullOrEmpty(ma)) continue;

                                    string ttText = colTrangThai > 0 ? ws.Row(r).Cell(colTrangThai).GetString().Trim() : "";
                                    string chiTiet = colChiTiet > 0 ? ws.Row(r).Cell(colChiTiet).GetString().Trim() : "";

                                    bool daThay = ttText.Contains("thay mới", StringComparison.OrdinalIgnoreCase) ||
                                                 ttText.Contains("thay đh", StringComparison.OrdinalIgnoreCase) ||
                                                 ttText.Contains("bất thường", StringComparison.OrdinalIgnoreCase) ||
                                                 ttText.Contains("nhỏ hơn", StringComparison.OrdinalIgnoreCase) ||
                                                 ttText.Contains("chỉ số giảm", StringComparison.OrdinalIgnoreCase) ||
                                                 chiTiet.Contains("thay đồng hồ mới", StringComparison.OrdinalIgnoreCase) ||
                                                 chiTiet.Contains("nhỏ hơn chỉ số trước", StringComparison.OrdinalIgnoreCase) ||
                                                 chiTiet.Contains("nhỏ hơn chỉ số cũ", StringComparison.OrdinalIgnoreCase) ||
                                                 chiTiet.Contains("chỉ số mới nhỏ hơn", StringComparison.OrdinalIgnoreCase) ||
                                                 chiTiet.Contains("chỉ số giảm", StringComparison.OrdinalIgnoreCase) ||
                                                 chiTiet.Contains("thay mới", StringComparison.OrdinalIgnoreCase);

                                    // Nếu có cột Chỉ số mới và Chỉ số cũ -> Tự tính nếu chỉ số mới < chỉ số cũ
                                    if (!daThay && colCsMoi > 0 && colCsCu > 0)
                                    {
                                        string valMoiStr = ws.Row(r).Cell(colCsMoi).GetString().Trim();
                                        string valCuStr = ws.Row(r).Cell(colCsCu).GetString().Trim();
                                        if (double.TryParse(valMoiStr, out double valMoi) && double.TryParse(valCuStr, out double valCu))
                                        {
                                            if (valMoi < valCu)
                                            {
                                                daThay = true;
                                                chiTiet = $"Chỉ số mới ({valMoi}) nhỏ hơn chỉ số cũ ({valCu}) -> Đã thay đồng hồ mới";
                                            }
                                        }
                                    }

                                    dict[ma] = new ScannedCustomerRecord
                                    {
                                        MaKH = ma,
                                        TenKH = colTenKH > 0 ? ws.Row(r).Cell(colTenKH).GetString().Trim() : "",
                                        DiaChi = colDiaChi > 0 ? ws.Row(r).Cell(colDiaChi).GetString().Trim() : "",
                                        MaDH = colMaDH > 0 ? ws.Row(r).Cell(colMaDH).GetString().Trim() : "",
                                        TrangThai = daThay ? TrangThaiKiemTra.CanhBaoMoiThay : TrangThaiKiemTra.KhongTangChiSo6Thang,
                                        ChiTiet = string.IsNullOrEmpty(chiTiet) 
                                            ? (daThay ? "Đã thay mới đồng hồ (chỉ số giảm - theo file nạp)" : "Chỉ số 6 tháng không tăng (theo file nạp)") 
                                            : chiTiet
                                    };
                                }
                            }
                            else
                            {
                                // Fallback: Quét các ô tìm mã khách hàng theo regex
                                for (int r = 1; r <= lastRow; r++)
                                {
                                    for (int c = 1; c <= lastCol; c++)
                                    {
                                        string cellVal = ws.Row(r).Cell(c).GetString().Trim();
                                        if (codeRegex.IsMatch(cellVal) && !dict.ContainsKey(cellVal))
                                        {
                                            dict[cellVal] = new ScannedCustomerRecord
                                            {
                                                MaKH = cellVal,
                                                TrangThai = TrangThaiKiemTra.KhongTangChiSo6Thang,
                                                ChiTiet = "Theo danh sách file nạp"
                                            };
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // Bỏ qua lỗi và xử lý các file khác
                }
            }

            return dict;
        }

        /// <summary>
        /// Xuất danh sách khách hàng không tăng chỉ số 6 tháng và bất thường đã thay mới ra file Excel riêng để chia sẻ hoặc lưu trữ
        /// </summary>
        public static void XuatFileKhachHangKhongTang(
            string outputPath, 
            IEnumerable<VerificationResult> items, 
            DateTime ngayKiemTra)
        {
            var list = items.ToList();
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("DS_KhongTang_ThayMoi");

                // Tiêu đề báo cáo
                ws.Cell("A1").Value = "CÔNG TY TNHH MỘT THÀNH VIÊN CẤP NƯỚC CAO BẰNG";
                ws.Cell("A1").Style.Font.SetBold().Font.SetFontSize(10);

                ws.Cell("A2").Value = "DANH SÁCH KHÁCH HÀNG 6 THÁNG KHÔNG TĂNG CHỈ SỐ & BẤT THƯỜNG ĐÃ THAY MỚI";
                ws.Cell("A2").Style.Font.SetBold().Font.SetFontSize(13).Font.SetFontColor(XLColor.FromHtml("#00695C"));

                ws.Cell("A3").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Mốc ngày rà soát: {ngayKiemTra:dd/MM/yyyy} | Tổng số lượng: {list.Count:N0} khách hàng";
                ws.Cell("A3").Style.Font.SetItalic().Font.SetFontSize(9.5).Font.SetFontColor(XLColor.FromHtml("#455A64"));

                // Header hàng 5
                string[] headers = new[]
                {
                    "STT", "Mã KH", "Tên Khách Hàng", "Địa Chỉ", "Phường/Xã", "Tổ/Khu/Xóm", 
                    "Mã ĐH", "Ngày Lắp", "Chỉ Số", "Phân Loại", "Chi Tiết Lịch Sử Tiêu Thụ"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = ws.Cell(5, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.SetBold().Font.SetFontColor(XLColor.White);
                    cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#00796B"));
                    cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                }
                ws.Row(5).Height = 26;

                int row = 6;
                for (int i = 0; i < list.Count; i++)
                {
                    var it = list[i];
                    ws.Cell(row, 1).Value = i + 1;
                    ws.Cell(row, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    ws.Cell(row, 2).SetValue(it.Meter.MaKH);
                    ws.Cell(row, 2).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    ws.Cell(row, 3).SetValue(it.Meter.TenKH);
                    ws.Cell(row, 4).SetValue(it.Meter.DiaChi);
                    ws.Cell(row, 5).SetValue(it.Meter.PhuongXa);
                    ws.Cell(row, 6).SetValue(it.Meter.ToKhuXom);

                    ws.Cell(row, 7).SetValue(it.Meter.MaDH);
                    ws.Cell(row, 7).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    if (it.Meter.NgayLap.HasValue)
                    {
                        ws.Cell(row, 8).SetValue(it.Meter.NgayLap.Value);
                        ws.Cell(row, 8).Style.DateFormat.Format = "dd/MM/yyyy";
                        ws.Cell(row, 8).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    }
                    else
                    {
                        ws.Cell(row, 8).SetValue(it.Meter.NgayLapText);
                    }

                    ws.Cell(row, 9).SetValue(it.Meter.ChiSo?.ToString() ?? "");
                    ws.Cell(row, 9).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

                    string phanLoai = it.KetQua == TrangThaiKiemTra.CanhBaoMoiThay || it.Meter.DaThayMoiDongHo == true
                        ? "Bất thường: Đã thay mới"
                        : "Không tăng CS 6 tháng (0 m³)";
                    ws.Cell(row, 10).SetValue(phanLoai);
                    ws.Cell(row, 10).Style.Font.SetBold();
                    ws.Cell(row, 10).Style.Font.SetFontColor(it.KetQua == TrangThaiKiemTra.CanhBaoMoiThay ? XLColor.FromHtml("#6A1B9A") : XLColor.FromHtml("#37474F"));

                    string chiTiet = !string.IsNullOrEmpty(it.Meter.ChiTietTieuThu6Thang) 
                        ? it.Meter.ChiTietTieuThu6Thang 
                        : it.GhiChu;
                    ws.Cell(row, 11).SetValue(chiTiet);

                    // Border cho từng ô
                    for (int c = 1; c <= 11; c++)
                    {
                        ws.Cell(row, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(row, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#CFD8DC");
                    }

                    if (i % 2 == 1)
                    {
                        ws.Row(row).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F5F7F8"));
                    }

                    row++;
                }

                ws.Columns().AdjustToContents();
                ws.Column(1).Width = 7;
                ws.Column(2).Width = 14;
                ws.Column(3).Width = 26;
                ws.Column(4).Width = 38;
                ws.Column(11).Width = 50;

                wb.SaveAs(outputPath);
            }
        }

        /// <summary>
        /// Lưu danh sách đồng hồ gộp từ nhiều tháng (hoặc quét từ web) ra file Excel chuẩn để nạp vào hệ thống
        /// </summary>
        public static void LuuDanhSachDongHoGop(string outputPath, List<CustomerMeter> meters, string title = "DANH SÁCH ĐỒNG HỒ NƯỚC ĐẾN HẠN KIỂM ĐỊNH NĂM 2027")
        {
            string? dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("DS_KiemDinh_2027");
                ws.ShowGridLines = true;

                // Tiêu đề
                ws.Cell(1, 1).Value = title;
                ws.Range(1, 1, 1, 11).Merge();
                ws.Row(1).Height = 30;
                var titleStyle = ws.Cell(1, 1).Style;
                titleStyle.Font.Bold = true;
                titleStyle.Font.FontSize = 14;
                titleStyle.Font.FontColor = XLColor.FromHtml("#0D47A1");
                titleStyle.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                titleStyle.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                // Thông tin tổng hợp
                ws.Cell(2, 1).Value = $"Tổng số đồng hồ: {meters.Count:N0} | Ngày lập danh sách: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                ws.Range(2, 1, 2, 11).Merge();
                ws.Row(2).Height = 20;
                ws.Cell(2, 1).Style.Font.Italic = true;
                ws.Cell(2, 1).Style.Font.FontSize = 10;
                ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromHtml("#455A64");
                ws.Cell(2, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                // Dòng tiêu đề cột (Row 3)
                int headerRow = 3;
                ws.Row(headerRow).Height = 25;
                string[] headers = {
                    "STT", "Lộ trình", "Mã KH", "Tên KH", "Địa chỉ",
                    "SĐT", "Mã ĐH", "Ngày lắp", "TT", "ĐK", "Chỉ số"
                };

                for (int col = 0; col < headers.Length; col++)
                {
                    var cell = ws.Cell(headerRow, col + 1);
                    cell.Value = headers[col];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1976D2");
                    cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                }

                // Ghi dữ liệu từ Row 4
                int row = 4;
                for (int i = 0; i < meters.Count; i++)
                {
                    var m = meters[i];
                    ws.Row(row).Height = 20;

                    ws.Cell(row, 1).Value = i + 1;
                    ws.Cell(row, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    ws.Cell(row, 2).Value = m.LoTrinh ?? "";
                    ws.Cell(row, 3).Value = m.MaKH ?? "";
                    ws.Cell(row, 3).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Cell(row, 3).Style.Font.Bold = true;

                    ws.Cell(row, 4).Value = m.TenKH ?? "";
                    ws.Cell(row, 5).Value = m.DiaChi ?? "";
                    ws.Cell(row, 6).Value = m.SDT ?? "";
                    ws.Cell(row, 7).Value = m.MaDH ?? "";

                    if (m.NgayLap.HasValue)
                    {
                        ws.Cell(row, 8).Value = m.NgayLap.Value.ToString("dd/MM/yyyy");
                        ws.Cell(row, 8).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    }
                    else
                    {
                        ws.Cell(row, 8).Value = m.NgayLapText ?? "";
                    }

                    ws.Cell(row, 9).Value = m.TrangThai ?? "";
                    ws.Cell(row, 9).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    ws.Cell(row, 10).Value = m.DKDH.HasValue ? m.DKDH.Value.ToString() : "";
                    ws.Cell(row, 10).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    ws.Cell(row, 11).Value = m.ChiSo.HasValue ? m.ChiSo.Value.ToString() : "";
                    ws.Cell(row, 11).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

                    for (int c = 1; c <= 11; c++)
                    {
                        ws.Cell(row, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        ws.Cell(row, c).Style.Border.OutsideBorderColor = XLColor.FromHtml("#E0E0E0");
                    }

                    if (i % 2 == 1)
                    {
                        ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F9FF");
                    }

                    row++;
                }

                ws.Columns().AdjustToContents();
                ws.Column(1).Width = 7;
                ws.Column(3).Width = 14;
                ws.Column(4).Width = 26;
                ws.Column(5).Width = 38;

                wb.SaveAs(outputPath);
            }
        }
    }
}
