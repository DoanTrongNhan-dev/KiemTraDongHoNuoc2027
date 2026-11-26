namespace KiemTraDongHoNuoc.Models
{
    public enum TrangThaiKiemTra
    {
        TatCa,
        DuDieuKienThayThe,    // >= 5 năm, đang sử dụng bình thường (không Cắt, không Hủy, có tăng chỉ số)
        KhongTangChiSo6Thang, // Chỉ số 6 tháng không tăng (sản lượng 0 m3) - Bị loại khỏi danh sách thay thế
        KhachHangDaHuy,       // Khách hàng nằm trong file danh sách hủy bỏ hợp đồng
        KhachHangDaCat,       // Khách hàng ghi chú trạng thái "Cắt" trên file web
        ChuaDu5Nam,           // < 5 năm theo ngày/tháng
        CanhBaoMoiThay,       // Đã thay mới đồng hồ (chỉ số giảm về 0)
        NgayKhongHopLe        // Thiếu ngày hoặc lỗi định dạng
    }
}
