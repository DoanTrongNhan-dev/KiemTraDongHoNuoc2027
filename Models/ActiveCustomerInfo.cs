using System;

namespace KiemTraDongHoNuoc.Models
{
    /// <summary>
    /// Thông tin khách hàng còn hiệu lực từ file khách hàng gốc (DanhSachKhachHang.xlsx)
    /// Dùng để làm thông tin gốc chuẩn hóa họ tên, địa chỉ, số điện thoại, mã đồng hồ.
    /// Lưu ý: Ngày lắp đặt đồng hồ sẽ được lấy từ file Excel xuất từ web chứ không lấy từ file này.
    /// </summary>
    public class ActiveCustomerInfo
    {
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string PhuongXa { get; set; } = string.Empty;
        public string ToKhuXom { get; set; } = string.Empty;
        public string SDT { get; set; } = string.Empty;
        public string MaDH { get; set; } = string.Empty;
        public DateTime? NgayLap { get; set; } // Ngày hợp đồng/ngày trong file gốc (chỉ tham khảo)
        public string SoHopDong { get; set; } = string.Empty;
    }
}
