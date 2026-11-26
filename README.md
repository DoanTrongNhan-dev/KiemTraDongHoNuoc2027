# HỆ THỐNG RÀ SOÁT & KIỂM TRA ĐỒNG HỒ NƯỚC ĐẾN HẠN THAY ĐỊNH KỲ NĂM 2027

> **Đơn vị áp dụng:** Công ty TNHH Một thành viên Cấp nước Cao Bằng  
> **Nền tảng:** C# 13 / .NET 9.0 (Windows Forms App, High DPI)  
> **Repository:** `https://github.com/DoanTrongNhan-dev/KiemTraDongHoNuoc2027.git`  
> **Mục tiêu:** Rà soát, đối soát, làm sạch và lọc sâu danh sách đồng hồ nước đo lường cần thay thế trong năm 2027 (chu kỳ 5 năm = 60 tháng) từ hệ thống phần mềm quản lý khách hàng (EOS-CRM: `https://cb_qlkh.vector.com.vn`).

---

## 1. Bối cảnh & Cải tiến trong phiên bản 2027

Hệ thống được thiết kế chuyên biệt để chuẩn bị kế hoạch kiểm định/thay thế đồng hồ nước cho **Năm 2027**:

1. **Quét tải dữ liệu theo từng tháng từ Web CRM:**
   - Kết nối trực tiếp tới trang: `https://cb_qlkh.vector.com.vn/Forms/DongHo/BaoCao/DanhSachKHDenHanKiemDinhTrongThang.aspx`
   - Cho phép chọn khoảng tháng cần quét (ví dụ: từ cuối tháng **12/2026** đến tháng **12/2027**).
   - Hệ thống tự động gửi yêu cầu, tải báo cáo từng tháng, gộp dữ liệu lại và loại bỏ các bản ghi trùng lặp thành một file Excel tổng hợp duy nhất.
2. **File Khách Hàng Gốc còn hiệu lực (`DanhSachKhachHang.xlsx`):**
   - Đóng vai trò là dữ liệu gốc đối soát chuẩn.
   - Bất kỳ khách hàng nào có trong danh sách kiểm định nhưng **không có trong file KH gốc** sẽ tự động được phân loại là **Đã hủy hợp đồng** (không cần phải nạp file hủy hay khôi phục riêng biệt).
3. **Lọc sạch trạng thái Cắt nước:**
   - Tự động phát hiện và loại bỏ ngay lập tức những khách hàng đang ở trạng thái "Cắt" nước.
4. **Loại trừ khách hàng không tăng chỉ số 6 tháng (0 m³):**
   - Khách hàng không dùng nước suốt nhiều tháng/năm. Việc thay thế gây lãng phí vật tư và nhân công.
5. **Loại trừ khách hàng ĐÃ THAY MỚI ĐỒNG HỒ:**
   - Nhận diện các đồng hồ có chỉ số mới nhỏ hơn chỉ số cũ trong 5 năm gần nhất (đồng hồ đã bị reset về 0).
6. **Lưu trữ & Tái sử dụng Cache quét 6T:**
   - Hỗ trợ xuất và nạp lại file kết quả quét tiêu thụ để không cần phải quét lại từ Web CRM mỗi lần mở phần mềm.

---

## 2. Kiến trúc & Công nghệ

- **Ngôn ngữ & Runtime:** C# 13 / .NET 9.0 (`net9.0-windows`).
- **Giao diện:** Windows Forms (High DPI, Auto-scale, Responsive DataGridView).
- **Thư viện xử lý Excel:** 
  - `ClosedXML 0.102.3`: Đọc/ghi file `.xlsx` tốc độ cao, hỗ trợ đa Sheet, định dạng style bảng biểu chuyên nghiệp, chạy độc lập không cần cài đặt Microsoft Excel. Đọc file qua `FileStream` với `FileShare.ReadWrite`.
  - `ExcelDataReader 3.9.0`: Giải mã và đọc nhanh luồng dữ liệu Excel (.xls/.xlsx) tải trực tiếp từ máy chủ Web CRM qua bộ nhớ RAM (MemoryStream).
- **Thư viện Web Automation & Scraping:** `HtmlAgilityPack 1.13.1` — bóc tách DOM HTML, xử lý `__VIEWSTATE`, form submit, cào báo cáo ReportViewer và popup quá trình sử dụng nước.

---

## 3. Cấu trúc thư mục dự án

