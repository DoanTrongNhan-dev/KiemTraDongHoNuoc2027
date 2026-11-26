using System;

namespace KiemTraDongHoNuoc.Models
{
    public class CustomerMeter
    {
        public int RowIndex { get; set; }
        public int STT { get; set; }
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string PhuongXa { get; set; } = string.Empty;
        public string ToKhuXom { get; set; } = string.Empty;
        public string SDT { get; set; } = string.Empty;
        public string MaDH { get; set; } = string.Empty; // Số seri đồng hồ
        public DateTime? NgayLap { get; set; }
        public string NgayLapText { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty; // "Cắt" hoặc để trống
        public int? DKDH { get; set; } // Đường kính đồng hồ (vd: 15)
        public int? ChiSo { get; set; }
        public string LoTrinh { get; set; } = string.Empty; // Lộ trình ghi chỉ số
        public bool? KhongTangChiSo6Thang { get; set; }
        public bool? DaThayMoiDongHo { get; set; }
        public string? ChiTietTieuThu6Thang { get; set; }
    }
}
