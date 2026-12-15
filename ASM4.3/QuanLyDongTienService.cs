namespace ASM4._3;

// =====================================================================
// LỚP XỬ LÝ NGHIỆP VỤ (không đụng đến giao diện)
//  - Lưu danh sách giao dịch
//  - Quản lý số tờ tiền hiện có của từng mệnh giá ("tồn kho")
//  - Kiểm tra dữ liệu, tính số dư, tìm cách trả tiền khi rút
// =====================================================================
public class QuanLyDongTienService
{
    // Danh sách toàn bộ giao dịch đã thực hiện
    private readonly List<GiaoDich> _giaoDichs = new();

    // Số tờ hiện có của từng mệnh giá. Ban đầu mọi mệnh giá đều = 0.
    // Key: mệnh giá (500000, 200000, ...)  Value: số tờ
    private readonly Dictionary<long, int> _tonKho =
        MenhGiaTien.DanhSach.ToDictionary(m => m, _ => 0);

    /// <summary>Danh sách giao dịch (chỉ đọc).</summary>
    public IReadOnlyList<GiaoDich> GiaoDichs => _giaoDichs;

    /// <summary>Số tờ hiện có của từng mệnh giá (chỉ đọc) - dùng cho menu Thống kê.</summary>
    public IReadOnlyDictionary<long, int> TonKho => _tonKho;

    /// <summary>Số dư = tổng các giao dịch Nộp - tổng các giao dịch Rút.</summary>
    public long SoDu => _giaoDichs.Sum(g =>
        g.HinhThuc == HinhThucGiaoDich.NopTien ? g.SoTien : -g.SoTien);

    /// <summary>
    /// Kiểm tra dữ liệu người dùng nhập trước khi mở bảng kê.
    /// Trả về null nếu hợp lệ, ngược lại trả về nội dung thông báo lỗi.
    /// </summary>
    public string? KiemTra(HinhThucGiaoDich hinhThuc, string maGd, long soTien)
    {
        if (string.IsNullOrWhiteSpace(maGd))
            return "Mã giao dịch không được để trống.";
        if (soTien <= 0)
            return "Số tiền không được để trống và phải lớn hơn 0.";
        if (soTien % 1000 != 0)                       // Số tiền phải chia hết cho 1000
            return "Số tiền phải là bội số của 1,000.";
        if (_giaoDichs.Any(g => string.Equals(g.MaGD, maGd.Trim(), StringComparison.OrdinalIgnoreCase)))
            return "Mã giao dịch đã tồn tại.";        // Không cho trùng mã giao dịch
        if (hinhThuc == HinhThucGiaoDich.RutTien && soTien > SoDu)
            return "Số dư không đủ tiền để rút.";     // Rút nhiều hơn số dư hiện có
        return null;
    }

