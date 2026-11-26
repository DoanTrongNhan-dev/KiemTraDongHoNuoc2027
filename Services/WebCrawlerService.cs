using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using HtmlAgilityPack;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using KiemTraDongHoNuoc.Models;

namespace KiemTraDongHoNuoc.Services
{
    public enum LoaiBaoCaoWeb
    {
        HuyBo,
        KhoiPhuc
    }

    /// <summary>
    /// Bản ghi khách hàng đã hủy hợp đồng hoặc khôi phục nước đọc từ web
    /// </summary>
    public class WebHuyRecord
    {
        public string MaKH    { get; set; } = "";
        public string TenKH   { get; set; } = "";
        public string DiaChi  { get; set; } = "";
        public string KyHuy   { get; set; } = "";
        public string LyDoHuy { get; set; } = "";
        public DateTime? NgayKy { get; set; }
        public LoaiSuKienKhachHang Loai { get; set; } = LoaiSuKienKhachHang.HuyBo;
    }

    /// <summary>
    /// Tùy chọn chi nhánh lấy từ dropdown trên web
    /// </summary>
    public class ChiNhanhOption
    {
        public string Value { get; set; } = "";
        public string Text  { get; set; } = "";
        public override string ToString() => Text;
    }

    /// <summary>
    /// Tùy chọn chung (Loại ĐH, Đường kính, v.v.) lấy từ dropdown trên web
    /// </summary>
    public class OptionItem
    {
        public string Value { get; set; } = "";
        public string Text  { get; set; } = "";
        public override string ToString() => Text;
    }

    /// <summary>
    /// Tùy chọn kỳ (tháng/năm) lấy từ dropdown trên web
    /// </summary>
    public class KyOption
    {
        public string Value { get; set; } = "";
        public string Text  { get; set; } = "";
        public int Year     { get; set; }
        public int Month    { get; set; }
        public override string ToString() => Text;
    }

    /// <summary>
    /// Bản ghi lịch sử tiêu thụ theo kỳ của khách hàng
    /// </summary>
    public class KyTieuThuRecord
    {
        public string KyHD { get; set; } = "";
        public string TuNgay { get; set; } = "";
        public string DenNgay { get; set; } = "";
        public int? CsCu { get; set; }
        public int? CsMoi { get; set; }
        public double SanLuong { get; set; }
    }

    /// <summary>
    /// Kết quả kiểm tra lịch sử tiêu thụ 6 tháng từ web
    /// </summary>
    public class KetQuaKiemTraTieuThu
    {
        public string MaKH { get; set; } = "";
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
        public bool KhongTangChiSo6Thang { get; set; }
        public bool DaThayMoiDongHo { get; set; }
        public string ChiTiet { get; set; } = "";
        public List<KyTieuThuRecord> DanhSachKy { get; set; } = new();
    }

    /// <summary>
    /// Service tự động đăng nhập và lấy dữ liệu khách hàng đã hủy HĐ từ web EOS-CRM
    /// </summary>
    public class WebCrawlerService : IDisposable
    {
        private const string BASE_URL   = "https://cb_qlkh.vector.com.vn";
        private const string LOGIN_URL  = BASE_URL + "/Login.aspx";
        public const string URL_HUY_BO        = BASE_URL + "/Forms/KhachHang/BaoCao/BaoCaoKhachHangHuyBo.aspx";
        public const string URL_KHOI_PHUC     = BASE_URL + "/Forms/KhachHang/BaoCao/BaoCaoKhachHangKhoiPhuc.aspx";
        public const string URL_KIEM_DINH     = BASE_URL + "/Forms/DongHo/BaoCao/DanhSachKHDenHanKiemDinh.aspx";
        public const string URL_KIEM_DINH_TRONG_THANG = BASE_URL + "/Forms/DongHo/BaoCao/DanhSachKHDenHanKiemDinhTrongThang.aspx";
        public const string URL_DANH_SACH_KH  = BASE_URL + "/Forms/KhachHang/BaoCao/DanhSachKhachHang.aspx";
        public const string URL_TRA_CUU       = BASE_URL + "/Forms/KhachHang/TraCuuKhachHang.aspx";

        private string _userField        = "txtUserName";
        private string _passField        = "txtPassword";
        private string _btnLoginField    = "btnOK";
        private string _kySelectName     = "";
        private string _kyInputName      = "txtKYHD";
        private string _defaultKyFromWeb = "";
        private string _chiNhanhName     = "";
        private string _btnBaoCaoName    = "btnBaoCao";
        private string _btnBaoCaoValue   = "Báo Cáo";

        private readonly HttpClient       _client;
        private readonly CookieContainer  _cookies;

        public bool IsLoggedIn { get; private set; }
        public HttpClient Client => _client;
        public string KyInputName => _kyInputName;
        public string DefaultKyFromWeb => _defaultKyFromWeb;

        static WebCrawlerService()
        {
            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            }
            catch {}
        }

        public WebCrawlerService()
        {
            _cookies = new CookieContainer();
            var handler = new HttpClientHandler
            {
                CookieContainer   = _cookies,
                AllowAutoRedirect = true,
                UseCookies        = true,
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };
            _client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(45) };
            _client.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            _client.DefaultRequestHeaders.Add("Accept",
                "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
            _client.DefaultRequestHeaders.Add("Accept-Charset", "utf-8");
        }

        // ════════════════════════════════════════════════════════════════════
        // 1. ĐĂNG NHẬP
        // ════════════════════════════════════════════════════════════════════
        public async Task<(bool Success, string ErrorMessage)> DangNhapAsync(string username, string password)
        {
            try
            {
                var getResp = await _client.GetAsync(LOGIN_URL);
                string getHtml = await ReadAsStringUtf8Async(getResp);
                var doc = LoadHtml(getHtml);

                var form = BuildForm(doc);

                string userKey = form.Keys.FirstOrDefault(k => k.Equals("txtUserName", StringComparison.OrdinalIgnoreCase))
                                ?? form.Keys.FirstOrDefault(k => k.Contains("user", StringComparison.OrdinalIgnoreCase))
                                ?? _userField;

                string passKey = form.Keys.FirstOrDefault(k => k.Equals("txtPassword", StringComparison.OrdinalIgnoreCase))
                                ?? form.Keys.FirstOrDefault(k => k.Contains("pass", StringComparison.OrdinalIgnoreCase))
                                ?? _passField;

                string btnKey  = form.Keys.FirstOrDefault(k => k.Equals("btnOK", StringComparison.OrdinalIgnoreCase))
                                ?? form.Keys.FirstOrDefault(k => k.Contains("btn", StringComparison.OrdinalIgnoreCase) && !k.Contains("reset", StringComparison.OrdinalIgnoreCase))
                                ?? _btnLoginField;

                _userField     = userKey;
                _passField     = passKey;
                _btnLoginField = btnKey;

                form[_userField]     = username;
                form[_passField]     = password;
                form[_btnLoginField] = ""; // EOS-CRM btnOK có value=""

                var postResp = await _client.PostAsync(LOGIN_URL, ToFormContent(form));
                string postHtml = await ReadAsStringUtf8Async(postResp);
                string finalUrl = postResp.RequestMessage?.RequestUri?.ToString() ?? "";

                // Kiểm tra nếu vẫn còn ở lại form đăng nhập
                if (finalUrl.Contains("Login.aspx", StringComparison.OrdinalIgnoreCase) && postHtml.Contains("txtPassword"))
                {
                    var errMatch = Regex.Match(postHtml, @"id=""lblErrorMsg""[^>]*>.*?<b>(.*?)</b>", RegexOptions.Singleline);
                    string errMsg = errMatch.Success ? ChuanHoaChuoi(errMatch.Groups[1].Value) : "";

                    if (string.IsNullOrEmpty(errMsg))
                    {
                        var spanMatch = Regex.Match(postHtml, @"id=""lblErrorMsg""[^>]*>(.*?)</span>", RegexOptions.Singleline);
                        if (spanMatch.Success) errMsg = ChuanHoaChuoi(spanMatch.Groups[1].Value);
                    }

                    if (string.IsNullOrEmpty(errMsg))
                    {
                        errMsg = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                    }

                    return (false, errMsg);
                }

                IsLoggedIn = true;
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi kết nối tới máy chủ: {ex.Message}");
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // 2. LẤY DANH SÁCH THAM SỐ (KỲ & CHI NHÁNH TỪ WEB)
        // ════════════════════════════════════════════════════════════════════
        public async Task<(List<KyOption> KyList, List<ChiNhanhOption> ChiNhanhList)> LayDanhSachThamSoAsync(LoaiBaoCaoWeb loai = LoaiBaoCaoWeb.HuyBo)
        {
            var kyList = new List<KyOption>();
            var chiNhanhList = new List<ChiNhanhOption>();

            string reportUrl = loai == LoaiBaoCaoWeb.KhoiPhuc ? URL_KHOI_PHUC : URL_HUY_BO;
            var resp = await _client.GetAsync(reportUrl);
            string html = await ReadAsStringUtf8Async(resp);

            if (resp.RequestMessage?.RequestUri?.ToString().Contains("Login.aspx", StringComparison.OrdinalIgnoreCase) == true)
            {
                IsLoggedIn = false;
                throw new Exception("Phiên làm việc đã hết hạn hoặc tài khoản không có quyền truy cập trang này.");
            }

            var doc = LoadHtml(html);

            // 1. Quét tìm ô text box nhập Kỳ (ví dụ: txtKYHD, txtKy)
            var allInputs = doc.DocumentNode.SelectNodes("//input[@type='text' or not(@type)]");
            if (allInputs != null)
            {
                foreach (var inp in allInputs)
                {
                    string id   = inp.GetAttributeValue("id", "").ToLowerInvariant();
                    string name = inp.GetAttributeValue("name", "");
                    string val  = inp.GetAttributeValue("value", "").Trim();

                    if (id.Contains("kyhd") || name.ToLower().Contains("kyhd") ||
                        id.Contains("txtky") || name.ToLower().Contains("txtky") ||
                        id.EndsWith("ky") || name.ToLower().EndsWith("ky"))
                    {
                        _kyInputName = name;
                        if (!string.IsNullOrEmpty(val)) _defaultKyFromWeb = val;
                        break;
                    }
                }

                if (string.IsNullOrEmpty(_defaultKyFromWeb))
                {
                    foreach (var inp in allInputs)
                    {
                        string val = inp.GetAttributeValue("value", "").Trim();
                        if (Regex.IsMatch(val, @"^\d{1,2}/\d{4}$"))
                        {
                            if (string.IsNullOrEmpty(_kyInputName)) _kyInputName = inp.GetAttributeValue("name", "");
                            _defaultKyFromWeb = val;
                            break;
                        }
                    }
                }
            }

            // 2. Quét các thẻ select nếu có
            var allSelects = doc.DocumentNode.SelectNodes("//select");
            HtmlNode? bestKySelect = null;
            HtmlNode? bestCnSelect = null;

            if (allSelects != null)
            {
                int maxDateOptions = 0;
                foreach (var sel in allSelects)
                {
                    string id   = sel.GetAttributeValue("id", "").ToLowerInvariant();
                    string name = sel.GetAttributeValue("name", "");
                    var options = sel.SelectNodes(".//option");
                    if (options == null || options.Count == 0) continue;

                    int dateCount = 0;
                    foreach (var opt in options)
                    {
                        string t = ChuanHoaChuoi(opt.InnerText);
                        string v = opt.GetAttributeValue("value", "").Trim();
                        var (m, y) = TrichXuatThangNam(t, v);
                        if (m > 0 && y > 0) dateCount++;
                    }

                    if (dateCount > maxDateOptions)
                    {
                        maxDateOptions = dateCount;
                        bestKySelect = sel;
                    }

                    bool looksLikeCN = id.Contains("chinhanh") || id.Contains("cn") || id.Contains("branch") ||
                                       name.ToLower().Contains("chinhanh") || name.ToLower().Contains("cn");

                    if (looksLikeCN || (dateCount == 0 && options.Count <= 50 && bestCnSelect == null))
                    {
                        bestCnSelect = sel;
                    }
                }
            }

            // Trích xuất Kỳ
            if (bestKySelect != null)
            {
                _kySelectName = bestKySelect.GetAttributeValue("name", "");
                var options = bestKySelect.SelectNodes(".//option");
                if (options != null)
                {
                    foreach (var opt in options)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        if (string.IsNullOrEmpty(v) && string.IsNullOrEmpty(t)) continue;

                        var (m, y) = TrichXuatThangNam(t, v);
                        kyList.Add(new KyOption
                        {
                            Value = v,
                            Text  = string.IsNullOrEmpty(t) ? v : t,
                            Month = m,
                            Year  = y
                        });
                    }
                }

                // Sắp xếp các kỳ theo thứ tự thời gian tăng dần (từ cũ đến mới)
                kyList = kyList
                    .OrderBy(k => k.Year > 0 ? k.Year : 9999)
                    .ThenBy(k => k.Month > 0 ? k.Month : 9999)
                    .ToList();
            }

            // Trích xuất Chi nhánh
            if (bestCnSelect != null && bestCnSelect != bestKySelect)
            {
                _chiNhanhName = bestCnSelect.GetAttributeValue("name", "");
                var options = bestCnSelect.SelectNodes(".//option");
                if (options != null)
                {
                    foreach (var opt in options)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        if (!string.IsNullOrEmpty(v) || t.ToLowerInvariant().Contains("tất cả"))
                        {
                            chiNhanhList.Add(new ChiNhanhOption
                            {
                                Value = string.IsNullOrEmpty(v) ? "%" : v,
                                Text  = string.IsNullOrEmpty(t) ? v : t
                            });
                        }
                    }
                }
            }

            // Tự động nhận diện nút Báo Cáo / btnReport
            var allSubmits = doc.DocumentNode.SelectNodes("//input[@type='submit' or @type='button'] | //button");
            if (allSubmits != null)
            {
                var btn = allSubmits.FirstOrDefault(b =>
                {
                    string v  = b.GetAttributeValue("value", "").ToLowerInvariant();
                    string text = b.InnerText.ToLowerInvariant();
                    string id = b.GetAttributeValue("id", "").ToLowerInvariant();
                    string n  = b.GetAttributeValue("name", "").ToLowerInvariant();
                    return v.Contains("báo") || v.Contains("xem") || text.Contains("báo") || text.Contains("xem") ||
                           id.Contains("bc") || id.Contains("report") || n.Contains("bc") || n.Contains("report") ||
                           id.Contains("btnreport") || n.Contains("btnreport");
                }) ?? allSubmits.FirstOrDefault();

                if (btn != null)
                {
                    _btnBaoCaoName  = btn.GetAttributeValue("name", "btnBaoCao");
                    _btnBaoCaoValue = btn.GetAttributeValue("value", "Báo Cáo");
                    if (string.IsNullOrEmpty(_btnBaoCaoValue)) _btnBaoCaoValue = "Báo Cáo";
                }
            }

            return (kyList, chiNhanhList);
        }

