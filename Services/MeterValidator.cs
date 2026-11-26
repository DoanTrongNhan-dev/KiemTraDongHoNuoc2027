using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using KiemTraDongHoNuoc.Models;

namespace KiemTraDongHoNuoc.Services
{
    public class MeterValidator
    {
        /// <summary>
        /// Bóc tách Phường(Xã) và Tổ/Khu/Xóm từ chuỗi địa chỉ
        /// Tương thích với các định dạng địa chỉ tại Cao Bằng và trên web EOS-CRM
        /// </summary>
        public static (string PhuongXa, string ToKhuXom) ParseDiaChi(string diaChi)
        {
            if (string.IsNullOrWhiteSpace(diaChi)) return ("", "");

            string phuong = "";
            string to = "";

            var parts = diaChi.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // 1. Tìm Phường / Xã / Thị trấn từ các phần tách bởi dấu phẩy
            foreach (var p in parts)
            {
                string clean = p.Trim();
                if (clean.StartsWith("Phường ", StringComparison.OrdinalIgnoreCase) || 
                    clean.StartsWith("Xã ", StringComparison.OrdinalIgnoreCase) || 
                    clean.StartsWith("Thị trấn ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("TT ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("TT. ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("P. ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("P.", StringComparison.OrdinalIgnoreCase))
                {
                    phuong = clean;
                    break;
                }
            }

            // Fallback Regex tìm Phường/Xã nếu không có dấu phẩy ngăn cách chuẩn
            if (string.IsNullOrEmpty(phuong))
            {
                var matchP = Regex.Match(diaChi, @"(Phường\s+[\p{L}\d\s]+|Xã\s+[\p{L}\d\s]+|Thị trấn\s+[\p{L}\d\s]+)", RegexOptions.IgnoreCase);
                if (matchP.Success)
                {
                    phuong = matchP.Value.Trim();
                }
            }

            // 2. Tìm Tổ / Khu / Xóm / Thôn / Bản / Phố / Lô
            foreach (var p in parts)
            {
                string clean = p.Trim();
                if (clean.Equals(phuong, StringComparison.OrdinalIgnoreCase)) continue;
                if (clean.StartsWith("Tỉnh ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("TP ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("TP. ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Thành phố ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Huyện ", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (clean.StartsWith("Tổ ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Tổ dân phố ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Xóm ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Khu ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Thôn ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Bản ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Phố ", StringComparison.OrdinalIgnoreCase) ||
                    clean.StartsWith("Lô ", StringComparison.OrdinalIgnoreCase))
                {
                    to = clean;
                    break;
                }
            }

            // Nếu chưa tìm thấy nhưng có phần đứng ngay trước Phường/Xã
            if (string.IsNullOrEmpty(to) && !string.IsNullOrEmpty(phuong))
            {
                int idxPhuong = Array.IndexOf(parts, phuong);
                if (idxPhuong > 0)
                {
                    string candidate = parts[idxPhuong - 1].Trim();
                    if (!candidate.StartsWith("Tỉnh", StringComparison.OrdinalIgnoreCase) &&
                        !candidate.StartsWith("TP", StringComparison.OrdinalIgnoreCase) &&
                        !candidate.StartsWith("Huyện", StringComparison.OrdinalIgnoreCase))
                    {
                        to = candidate;
                    }
                }
            }

            // Fallback Regex tìm Tổ/Xóm/Khu
            if (string.IsNullOrEmpty(to))
            {
                var matchT = Regex.Match(diaChi, @"(Tổ dân phố\s+[\p{L}\d\s]+|Tổ\s+\d+|Xóm\s+[\p{L}\d\s]+|Khu\s+[\p{L}\d\s]+|Lô\s+[\p{L}\d\s]+)", RegexOptions.IgnoreCase);
                if (matchT.Success)
                {
                    to = matchT.Value.Trim();
                }
            }

            // Chuẩn hóa tên Phường/Xã (viết hoa chữ cái đầu mỗi từ)
            if (!string.IsNullOrEmpty(phuong))
            {
                phuong = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(phuong.ToLower());
            }

            // Chuẩn hóa tên Tổ/Khu/Xóm
            if (!string.IsNullOrEmpty(to))
            {
                to = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(to.ToLower());
            }

            return (phuong, to);
        }
        public static (List<VerificationResult> Results, ThongKeKetQua Stats) KiemTraDanhSach(
            List<CustomerMeter> meters, 
            DateTime ngayKiemTra,
            HashSet<string>? danhSachMaKHHuy = null,
            Dictionary<string, ActiveCustomerInfo>? danhSachKHHieuLuc = null,
            IEnumerable<CustomerHistoryEvent>? suKienHuy = null,
            IEnumerable<CustomerHistoryEvent>? suKienKhoiPhuc = null,
            Dictionary<string, ScannedCustomerRecord>? danhSachKhongTangNapVao = null)
        {
            var results = new List<VerificationResult>();
            // Mốc 5 năm trước tính chính xác theo ngày
            DateTime moc5Nam = ngayKiemTra.AddYears(-5);

            // Gom nhóm sự kiện Hủy mới nhất theo từng Mã KH
            var dictHuy = new Dictionary<string, CustomerHistoryEvent>(StringComparer.OrdinalIgnoreCase);
            if (suKienHuy != null)
            {
                foreach (var ev in suKienHuy.Where(e => !string.IsNullOrWhiteSpace(e.MaKH)))
                {
                    string code = ev.MaKH.Trim();
                    if (!dictHuy.TryGetValue(code, out var cur) || (ev.NgayKy ?? DateTime.MinValue) > (cur.NgayKy ?? DateTime.MinValue))
                    {
                        dictHuy[code] = ev;
                    }
                }
            }

            // Gom nhóm sự kiện Khôi phục mới nhất theo từng Mã KH
            var dictKP = new Dictionary<string, CustomerHistoryEvent>(StringComparer.OrdinalIgnoreCase);
            if (suKienKhoiPhuc != null)
            {
                foreach (var ev in suKienKhoiPhuc.Where(e => !string.IsNullOrWhiteSpace(e.MaKH)))
                {
                    string code = ev.MaKH.Trim();
                    if (!dictKP.TryGetValue(code, out var cur) || (ev.NgayKy ?? DateTime.MinValue) > (cur.NgayKy ?? DateTime.MinValue))
                    {
                        dictKP[code] = ev;
                    }
                }
            }

            foreach (var m in meters)
            {
                var item = new VerificationResult { Meter = m };
                string maKH = m.MaKH?.Trim() ?? "";

                // Tự động phân tích Phường/Xã và Tổ/Khu/Xóm từ địa chỉ
                var (phuongParsed, toParsed) = ParseDiaChi(m.DiaChi);
                m.PhuongXa = phuongParsed;
                m.ToKhuXom = toParsed;

                // ═════════════════════════════════════════════════════════════════════════
                // BƯỚC 1 (ƯU TIÊN TUYỆT ĐỐI): LOẠI BỎ KHÁCH HÀNG CÓ TRẠNG THÁI "CẮT" TRÊN FILE WEB
                // Bất kỳ khách hàng nào trên file ĐH xuất từ web có TT là Cắt thì lập tức loại bỏ,
                // TUYỆT ĐỐI KHÔNG cho vào danh sách đủ điều kiện thay thế 5 năm!
                // ═════════════════════════════════════════════════════════════════════════
                string ttNorm = (m.TrangThai ?? "").Trim().Normalize(NormalizationForm.FormC);
                bool daCat = !string.IsNullOrWhiteSpace(ttNorm) && 
                             (ttNorm.IndexOf("Cắt", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              ttNorm.IndexOf("cắt", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              ttNorm.IndexOf("Cat", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              ttNorm.IndexOf("cat", StringComparison.OrdinalIgnoreCase) >= 0);

                if (daCat)
                {
                    item.KetQua = TrangThaiKiemTra.KhachHangDaCat;
                    item.GhiChu = "Bị loại: Khách hàng ở trạng thái Cắt nước (File ĐH trên 5 năm)";
                    results.Add(item);
                    continue; // Dừng ngay, không xét bất kỳ điều kiện nào khác
                }

                // So sánh thứ tự thời gian giữa Hủy và Khôi phục:
                // Xác định xem khách hàng được khôi phục trước hay hủy trước
                dictHuy.TryGetValue(maKH, out var evHuy);
                dictKP.TryGetValue(maKH, out var evKP);

                bool daHuy = false;
                bool daKhoiPhuc = false;
                string chiTietSuKien = "";

                if (evHuy != null && evKP != null)
                {
                    DateTime dtHuy = evHuy.NgayKy ?? DateTime.MinValue;
                    DateTime dtKP = evKP.NgayKy ?? DateTime.MinValue;

                    if (dtKP >= dtHuy)
                    {
                        // Khôi phục SAU HOẶC CÙNG KỲ với Hủy (Hủy trước -> Khôi phục sau trong cùng kỳ/kỳ sau) -> KH ĐÃ MỞ LẠI NƯỚC
                        daKhoiPhuc = true;
                        daHuy = false;
                        chiTietSuKien = dtKP > dtHuy
                            ? $"Đã khôi phục kỳ {evKP.KyText} (sau khi hủy kỳ {evHuy.KyText})"
                            : $"Đã khôi phục trong kỳ {evKP.KyText} (sau khi hủy cùng kỳ)";
                    }
                    else
                    {
                        // Hủy SAU khi Khôi phục (Hủy ở kỳ sau so với kỳ đã khôi phục) -> KH ĐÃ HỦY
                        daHuy = true;
                        daKhoiPhuc = false;
                        chiTietSuKien = $"Đã hủy hợp đồng kỳ {evHuy.KyText} (sau khi khôi phục kỳ {evKP.KyText})";
                    }
                }
                else if (evHuy != null)
                {
                    daHuy = true;
                    chiTietSuKien = string.IsNullOrEmpty(evHuy.KyText) ? "Đã hủy hợp đồng" : $"Đã hủy hợp đồng kỳ {evHuy.KyText}";
                }
                else if (evKP != null)
                {
                    daKhoiPhuc = true;
                    chiTietSuKien = string.IsNullOrEmpty(evKP.KyText) ? "Đã khôi phục nước" : $"Đã khôi phục lại nước kỳ {evKP.KyText}";
                }
                else if (danhSachMaKHHuy != null && danhSachMaKHHuy.Contains(maKH))
                {
                    daHuy = true;
                    chiTietSuKien = "Đã hủy hợp đồng theo danh sách hủy";
                }

                // 2. Chuẩn hóa thông tin từ File Danh Sách Khách Hàng Còn Hiệu Lực (File Gốc)
                if (danhSachKHHieuLuc != null && danhSachKHHieuLuc.Count > 0 && !string.IsNullOrWhiteSpace(maKH))
                {
                    if (danhSachKHHieuLuc.TryGetValue(maKH, out var activeInfo))
                    {
                        // Chuẩn hóa tên KH, địa chỉ đầy đủ, SĐT, mã ĐH từ File Khách Hàng Gốc
                        if (!string.IsNullOrWhiteSpace(activeInfo.TenKH)) m.TenKH = activeInfo.TenKH;
                        if (!string.IsNullOrWhiteSpace(activeInfo.DiaChi)) m.DiaChi = activeInfo.DiaChi;
                        if (!string.IsNullOrWhiteSpace(activeInfo.SDT)) m.SDT = activeInfo.SDT;
                        if (!string.IsNullOrWhiteSpace(activeInfo.MaDH)) m.MaDH = activeInfo.MaDH;

                        // Cập nhật lại Phường/Xã và Tổ theo địa chỉ chuẩn hóa từ File Gốc
                        var (pActive, tActive) = ParseDiaChi(m.DiaChi);
                        if (!string.IsNullOrEmpty(pActive)) m.PhuongXa = pActive;
                        if (!string.IsNullOrEmpty(tActive)) m.ToKhuXom = tActive;

                        // QUY TẮC NGHIỆP VỤ: Ngày lắp đặt BẮT BUỘC lấy từ File Excel xuất từ Web,
                        // TUYỆT ĐỐI KHÔNG lấy trong file KH còn hiệu lực!
                    }
                    else if (!daKhoiPhuc)
                    {
                        // Khách hàng KHÔNG CÓ trong file KH còn hiệu lực (File Gốc) VÀ không có biên bản khôi phục mới nhất -> Đã hủy / thanh lý hợp đồng
                        item.KetQua = TrangThaiKiemTra.KhachHangDaHuy;
                        item.GhiChu = "Bị loại: Không có trong danh sách KH còn hiệu lực (Đã thanh lý/hủy HĐ)";
                        results.Add(item);
                        continue;
                    }
                }

                // 3. Kiểm tra ngày lắp đặt có hợp lệ không (lấy từ file Excel xuất từ Web)
                if (!m.NgayLap.HasValue)
                {
                    item.KetQua = TrangThaiKiemTra.NgayKhongHopLe;
                    item.GhiChu = "Thiếu ngày lắp đặt trên file xuất từ web";
                    results.Add(item);
                    continue;
                }

                DateTime ngayLap = m.NgayLap.Value;
                double tongSoNgay = (ngayKiemTra - ngayLap).TotalDays;
                item.SoThangSuDung = Math.Round(tongSoNgay / 30.4375, 1);

                // Tính thời gian sử dụng: Số năm kèm (X năm Y tháng)
                int years = ngayKiemTra.Year - ngayLap.Year;
                int months = ngayKiemTra.Month - ngayLap.Month;
                if (ngayKiemTra.Day < ngayLap.Day)
                {
                    months--;
                }
                if (months < 0)
                {
                    years--;
                    months += 12;
                }
                item.ThoiGianSuDungText = years > 0 
                    ? $"{years} năm ({years} năm {months} tháng)" 
                    : $"0 năm ({months} tháng)";

                string thoiGianChiTiet = years > 0 
                    ? (months > 0 ? $"{years} năm {months} tháng" : $"{years} năm") 
                    : $"{months} tháng";

                // 4. LOẠI BỎ KHÁCH HÀNG ĐÃ HỦY HỢP ĐỒNG (Nếu Hủy sau Khôi phục hoặc chỉ có Hủy)
                if (daHuy)
                {
                    item.KetQua = TrangThaiKiemTra.KhachHangDaHuy;
                    item.GhiChu = $"Bị loại: {chiTietSuKien} (Đã dùng được {thoiGianChiTiet})";
                    results.Add(item);
                    continue;
                }

                // 4b. KIỂM TRA TỪ FILE KHÔNG TĂNG / ĐÃ QUÉT NẠP VÀO
                if (danhSachKhongTangNapVao != null && !string.IsNullOrWhiteSpace(maKH) && danhSachKhongTangNapVao.TryGetValue(maKH, out var recKhongTang))
                {
                    m.KhongTangChiSo6Thang = (recKhongTang.TrangThai == TrangThaiKiemTra.KhongTangChiSo6Thang);
                    m.DaThayMoiDongHo = (recKhongTang.TrangThai == TrangThaiKiemTra.CanhBaoMoiThay);
                    m.ChiTietTieuThu6Thang = recKhongTang.ChiTiet;

                    if (m.DaThayMoiDongHo == true)
                    {
                        item.KetQua = TrangThaiKiemTra.CanhBaoMoiThay;
                        item.GhiChu = string.IsNullOrEmpty(recKhongTang.ChiTiet)
                            ? "Bị loại: Đã thay đồng hồ mới (Theo file nạp)"
                            : $"Bị loại: {recKhongTang.ChiTiet}";
                        results.Add(item);
                        continue;
                    }
                    else
                    {
                        item.KetQua = TrangThaiKiemTra.KhongTangChiSo6Thang;
                        item.GhiChu = string.IsNullOrEmpty(recKhongTang.ChiTiet)
                            ? "Bị loại: Chỉ số 6 tháng không tăng (0 m³ - Theo file nạp)"
                            : $"Bị loại: {recKhongTang.ChiTiet}";
                        results.Add(item);
                        continue;
                    }
                }

                // 4c. LOẠI BỎ KHÁCH HÀNG 6 THÁNG KHÔNG TĂNG CHỈ SỐ (Sản lượng 0 m³)
                if (m.KhongTangChiSo6Thang == true)
                {
                    item.KetQua = TrangThaiKiemTra.KhongTangChiSo6Thang;
                    item.GhiChu = $"Bị loại: Chỉ số 6 tháng không tăng (sản lượng 0 m³). {m.ChiTietTieuThu6Thang}";
                    results.Add(item);
                    continue;
                }

                // 4d. LOẠI BỎ KHÁCH HÀNG ĐÃ THAY MỚI ĐỒNG HỒ (Chỉ số gần nhất < chỉ số trước đó trong 5 năm)
                if (m.DaThayMoiDongHo == true)
                {
                    item.KetQua = TrangThaiKiemTra.CanhBaoMoiThay;
                    item.GhiChu = $"Bị loại: {m.ChiTietTieuThu6Thang}";
                    results.Add(item);
                    continue;
                }

                // 5. Kiểm tra điều kiện đủ 5 năm tròn (theo ngày)
                if (ngayLap > moc5Nam)
                {
                    int soNgayThieu = (int)Math.Ceiling((ngayLap - moc5Nam).TotalDays);
                    item.SoNgayConThieu = soNgayThieu > 0 ? soNgayThieu : 1;

                    // Nếu đồng hồ lắp từ 2022 trở lại đây (Đồng hồ vừa thay mới lọc nhầm vào danh sách ĐH >= 5 năm)
                    if (ngayLap.Year >= 2022)
                    {
                        item.KetQua = TrangThaiKiemTra.CanhBaoMoiThay;
                        item.GhiChu = $"Bất thường: Vừa thay mới {ngayLap:dd/MM/yyyy}, mới dùng {thoiGianChiTiet}, còn thiếu {item.SoNgayConThieu} ngày";
                    }
                    else
                    {
                        item.KetQua = TrangThaiKiemTra.ChuaDu5Nam;
                        item.GhiChu = $"Chưa đủ 5 năm (Mới dùng được {thoiGianChiTiet}, còn thiếu {item.SoNgayConThieu} ngày)";
                    }
                }
                else
                {
                    item.KetQua = TrangThaiKiemTra.DuDieuKienThayThe;
                    item.GhiChu = $"Đủ điều kiện thay thế (Đã dùng được {thoiGianChiTiet})";
                }

                results.Add(item);
            }

            // Sắp xếp danh sách theo thứ tự ngày lắp từ cao xuống thấp (từ mới nhất đến cũ nhất; ngày không hợp lệ đưa về cuối)
            results = results
                .OrderBy(x => x.Meter.NgayLap.HasValue ? 0 : 1)
                .ThenByDescending(x => x.Meter.NgayLap)
                .ToList();

            // Đánh lại số thứ tự STT theo danh sách đã sắp xếp
            for (int i = 0; i < results.Count; i++)
            {
                results[i].Meter.STT = i + 1;
            }

            var stats = new ThongKeKetQua
            {
                TongSoDongHo = results.Count,
                DuDieuKien = results.Count(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe),
                KhongTangChiSo6Thang = results.Count(x => x.KetQua == TrangThaiKiemTra.KhongTangChiSo6Thang),
                DaHuyHopDong = results.Count(x => x.KetQua == TrangThaiKiemTra.KhachHangDaHuy),
                DaCatNuoc = results.Count(x => x.KetQua == TrangThaiKiemTra.KhachHangDaCat),
                ChuaDu5Nam = results.Count(x => x.KetQua == TrangThaiKiemTra.ChuaDu5Nam),
                BatThuongMoiThay = results.Count(x => x.KetQua == TrangThaiKiemTra.CanhBaoMoiThay),
                NgayKhongHopLe = results.Count(x => x.KetQua == TrangThaiKiemTra.NgayKhongHopLe)
            };

            return (results, stats);
        }
    }
}