    /// <summary>
    /// Tìm cách trả đúng số tiền cần rút bằng các tờ tiền đang có (KHÔNG dùng đệ quy).
    /// Trả về true nếu tìm được; phuongAn là mệnh giá -> số tờ cần đưa ra.
    /// Trả về false nếu đủ tiền nhưng số lượng/mệnh giá hiện có không ghép được đúng số tiền.
    ///
    /// Cách làm: thử từ mệnh giá lớn nhất, lấy càng nhiều tờ càng tốt; nếu bế tắc thì
    /// "lùi lại" giảm bớt 1 tờ ở mệnh giá trước đó rồi thử tiếp (quay lui bằng vòng lặp).
    /// </summary>
    public bool TryLapPhuongAnRut(long soTien, out Dictionary<long, int> phuongAn)
    {
        phuongAn = new Dictionary<long, int>();
        if (soTien <= 0) return false;

        long[] mg = MenhGiaTien.DanhSach;                 // Các mệnh giá, lớn -> nhỏ
        int n = mg.Length;
        int[] coSan = mg.Select(m => _tonKho[m]).ToArray();   // Số tờ đang có của từng mệnh giá

        // tongConLai[i] = tổng tiền tối đa có thể trả nếu chỉ dùng các mệnh giá từ i trở xuống.
        // Dùng để cắt nhánh sớm: nếu số tiền còn lại vượt giá trị này thì chắc chắn không làm được.
        long[] tongConLai = new long[n + 1];
        for (int i = n - 1; i >= 0; i--)
            tongConLai[i] = tongConLai[i + 1] + mg[i] * coSan[i];

        int[] thu = new int[n];            // thu[i]  = số tờ đang thử ở mệnh giá thứ i
        long[] conLai = new long[n + 1];   // conLai[i] = số tiền còn phải trả khi xét đến mệnh giá thứ i
        conLai[0] = soTien;

        // Ghi nhớ các trạng thái (mệnh giá i, số tiền còn lại) đã biết chắc là thất bại
        // để không phải thử lại, giúp chạy nhanh.
        var thatBai = new HashSet<(int, long)>();

        int idx = 0;           // Đang xét mệnh giá thứ idx
        bool vaoMoi = true;    // true: vừa bước xuống mệnh giá này | false: vừa quay lại từ mệnh giá nhỏ hơn
        bool thanhCong = false;

        while (idx >= 0)       // idx < 0 nghĩa là đã thử hết mọi khả năng -> thất bại
        {
            if (vaoMoi)
            {
                // Đã trả đủ số tiền -> xong
                if (conLai[idx] == 0) { thanhCong = true; break; }

                // Hết mệnh giá, hoặc chắc chắn không đủ, hoặc đã biết trạng thái này thất bại
                // -> quay lại mệnh giá lớn hơn để thử số tờ ít hơn
                if (idx == n || conLai[idx] > tongConLai[idx] || thatBai.Contains((idx, conLai[idx])))
                {
                    idx--;
                    vaoMoi = false;
                    continue;
                }

                // Bắt đầu thử với số tờ nhiều nhất có thể ở mệnh giá này
                thu[idx] = (int)Math.Min(coSan[idx], conLai[idx] / mg[idx]);
            }
            else
            {
                // Vừa quay lại: thử ít hơn 1 tờ
                thu[idx]--;
            }

            // Đã thử hết các số tờ ở mệnh giá này mà không được -> ghi nhớ thất bại rồi quay lại
            if (thu[idx] < 0)
            {
                thatBai.Add((idx, conLai[idx]));
                idx--;
                vaoMoi = false;
                continue;
            }

            // Chấp nhận số tờ đang thử, tính số tiền còn lại rồi xét mệnh giá nhỏ hơn kế tiếp
            conLai[idx + 1] = conLai[idx] - thu[idx] * mg[idx];
            idx++;
            vaoMoi = true;
        }

        if (!thanhCong) return false;

        // Các mệnh giá từ 0 đến idx-1 là số tờ đã chọn
        for (int i = 0; i < idx; i++)
            if (thu[i] > 0) phuongAn[mg[i]] = thu[i];
        return true;
    }

    /// <summary>Thực hiện nộp tiền: cộng số tờ vào tồn kho và thêm giao dịch.</summary>
    public GiaoDich NopTien(string maGd, long soTien, string ghiChu, IReadOnlyDictionary<long, int> bangKe)
    {
        KiemTraBangKe(soTien, bangKe);
        foreach (var (menhGia, soTo) in bangKe)
            _tonKho[menhGia] += soTo;
        return ThemGiaoDich(HinhThucGiaoDich.NopTien, maGd, soTien, ghiChu, bangKe);
    }

    /// <summary>Thực hiện rút tiền: trừ số tờ khỏi tồn kho và thêm giao dịch.</summary>
    public GiaoDich RutTien(string maGd, long soTien, string ghiChu, IReadOnlyDictionary<long, int> bangKe)
    {
        KiemTraBangKe(soTien, bangKe);

        // Kiểm tra đủ tờ trước khi trừ để tránh trừ dở dang
        foreach (var (menhGia, soTo) in bangKe)
            if (!_tonKho.TryGetValue(menhGia, out var coSan) || coSan < soTo)
                throw new InvalidOperationException("Không đủ số tờ để rút.");

        foreach (var (menhGia, soTo) in bangKe)
            _tonKho[menhGia] -= soTo;
        return ThemGiaoDich(HinhThucGiaoDich.RutTien, maGd, soTien, ghiChu, bangKe);
    }

    /// <summary>Đảm bảo tổng bảng kê (số tờ x mệnh giá) đúng bằng số tiền giao dịch.</summary>
    private static void KiemTraBangKe(long soTien, IReadOnlyDictionary<long, int> bangKe)
    {
        long tong = bangKe.Sum(kv => kv.Key * kv.Value);
        if (tong != soTien)
            throw new InvalidOperationException("Tổng bảng kê không khớp với số tiền giao dịch.");
    }

    /// <summary>Tạo giao dịch mới (tự đánh STT) và thêm vào danh sách.</summary>
    private GiaoDich ThemGiaoDich(HinhThucGiaoDich ht, string maGd, long soTien, string ghiChu,
        IReadOnlyDictionary<long, int> bangKe)
    {
        var gd = new GiaoDich
        {
            STT = _giaoDichs.Count + 1,
            MaGD = maGd.Trim(),
            HinhThuc = ht,
            SoTien = soTien,
            GhiChu = ghiChu,
            BangKe = new Dictionary<long, int>(bangKe)
        };
        _giaoDichs.Add(gd);
        return gd;
    }
}
