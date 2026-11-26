using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace KiemTraDongHoNuoc.Models
{
    public enum LoaiSuKienKhachHang
    {
        HuyBo,
        KhoiPhuc
    }

    /// <summary>
    /// Bản ghi lịch sử sự kiện (Hủy hợp đồng hoặc Khôi phục lại nước)
    /// </summary>
    public class CustomerHistoryEvent
    {
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public LoaiSuKienKhachHang Loai { get; set; }
        public string KyText { get; set; } = string.Empty;
        public DateTime? NgayKy { get; set; }
        public string LyDo { get; set; } = string.Empty;

        /// <summary>
        /// Phân tích chuỗi ngày hoặc kỳ (ví dụ "10/2026", "01/09/2026", "2026-09-01") thành mốc DateTime để so sánh trước sau
        /// </summary>
        public static DateTime? ParseKyOrDate(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();

            // 1. Dạng ngày đầy đủ: dd/MM/yyyy hoặc dd/MM/yyyy HH:mm:ss
            if (DateTime.TryParseExact(text, 
                new[] { "dd/MM/yyyy", "d/M/yyyy", "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy hh:mm:ss tt", "yyyy-MM-dd" }, 
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dtFull))
            {
                return dtFull;
            }

            // 2. Dạng Tháng/Năm: MM/yyyy hoặc M/yyyy
            var m = Regex.Match(text, @"(\d{1,2})/(\d{4})");
            if (m.Success && int.TryParse(m.Groups[1].Value, out int month) && int.TryParse(m.Groups[2].Value, out int year))
            {
                if (month >= 1 && month <= 12 && year >= 1990 && year <= 2100)
                {
                    return new DateTime(year, month, 1);
                }
            }

            // 3. Fallback Parse
            if (DateTime.TryParse(text, out DateTime dtFallback))
            {
                return dtFallback;
            }

            return null;
        }
    }
}