        // ════════════════════════════════════════════════════════════════════
        // 3. LẤY DỮ LIỆU CỦA 1 KỲ CỤ THỂ
        // ════════════════════════════════════════════════════════════════════
        public async Task<List<WebHuyRecord>> LayDuLieuMotKyAsync(
            KyOption ky, 
            string chiNhanhValue,
            LoaiBaoCaoWeb loai = LoaiBaoCaoWeb.HuyBo,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            string reportUrl = loai == LoaiBaoCaoWeb.KhoiPhuc ? URL_KHOI_PHUC : URL_HUY_BO;
            var getResp = await _client.GetAsync(reportUrl, ct);
            string html = await ReadAsStringUtf8Async(getResp, ct);
            var doc     = LoadHtml(html);

            var form = BuildForm(doc);

            // 1. Gán ô input text Kỳ (txtKYHD)
            if (!string.IsNullOrEmpty(_kyInputName))
                form[_kyInputName] = ky.Value;

            // 2. Quét thêm tất cả các key có thể liên quan tới kỳ trên form
            foreach (var key in form.Keys.ToList())
            {
                string kl = key.ToLowerInvariant();
                if (kl.Contains("kyhd") || kl.EndsWith("txtky") || kl.Contains("$txtky") || kl == "txtky")
                {
                    form[key] = ky.Value;
                }
            }

            // 3. Gán ô select nếu có
            if (!string.IsNullOrEmpty(_kySelectName))
                form[_kySelectName] = ky.Value;

            if (!string.IsNullOrEmpty(_chiNhanhName) && !string.IsNullOrEmpty(chiNhanhValue))
                form[_chiNhanhName] = chiNhanhValue;

            // Thêm các select khác đang hiển thị
            var allSelects = doc.DocumentNode.SelectNodes("//select");
            if (allSelects != null)
            {
                foreach (var sel in allSelects)
                {
                    string sname = sel.GetAttributeValue("name", "");
                    if (string.IsNullOrEmpty(sname) || sname == _kySelectName || sname == _chiNhanhName) continue;
                    var selected = sel.SelectSingleNode(".//option[@selected]");
                    string defVal = selected?.GetAttributeValue("value", "") ??
                                   sel.SelectSingleNode(".//option")?.GetAttributeValue("value", "") ?? "";
                    form[sname] = defVal;
                }
            }

            if (!string.IsNullOrEmpty(_btnBaoCaoName))
            {
                form["__EVENTTARGET"] = _btnBaoCaoName;
                form["__EVENTARGUMENT"] = "";
                form[_btnBaoCaoName] = _btnBaoCaoValue;
            }
            else
            {
                form["btnBaoCao"] = "Báo Cáo";
            }

            ct.ThrowIfCancellationRequested();
            var postResp = await _client.PostAsync(reportUrl, ToFormContent(form), ct);
            string resultHtml = await ReadAsStringUtf8Async(postResp, ct);

            return ParseTable(resultHtml, ky.Text, loai == LoaiBaoCaoWeb.KhoiPhuc ? LoaiSuKienKhachHang.KhoiPhuc : LoaiSuKienKhachHang.HuyBo);
        }

        // ════════════════════════════════════════════════════════════════════
        // 4. LẤY TOÀN BỘ DỮ LIỆU TRONG DANH SÁCH CÁC KỲ ĐƯỢC CHỌN
        // ════════════════════════════════════════════════════════════════════
        public async Task<(List<WebHuyRecord> Records, int TotalKy, int TotalUnique)> LayToanBoDuLieuAsync(
            List<KyOption> kyList,
            string chiNhanhValue,
            LoaiBaoCaoWeb loai = LoaiBaoCaoWeb.HuyBo,
            IProgress<(int Current, int Total, string Message)>? progress = null,
            CancellationToken ct = default)
        {
            var allRecords = new List<WebHuyRecord>();
            string loaiTen = loai == LoaiBaoCaoWeb.KhoiPhuc ? "khôi phục" : "hủy hợp đồng";

            for (int i = 0; i < kyList.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var ky = kyList[i];
                progress?.Report((i + 1, kyList.Count, $"⏳ Đang tải kỳ {ky.Text} ({i + 1}/{kyList.Count})..."));

                try
                {
                    var records = await LayDuLieuMotKyAsync(ky, chiNhanhValue, loai, ct);
                    allRecords.AddRange(records);
                    progress?.Report((i + 1, kyList.Count, $"✓ Kỳ {ky.Text}: Tìm thấy {records.Count} KH {loaiTen}"));

                    await Task.Delay(50, ct);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    progress?.Report((i + 1, kyList.Count, $"⚠ Kỳ {ky.Text} gặp lỗi: {ex.Message}"));
                }
            }

            // Lọc trùng theo Mã KH (giữ bản ghi có ngày kỳ mới nhất)
            var unique = allRecords
                .Where(r => !string.IsNullOrWhiteSpace(r.MaKH))
                .GroupBy(r => r.MaKH.Trim().ToUpperInvariant())
                .Select(g => g.OrderByDescending(x => x.NgayKy ?? DateTime.MinValue).First())
                .ToList();

            return (unique, kyList.Count, unique.Count);
        }

