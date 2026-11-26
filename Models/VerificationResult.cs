using System;

namespace KiemTraDongHoNuoc.Models
{
    public class VerificationResult
    {
        public CustomerMeter Meter { get; set; } = new CustomerMeter();
        public TrangThaiKiemTra KetQua { get; set; } = TrangThaiKiemTra.DuDieuKienThayThe;
        public double SoThangSuDung { get; set; }
        public string ThoiGianSuDungText { get; set; } = string.Empty;
        public int SoNgayConThieu { get; set; }
        public string GhiChu { get; set; } = string.Empty;
        public string TenTrangThai => KetQua switch
        {
            TrangThaiKiemTra.DuDieuKienThayThe => "Đủ điều kiện (>= 5 năm)",
            TrangThaiKiemTra.KhongTangChiSo6Thang => "Không tăng CS 6 tháng (0 m³)",
            TrangThaiKiemTra.KhachHangDaHuy => "ĐÃ HỦY HỢP ĐỒNG",
            TrangThaiKiemTra.KhachHangDaCat => "Đã Cắt nước",
            TrangThaiKiemTra.ChuaDu5Nam => $"Chưa đủ 5 năm (Thiếu {SoNgayConThieu} ngày)",
            TrangThaiKiemTra.CanhBaoMoiThay => "BẤT THƯỜNG: Vừa thay mới",
            _ => "Ngày không hợp lệ"
        };
    }

    public class ThongKeKetQua
    {
        public int TongSoDongHo { get; set; }
        public int DuDieuKien { get; set; }
        public int KhongTangChiSo6Thang { get; set; }
        public int DaHuyHopDong { get; set; }
        public int DaCatNuoc { get; set; }
        public int ChuaDu5Nam { get; set; }
        public int BatThuongMoiThay { get; set; }
        public int NgayKhongHopLe { get; set; }
    }
}
