namespace ASM4._3;

public class QuanLyDongTienService
{
    private readonly List<GiaoDich> _giaoDichs = new();

    private readonly Dictionary<long, int> _tonKho =
        MenhGiaTien.DanhSach.ToDictionary(m => m, _ => 0);

    public IReadOnlyList<GiaoDich> GiaoDichs => _giaoDichs;

    public IReadOnlyDictionary<long, int> TonKho => _tonKho;

    public long SoDu => _giaoDichs.Sum(g =>
        g.HinhThuc == HinhThucGiaoDich.NopTien ? g.SoTien : -g.SoTien);

    // Kiểm tra dữ liệu nhập (mã trống, số tiền, trùng mã, rút vượt số dư). Hợp lệ trả về null, sai trả về thông báo lỗi.
    public string? KiemTra(HinhThucGiaoDich hinhThuc, string maGd, long soTien)
    {
        if (string.IsNullOrWhiteSpace(maGd))
            return "Mã giao dịch không được để trống.";
        if (soTien <= 0)
            return "Số tiền không được để trống và phải lớn hơn 0.";
        if (soTien % 1000 != 0)
            return "Số tiền phải là bội số của 1,000.";
        if (_giaoDichs.Any(g => string.Equals(g.MaGD, maGd.Trim(), StringComparison.OrdinalIgnoreCase)))
            return "Mã giao dịch đã tồn tại.";
        if (hinhThuc == HinhThucGiaoDich.RutTien && soTien > SoDu)
            return "Số dư không đủ tiền để rút.";
        return null;
    }

    // Tìm số tờ từng mệnh giá để trả đúng số tiền rút từ tiền đang có (dùng vòng lặp, không đệ quy). Không tìm được trả về false.
    public bool TryLapPhuongAnRut(long soTien, out Dictionary<long, int> phuongAn)
    {
        phuongAn = new Dictionary<long, int>();
        if (soTien <= 0) return false;

        long[] mg = MenhGiaTien.DanhSach;
        int n = mg.Length;
        int[] coSan = mg.Select(m => _tonKho[m]).ToArray();

        long[] tongConLai = new long[n + 1];
        for (int i = n - 1; i >= 0; i--)
            tongConLai[i] = tongConLai[i + 1] + mg[i] * coSan[i];

        int[] thu = new int[n];
        long[] conLai = new long[n + 1];
        conLai[0] = soTien;

        var thatBai = new HashSet<(int, long)>();

        int idx = 0;
        bool vaoMoi = true;
        bool thanhCong = false;

        while (idx >= 0)
        {
            if (vaoMoi)
            {
                if (conLai[idx] == 0) { thanhCong = true; break; }

                if (idx == n || conLai[idx] > tongConLai[idx] || thatBai.Contains((idx, conLai[idx])))
                {
                    idx--;
                    vaoMoi = false;
                    continue;
                }

                thu[idx] = (int)Math.Min(coSan[idx], conLai[idx] / mg[idx]);
            }
            else
            {
                thu[idx]--;
            }

            if (thu[idx] < 0)
            {
                thatBai.Add((idx, conLai[idx]));
                idx--;
                vaoMoi = false;
                continue;
            }

            conLai[idx + 1] = conLai[idx] - thu[idx] * mg[idx];
            idx++;
            vaoMoi = true;
        }

        if (!thanhCong) return false;

        for (int i = 0; i < idx; i++)
            if (thu[i] > 0) phuongAn[mg[i]] = thu[i];
        return true;
    }

    // Nộp tiền: cộng số tờ vào tồn kho và thêm giao dịch mới.
    public GiaoDich NopTien(string maGd, long soTien, string ghiChu, IReadOnlyDictionary<long, int> bangKe)
    {
        KiemTraBangKe(soTien, bangKe);
        foreach (var (menhGia, soTo) in bangKe)
            _tonKho[menhGia] += soTo;
        return ThemGiaoDich(HinhThucGiaoDich.NopTien, maGd, soTien, ghiChu, bangKe);
    }

    // Rút tiền: trừ số tờ khỏi tồn kho và thêm giao dịch mới.
    public GiaoDich RutTien(string maGd, long soTien, string ghiChu, IReadOnlyDictionary<long, int> bangKe)
    {
        KiemTraBangKe(soTien, bangKe);

        foreach (var (menhGia, soTo) in bangKe)
            if (!_tonKho.TryGetValue(menhGia, out var coSan) || coSan < soTo)
                throw new InvalidOperationException("Không đủ số tờ để rút.");

        foreach (var (menhGia, soTo) in bangKe)
            _tonKho[menhGia] -= soTo;
        return ThemGiaoDich(HinhThucGiaoDich.RutTien, maGd, soTien, ghiChu, bangKe);
    }

    // Kiểm tra tổng bảng kê (số tờ x mệnh giá) có bằng số tiền giao dịch không.
    private static void KiemTraBangKe(long soTien, IReadOnlyDictionary<long, int> bangKe)
    {
        long tong = bangKe.Sum(kv => kv.Key * kv.Value);
        if (tong != soTien)
            throw new InvalidOperationException("Tổng bảng kê không khớp với số tiền giao dịch.");
    }

    // Tạo giao dịch mới (tự đánh STT) và thêm vào danh sách.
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