```text
KiemTraDongHoNuoc2027/
├── Models/
│   ├── CustomerMeter.cs          # Thực thể thông tin đồng hồ & khách hàng (Mã KH, Ngày lắp, TT, Chỉ số, Lộ trình...)
│   ├── VerificationEnums.cs      # Định nghĩa enum TrangThaiKiemTra (7 trạng thái)
│   ├── VerificationResult.cs     # Kết quả rà soát từng dòng & thống kê KPI (ThongKeKetQua)
│   ├── ActiveCustomerInfo.cs     # Thông tin khách hàng hiệu lực từ File Gốc (DanhSachKhachHang.xlsx)
│   ├── ScannedCustomerRecord.cs  # Cache bản ghi khách hàng 0 m³ và đã thay mới
│   └── CustomerHistoryEvent.cs   # Lịch sử sự kiện theo kỳ
│
├── Services/
│   ├── MeterValidator.cs         # Trái tim logic rà soát, tính tuổi đồng hồ & phân loại trạng thái
│   ├── ExcelService.cs           # Đọc file Excel CRM, gộp file kiểm định & xuất Excel báo cáo
│   └── WebCrawlerService.cs      # Tự động hóa đăng nhập, quét kiểm định theo tháng & kiểm tra lịch sử tiêu thụ 6T
│
├── Forms/
│   ├── MainForm.cs               # Giao diện chính: KPI tương tác, bảng dữ liệu, lọc phường/khối, quét web, xuất Excel
│   ├── MainForm.Designer.cs      # Thiết kế giao diện chính
│   ├── WebKiemDinhTrongThangForm.cs # Hộp thoại quét tải danh sách kiểm định theo tháng năm 2027 (DanhSachKHDenHanKiemDinhTrongThang.aspx)
│   └── WebActiveCustForm.cs      # Hộp thoại tải danh sách khách hàng hiệu lực từ Web (DanhSachKhachHang.aspx)
│
├── Program.cs                    # Điểm khởi động ứng dụng & chế độ kiểm thử tự động CLI
└── KiemTraDongHoNuoc2027.csproj  # Cấu hình project .NET
```

---

## 4. Bảng phân loại 7 trạng thái kiểm tra

| STT | Trạng thái (`TrangThaiKiemTra`) | Màu hiển thị | Ý nghĩa & Tiêu chuẩn |
|:---:|:---|:---:|:---|
| 1 | **Đủ điều kiện (>= 5 năm)** | Xanh lá | Đã sử dụng ≥ 5 năm tròn, không bị Hủy, không bị Cắt, có tiêu thụ nước bình thường. |
| 2 | **Không tăng CS 6 tháng (0 m³)** | Xám bạc | 6 kỳ gần nhất sản lượng 0 m³, hoặc không có lịch sử tiêu thụ định kỳ. Bị loại. |
| 3 | **Khách hàng đã Hủy hợp đồng** | Cam đất | Khách hàng không có trong File KH gốc còn hiệu lực (đã thanh lý/hủy hợp đồng). |
| 4 | **Khách hàng đã Cắt nước** | Đỏ nhạt | Khách hàng mang trạng thái "Cắt" trên danh sách web. Bị loại ưu tiên. |
| 5 | **Chưa đủ 5 năm** | Vàng | Chưa đủ 5 năm tròn theo ngày, hiển thị rõ số ngày còn thiếu để hoãn kỳ sau. |
| 6 | **Bất thường: Vừa thay mới** | Tím | Chỉ số mới nhỏ hơn chỉ số cũ trong 5 năm gần nhất (đồng hồ đã bị reset về 0). |
| 7 | **Ngày không hợp lệ** | Xám | Thiếu ngày lắp đặt hoặc không đúng định dạng ngày tháng. |

---

## 5. Quy trình vận hành chuẩn

1. **Bước 1 - Tải hoặc chọn danh sách đồng hồ cần thay năm 2027:**
   - Bấm **`🌐 Tải từ web...`** tại mục 1.
   - Chọn chi nhánh, loại ĐH, cỡ đường kính, và khoảng kỳ quét (mặc định: `12/2026` ➔ `12/2027`).
   - Bấm **`⬇ Bắt Đầu Quét Tải Các Tháng`**: hệ thống sẽ quét tự động từng tháng qua `DanhSachKHDenHanKiemDinhTrongThang.aspx` và gộp thành file Excel chuẩn.
2. **Bước 2 - Chọn File Khách Hàng Gốc còn hiệu lực (`DanhSachKhachHang.xlsx`):**
   - Bấm `Chọn file...` hoặc bấm `🌐 Tải từ web...` để tải từ `DanhSachKhachHang.aspx`.
3. **Bước 3 - Nạp file KH không tăng 6T / Đã thay mới (nếu đã có):**
   - Nạp file đã xuất từ các đợt quét trước đó để loại trừ ngay lập tức mà không cần quét lại web.
4. **Bước 4 - Bắt đầu rà soát:**
   - Chọn mốc ngày kiểm tra (mặc định `01/01/2027` hoặc ngày mong muốn) ➔ Bấm **`🔍 Bắt Đầu Rà Soát`**. Hệ thống đối soát sạch sẽ trong 1 giây.
5. **Bước 5 - Quét sâu Tiêu thụ Web CRM (nếu cần):**
   - Bấm **`📊 Quét Tiêu Thụ (Đủ ĐK)`** để cào popup tiêu thụ và loại trừ triệt để khách hàng 0 m³ hoặc chỉ số mới < chỉ số cũ.
6. **Bước 6 - Xuất báo cáo:**
   - Bấm **`💾 Xuất Excel Theo Đang Lọc`** để bàn giao danh sách đồng hồ đủ điều kiện thay thế năm 2027.

---

## 6. Biên dịch & Đóng gói phát hành

```powershell
# Biên dịch chạy thử
dotnet build -c Release

# Đóng gói bản Portable đầy đủ (.exe chạy độc lập không cần cài .NET Runtime)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "./Publish"

# Đóng gói bản Mini (yêu cầu cài .NET 9 Desktop Runtime)
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o "./Publish_Mini"
```
