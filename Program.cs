using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using KiemTraDongHoNuoc.Forms;
using KiemTraDongHoNuoc.Models;
using KiemTraDongHoNuoc.Services;

namespace KiemTraDongHoNuoc
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length >= 3 && args[0] == "--quet-hangloat")
            {
                QuetHangLoatVaGhiMD(args[1], args[2]).GetAwaiter().GetResult();
                return;
            }

            if (args != null && args.Length > 1 && args[0] == "--inspect")
            {
                if (args.Length == 2)
                    InspectCustomerFull(args[1]).GetAwaiter().GetResult();
                else
                    InspectCustomers(args.Skip(1).ToArray()).GetAwaiter().GetResult();
                return;
            }

            if (args != null && args.Length > 0 && args[0] == "--check")
            {
                for (int i = 1; i < args.Length; i++)
                {
                    CheckCustomer(args[i]);
                }
                return;
            }

            if (args != null && args.Length > 0 && args[0] == "--test-trongthang")
            {
                TestTrongThang(args.Length > 1 ? args[1] : "01/2027").GetAwaiter().GetResult();
                return;
            }

            if (args != null && args.Length > 0 && args[0] == "--test-search")
            {
                TestSearchCust().GetAwaiter().GetResult();
                return;
            }

            if (args != null && args.Length > 0 && args[0] == "--info")
            {
                PrintFileInfo();
                return;
            }

            if (args != null && args.Length > 0 && args[0] == "--test")
            {
                RunTest();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        static void PrintFileInfo()
        {
            string down = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string fActive = Path.Combine(down, "DanhSachKhachHang.xlsx");
            string fMeter = Path.Combine(down, "DanhSachKhachHangDenHanTDHKD.xlsx");

            if (File.Exists(fActive) && File.Exists(fMeter))
            {
                var dictActive = ExcelService.DocDanhSachKhachHangHieuLuc(fActive);
                var meters = ExcelService.DocFileExcel(fMeter);
                var (results, stats) = MeterValidator.KiemTraDanhSach(meters, DateTime.Today, null, dictActive, null, null);

                int hasPhuong = results.Count(x => !string.IsNullOrEmpty(x.Meter.PhuongXa));
                int hasTo = results.Count(x => !string.IsNullOrEmpty(x.Meter.ToKhuXom));

                Console.WriteLine($"Total meters: {results.Count}");
                Console.WriteLine($"Meters with parsed Phường/Xã: {hasPhuong} ({hasPhuong * 100.0 / results.Count:F1}%)");
                Console.WriteLine($"Meters with parsed Tổ/Khu/Xóm: {hasTo} ({hasTo * 100.0 / results.Count:F1}%)");
                Console.WriteLine($"Khách hàng Đã Cắt: {stats.DaCatNuoc}");
                Console.WriteLine($"Đủ điều kiện: {stats.DuDieuKien}");
            }
        }

        static void CheckCustomer(string code)
        {
            Console.WriteLine($"=== CHECKING CUSTOMER: {code} ===");
            string down = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            
            // 1. Check in DanhSachKhachHangDenHanTDHKD.xlsx
            string fMeter = Path.Combine(down, "DanhSachKhachHangDenHanTDHKD.xlsx");
            if (!File.Exists(fMeter))
            {
                var f = Directory.GetFiles(down, "DanhSachKhachHangDenHanTDHKD*.xlsx").OrderByDescending(x => File.GetLastWriteTime(x)).FirstOrDefault();
                if (f != null) fMeter = f;
            }
            CustomerMeter? foundMeter = null;
            if (File.Exists(fMeter))
            {
                var meters = ExcelService.DocFileExcel(fMeter);
                foundMeter = meters.FirstOrDefault(x => x.MaKH.Equals(code, StringComparison.OrdinalIgnoreCase));
                if (foundMeter != null)
                {
                    Console.WriteLine($"[1. CÓ TRONG {Path.GetFileName(fMeter)}]");
                    Console.WriteLine($"   - STT: {foundMeter.STT}");
                    Console.WriteLine($"   - Tên KH: {foundMeter.TenKH}");
                    Console.WriteLine($"   - Địa chỉ: {foundMeter.DiaChi}");
                    Console.WriteLine($"   - SĐT: {foundMeter.SDT}");
                    Console.WriteLine($"   - Mã ĐH: {foundMeter.MaDH}");
                    Console.WriteLine($"   - Ngày lắp: {foundMeter.NgayLap:dd/MM/yyyy}");
                    Console.WriteLine($"   - Cột Trạng thái: '{foundMeter.TrangThai}'");
                    Console.WriteLine($"   - Cỡ ĐK: {foundMeter.DKDH}, Chỉ số: {foundMeter.ChiSo}");
                    Console.WriteLine($"   - Lộ trình: {foundMeter.LoTrinh}");
                }
                else
                {
                    Console.WriteLine($"[1. KHÔNG CÓ trong {Path.GetFileName(fMeter)}]");
                }
            }

            // 2. Check in DanhSachKhachHang.xlsx (Còn hiệu lực)
            string fActive = Path.Combine(down, "DanhSachKhachHang.xlsx");
            if (!File.Exists(fActive))
            {
                var f = Directory.GetFiles(down, "DanhSachKhachHang_*.xlsx").OrderByDescending(x => File.GetLastWriteTime(x)).FirstOrDefault();
                if (f != null) fActive = f;
            }
            Dictionary<string, ActiveCustomerInfo>? activeDict = null;
            if (File.Exists(fActive))
            {
                activeDict = ExcelService.DocDanhSachKhachHangHieuLuc(fActive);
                if (activeDict.TryGetValue(code, out var act))
                {
                    Console.WriteLine($"[2. CÓ TRONG {Path.GetFileName(fActive)} (Hiệu lực)]");
                    Console.WriteLine($"   - Tên KH: {act.TenKH}");
                    Console.WriteLine($"   - Địa chỉ: {act.DiaChi}");
                    Console.WriteLine($"   - Mã ĐH: {act.MaDH}");
                    Console.WriteLine($"   - Ngày lắp: {act.NgayLap:dd/MM/yyyy}");
                    Console.WriteLine($"   - Số HĐ: {act.SoHopDong}");
                }
                else
                {
                    Console.WriteLine($"[2. KHÔNG CÓ trong {Path.GetFileName(fActive)} (Hiệu lực)]");
                }
            }

            // 3. Search in all other files in Downloads
            foreach (var f in Directory.GetFiles(down, "*.xlsx"))
            {
                if (f == fMeter || f == fActive) continue;
                try
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook(f))
                    {
                        foreach (var ws in wb.Worksheets)
                        {
                            var foundCell = ws.Search(code).FirstOrDefault();
                            if (foundCell != null)
                            {
                                var row = foundCell.WorksheetRow();
                                int maxCol = Math.Min(15, row.LastCellUsed()?.Address.ColumnNumber ?? 10);
                                var cells = Enumerable.Range(1, maxCol).Select(c => row.Cell(c).GetString().Trim()).Where(s => !string.IsNullOrEmpty(s));
                                Console.WriteLine($"[3. TÌM THẤY trong {Path.GetFileName(f)} (Sheet '{ws.Name}', Dòng {foundCell.Address.RowNumber})]:");
                                Console.WriteLine($"   " + string.Join(" | ", cells));
                            }
                        }
                    }
                }
                catch {}
            }

            // 4. Run validator on this meter
            if (foundMeter != null)
            {
                var (results, stats) = MeterValidator.KiemTraDanhSach(
                    new List<CustomerMeter> { foundMeter }, 
                    DateTime.Today, 
                    null, 
                    activeDict, 
                    null, 
                    null);

                var res = results[0];
                Console.WriteLine($"[4. KẾT QUẢ RÀ SOÁT CỦA MeterValidator]: ");
                Console.WriteLine($"   - Phân loại: {res.TenTrangThai}");
                Console.WriteLine($"   - Thời gian sử dụng: {res.ThoiGianSuDungText}");
                Console.WriteLine($"   - Ghi chú: {res.GhiChu}");
            }
        }

        static void RunTest()
        {
            Console.WriteLine("Running automated validation test...");
            string sampleFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), 
                "Downloads", 
                "DanhSachKhachHangDenHanTDHKD.xlsx");

            if (!File.Exists(sampleFile))
            {
                string down = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                var f = Directory.GetFiles(down, "DanhSachKhachHangDenHanTDHKD*.xlsx").OrderByDescending(x => File.GetLastWriteTime(x)).FirstOrDefault();
                if (f != null) sampleFile = f;
            }

            if (!File.Exists(sampleFile))
            {
                Console.WriteLine("Sample file not found at: " + sampleFile);
                return;
            }

            var meters = ExcelService.DocFileExcel(sampleFile);
            Console.WriteLine($"Read {meters.Count} meters successfully.");

            // Lấy 3 mã khách hàng thực tế (không ở trạng thái Cắt) để giả lập danh sách file hủy
            var testHuyIds = meters.Where(x => string.IsNullOrWhiteSpace(x.TrangThai) || !x.TrangThai.Contains("Cắt", StringComparison.OrdinalIgnoreCase)).Take(3).Select(x => x.MaKH).ToList();
            Console.WriteLine($"Simulating cancelled customer IDs: {string.Join(", ", testHuyIds)}");

            // Tạo thử 2 file Excel hủy tạm thời để kiểm tra DocDanhSachMaKHHuy đa file
            string tempHuy1 = Path.Combine(Path.GetTempPath(), "FileHuy_Dot1.xlsx");
            string tempHuy2 = Path.Combine(Path.GetTempPath(), "FileHuy_Dot2.xlsx");

            using (var wb1 = new ClosedXML.Excel.XLWorkbook())
            {
                var ws = wb1.Worksheets.Add("DS");
                ws.Cell(1, 1).Value = "STT";
                ws.Cell(1, 2).Value = "Mã KH";
                ws.Cell(2, 1).Value = 1;
                ws.Cell(2, 2).Value = testHuyIds[0];
                ws.Cell(3, 1).Value = 2;
                ws.Cell(3, 2).Value = testHuyIds[1];
                wb1.SaveAs(tempHuy1);
            }

            using (var wb2 = new ClosedXML.Excel.XLWorkbook())
            {
                var ws = wb2.Worksheets.Add("DS_Huy");
                ws.Cell(1, 1).Value = "STT";
                ws.Cell(1, 2).Value = "Mã khách hàng";
                ws.Cell(2, 1).Value = 1;
                ws.Cell(2, 2).Value = testHuyIds[2];
                wb2.SaveAs(tempHuy2);
            }

            var loadedHuySet = ExcelService.DocDanhSachMaKHHuy(new[] { tempHuy1, tempHuy2 });
            File.Delete(tempHuy1);
            File.Delete(tempHuy2);

            Console.WriteLine($"[SUCCESS] Read from multi-files cancelled list: {loadedHuySet.Count} unique IDs loaded.");

            var (results, stats) = MeterValidator.KiemTraDanhSach(meters, DateTime.Today, loadedHuySet);
            Console.WriteLine($"Stats:\n" +
                              $"- Total: {stats.TongSoDongHo}\n" +
                              $"- Eligible: {stats.DuDieuKien}\n" +
                              $"- Cancelled: {stats.DaHuyHopDong}\n" +
                              $"- Cut: {stats.DaCatNuoc}\n" +
                              $"- <5 Years: {stats.ChuaDu5Nam}\n" +
                              $"- Anomalous: {stats.BatThuongMoiThay}\n" +
                              $"- Invalid Date: {stats.NgayKhongHopLe}");

            // Kiểm tra xem 3 mã này có được loại trừ chính xác không
            int foundHuyCount = results.Count(x => x.KetQua == TrangThaiKiemTra.KhachHangDaHuy);
            if (foundHuyCount != 3)
            {
                Console.WriteLine($"[ERROR] Expected 3 cancelled customers, found {foundHuyCount}");
            }
            else
            {
                Console.WriteLine("[SUCCESS] Cancelled customer exclusion verified!");
            }

            // Kiểm tra các khách hàng có trạng thái Cắt
            int cutCount = results.Count(x => x.KetQua == TrangThaiKiemTra.KhachHangDaCat);
            Console.WriteLine($"[SUCCESS] Cut customers detected: {cutCount}");

            // Kiểm tra xuất Excel đa Sheet & 1 Sheet theo bộ lọc
            string testOut = Path.Combine(Path.GetTempPath(), "Test_Export_Validation.xlsx");
            ExcelService.XuatFileExcel(testOut, results, stats, DateTime.Today);
            if (File.Exists(testOut))
            {
                Console.WriteLine($"[SUCCESS] Export multi-sheet Excel generated at {testOut} (Size: {new FileInfo(testOut).Length} bytes)");
                File.Delete(testOut);
            }
            else
            {
                Console.WriteLine("[ERROR] Export file not created!");
            }

            string testOutSingle = Path.Combine(Path.GetTempPath(), "Test_Export_SingleSheet.xlsx");
            var filteredSample = results.Where(x => x.KetQua == TrangThaiKiemTra.DuDieuKienThayThe).ToList();
            ExcelService.XuatFileExcelDonSheet(testOutSingle, filteredSample, "Đủ Điều Kiện", DateTime.Today);
            if (File.Exists(testOutSingle))
            {
                Console.WriteLine($"[SUCCESS] Export single-sheet filtered Excel generated at {testOutSingle} (Rows: {filteredSample.Count}, Size: {new FileInfo(testOutSingle).Length} bytes)");
                File.Delete(testOutSingle);
            }
            else
            {
                Console.WriteLine("[ERROR] Export single-sheet file not created!");
            }

            // Kiểm tra giải mã Unicode Mojibake cho Chi nhánh và báo cáo
            Console.WriteLine("\nTesting Unicode Mojibake Recovery...");
            string moji1 = "Chi nhÃ¡nh ThÃ nh phá»‘";
            string rec1 = WebCrawlerService.SuaLoiFontMojibake(moji1);
            if (rec1 == "Chi nhánh Thành phố")
                Console.WriteLine($"[SUCCESS] Mojibake 1 recovered: '{moji1}' ➔ '{rec1}'");
            else
                Console.WriteLine($"[ERROR] Mojibake 1 recovery failed! Expected 'Chi nhánh Thành phố', got '{rec1}'");

            string moji2 = "Chi nhÃ¡nh HÃ²a An";
            string rec2 = WebCrawlerService.SuaLoiFontMojibake(moji2);
            if (rec2 == "Chi nhánh Hòa An")
                Console.WriteLine($"[SUCCESS] Mojibake 2 recovered: '{moji2}' ➔ '{rec2}'");
            else
                Console.WriteLine($"[ERROR] Mojibake 2 recovery failed! Expected 'Chi nhánh Hòa An', got '{rec2}'");

            // Kiểm tra trích xuất Kỳ và lọc khoảng kỳ
            Console.WriteLine("\nTesting Period Parsing and Range Filtering...");
            var (m1, y1) = WebCrawlerService.TrichXuatThangNam("Kỳ 01/2026", "202601");
            var (m2, y2) = WebCrawlerService.TrichXuatThangNam("Tháng 12/2026", "12/2026");
            if (m1 == 1 && y1 == 2026 && m2 == 12 && y2 == 2026)
                Console.WriteLine($"[SUCCESS] Period parsing: (1, 2026) & (12, 2026) extracted successfully.");
            else
                Console.WriteLine($"[ERROR] Period parsing failed: ({m1}, {y1}) & ({m2}, {y2})");

            var mockKyList = Enumerable.Range(1, 12).Select(i => new KyOption
            {
                Month = i,
                Year = 2026,
                Value = $"2026{i:D2}",
                Text = $"Kỳ {i:D2}/2026"
            }).ToList();

            var rangeResult = WebCrawlerService.LocKyTheoKhoang(mockKyList, mockKyList.First(), mockKyList.Last());
            if (rangeResult.Count == 12)
                Console.WriteLine($"[SUCCESS] Range filtering: selected full year (12 periods) successfully ({rangeResult.First().Text} ➔ {rangeResult.Last().Text}).");
            else
                Console.WriteLine($"[ERROR] Range filtering failed! Expected 12, got {rangeResult.Count}");

            // Kiểm tra tải thông số và trích xuất danh sách đồng hồ từ DanhSachKHDenHanKiemDinh.aspx
            Console.WriteLine("\nTesting Web Crawler for DanhSachKHDenHanKiemDinh.aspx...");
            using (var crawler = new WebCrawlerService())
            {
                var loginRes = crawler.DangNhapAsync("nhandt", "1").GetAwaiter().GetResult();
                if (loginRes.Success)
                {
                    var (chiNhanhs, loaiDHs, duongKinhs, defNgay) = crawler.LayThamSoKiemDinhAsync().GetAwaiter().GetResult();
                    Console.WriteLine($"[SUCCESS] Loaded kiem dinh parameters: {chiNhanhs.Count} chi nhánh, {loaiDHs.Count} loại ĐH, {duongKinhs.Count} đường kính. Default date: {defNgay}");

                    var progress = new Progress<string>(msg => Console.WriteLine($"   [Crawler] {msg}"));
                    var (downPath, count) = crawler.TaiBaoCaoKiemDinhAsync("%", "%", "%", DateTime.Today, progress).GetAwaiter().GetResult();
                    if (File.Exists(downPath) && count > 0)
                    {
                        Console.WriteLine($"[SUCCESS] Downloaded & parsed {count} meters from web kiem dinh report! File: {downPath}");
                        try { File.Delete(downPath); } catch {}
                    }
                    else
                    {
                        Console.WriteLine($"[ERROR] Failed to download or parse meters. Count: {count}");
                    }
                }
                else
                {
                    Console.WriteLine($"[WARN] Could not login to test web kiem dinh: {loginRes.ErrorMessage}");
                }
            }
        }

        static async System.Threading.Tasks.Task TestTrongThang(string ky)
        {
            Console.WriteLine($"=== TESTING TRONG THANG FOR KY: {ky} ===");
            using var crawler = new WebCrawlerService();
            var (ok, err) = await crawler.DangNhapAsync("nhandt", "1");
            Console.WriteLine($"Login: {ok}, err: {err}");
            if (!ok) return;

            var (cns, loais, dks, defNgay, defKy) = await crawler.LayThamSoKiemDinhTrongThangAsync();
            Console.WriteLine($"Tham so: {cns.Count} chi nhanh, {loais.Count} loai DH, {dks.Count} DK. DefNgay={defNgay}, DefKy={defKy}");

            var (bytes, ext, meters) = await crawler.TaiBaoCaoKiemDinhTrongThangMotKyAsync(ky, "%", "%", "%", DateTime.Today);
            Console.WriteLine($"Result for {ky}: Bytes={bytes?.Length ?? 0}, Ext={ext}, MetersCount={meters.Count}");
            if (meters.Count > 0)
            {
                var first = meters[0];
                Console.WriteLine($"First meter: MaKH={first.MaKH}, TenKH={first.TenKH}, DiaChi={first.DiaChi}, NgayLap={first.NgayLap:dd/MM/yyyy}, TT={first.TrangThai}, DK={first.DKDH}");
            }
        }

        static async System.Threading.Tasks.Task TestSearchCust()
        {
            using var crawler = new WebCrawlerService();
            var (ok, err) = await crawler.DangNhapAsync("nhandt", "1");
            Console.WriteLine($"Login: {ok}, err: {err}");
            if (!ok) return;

            string[] urls = new[] {
                "https://cb_qlkh.vector.com.vn/Forms/GhiChiSo/BaoCao/BaoCaoKhachHangKhongPhatHanhHoaDonNhieuThang.aspx",
                "https://cb_qlkh.vector.com.vn/Forms/GhiChiSo/BaoCao/BaoCaoKhachHangTheoKLTieuThu.aspx",
                "https://cb_qlkh.vector.com.vn/Forms/GhiChiSo/BaoCao/BaoCaoKhachHangBatThuong.aspx"
            };

            foreach (var u in urls)
            {
                Console.WriteLine($"\n--- Checking {u} ---");
                var resp = await crawler.Client.GetAsync(u);
                string html = await resp.Content.ReadAsStringAsync();
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);
                var inputs = doc.DocumentNode.SelectNodes("//input | //select");
                if (inputs != null)
                {
                    foreach (var inp in inputs)
                    {
                        string id = inp.GetAttributeValue("id", "");
                        string name = inp.GetAttributeValue("name", "");
                        if (!string.IsNullOrEmpty(id) && !id.StartsWith("__"))
                        {
                            Console.WriteLine($"  Field: {id} ({inp.Name})");
                        }
                    }
                }
            }
        }

        private static Dictionary<string, DateTime?>? _cachedNgayLapDict;
        static DateTime? GetNgayLapFromFiles(string code)
        {
            if (_cachedNgayLapDict == null)
            {
                _cachedNgayLapDict = new Dictionary<string, DateTime?>(StringComparer.OrdinalIgnoreCase);
                try
                {
                    string down = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                    var f = Directory.GetFiles(down, "DanhSachKhachHangDenHanTDHKD*.xlsx").OrderByDescending(x => File.GetLastWriteTime(x)).FirstOrDefault();
                    if (f != null)
                    {
                        var meters = ExcelService.DocFileExcel(f);
                        foreach (var m in meters)
                        {
                            if (!string.IsNullOrEmpty(m.MaKH))
                                _cachedNgayLapDict[m.MaKH] = m.NgayLap;
                        }
                    }
                }
                catch {}
            }
            _cachedNgayLapDict.TryGetValue(code, out var dt);
            return dt;
        }

        static async System.Threading.Tasks.Task InspectCustomerFull(string code)
        {
            using var crawler = new WebCrawlerService();
            Console.WriteLine("Logging in to EOS-CRM...");
            var (ok, err) = await crawler.DangNhapAsync("nhandt", "1");
            if (!ok) { Console.WriteLine($"Login failed: {err}"); return; }

            var dtNgayLap = GetNgayLapFromFiles(code);
            Console.WriteLine($"NgayLap in Excel: {dtNgayLap:dd/MM/yyyy}");
            var res = await crawler.KiemTraTieuThu6ThangAsync(code, DateTime.Today, dtNgayLap);
            Console.WriteLine($"Result for {code}:");
            Console.WriteLine($"Success: {res.Success}");
            Console.WriteLine($"DaThayMoiDongHo: {res.DaThayMoiDongHo}");
            Console.WriteLine($"KhongTangChiSo6Thang: {res.KhongTangChiSo6Thang}");
            Console.WriteLine($"ChiTiet: {res.ChiTiet}");
            Console.WriteLine("\n--- All consumption records (newest to oldest): ---");
            foreach (var r in res.DanhSachKy)
            {
                Console.WriteLine($"Ky: {r.KyHD, -8} | Tu: {r.TuNgay, -10} | Den: {r.DenNgay, -10} | CSCu: {r.CsCu, 5} | CSMoi: {r.CsMoi, 5} | SanLuong: {r.SanLuong, 5}");
            }
        }

        static async System.Threading.Tasks.Task InspectCustomers(string[] codes)
        {
            using var crawler = new WebCrawlerService();
            Console.WriteLine("Logging in to EOS-CRM...");
            var (ok, err) = await crawler.DangNhapAsync("nhandt", "1");
            if (!ok)
            {
                Console.WriteLine($"Login failed: {err}");
                return;
            }
            Console.WriteLine("Logged in successfully.\n");

            foreach (var code in codes)
            {
                Console.WriteLine($"==================== CUSTOMER: {code} ====================");
                var dtNgayLap = GetNgayLapFromFiles(code);
                Console.WriteLine($"NgayLap in Excel: {dtNgayLap:dd/MM/yyyy}");
                var res = await crawler.KiemTraTieuThu6ThangAsync(code, DateTime.Today, dtNgayLap);
                Console.WriteLine($"Success: {res.Success}, Error: {res.ErrorMessage}");
                Console.WriteLine($"DaThayMoiDongHo: {res.DaThayMoiDongHo}");
                Console.WriteLine($"KhongTangChiSo6Thang: {res.KhongTangChiSo6Thang}");
                Console.WriteLine($"ChiTiet: {res.ChiTiet}");
            }
        }

        static async System.Threading.Tasks.Task QuetHangLoatVaGhiMD(string inputTxtFile, string outputMdFile)
        {
            var allCodes = System.IO.File.ReadAllLines(inputTxtFile)
                .Select(l => l.Trim())
                .Where(l => System.Text.RegularExpressions.Regex.IsMatch(l, @"^TP\d+$"))
                .ToArray();

            Console.WriteLine($"[INFO] Tổng {allCodes.Length} mã KH cần quét...");

            using var crawler = new WebCrawlerService();
            var (ok, err) = await crawler.DangNhapAsync("nhandt", "1");
            if (!ok) { Console.WriteLine($"[LỖI ĐĂNG NHẬP] {err}"); return; }
            Console.WriteLine("[OK] Đăng nhập thành công.\n");

            var dsThayMoi = new System.Collections.Generic.List<(string MaKH, string ChiTiet)>();
            var dsKhongTang = new System.Collections.Generic.List<(string MaKH, string ChiTiet)>();
            var dsLoi = new System.Collections.Generic.List<(string MaKH, string Loi)>();
            var dsHopLe = new System.Collections.Generic.List<string>();
            int soLanDangNhapLai = 0;

            for (int i = 0; i < allCodes.Length; i++)
            {
                var maKH = allCodes[i];
                int pct = (int)Math.Round((double)(i + 1) * 100 / allCodes.Length);
                Console.Write($"\r[{i+1}/{allCodes.Length}] {pct}% - {maKH}...     ");

                // Thử tối đa 3 lần, tự đăng nhập lại nếu hết phiên
                KetQuaKiemTraTieuThu? res = null;
                for (int attempt = 0; attempt < 3; attempt++)
                {
                    res = await crawler.KiemTraTieuThu6ThangAsync(maKH, DateTime.Today);

                    // Nếu lỗi do hết phiên -> đăng nhập lại
                    if (!res.Success && (res.ErrorMessage?.Contains("đăng nhập", StringComparison.OrdinalIgnoreCase) == true
                                      || res.ErrorMessage?.Contains("hết hạn", StringComparison.OrdinalIgnoreCase) == true
                                      || res.ErrorMessage?.Contains("Login", StringComparison.OrdinalIgnoreCase) == true))
                    {
                        soLanDangNhapLai++;
                        Console.Write($"\r[{i+1}/{allCodes.Length}] Phiên hết hạn - đăng nhập lại (lần {soLanDangNhapLai})...");
                        crawler.XoaCacheTraCuu();
                        var (okLai, _) = await crawler.DangNhapAsync("nhandt", "1");
                        if (!okLai) break;
                        await System.Threading.Tasks.Task.Delay(500);
                        continue;
                    }
                    break;
                }

                if (res == null || !res.Success)
                {
                    dsLoi.Add((maKH, res?.ErrorMessage ?? "Lỗi không xác định"));
                }
                else if (res.DaThayMoiDongHo)
                {
                    dsThayMoi.Add((maKH, res.ChiTiet ?? ""));
                }
                else if (res.KhongTangChiSo6Thang)
                {
                    dsKhongTang.Add((maKH, res.ChiTiet ?? ""));
                }
                else
                {
                    dsHopLe.Add(maKH);
                }

                // Lưu tạm mỗi 50 KH để không mất dữ liệu nếu bị gián đoạn
                if ((i + 1) % 50 == 0 || i == allCodes.Length - 1)
                {
                    GhiFileMD(outputMdFile + ".tmp", allCodes.Length, i + 1, dsThayMoi, dsKhongTang, dsLoi, dsHopLe, true);
                    Console.Write($"\r[{i+1}/{allCodes.Length}] {pct}% - Đã lưu tạm...     ");
                }

                await System.Threading.Tasks.Task.Delay(40);
            }
            Console.WriteLine();

            GhiFileMD(outputMdFile, allCodes.Length, allCodes.Length, dsThayMoi, dsKhongTang, dsLoi, dsHopLe, false);
            System.IO.File.Delete(outputMdFile + ".tmp");
            Console.WriteLine($"\n[HOÀN TẤT] Đã ghi kết quả vào: {outputMdFile}");
            Console.WriteLine($"  - Vẫn đủ điều kiện: {dsHopLe.Count} KH");
            Console.WriteLine($"  - Thay mới đồng hồ: {dsThayMoi.Count} KH");
            Console.WriteLine($"  - 6 tháng 0 m³:     {dsKhongTang.Count} KH");
            Console.WriteLine($"  - Lỗi:              {dsLoi.Count} KH");
            Console.WriteLine($"  - Số lần đăng nhập lại: {soLanDangNhapLai}");
        }

        static void GhiFileMD(
            string path, int tongSo, int daScan,
            System.Collections.Generic.List<(string MaKH, string ChiTiet)> dsThayMoi,
            System.Collections.Generic.List<(string MaKH, string ChiTiet)> dsKhongTang,
            System.Collections.Generic.List<(string MaKH, string Loi)> dsLoi,
            System.Collections.Generic.List<string> dsHopLe,
            bool laTam)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("# KẾT QUẢ QUÉT LỊCH SỬ TIÊU THỤ WEB CRM");
            if (laTam)
                sb.AppendLine($"> ⏳ **ĐANG QUÉT ({daScan}/{tongSo})** - Cập nhật lúc: {DateTime.Now:dd/MM/yyyy HH:mm:ss}  ");
            else
                sb.AppendLine($"> ✅ **HOÀN TẤT** - Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}  ");
            sb.AppendLine($"> **Tổng số KH quét:** {tongSo}  ");
            sb.AppendLine($"> **Mốc ngày kiểm tra:** {DateTime.Today:dd/MM/yyyy}");
            sb.AppendLine();
            sb.AppendLine("## 📊 TÓM TẮT KẾT QUẢ");
            sb.AppendLine();
            sb.AppendLine($"| Phân loại | Số lượng |");
            sb.AppendLine($"|-----------|----------|");
            sb.AppendLine($"| ✅ Vẫn đủ điều kiện (tiêu thụ bình thường) | **{dsHopLe.Count}** |");
            sb.AppendLine($"| 🔄 Bị loại: Đã thay đồng hồ mới (chỉ số reset) | **{dsThayMoi.Count}** |");
            sb.AppendLine($"| ❌ Bị loại: 6 tháng không tăng chỉ số (0 m³) | **{dsKhongTang.Count}** |");
            sb.AppendLine($"| ⚠️ Lỗi kết nối / không tìm thấy | **{dsLoi.Count}** |");
            sb.AppendLine($"| **Tổng đã quét** | **{daScan}/{tongSo}** |");
            sb.AppendLine();

            if (dsThayMoi.Count > 0)
            {
                sb.AppendLine("---");
                sb.AppendLine("## 🔄 DANH SÁCH BỊ LOẠI: ĐÃ THAY ĐỒNG HỒ MỚI");
                sb.AppendLine($"> Phát hiện {dsThayMoi.Count} khách hàng có chỉ số đồng hồ bị reset (đã thay đồng hồ mới).");
                sb.AppendLine();
                sb.AppendLine("| STT | Mã KH | Chi tiết phát hiện |");
                sb.AppendLine("|-----|-------|--------------------|");
                for (int i = 0; i < dsThayMoi.Count; i++)
                    sb.AppendLine($"| {i+1} | **{dsThayMoi[i].MaKH}** | {dsThayMoi[i].ChiTiet} |");
                sb.AppendLine();
            }

            if (dsKhongTang.Count > 0)
            {
                sb.AppendLine("---");
                sb.AppendLine("## ❌ DANH SÁCH BỊ LOẠI: 6 THÁNG KHÔNG TĂNG CHỈ SỐ (0 m³)");
                sb.AppendLine($"> Phát hiện {dsKhongTang.Count} khách hàng không có tiêu thụ nước trong 6 kỳ gần nhất.");
                sb.AppendLine();
                sb.AppendLine("| STT | Mã KH | Chi tiết |");
                sb.AppendLine("|-----|-------|----------|");
                for (int i = 0; i < dsKhongTang.Count; i++)
                    sb.AppendLine($"| {i+1} | **{dsKhongTang[i].MaKH}** | {dsKhongTang[i].ChiTiet} |");
                sb.AppendLine();
            }

            if (dsLoi.Count > 0)
            {
                sb.AppendLine("---");
                sb.AppendLine("## ⚠️ DANH SÁCH LỖI KẾT NỐI / KHÔNG TÌM THẤY");
                sb.AppendLine();
                sb.AppendLine("| STT | Mã KH | Lỗi |");
                sb.AppendLine("|-----|-------|-----|");
                for (int i = 0; i < dsLoi.Count; i++)
                    sb.AppendLine($"| {i+1} | **{dsLoi[i].MaKH}** | {dsLoi[i].Loi} |");
                sb.AppendLine();
            }

            if (dsHopLe.Count > 0)
            {
                sb.AppendLine("---");
                sb.AppendLine("## ✅ DANH SÁCH VẪN ĐỦ ĐIỀU KIỆN SAU KHI LỌC WEB");
                sb.AppendLine($"> {dsHopLe.Count} khách hàng có tiêu thụ nước bình thường trong 6 kỳ gần nhất và đồng hồ chưa thay mới.");
                sb.AppendLine();
                sb.AppendLine("| STT | Mã KH |");
                sb.AppendLine("|-----|-------|");
                for (int i = 0; i < dsHopLe.Count; i++)
                    sb.AppendLine($"| {i+1} | {dsHopLe[i]} |");
                sb.AppendLine();
            }

            System.IO.File.WriteAllText(path, sb.ToString(), System.Text.Encoding.UTF8);
        }
    }
}
