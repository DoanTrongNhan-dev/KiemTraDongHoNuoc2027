using System;

namespace KiemTraDongHoNuoc.Models
{
    /// <summary>
    /// Bản ghi khách hàng không tăng chỉ số hoặc đã thay mới đồng hồ (từ file nạp hoặc kết quả quét)
    /// </summary>
    public class ScannedCustomerRecord
    {
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string MaDH { get; set; } = string.Empty;
        public TrangThaiKiemTra TrangThai { get; set; } = TrangThaiKiemTra.KhongTangChiSo6Thang;
        public string ChiTiet { get; set; } = string.Empty;
        public DateTime? NgayQuet { get; set; }
    }
}