        // ════════════════════════════════════════════════════════════════════
        // 4.1. LẤY THAM SỐ & TẢI BÁO CÁO ĐỒNG HỒ ĐẾN HẠN KIỂM ĐỊNH TỪ WEB
        // ════════════════════════════════════════════════════════════════════
        public async Task<(List<ChiNhanhOption> ChiNhanhList, List<OptionItem> LoaiDHList, List<OptionItem> DuongKinhList, string DefaultNgayLap)> LayThamSoKiemDinhAsync()
        {
            var chiNhanhList = new List<ChiNhanhOption>();
            var loaiDHList = new List<OptionItem>();
            var duongKinhList = new List<OptionItem>();
            string defaultNgayLap = DateTime.Today.ToString("dd/MM/yyyy");

            var resp = await _client.GetAsync(URL_KIEM_DINH);
            string html = await ReadAsStringUtf8Async(resp);

            if (resp.RequestMessage?.RequestUri?.ToString().Contains("Login.aspx", StringComparison.OrdinalIgnoreCase) == true)
            {
                IsLoggedIn = false;
                throw new Exception("Phiên làm việc đã hết hạn hoặc tài khoản không có quyền truy cập trang này.");
            }

            var doc = LoadHtml(html);

            // 1. Quét Chi nhánh (ctl00$mainCPH$ddlKHUVUC)
            var selKhuVuc = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlKHUVUC') or contains(@id, 'ddlKHUVUC')]");
            if (selKhuVuc != null)
            {
                var opts = selKhuVuc.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        chiNhanhList.Add(new ChiNhanhOption { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 2. Quét Loại ĐH (ctl00$mainCPH$ddlLoaiDH)
            var selLoaiDH = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlLoaiDH') or contains(@id, 'ddlLoaiDH')]");
            if (selLoaiDH != null)
            {
                var opts = selLoaiDH.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        loaiDHList.Add(new OptionItem { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 3. Quét Đường kính (ctl00$mainCPH$ddlDuongKinh)
            var selDK = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlDuongKinh') or contains(@id, 'ddlDuongKinh')]");
            if (selDK != null)
            {
                var opts = selDK.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        duongKinhList.Add(new OptionItem { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 4. Quét Ngày lập (ctl00$mainCPH$txtNgaylap)
            var inpNgay = doc.DocumentNode.SelectSingleNode("//input[contains(@name, 'txtNgaylap') or contains(@id, 'txtNgaylap')]");
            if (inpNgay != null)
            {
                string v = inpNgay.GetAttributeValue("value", "").Trim();
                if (!string.IsNullOrEmpty(v)) defaultNgayLap = v;
            }

            return (chiNhanhList, loaiDHList, duongKinhList, defaultNgayLap);
        }

        // ════════════════════════════════════════════════════════════════════
        // 4.1B. LẤY THAM SỐ BÁO CÁO ĐỒNG HỒ ĐẾN HẠN KIỂM ĐỊNH TRONG THÁNG (2027)
        // ════════════════════════════════════════════════════════════════════
        public async Task<(List<ChiNhanhOption> ChiNhanhList, List<OptionItem> LoaiDHList, List<OptionItem> DuongKinhList, string DefaultNgayLap, string DefaultKy)> LayThamSoKiemDinhTrongThangAsync()
        {
            var chiNhanhList = new List<ChiNhanhOption>();
            var loaiDHList = new List<OptionItem>();
            var duongKinhList = new List<OptionItem>();
            string defaultNgayLap = DateTime.Today.ToString("dd/MM/yyyy");
            string defaultKy = "01/2027";

            var resp = await _client.GetAsync(URL_KIEM_DINH_TRONG_THANG);
            string html = await ReadAsStringUtf8Async(resp);

            if (resp.RequestMessage?.RequestUri?.ToString().Contains("Login.aspx", StringComparison.OrdinalIgnoreCase) == true)
            {
                IsLoggedIn = false;
                throw new Exception("Phiên làm việc đã hết hạn hoặc tài khoản không có quyền truy cập trang này.");
            }

            var doc = LoadHtml(html);

            // 1. Quét Chi nhánh (ctl00$mainCPH$ddlKHUVUC)
            var selKhuVuc = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlKHUVUC') or contains(@id, 'ddlKHUVUC')]");
            if (selKhuVuc != null)
            {
                var opts = selKhuVuc.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        chiNhanhList.Add(new ChiNhanhOption { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 2. Quét Loại ĐH (ctl00$mainCPH$ddlLoaiDH)
            var selLoaiDH = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlLoaiDH') or contains(@id, 'ddlLoaiDH')]");
            if (selLoaiDH != null)
            {
                var opts = selLoaiDH.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        loaiDHList.Add(new OptionItem { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 3. Quét Đường kính (ctl00$mainCPH$ddlDuongKinh)
            var selDK = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlDuongKinh') or contains(@id, 'ddlDuongKinh')]");
            if (selDK != null)
            {
                var opts = selDK.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        duongKinhList.Add(new OptionItem { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 4. Quét Ngày lập (ctl00$mainCPH$txtNgaylap)
            var inpNgay = doc.DocumentNode.SelectSingleNode("//input[contains(@name, 'txtNgaylap') or contains(@id, 'txtNgaylap')]");
            if (inpNgay != null)
            {
                string v = inpNgay.GetAttributeValue("value", "").Trim();
                if (!string.IsNullOrEmpty(v)) defaultNgayLap = v;
            }

            // 5. Quét Kỳ (ctl00$mainCPH$txtKYHD)
            var inpKy = doc.DocumentNode.SelectSingleNode("//input[contains(@name, 'txtKYHD') or contains(@id, 'txtKYHD')]");
            if (inpKy != null)
            {
                string v = inpKy.GetAttributeValue("value", "").Trim();
                if (!string.IsNullOrEmpty(v)) defaultKy = v;
            }

            return (chiNhanhList, loaiDHList, duongKinhList, defaultNgayLap, defaultKy);
        }

        /// <summary>
        /// Tải báo cáo kiểm định của 1 kỳ (tháng) từ trang DanhSachKHDenHanKiemDinhTrongThang.aspx
        /// </summary>
        public async Task<(byte[]? FileBytes, string FileExt, List<CustomerMeter> Meters)> TaiBaoCaoKiemDinhTrongThangMotKyAsync(
            string ky,
            string chiNhanhValue,
            string loaiDHValue,
            string duongKinhValue,
            DateTime ngayLap,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var getResp = await _client.GetAsync(URL_KIEM_DINH_TRONG_THANG, ct);
            string getHtml = await ReadAsStringUtf8Async(getResp, ct);
            var doc = LoadHtml(getHtml);

            var form = BuildForm(doc);

            // Gán các trường tìm kiếm theo tiêu chí
            form["ctl00$mainCPH$ddlKHUVUC"] = string.IsNullOrEmpty(chiNhanhValue) ? "%" : chiNhanhValue;
            form["ctl00$mainCPH$ddlLoaiDH"] = string.IsNullOrEmpty(loaiDHValue) ? "%" : loaiDHValue;
            form["ctl00$mainCPH$ddlDuongKinh"] = string.IsNullOrEmpty(duongKinhValue) ? "%" : duongKinhValue;
            form["ctl00$mainCPH$txtNgaylap"] = ngayLap.ToString("dd/MM/yyyy");
            form["ctl00$mainCPH$txtKYHD"] = ky;

            foreach (var key in form.Keys.ToList())
            {
                string kl = key.ToLowerInvariant();
                if (kl.Contains("ddlkhuvuc")) form[key] = string.IsNullOrEmpty(chiNhanhValue) ? "%" : chiNhanhValue;
                else if (kl.Contains("ddlloaidh")) form[key] = string.IsNullOrEmpty(loaiDHValue) ? "%" : loaiDHValue;
                else if (kl.Contains("ddlduongkinh")) form[key] = string.IsNullOrEmpty(duongKinhValue) ? "%" : duongKinhValue;
                else if (kl.Contains("txtngaylap")) form[key] = ngayLap.ToString("dd/MM/yyyy");
                else if (kl.Contains("txtkyhd")) form[key] = ky;
            }

            form["ctl00$mainCPH$btnBaoCao"] = "Báo Cáo";
            form["__EVENTTARGET"] = "ctl00$mainCPH$btnBaoCao";
            form["__EVENTARGUMENT"] = "";

            ct.ThrowIfCancellationRequested();

            var postResp = await _client.PostAsync(URL_KIEM_DINH_TRONG_THANG, ToFormContent(form), ct);
            string postHtml = await ReadAsStringUtf8Async(postResp, ct);

            var exportMatch = Regex.Match(postHtml, @"ExportUrlBase"":""([^""]*)""");
            if (!exportMatch.Success)
            {
                // Kiểm tra xem có phải không có dữ liệu cho tháng này không
                var lblMsg = Regex.Match(postHtml, @"id=""lblMessage""[^>]*>(.*?)</span>", RegexOptions.Singleline);
                string msgText = lblMsg.Success ? ChuanHoaChuoi(lblMsg.Groups[1].Value) : "";
                if (msgText.Contains("không", StringComparison.OrdinalIgnoreCase) || 
                    postHtml.Contains("Không có dữ liệu", StringComparison.OrdinalIgnoreCase))
                {
                    return (null, "", new List<CustomerMeter>());
                }
                // Nếu trang hiển thị không có kết quả
                return (null, "", new List<CustomerMeter>());
            }

            string exportBase = exportMatch.Groups[1].Value.Replace(@"\u0026", "&");
            byte[]? fileBytes = null;
            string fileExt = ".xlsx";

            // 1. Thử tải EXCELOPENXML (.xlsx)
            try
            {
                string urlXlsx = BASE_URL + exportBase + "EXCELOPENXML";
                var respXlsx = await _client.GetAsync(urlXlsx, ct);
                if (respXlsx.IsSuccessStatusCode)
                {
                    byte[] b = await respXlsx.Content.ReadAsByteArrayAsync(ct);
                    if (b.Length > 0 && b[0] == 'P' && b[1] == 'K')
                    {
                        fileBytes = b;
                        fileExt = ".xlsx";
                    }
                }
            }
            catch {}

            // 2. Fallback sang định dạng Excel thông thường (.xls)
            if (fileBytes == null)
            {
                string urlXls = BASE_URL + exportBase + "Excel";
                var respXls = await _client.GetAsync(urlXls, ct);
                if (respXls.IsSuccessStatusCode)
                {
                    byte[] b = await respXls.Content.ReadAsByteArrayAsync(ct);
                    if (b.Length > 0)
                    {
                        fileBytes = b;
                        fileExt = (b[0] == 'P' && b[1] == 'K') ? ".xlsx" : ".xls";
                    }
                }
            }

            if (fileBytes == null || fileBytes.Length == 0)
            {
                return (null, "", new List<CustomerMeter>());
            }

            // Lưu tạm ra file để đọc danh sách đồng hồ
            string tempFile = Path.Combine(Path.GetTempPath(), $"kiemdinh_{ky.Replace("/", "_")}_{Guid.NewGuid():N}{fileExt}");
            await File.WriteAllBytesAsync(tempFile, fileBytes, ct);

            List<CustomerMeter> meters;
            try
            {
                meters = ExcelService.DocFileExcel(tempFile);
            }
            finally
            {
                try { File.Delete(tempFile); } catch {}
            }

            return (fileBytes, fileExt, meters);
        }

        /// <summary>
        /// Quét từng tháng từ web CRM (DanhSachKHDenHanKiemDinhTrongThang.aspx), gộp tất cả các tháng lại thành 1 file Excel duy nhất
        /// </summary>
        public async Task<(string FilePath, int MeterCount, List<CustomerMeter> AllMeters)> TaiBaoCaoKiemDinhNhieuThangAsync(
            List<string> kyList,
            string chiNhanhValue,
            string loaiDHValue,
            string duongKinhValue,
            DateTime ngayLap,
            IProgress<(int Current, int Total, string Message, int MeterCount)>? progress = null,
            CancellationToken ct = default)
        {
            var allMeters = new List<CustomerMeter>();
            var seenMaKH = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < kyList.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                string ky = kyList[i];
                progress?.Report((i + 1, kyList.Count, $"⏳ Đang quét tháng {ky} ({i + 1}/{kyList.Count})...", allMeters.Count));

                try
                {
                    var (bytes, ext, meters) = await TaiBaoCaoKiemDinhTrongThangMotKyAsync(
                        ky, chiNhanhValue, loaiDHValue, duongKinhValue, ngayLap, ct);

                    int countThang = 0;
                    if (meters != null && meters.Count > 0)
                    {
                        foreach (var m in meters)
                        {
                            if (string.IsNullOrWhiteSpace(m.MaKH)) continue;
                            if (seenMaKH.Add(m.MaKH.Trim()))
                            {
                                allMeters.Add(m);
                                countThang++;
                            }
                        }
                    }

                    progress?.Report((i + 1, kyList.Count, $"✓ Tháng {ky}: Tìm thấy {meters?.Count ?? 0} ĐH (+{countThang} ĐH mới, Tổng: {allMeters.Count})", allMeters.Count));
                    await Task.Delay(50, ct);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    progress?.Report((i + 1, kyList.Count, $"⚠ Tháng {ky} gặp lỗi: {ex.Message}", allMeters.Count));
                }
            }

            // Đánh lại số thứ tự STT
            for (int i = 0; i < allMeters.Count; i++)
            {
                allMeters[i].STT = i + 1;
            }

            // Lưu file Excel gộp vào Downloads hoặc Temp
            string saveDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (!Directory.Exists(saveDir))
            {
                saveDir = Path.GetTempPath();
            }

            string kyBatDau = kyList.FirstOrDefault()?.Replace("/", "_") ?? "2027";
            string kyKetThuc = kyList.LastOrDefault()?.Replace("/", "_") ?? "2027";
            string fileName = $"DanhSachKhachHangDenHanTDHKD_2027_{kyBatDau}_den_{kyKetThuc}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string targetPath = Path.Combine(saveDir, fileName);

            ExcelService.LuuDanhSachDongHoGop(targetPath, allMeters, $"DANH SÁCH ĐỒNG HỒ NƯỚC ĐẾN HẠN KIỂM ĐỊNH NĂM 2027 ({kyList.FirstOrDefault()} - {kyList.LastOrDefault()})");

            return (targetPath, allMeters.Count, allMeters);
        }

        public async Task<(string FilePath, int MeterCount)> TaiBaoCaoKiemDinhAsync(
            string chiNhanhValue,
            string loaiDHValue,
            string duongKinhValue,
            DateTime ngayLap,
            IProgress<string>? progress = null,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            progress?.Report("🌐 Đang kết nối tới trang báo cáo kiểm định...");

            var getResp = await _client.GetAsync(URL_KIEM_DINH, ct);
            string getHtml = await ReadAsStringUtf8Async(getResp, ct);
            var doc = LoadHtml(getHtml);

            var form = BuildForm(doc);

            // Gán các trường tìm kiếm theo tiêu chí người dùng
            form["ctl00$mainCPH$ddlKHUVUC"] = string.IsNullOrEmpty(chiNhanhValue) ? "%" : chiNhanhValue;
            form["ctl00$mainCPH$ddlLoaiDH"] = string.IsNullOrEmpty(loaiDHValue) ? "%" : loaiDHValue;
            form["ctl00$mainCPH$ddlDuongKinh"] = string.IsNullOrEmpty(duongKinhValue) ? "%" : duongKinhValue;
            form["ctl00$mainCPH$txtNgaylap"] = ngayLap.ToString("dd/MM/yyyy");

            foreach (var key in form.Keys.ToList())
            {
                string kl = key.ToLowerInvariant();
                if (kl.Contains("ddlkhuvuc")) form[key] = string.IsNullOrEmpty(chiNhanhValue) ? "%" : chiNhanhValue;
                else if (kl.Contains("ddlloaidh")) form[key] = string.IsNullOrEmpty(loaiDHValue) ? "%" : loaiDHValue;
                else if (kl.Contains("ddlduongkinh")) form[key] = string.IsNullOrEmpty(duongKinhValue) ? "%" : duongKinhValue;
                else if (kl.Contains("txtngaylap")) form[key] = ngayLap.ToString("dd/MM/yyyy");
            }

            form["__EVENTTARGET"] = "ctl00$mainCPH$btnBaoCao";
            form["__EVENTARGUMENT"] = "";

            progress?.Report($"⏳ Đang gửi yêu cầu lọc báo cáo (Chi nhánh: {chiNhanhValue}, Ngày: {ngayLap:dd/MM/yyyy}, Loại ĐH: {loaiDHValue}, ĐK: {duongKinhValue})...");
            ct.ThrowIfCancellationRequested();

            var postResp = await _client.PostAsync(URL_KIEM_DINH, ToFormContent(form), ct);
            string postHtml = await ReadAsStringUtf8Async(postResp, ct);

            progress?.Report("⏳ Đang phân tích kết quả báo cáo từ máy chủ...");
            var exportMatch = Regex.Match(postHtml, @"ExportUrlBase"":""([^""]*)""");
            if (!exportMatch.Success)
            {
                var lblMsg = Regex.Match(postHtml, @"id=""lblMessage""[^>]*>(.*?)</span>", RegexOptions.Singleline);
                if (lblMsg.Success && !string.IsNullOrWhiteSpace(lblMsg.Groups[1].Value))
                {
                    throw new Exception("Hệ thống CRM phản hồi: " + ChuanHoaChuoi(lblMsg.Groups[1].Value));
                }
                throw new Exception("Không tìm thấy đường dẫn xuất dữ liệu báo cáo (ExportUrlBase) từ hệ thống CRM.");
            }

            string exportBase = exportMatch.Groups[1].Value.Replace(@"\u0026", "&");
            progress?.Report("⬇ Đang tải file Excel từ máy chủ EOS-CRM...");

            byte[]? fileBytes = null;
            string fileExt = ".xlsx";

            // 1. Thử tải định dạng EXCELOPENXML (.xlsx)
            try
            {
                string urlXlsx = BASE_URL + exportBase + "EXCELOPENXML";
                var respXlsx = await _client.GetAsync(urlXlsx, ct);
                if (respXlsx.IsSuccessStatusCode)
                {
                    byte[] b = await respXlsx.Content.ReadAsByteArrayAsync(ct);
                    if (b.Length > 0 && b[0] == 'P' && b[1] == 'K')
                    {
                        fileBytes = b;
                        fileExt = ".xlsx";
                    }
                }
            }
            catch {}

            // 2. Fallback sang định dạng Excel thông thường
            if (fileBytes == null)
            {
                string urlXls = BASE_URL + exportBase + "Excel";
                var respXls = await _client.GetAsync(urlXls, ct);
                if (respXls.IsSuccessStatusCode)
                {
                    byte[] b = await respXls.Content.ReadAsByteArrayAsync(ct);
                    if (b.Length > 0)
                    {
                        fileBytes = b;
                        fileExt = (b[0] == 'P' && b[1] == 'K') ? ".xlsx" : ".xls";
                    }
                }
            }

            if (fileBytes == null || fileBytes.Length == 0)
            {
                throw new Exception("Không thể tải file Excel kết quả từ máy chủ CRM.");
            }

            // Lưu file vào thư mục Downloads hoặc Temp
            string saveDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (!Directory.Exists(saveDir))
            {
                saveDir = Path.GetTempPath();
            }

            string fileName = $"DanhSachKhachHangDenHanTDHKD_{DateTime.Now:yyyyMMdd_HHmmss}{fileExt}";
            string targetPath = Path.Combine(saveDir, fileName);
            await File.WriteAllBytesAsync(targetPath, fileBytes, ct);

            progress?.Report($"💾 Đã lưu file: {fileName} ({fileBytes.Length:N0} bytes)");
            progress?.Report("📊 Đang đọc và kiểm tra danh sách đồng hồ từ file...");

            var meters = ExcelService.DocFileExcel(targetPath);
            progress?.Report($"✓ Hoàn tất! Đã trích xuất thành công {meters.Count:N0} đồng hồ.");

            return (targetPath, meters.Count);
        }

        // ════════════════════════════════════════════════════════════════════
        // 4.2. LẤY THAM SỐ & TẢI DANH SÁCH KHÁCH HÀNG CÒN HIỆU LỰC TỪ WEB
        // ════════════════════════════════════════════════════════════════════
        public async Task<(List<ChiNhanhOption> ChiNhanhList, List<OptionItem> LoaiKHList, string DefaultNgayLap)> LayThamSoDanhSachKHAsync()
        {
            var chiNhanhList = new List<ChiNhanhOption>();
            var loaiKHList = new List<OptionItem>();
            string defaultNgayLap = DateTime.Today.ToString("dd/MM/yyyy");

            var resp = await _client.GetAsync(URL_DANH_SACH_KH);
            string html = await ReadAsStringUtf8Async(resp);

            if (resp.RequestMessage?.RequestUri?.ToString().Contains("Login.aspx", StringComparison.OrdinalIgnoreCase) == true)
            {
                IsLoggedIn = false;
                throw new Exception("Phiên làm việc đã hết hạn hoặc tài khoản không có quyền truy cập trang này.");
            }

            var doc = LoadHtml(html);

            // 1. Quét Chi nhánh (ctl00$mainCPH$ddlKHUVUC)
            var selKhuVuc = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlKHUVUC') or contains(@id, 'ddlKHUVUC')]");
            if (selKhuVuc != null)
            {
                var opts = selKhuVuc.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        chiNhanhList.Add(new ChiNhanhOption { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 2. Quét Loại khách hàng (ctl00$mainCPH$ddlLKH)
            var selLKH = doc.DocumentNode.SelectSingleNode("//select[contains(@name, 'ddlLKH') or contains(@id, 'ddlLKH')]");
            if (selLKH != null)
            {
                var opts = selLKH.SelectNodes(".//option");
                if (opts != null)
                {
                    foreach (var opt in opts)
                    {
                        string v = opt.GetAttributeValue("value", "").Trim();
                        string t = ChuanHoaChuoi(opt.InnerText);
                        loaiKHList.Add(new OptionItem { Value = v, Text = string.IsNullOrEmpty(t) ? v : t });
                    }
                }
            }

            // 3. Quét Ngày lập (ctl00$mainCPH$txtNgayLap)
            var inpNgay = doc.DocumentNode.SelectSingleNode("//input[contains(@name, 'txtNgayLap') or contains(@id, 'txtNgayLap')]");
            if (inpNgay != null)
            {
                string v = inpNgay.GetAttributeValue("value", "").Trim();
                if (!string.IsNullOrEmpty(v)) defaultNgayLap = v;
            }

            return (chiNhanhList, loaiKHList, defaultNgayLap);
        }

        public async Task<(string FilePath, int CustomerCount)> TaiBaoCaoDanhSachKHAsync(
            string chiNhanhValue,
            string loaiKHValue,
            DateTime ngayLap,
            IProgress<string>? progress = null,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            progress?.Report("🌐 Đang kết nối tới trang Báo cáo Danh sách khách hàng...");

            var getResp = await _client.GetAsync(URL_DANH_SACH_KH, ct);
            string getHtml = await ReadAsStringUtf8Async(getResp, ct);
            var doc = LoadHtml(getHtml);

            var form = BuildForm(doc);

            // Gán các trường lọc
            form["ctl00$mainCPH$ddlKHUVUC"] = string.IsNullOrEmpty(chiNhanhValue) ? "%" : chiNhanhValue;
            form["ctl00$mainCPH$ddlLKH"] = string.IsNullOrEmpty(loaiKHValue) ? "%" : loaiKHValue;
            form["ctl00$mainCPH$ddlQUAN"] = "%";
            form["ctl00$mainCPH$txtNgayLap"] = ngayLap.ToString("dd/MM/yyyy");

            foreach (var key in form.Keys.ToList())
            {
                string kl = key.ToLowerInvariant();
                if (kl.Contains("ddlkhuvuc")) form[key] = string.IsNullOrEmpty(chiNhanhValue) ? "%" : chiNhanhValue;
                else if (kl.Contains("ddllkh")) form[key] = string.IsNullOrEmpty(loaiKHValue) ? "%" : loaiKHValue;
                else if (kl.Contains("txtngaylap")) form[key] = ngayLap.ToString("dd/MM/yyyy");
            }

            form["__EVENTTARGET"] = "ctl00$mainCPH$btnReport";
            form["__EVENTARGUMENT"] = "";

            progress?.Report($"⏳ Đang gửi yêu cầu báo cáo KH (Chi nhánh: {chiNhanhValue}, Loại KH: {loaiKHValue}, Ngày: {ngayLap:dd/MM/yyyy})...");
            ct.ThrowIfCancellationRequested();

            var postResp = await _client.PostAsync(URL_DANH_SACH_KH, ToFormContent(form), ct);
            string postHtml = await ReadAsStringUtf8Async(postResp, ct);

            progress?.Report("⏳ Đang phân tích kết quả báo cáo từ máy chủ...");
            var exportMatch = Regex.Match(postHtml, @"ExportUrlBase"":""([^""]*)""");
            if (!exportMatch.Success)
            {
                var lblMsg = Regex.Match(postHtml, @"id=""lblMessage""[^>]*>(.*?)</span>", RegexOptions.Singleline);
                if (lblMsg.Success && !string.IsNullOrWhiteSpace(lblMsg.Groups[1].Value))
                {
                    throw new Exception("Hệ thống CRM phản hồi: " + ChuanHoaChuoi(lblMsg.Groups[1].Value));
                }
                throw new Exception("Không tìm thấy đường dẫn xuất dữ liệu báo cáo (ExportUrlBase) từ hệ thống CRM.");
            }

            string exportBase = exportMatch.Groups[1].Value.Replace(@"\u0026", "&");
            progress?.Report("⬇ Đang tải file Excel Danh sách khách hàng từ máy chủ EOS-CRM...");

            byte[]? fileBytes = null;
            string fileExt = ".xlsx";

            // 1. Thử tải định dạng EXCELOPENXML (.xlsx)
            try
            {
                string urlXlsx = BASE_URL + exportBase + "EXCELOPENXML";
                var respXlsx = await _client.GetAsync(urlXlsx, ct);
                if (respXlsx.IsSuccessStatusCode)
                {
                    byte[] b = await respXlsx.Content.ReadAsByteArrayAsync(ct);
                    if (b.Length > 0 && b[0] == 'P' && b[1] == 'K')
                    {
                        fileBytes = b;
                        fileExt = ".xlsx";
                    }
                }
            }
            catch {}

            // 2. Fallback sang định dạng Excel thông thường
            if (fileBytes == null)
            {
                string urlXls = BASE_URL + exportBase + "Excel";
                var respXls = await _client.GetAsync(urlXls, ct);
                if (respXls.IsSuccessStatusCode)
                {
                    byte[] b = await respXls.Content.ReadAsByteArrayAsync(ct);
                    if (b.Length > 0)
                    {
                        fileBytes = b;
                        fileExt = (b[0] == 'P' && b[1] == 'K') ? ".xlsx" : ".xls";
                    }
                }
            }

            if (fileBytes == null || fileBytes.Length == 0)
            {
                throw new Exception("Không thể tải file Excel kết quả từ máy chủ CRM.");
            }

            // Lưu file vào thư mục Downloads hoặc Temp
            string saveDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (!Directory.Exists(saveDir))
            {
                saveDir = Path.GetTempPath();
            }

            string fileName = $"DanhSachKhachHang_{DateTime.Now:yyyyMMdd_HHmmss}{fileExt}";
            string targetPath = Path.Combine(saveDir, fileName);
            await File.WriteAllBytesAsync(targetPath, fileBytes, ct);

            progress?.Report($"💾 Đã lưu file: {fileName} ({fileBytes.Length:N0} bytes)");
            progress?.Report("📊 Đang đọc và đối chiếu danh sách khách hàng hiệu lực...");

            var activeDict = ExcelService.DocDanhSachKhachHangHieuLuc(targetPath);
            progress?.Report($"✓ Hoàn tất! Đã trích xuất thành công {activeDict.Count:N0} khách hàng hiệu lực.");

            return (targetPath, activeDict.Count);
        }

        // ════════════════════════════════════════════════════════════════════
        // 5. BÓC TÁCH BẢNG DỮ LIỆU HTML
        // ════════════════════════════════════════════════════════════════════
        private static List<WebHuyRecord> ParseTable(string html, string kyLabel, LoaiSuKienKhachHang loai = LoaiSuKienKhachHang.HuyBo)
        {
            var records = new List<WebHuyRecord>();
            if (string.IsNullOrWhiteSpace(html)) return records;

            var doc = LoadHtml(html);
            var tables = doc.DocumentNode.SelectNodes("//table");
            if (tables == null || tables.Count == 0) return records;

            var codeRegex = new Regex(@"^[A-Za-z]{1,4}\d{4,9}$|^\d{6,10}$", RegexOptions.Compiled);

            foreach (var table in tables)
            {
                // Chỉ lấy các dòng con trực tiếp của bảng hiện tại để tránh lỗi bóc tách lặp các dòng của bảng con trong ReportViewer
                var trs = table.SelectNodes("./tr | ./tbody/tr");
                if (trs == null || trs.Count < 2) continue;

                int headerRowIdx = -1;
                int colMaKH = -1;
                int colTenKH = -1;
                int colDiaChi = -1;
                int colKyHuy = -1;
                int colLyDo = -1;

                // Quét tìm dòng tiêu đề
                for (int r = 0; r < Math.Min(15, trs.Count); r++)
                {
                    var ths = trs[r].SelectNodes("./th | ./td");
                    if (ths == null || ths.Count < 3) continue;

                    for (int c = 0; c < ths.Count; c++)
                    {
                        string text = ChuanHoaChuoi(ths[c].InnerText).ToLowerInvariant();
                        if (text.Contains("ma kh") || text == "ma kh" || text.Contains("makh") || text.Contains("mã kh") ||
                            text.Contains("mã khách") || text.Contains("ma khach") || text.Contains("mã đối tượng") ||
                            text.Contains("mã hđ") || text.Contains("ma hop dong") || text.Contains("hợp đồng"))
                            colMaKH = c;
                        else if (text.Contains("ten kh") || text.Contains("ten khach") || text.Contains("họ tên") ||
                                 text.Contains("tên kh") || text.Contains("tên khách hàng") || text.Contains("ho ten"))
                            colTenKH = c;
                        else if (text.Contains("dia chi") || text.Contains("địa chỉ"))
                            colDiaChi = c;
                        else if (text.Contains("ky") || text.Contains("kỳ") || text.Contains("ngày") || text.Contains("ngay"))
                            colKyHuy = c;
                        else if (text.Contains("ly do") || text.Contains("lý do") || text.Contains("nguyen nhan") || text.Contains("nguyên nhân"))
                            colLyDo = c;
                    }

                    if (colMaKH != -1)
                    {
                        headerRowIdx = r;
                        break;
                    }
                }

                if (headerRowIdx != -1)
                {
                    var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    for (int r = headerRowIdx + 1; r < trs.Count; r++)
                    {
                        var tds = trs[r].SelectNodes("./td");
                        if (tds == null || tds.Count <= colMaKH) continue;

                        string maKH = ChuanHoaChuoi(tds[colMaKH].InnerText);
                        if (string.IsNullOrWhiteSpace(maKH) || !codeRegex.IsMatch(maKH))
                            continue;

                        if (maKH.Contains("Tổng") || maKH.Contains("Cộng") || maKH.Contains("Số lượng"))
                            continue;

                        if (seenCodes.Contains(maKH))
                            continue;
                        seenCodes.Add(maKH);

                        string tenKH  = colTenKH >= 0 && colTenKH < tds.Count ? ChuanHoaChuoi(tds[colTenKH].InnerText) : "";
                        string diaChi = colDiaChi >= 0 && colDiaChi < tds.Count ? ChuanHoaChuoi(tds[colDiaChi].InnerText) : "";
                        string kyHuy  = colKyHuy >= 0 && colKyHuy < tds.Count ? ChuanHoaChuoi(tds[colKyHuy].InnerText) : kyLabel;
                        if (string.IsNullOrEmpty(kyHuy)) kyHuy = kyLabel;
                        string lyDo   = colLyDo >= 0 && colLyDo < tds.Count ? ChuanHoaChuoi(tds[colLyDo].InnerText) : "";

                        records.Add(new WebHuyRecord
                        {
                            MaKH    = maKH,
                            TenKH   = tenKH,
                            DiaChi  = diaChi,
                            KyHuy   = kyHuy,
                            LyDoHuy = lyDo,
                            NgayKy  = CustomerHistoryEvent.ParseKyOrDate(kyHuy),
                            Loai    = loai
                        });
                    }

                    if (records.Count > 0) return records;
                }

                // Fallback: Quét tìm tất cả các dòng có ô khớp định dạng mã khách hàng
                var fallbackSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int r = 0; r < trs.Count; r++)
                {
                    var tds = trs[r].SelectNodes("./td");
                    if (tds == null || tds.Count < 3) continue;

                    for (int c = 0; c < tds.Count; c++)
                    {
                        string val = ChuanHoaChuoi(tds[c].InnerText);
                        if (codeRegex.IsMatch(val) && !fallbackSeen.Contains(val))
                        {
                            fallbackSeen.Add(val);
                            string tenKH  = c + 1 < tds.Count ? ChuanHoaChuoi(tds[c + 1].InnerText) : "";
                            string diaChi = c + 2 < tds.Count ? ChuanHoaChuoi(tds[c + 2].InnerText) : "";
                            string lyDo   = c + 4 < tds.Count ? ChuanHoaChuoi(tds[c + 4].InnerText) : "";

                            records.Add(new WebHuyRecord
                            {
                                MaKH    = val,
                                TenKH   = tenKH,
                                DiaChi  = diaChi,
                                KyHuy   = kyLabel,
                                LyDoHuy = lyDo
                            });
                            break;
                        }
                    }
                }

                if (records.Count > 0) return records;
            }

            return records;
        }

        // ════════════════════════════════════════════════════════════════════
        // 6. HELPER: LỌC DANH SÁCH KỲ THEO KHOẢNG CHỌN
        // ════════════════════════════════════════════════════════════════════
        public static List<KyOption> LocKyTheoKhoang(
            List<KyOption> allKy, KyOption fromKy, KyOption toKy)
        {
            if (allKy == null || allKy.Count == 0) return new List<KyOption>();
            if (fromKy == null || toKy == null) return allKy;

            int fromIdx = allKy.IndexOf(fromKy);
            int toIdx   = allKy.IndexOf(toKy);

            if (fromIdx != -1 && toIdx != -1)
            {
                int start = Math.Min(fromIdx, toIdx);
                int end   = Math.Max(fromIdx, toIdx);
                return allKy.Skip(start).Take(end - start + 1).ToList();
            }

            if (fromKy.Year > 0 && toKy.Year > 0)
            {
                int fromNum = fromKy.Year * 100 + fromKy.Month;
                int toNum   = toKy.Year * 100 + toKy.Month;
                int startNum = Math.Min(fromNum, toNum);
                int endNum   = Math.Max(fromNum, toNum);

                return allKy.Where(k =>
                {
                    int kNum = k.Year * 100 + k.Month;
                    return kNum >= startNum && kNum <= endNum;
                }).ToList();
            }

            return allKy;
        }

        public static (int Month, int Year) TrichXuatThangNam(string text, string value)
        {
            string[] candidates = { text, value };
            foreach (var s in candidates)
            {
                if (string.IsNullOrWhiteSpace(s)) continue;

                // Khớp định dạng: "Kỳ 01/2026", "Tháng 10/2026", "10/2026", "01 - 2026", v.v.
                var m = Regex.Match(s, @"(?:kỳ|tháng)?\s*(\d{1,2})\s*[/_\-\s]\s*(\d{4})", RegexOptions.IgnoreCase);
                if (m.Success && int.TryParse(m.Groups[1].Value, out int mo) && int.TryParse(m.Groups[2].Value, out int yr))
                {
                    if (mo >= 1 && mo <= 12 && yr >= 2000 && yr <= 2100) return (mo, yr);
                }

                // Khớp định dạng ngược: "2026/10", "2026 - 10"
                m = Regex.Match(s, @"\b(\d{4})\s*[/_\-\s]\s*(\d{1,2})\b");
                if (m.Success && int.TryParse(m.Groups[1].Value, out int yr2) && int.TryParse(m.Groups[2].Value, out int mo2))
                {
                    if (mo2 >= 1 && mo2 <= 12 && yr2 >= 2000 && yr2 <= 2100) return (mo2, yr2);
                }

                // Khớp định dạng 6 chữ số liền: "202610" hoặc "102026"
                m = Regex.Match(s, @"\b(\d{6})\b");
                if (m.Success)
                {
                    string digits = m.Groups[1].Value;
                    if (int.TryParse(digits.Substring(0, 4), out int y3) && int.TryParse(digits.Substring(4, 2), out int m3))
                    {
                        if (y3 >= 2000 && y3 <= 2100 && m3 >= 1 && m3 <= 12) return (m3, y3);
                    }
                    if (int.TryParse(digits.Substring(0, 2), out int m4) && int.TryParse(digits.Substring(2, 4), out int y4))
                    {
                        if (y4 >= 2000 && y4 <= 2100 && m4 >= 1 && m4 <= 12) return (m4, y4);
                    }
                }
            }
            return (0, 0);
        }

        // ════════════════════════════════════════════════════════════════════
        // 7. XỬ LÝ UNICODE & BỘ ĐỆM UTF-8
        // ════════════════════════════════════════════════════════════════════
        private static async Task<string> ReadAsStringUtf8Async(HttpResponseMessage response, CancellationToken ct = default)
        {
            byte[] bytes = await response.Content.ReadAsByteArrayAsync(ct);
            if (bytes == null || bytes.Length == 0) return "";

            // Thử nhận diện charset từ header hoặc meta tag
            Encoding? enc = null;
            string? headerCharset = response.Content.Headers.ContentType?.CharSet?.Trim('\"', '\'');
            if (!string.IsNullOrEmpty(headerCharset))
            {
                try { enc = Encoding.GetEncoding(headerCharset); }
                catch {}
            }

            if (enc == null)
            {
                // Quét 1024 bytes đầu tìm meta charset
                string head = Encoding.ASCII.GetString(bytes, 0, Math.Min(bytes.Length, 1024));
                var match = Regex.Match(head, @"charset\s*=\s*[""']?([a-zA-Z0-9_-]+)", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    try { enc = Encoding.GetEncoding(match.Groups[1].Value); }
                    catch {}
                }
            }

            enc ??= Encoding.UTF8;
            string text = enc.GetString(bytes);

            return SuaLoiFontMojibake(text);
        }

        public static string ChuanHoaChuoi(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            string s = WebUtility.HtmlDecode(text).Trim();
            if (s.Contains("&")) s = WebUtility.HtmlDecode(s).Trim();
            s = s.Replace('\u00A0', ' '); // Chuyển non-breaking space (&nbsp;) thành khoảng trắng chuẩn
            s = Regex.Replace(s, @"\s+", " ").Trim();
            s = SuaLoiFontMojibake(s);
            return s;
        }

        public static string SuaLoiFontMojibake(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            // Nhận diện các mẫu lỗi điển hình khi UTF-8 tiếng Việt bị decode nhầm bằng Windows-1252 hoặc ISO-8859-1
            bool coDauHieu = text.Contains("Ã") || text.Contains("Ä") || text.Contains("áº") ||
                             text.Contains("á»") || text.Contains("Â") || text.Contains("Æ¡") ||
                             text.Contains("Æ°") || text.Contains("Å©") || text.Contains("á»£") ||
                             text.Contains("á»‘") || text.Contains("á»™") || text.Contains("á»…") ||
                             text.Contains("á» ") || text.Contains("áº£") || text.Contains("áº¡") ||
                             text.Contains("Ä‘") || text.Contains("Ä\u0091") || text.Contains("Ä\u0090");

            if (coDauHieu)
            {
                // Thử giải mã ngược qua Windows-1252 (chuẩn phổ biến của IIS / Windows Server)
                try
                {
                    Encoding enc1252;
                    try { enc1252 = Encoding.GetEncoding(1252); }
                    catch { enc1252 = Encoding.Latin1; }

                    byte[] b1252 = enc1252.GetBytes(text);
                    string rec1252 = Encoding.UTF8.GetString(b1252);
                    if (!rec1252.Contains('\uFFFD') && !rec1252.Contains("Ã") && !rec1252.Contains("áº") && !rec1252.Contains("á»"))
                    {
                        return rec1252;
                    }
                }
                catch {}

                // Thử giải mã ngược qua ISO-8859-1 (Latin1)
                try
                {
                    byte[] bLatin1 = Encoding.Latin1.GetBytes(text);
                    string recLatin1 = Encoding.UTF8.GetString(bLatin1);
                    if (!recLatin1.Contains('\uFFFD') && !recLatin1.Contains("Ã") && !recLatin1.Contains("áº") && !recLatin1.Contains("á»"))
                    {
                        return recLatin1;
                    }
                }
                catch {}
            }
            return text;
        }

        private static HtmlDocument LoadHtml(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            return doc;
        }

        private static Dictionary<string, string> BuildForm(HtmlDocument doc)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var inputs = doc.DocumentNode.SelectNodes("//input[not(@type='submit') and not(@type='button') and not(@type='image') and not(@type='reset')]");
            if (inputs != null)
            {
                foreach (var inp in inputs)
                {
                    string n = inp.GetAttributeValue("name", "");
                    string v = inp.GetAttributeValue("value", "");
                    if (!string.IsNullOrEmpty(n))
                        dict[n] = v;
                }
            }
            return dict;
        }

        private static FormUrlEncodedContent ToFormContent(Dictionary<string, string> form)
            => new FormUrlEncodedContent(form.Select(kv => new KeyValuePair<string, string>(kv.Key, kv.Value)));

        /// <summary>
        /// Phân tích chuỗi kỳ (ví dụ "10/2026", "05/2026") thành mốc DateTime để sắp xếp chính xác từ mới nhất đến cũ nhất
        /// </summary>
        public static DateTime ParseKyToDate(string? kyText)
        {
            if (string.IsNullOrWhiteSpace(kyText)) return DateTime.MinValue;
            var m = Regex.Match(kyText, @"(\d{1,2})/(\d{4})");
            if (m.Success && int.TryParse(m.Groups[1].Value, out int month) && int.TryParse(m.Groups[2].Value, out int year))
            {
                if (month >= 1 && month <= 12 && year >= 1990 && year <= 2100)
                {
                    return new DateTime(year, month, 1);
                }
            }
            return DateTime.MinValue;
        }

        // ════════════════════════════════════════════════════════════════════
        // 8. KIỂM TRA LỊCH SỬ TIÊU THỤ 6 THÁNG CỦA KHÁCH HÀNG TỪ WEB
        // ════════════════════════════════════════════════════════════════════
        private Dictionary<string, string>? _cachedTraCuuForm;
        private DateTime _cachedTraCuuTime = DateTime.MinValue;

        public void XoaCacheTraCuu()
        {
            _cachedTraCuuForm = null;
            _cachedTraCuuTime = DateTime.MinValue;
        }

        private async Task<Dictionary<string, string>> LayFormTraCuuAsync(bool forceRefresh = false, CancellationToken ct = default)
        {
            if (!forceRefresh && _cachedTraCuuForm != null && (DateTime.UtcNow - _cachedTraCuuTime).TotalMinutes < 15)
            {
                return new Dictionary<string, string>(_cachedTraCuuForm);
            }

            var getResp = await _client.GetAsync(URL_TRA_CUU, ct);
            string getHtml = await ReadAsStringUtf8Async(getResp, ct);
            var docGet = LoadHtml(getHtml);
            var formVals = BuildForm(docGet);

            _cachedTraCuuForm = formVals;
            _cachedTraCuuTime = DateTime.UtcNow;
            return new Dictionary<string, string>(_cachedTraCuuForm);
        }

        public async Task<KetQuaKiemTraTieuThu> KiemTraTieuThu6ThangAsync(
            string maKH, 
            DateTime? ngayKiemTra = null, 
            DateTime? ngayLap = null, 
            CancellationToken ct = default)
        {
            var res = new KetQuaKiemTraTieuThu { MaKH = maKH };
            if (!IsLoggedIn)
            {
                res.ErrorMessage = "Chưa đăng nhập hệ thống web EOS-CRM.";
                return res;
            }

            DateTime dtMocKiemTra = (ngayKiemTra ?? DateTime.Today).Date;

            try
            {
                // 1. Tải trang tra cứu khách hàng để lấy ViewState (sử dụng cache tăng tốc tối đa)
                var formVals = await LayFormTraCuuAsync(forceRefresh: false, ct);

                // 2. Tìm kiếm theo Mã KH
                string txtIdKey = formVals.Keys.FirstOrDefault(k => k.EndsWith("txtIDKH", StringComparison.OrdinalIgnoreCase)) 
                                  ?? "ctl00$mainCPH$filterPanel$txtIDKH";
                string btnFilterKey = formVals.Keys.FirstOrDefault(k => k.EndsWith("btnFilter", StringComparison.OrdinalIgnoreCase)) 
                                      ?? "ctl00$mainCPH$filterPanel$btnFilter";

                formVals[txtIdKey] = maKH;
                formVals[btnFilterKey] = "";

                var searchResp = await _client.PostAsync(URL_TRA_CUU, ToFormContent(formVals), ct);
                string searchHtml = await ReadAsStringUtf8Async(searchResp, ct);
                var docSearch = LoadHtml(searchHtml);

                // 3. Tìm link "Tiêu thụ" của khách hàng trong bảng kết quả
                var lnkTieuThu = docSearch.DocumentNode.SelectSingleNode("//a[contains(@id, 'lnkTieuThu')]");
                if (lnkTieuThu == null)
                {
                    // Nếu không thấy (có thể do phiên hoặc ViewState cache bị cũ), thử refresh cache 1 lần
                    formVals = await LayFormTraCuuAsync(forceRefresh: true, ct);
                    formVals[txtIdKey] = maKH;
                    formVals[btnFilterKey] = "";

                    searchResp = await _client.PostAsync(URL_TRA_CUU, ToFormContent(formVals), ct);
                    searchHtml = await ReadAsStringUtf8Async(searchResp, ct);
                    docSearch = LoadHtml(searchHtml);
                    lnkTieuThu = docSearch.DocumentNode.SelectSingleNode("//a[contains(@id, 'lnkTieuThu')]");
                }

                if (lnkTieuThu == null)
                {
                    res.ErrorMessage = $"Không tìm thấy khách hàng {maKH} hoặc link tiêu thụ trên web.";
                    return res;
                }

                string eventTarget = "";
                string href = lnkTieuThu.GetAttributeValue("href", "");
                var matchPostback = Regex.Match(href, @"__doPostBack\('([^']*)'");
                if (matchPostback.Success)
                {
                    eventTarget = matchPostback.Groups[1].Value;
                }
                else
                {
                    eventTarget = lnkTieuThu.GetAttributeValue("id", "").Replace('_', '$');
                }

                // 4. Gửi Ajax Postback mở báo cáo tiêu thụ
                var formValsAjax = BuildForm(docSearch);
                formValsAjax["ctl00$ScriptManager1"] = $"ctl00$mainCPH$upnlReport|{eventTarget}";
                formValsAjax["__EVENTTARGET"] = eventTarget;
                formValsAjax["__EVENTARGUMENT"] = "";
                formValsAjax["__ASYNCPOST"] = "true";

                var reqAjax = new HttpRequestMessage(HttpMethod.Post, URL_TRA_CUU);
                reqAjax.Headers.Add("X-MicrosoftAjax", "Delta=true");
                reqAjax.Content = ToFormContent(formValsAjax);

                var ajaxResp = await _client.SendAsync(reqAjax, ct);
                string deltaResp = await ReadAsStringUtf8Async(ajaxResp, ct);

                // 5. Trích xuất ControlID của ReportViewer
                var mControlId = Regex.Match(deltaResp, @"ControlID=([a-f0-9]+)", RegexOptions.IgnoreCase);
                if (!mControlId.Success)
                {
                    res.ErrorMessage = "Không thể lấy ControlID từ ReportViewer.";
                    return res;
                }

                string controlId = mControlId.Groups[1].Value;

                // 6. Tải file Excel báo cáo quá trình sử dụng nước từ AXD handler
                string axdUrl = $"{BASE_URL}/Reserved.ReportViewerWebControl.axd?Culture=1033&CultureOverrides=True&UICulture=1033&UICultureOverrides=True&ReportStack=1&ControlID={controlId}&Mode=true&OpType=Export&FileName=ThongTinSuDungNuoc&ContentDisposition=OnlyHtmlInline&Format=Excel";
                var axdResp = await _client.GetAsync(axdUrl, ct);
                byte[] bytes = await axdResp.Content.ReadAsByteArrayAsync(ct);

                if (bytes == null || bytes.Length < 500)
                {
                    res.ErrorMessage = "Không tải được file Excel lịch sử tiêu thụ từ máy chủ.";
                    return res;
                }

                // 7. Đọc dữ liệu tiêu thụ từ byte array bằng ExcelDataReader
                using var stream = new System.IO.MemoryStream(bytes);
                using var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream);

                int colKy = -1;
                int colCsCu = -1;
                int colCsMoi = -1;
                int colSanLuong = -1;
                int colTuNgay = -1;
                int colDenNgay = -1;
                bool daTimThayHeader = false;

                var records = new List<KyTieuThuRecord>();

                while (reader.Read())
                {
                    if (!daTimThayHeader)
                    {
                        // Quét hàng tiêu đề
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string txt = reader.GetValue(i)?.ToString()?.Trim() ?? "";
                            if (string.IsNullOrEmpty(txt)) continue;

                            if (txt.Contains("KỲ", StringComparison.OrdinalIgnoreCase) || txt.Contains("Kỳ", StringComparison.OrdinalIgnoreCase))
                                colKy = i;
                            else if (txt.Contains("CS cũ", StringComparison.OrdinalIgnoreCase) || txt.Contains("Chỉ số cũ", StringComparison.OrdinalIgnoreCase))
                                colCsCu = i;
                            else if (txt.Contains("CS mới", StringComparison.OrdinalIgnoreCase) || txt.Contains("Chỉ số mới", StringComparison.OrdinalIgnoreCase))
                                colCsMoi = i;
                            else if (txt.Contains("Tiêu thụ", StringComparison.OrdinalIgnoreCase) || txt.Contains("KL", StringComparison.OrdinalIgnoreCase))
                                colSanLuong = i;
                            else if (txt.Contains("Từ ngày", StringComparison.OrdinalIgnoreCase))
                                colTuNgay = i;
                            else if (txt.Contains("Đến ngày", StringComparison.OrdinalIgnoreCase))
                                colDenNgay = i;
                        }

                        if (colKy >= 0 && (colSanLuong >= 0 || (colCsCu >= 0 && colCsMoi >= 0)))
                        {
                            daTimThayHeader = true;
                        }
                        continue;
                    }

                    // Đã qua header, đọc từng dòng kỳ tiêu thụ
                    string kyText = colKy >= 0 ? reader.GetValue(colKy)?.ToString()?.Trim() ?? "" : "";
                    if (string.IsNullOrEmpty(kyText) || kyText.Contains("TỔNG", StringComparison.OrdinalIgnoreCase))
                    {
                        if (records.Count > 0 && kyText.Contains("TỔNG", StringComparison.OrdinalIgnoreCase))
                            break;
                        continue;
                    }

                    // Kiểm tra định dạng kỳ: vd "10/2026", "09/2026"
                    if (!Regex.IsMatch(kyText, @"\d{1,2}/\d{4}"))
                        continue;

                    int? csCu = null;
                    if (colCsCu >= 0 && int.TryParse(reader.GetValue(colCsCu)?.ToString()?.Trim(), out int valCu))
                        csCu = valCu;

                    int? csMoi = null;
                    if (colCsMoi >= 0 && int.TryParse(reader.GetValue(colCsMoi)?.ToString()?.Trim(), out int valMoi))
                        csMoi = valMoi;

                    double sanLuong = 0;
                    if (colSanLuong >= 0 && double.TryParse(reader.GetValue(colSanLuong)?.ToString()?.Trim(), out double valSl))
                        sanLuong = valSl;
                    else if (csCu.HasValue && csMoi.HasValue)
                        sanLuong = Math.Max(0, csMoi.Value - csCu.Value);

                    // Chuẩn hóa: Nếu khách hàng không dùng nước trong kỳ (SanLuong == 0),
                    // nhưng cột CS Mới trên CRM bị để trống hoặc hiển thị là 0 trong khi CS Cũ > 0 (như TP003902),
                    // thì chỉ số thực tế của đồng hồ ở cuối kỳ vẫn giữ nguyên là CS Cũ (không thay mới, chỉ số không tăng).
                    if (sanLuong == 0 && csCu.HasValue && csCu.Value > 0 && (!csMoi.HasValue || csMoi.Value == 0))
                    {
                        csMoi = csCu.Value;
                    }

                    string tuNgay = colTuNgay >= 0 ? reader.GetValue(colTuNgay)?.ToString()?.Trim() ?? "" : "";
                    string denNgay = colDenNgay >= 0 ? reader.GetValue(colDenNgay)?.ToString()?.Trim() ?? "" : "";

                    records.Add(new KyTieuThuRecord
                    {
                        KyHD = kyText,
                        TuNgay = tuNgay,
                        DenNgay = denNgay,
                        CsCu = csCu,
                        CsMoi = csMoi,
                        SanLuong = sanLuong
                    });
                }

                // Sắp xếp các kỳ từ mới nhất đến cũ nhất theo thời gian (giảm dần)
                records = records
                    .OrderByDescending(k => ParseKyToDate(k.KyHD))
                    .ToList();

                res.DanhSachKy = records;
                res.Success = true;

                // 8. ĐÁNH GIÁ ĐIỀU KIỆN TIÊU THỤ THEO THỨ TỰ PHÂN LOẠI CHUẨN XÁC:
                // ═════════════════════════════════════════════════════════════════════════
                // BƯỚC 1: KIỂM TRA 6 THÁNG KHÔNG TĂNG CHỈ SỐ (0 m³) THEO CỬA SỔ TRƯỢT HIỆN TẠI
                // Ưu tiên xác định tình trạng hoạt động thực tế hiện tại của đồng hồ
                // ═════════════════════════════════════════════════════════════════════════
                if (records.Count == 0)
                {
                    res.KhongTangChiSo6Thang = true;
                    res.ChiTiet = "Không có bất kỳ dữ liệu kỳ tiêu thụ nào trên Web CRM (không dùng nước).";
                    return res;
                }

                // Kiểm tra nếu kỳ gần nhất ghi nhận trên hệ thống đã quá 6 tháng trước so với ngày kiểm tra (ngừng dùng nước lâu ngày)
                DateTime dtKyMoiNhat = ParseKyToDate(records[0].KyHD);
                if (dtKyMoiNhat != DateTime.MinValue && dtKyMoiNhat < dtMocKiemTra.AddMonths(-6))
                {
                    res.KhongTangChiSo6Thang = true;
                    res.ChiTiet = $"Đã ngừng dùng nước (Kỳ gần nhất ghi nhận là {records[0].KyHD}, quá 6 tháng gần đây không có chỉ số tiêu thụ).";
                    return res;
                }

                // Cửa sổ 6 kỳ trượt tự động:
                DateTime dtThangHienTai = new DateTime(dtMocKiemTra.Year, dtMocKiemTra.Month, 1);
                DateTime dtMaxRecord = ParseKyToDate(records[0].KyHD);
                DateTime dtKyKetThuc = (dtMaxRecord >= dtThangHienTai) ? dtMaxRecord : dtThangHienTai.AddMonths(-1);
                DateTime dtKyBatDau = dtKyKetThuc.AddMonths(-5);

                // Lọc các kỳ tiêu thụ của khách hàng rơi vào đúng cửa sổ 6 kỳ này
                var recordsTrong6Ky = records
                    .Where(r => {
                        var d = ParseKyToDate(r.KyHD);
                        return d >= dtKyBatDau && d <= dtKyKetThuc;
                    })
                    .OrderByDescending(r => ParseKyToDate(r.KyHD))
                    .ToList();

                // Trường hợp 1: Trong 6 kỳ này hoàn toàn không có hóa đơn nào (ngừng dùng nước)
                if (recordsTrong6Ky.Count == 0)
                {
                    res.KhongTangChiSo6Thang = true;
                    string kyGanNhat = records.Count > 0 ? records[0].KyHD : "không có";
                    res.ChiTiet = $"Trong 6 kỳ gần nhất (từ {dtKyBatDau:MM/yyyy} đến {dtKyKetThuc:MM/yyyy}) không phát sinh dữ liệu dùng nước (kỳ gần nhất có số liệu là {kyGanNhat}).";
                    return res;
                }

                double tongSl6Ky = recordsTrong6Ky.Sum(k => k.SanLuong);

                // Kiểm tra xem có kỳ nào có chỉ số mới tăng (CS mới > CS cũ) hoặc sản lượng > 0 không
                bool coKyTangChiSo = recordsTrong6Ky.Any(k => 
                    k.SanLuong > 0 || 
                    (k.CsMoi.HasValue && k.CsCu.HasValue && k.CsMoi.Value > k.CsCu.Value)
                );

                var recMoiNhat = recordsTrong6Ky.First();
                var recCuNhat = recordsTrong6Ky.Last();
                int? csMoiNhatHienTai = recMoiNhat.CsMoi ?? recMoiNhat.CsCu;
                int? csBanDau6Ky = recCuNhat.CsCu ?? recCuNhat.CsMoi;

                // Nếu chỉ số mới hiện tại lớn hơn chỉ số ban đầu 6 kỳ trước -> Đồng hồ có chạy/tăng số
                bool chiSoTongTheTang = (csMoiNhatHienTai.HasValue && csBanDau6Ky.HasValue && csMoiNhatHienTai.Value > csBanDau6Ky.Value);

                // NẾU KHÔNG CÓ TIÊU THỤ TRONG 6 KỲ GẦN NHẤT (Sản lượng 0 m3, CS không tăng):
                // Xếp ngay vào nhóm Khách hàng 6 tháng không tăng chỉ số (0 m3)
                if (tongSl6Ky <= 0 && !coKyTangChiSo && !chiSoTongTheTang)
                {
                    res.KhongTangChiSo6Thang = true;
                    string chiTietKies = string.Join(", ", recordsTrong6Ky.Select(k => $"{k.KyHD}: {k.SanLuong:0.#} m³ (CS: {k.CsCu}->{k.CsMoi})"));
                    res.ChiTiet = $"6 kỳ gần nhất (từ {dtKyBatDau:MM/yyyy} đến {dtKyKetThuc:MM/yyyy}) chỉ số không tăng / sản lượng 0 m³ [{chiTietKies}]";
                    return res;
                }

                // Dị biệt bổ sung: Khách hàng có lịch sử nhiều năm nhưng chỉ có ít kỳ ghi với sản lượng rất thấp VÀ 6 kỳ qua không có sản lượng
                if (records.Count <= 4 && records.Sum(k => k.SanLuong) <= 5 && tongSl6Ky <= 0)
                {
                    res.KhongTangChiSo6Thang = true;
                    res.ChiTiet = $"Không có lịch sử tiêu thụ định kỳ (chỉ có {records.Count} kỳ ghi, tổng sản lượng {records.Sum(k => k.SanLuong):0.#} m³ trong nhiều năm)";
                    return res;
                }

                // ═════════════════════════════════════════════════════════════════════════
                // BƯỚC 2: NẾU CÓ TIÊU THỤ NƯỚC -> KIỂM TRA ĐỒNG HỒ CÓ BỊ THAY MỚI TRONG 5 NĂM QUA
                // ═════════════════════════════════════════════════════════════════════════
                int? csHienTai = (records[0].CsMoi > 0)
                    ? records[0].CsMoi
                    : (records[0].CsCu ?? records[0].CsMoi);

                // Lọc danh sách kỳ có số liệu thực tế (loại bỏ kỳ rỗng hoàn toàn do nhân viên bỏ trống: CsCu=0, CsMoi=0, SanLuong=0)
                var dsKyHopLe = records
                    .Where(r => !((r.CsCu ?? 0) == 0 && (r.CsMoi ?? 0) == 0 && r.SanLuong == 0))
                    .ToList();

                DateTime dtMoc5Nam = dtMocKiemTra.AddYears(-5);

                for (int i = 0; i < dsKyHopLe.Count; i++)
                {
                    var k = dsKyHopLe[i];

                    // Trường hợp A: Trong cùng kỳ k có CsMoi < CsCu (chỉ số quay lùi)
                    if (k.CsCu.HasValue && k.CsMoi.HasValue && k.CsMoi.Value < k.CsCu.Value)
                    {
                        DateTime dtKyK = ParseKyToDate(k.KyHD);
                        if (dtKyK != DateTime.MinValue && dtKyK < dtMoc5Nam)
                        {
                            continue;
                        }

                        // Nếu CsMoi <= 0 và SanLuong <= 0: Đây là kỳ nhân viên để trống hoặc không dùng nước (0 m3), không phải thay mới
                        if (k.CsMoi.Value <= 0 && k.SanLuong <= 0)
                        {
                            continue;
                        }

                        // Kiểm tra các kỳ ngay sau đó trong dsKyHopLe (kỳ mới hơn, từ i-1 lùi về 0)
                        // Để phân biệt giữa "Kỳ bị null nhân viên không ghi số" vs "Thay mới đồng hồ thật":
                        bool laKyNullBoTrong = false;
                        for (int j = i - 1; j >= 0; j--)
                        {
                            var kySau = dsKyHopLe[j];
                            if (kySau.CsCu.HasValue && kySau.CsCu.Value >= k.CsCu.Value - 1)
                            {
                                laKyNullBoTrong = true;
                                break;
                            }
                            if (kySau.CsCu.HasValue && kySau.CsCu.Value < k.CsCu.Value - 5 && (kySau.CsMoi ?? 0) < k.CsCu.Value)
                            {
                                laKyNullBoTrong = false;
                                break;
                            }
                        }

                        if (laKyNullBoTrong)
                        {
                            continue;
                        }

                        res.DaThayMoiDongHo = true;
                        res.ChiTiet = $"BẤT THƯỜNG: Đã thay đồng hồ mới (Kỳ {k.KyHD} có Chỉ số mới {k.CsMoi} nhỏ hơn Chỉ số cũ {k.CsCu})";
                        return res;
                    }

                    // Trường hợp B: Giữa kỳ này (k) và kỳ liền kề trước đó (k+1) trong dsKyHopLe:
                    // Kỳ liền kề trước đó (cũ hơn) có chỉ số cao (>= 15), nhưng sang kỳ này (mới hơn) chỉ số cũ bị reset về 0 (<= 5).
                    if (i < dsKyHopLe.Count - 1)
                    {
                        DateTime dtKyNay = ParseKyToDate(k.KyHD);
                        if (dtKyNay != DateTime.MinValue && dtKyNay < dtMoc5Nam)
                        {
                            continue;
                        }

                        var kyTruoc = dsKyHopLe[i + 1];
                        int csMaxTruoc = Math.Max(kyTruoc.CsMoi ?? -1, kyTruoc.CsCu ?? -1);
                        int csDauKyNay = k.CsCu ?? (k.CsMoi ?? -1);

                        if (csMaxTruoc >= 15 && csDauKyNay >= 0 && csDauKyNay <= 5 && csDauKyNay < csMaxTruoc - 10)
                        {
                            res.DaThayMoiDongHo = true;
                            res.ChiTiet = $"BẤT THƯỜNG: Đã thay đồng hồ mới (Kỳ {k.KyHD} chỉ số bắt đầu lại từ {csDauKyNay} m³ trong khi kỳ trước {kyTruoc.KyHD} chỉ số đã đạt {csMaxTruoc} m³)";
                            return res;
                        }
                    }

                    // Trường hợp C: Thay đồng hồ giữa kỳ trong vòng 5 năm qua (Sản lượng tính tiền lớn hơn mức tăng chỉ số và Chỉ số cũ <= 5)
                    // Áp dụng cho các đợt thay đồng hồ giữa kỳ (như kỳ 05/2022)
                    // Ví dụ: TP010949 kỳ 05/2022: CS Cũ=0, CS Mới=14 nhưng Sản lượng=25 m³ (ĐH cũ chạy 11 m³ trước khi tháo, ĐH mới chạy 14 m³)
                    //        TP012212 kỳ 05/2022: CS Cũ=0, CS Mới=14 nhưng Sản lượng=21 m³ (ĐH cũ chạy 7 m³ trước khi tháo, ĐH mới chạy 14 m³)
                    if (k.CsCu.HasValue && k.CsMoi.HasValue && k.CsCu.Value <= 5 && k.CsMoi.Value > k.CsCu.Value)
                    {
                        double tangChiSo = k.CsMoi.Value - k.CsCu.Value;
                        if (k.SanLuong > tangChiSo)
                        {
                            DateTime dtKyThay = ParseKyToDate(k.KyHD);
                            if (dtKyThay != DateTime.MinValue && dtKyThay >= dtMoc5Nam)
                            {
                                res.DaThayMoiDongHo = true;
                                double slCu = k.SanLuong - tangChiSo;
                                res.ChiTiet = $"BẤT THƯỜNG: Vừa thay mới đồng hồ kỳ {k.KyHD} (ĐH cũ chạy {slCu:0.#} m³, ĐH mới bắt đầu từ {k.CsCu} đến {k.CsMoi} m³, tổng SL {k.SanLuong:0.#} m³ - Chưa đủ 5 năm)";
                                return res;
                            }
                        }
                    }
                }

                // Trường hợp D: Khách hàng có ngày lắp hồ sơ từ trước năm 2021 (ví dụ TP016932 lắp 04/05/2012)
                // Nhưng trên CRM kỳ bắt đầu (thường là 05/2022) lại có chỉ số bắt đầu lại từ 0 (CsCu <= 1)
                // và khách hàng có dùng nước bình thường sau đó (chỉ số hiện tại >= 15 m³)
                // -> Đồng hồ thực tế đã được thay mới năm 2022 (chỉ số reset về 0), nhưng hồ sơ chưa cập nhật ngày lắp mới
                // -> Đến nay (2026) mới dùng được ~4 năm, CHƯA ĐỦ 5 NĂM!
                if (ngayLap.HasValue && ngayLap.Value < new DateTime(2021, 1, 1))
                {
                    var kyCuNhat = dsKyHopLe.LastOrDefault();
                    if (kyCuNhat != null)
                    {
                        int csDau = kyCuNhat.CsCu ?? 0;
                        int csCuoi = csHienTai ?? 0;
                        if (csDau <= 1 && csCuoi >= 15)
                        {
                            DateTime dtKyCuNhat = ParseKyToDate(kyCuNhat.KyHD);
                            if (dtKyCuNhat != DateTime.MinValue && dtKyCuNhat >= dtMoc5Nam)
                            {
                                res.DaThayMoiDongHo = true;
                                res.ChiTiet = $"BẤT THƯỜNG: Vừa thay mới đồng hồ năm {dtKyCuNhat.Year} (Hồ sơ ghi ngày lắp {ngayLap.Value:dd/MM/yyyy}, nhưng kỳ {kyCuNhat.KyHD} chỉ số bắt đầu lại từ {csDau} m³ đến nay {csCuoi} m³ - Chưa đủ 5 năm)";
                                return res;
                            }
                        }
                    }
                }

                // Quy tắc 2: Chỉ số gần nhất nhỏ hơn chỉ số các lần trước trong 5 năm (như khách hàng TP019389)
                // Ngày 20/10/2026 CS=15, nhưng ngày 22/07/2025 CS=417 (444) -> Đã thay mới về 0
                if (csHienTai.HasValue && csHienTai.Value > 0)
                {
                    KyTieuThuRecord? kyCuLonHon = null;
                    int maxCsCu = -1;

                    foreach (var k in records.Skip(1))
                    {
                        DateTime dtKyCu = ParseKyToDate(k.KyHD);
                        if (dtKyCu != DateTime.MinValue && dtKyCu < dtMoc5Nam)
                        {
                            continue;
                        }

                        int csCuKy = Math.Max(k.CsMoi ?? -1, k.CsCu ?? -1);
                        if (csCuKy > csHienTai.Value && csCuKy > maxCsCu)
                        {
                            maxCsCu = csCuKy;
                            kyCuLonHon = k;
                        }
                    }

                    if (kyCuLonHon != null && maxCsCu > csHienTai.Value)
                    {
                        res.DaThayMoiDongHo = true;
                        res.ChiTiet = $"BẤT THƯỜNG: Đã thay đồng hồ mới (Chỉ số gần nhất {csHienTai} m³ kỳ {records[0].KyHD} nhỏ hơn chỉ số trước đó {maxCsCu} m³ kỳ {kyCuLonHon.KyHD})";
                        return res;
                    }
                }

                // ═════════════════════════════════════════════════════════════════════════
                // BƯỚC 3: CÓ TIÊU THỤ NƯỚC BÌNH THƯỜNG VÀ ĐỒNG HỒ CHƯA BỊ THAY MỚI
                // ═════════════════════════════════════════════════════════════════════════
                res.KhongTangChiSo6Thang = false;
                res.DaThayMoiDongHo = false;
                string dsChiTiet6Ky = string.Join(", ", recordsTrong6Ky.Select(k => $"{k.KyHD}: {k.SanLuong:0.#} m³ (CS: {k.CsCu}->{k.CsMoi})"));
                res.ChiTiet = $"Có tiêu thụ nước trong 6 kỳ gần nhất (từ {dtKyBatDau:MM/yyyy} đến {dtKyKetThuc:MM/yyyy}, tổng {tongSl6Ky:0.#} m³: {dsChiTiet6Ky})";
                return res;
            }
            catch (OperationCanceledException)
            {
                res.ErrorMessage = "Thao tác đã bị hủy.";
                return res;
            }
            catch (Exception ex)
            {
                res.ErrorMessage = $"Lỗi khi kiểm tra tiêu thụ khách hàng {maKH}: {ex.Message}";
                return res;
            }
        }

        public async Task KiemTraDanhSachTieuThuAsync(
            IEnumerable<CustomerMeter> meters,
            DateTime? ngayKiemTra = null,
            Action<int, int, CustomerMeter, KetQuaKiemTraTieuThu>? onProgress = null,
            CancellationToken ct = default)
        {
            var list = meters.ToList();
            int total = list.Count;
            for (int i = 0; i < total; i++)
            {
                ct.ThrowIfCancellationRequested();
                var m = list[i];
                var res = await KiemTraTieuThu6ThangAsync(m.MaKH, ngayKiemTra, m.NgayLap, ct);
                if (res.Success)
                {
                    m.KhongTangChiSo6Thang = res.KhongTangChiSo6Thang;
                    m.DaThayMoiDongHo = res.DaThayMoiDongHo;
                    m.ChiTietTieuThu6Thang = res.ChiTiet;
                }
                onProgress?.Invoke(i + 1, total, m, res);
            }
        }

        public void Dispose() => _client.Dispose();
    }
}
