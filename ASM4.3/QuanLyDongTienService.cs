
namespace ASM4._3;

public class QuanLyDongTienService
{
    private readonly List<GiaoDich> _giaoDichs = new();
    private readonly Dictionary<long, int> _tonKho =
        MenhGiaTien.DanhSach.ToDictionary(m => m, _ => 0);

    public IReadOnlyList<GiaoDich> GiaoDichs => _giaoDichs;

    /// <summary>Số tờ hiện có của từng mệnh giá.</summary>
    public IReadOnlyDictionary<long, int> TonKho => _tonKho;

    /// <summary>Số dư = tổng giao dịch Gửi - tổng giao dịch Rút.</summary>
    public long SoDu => _giaoDichs.Sum(g =>
        g.HinhThuc == HinhThucGiaoDich.NopTien ? g.SoTien : -g.SoTien);

    /// <summary>Kiểm tra dữ liệu nhập. Trả về null nếu hợp lệ, ngược lại trả về thông báo lỗi.</summary>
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

    /// <summary>
    /// Tìm cách trả đúng số tiền rút bằng các tờ đang có. Trả về false nếu số lượng/mệnh giá không đáp ứng.
    /// </summary>
    public bool TryLapPhuongAnRut(long soTien, out Dictionary<long, int> phuongAn)
    {
        var mg = MenhGiaTien.DanhSach;
        var coSan = mg.Select(m => _tonKho[m]).ToArray();
        var chon = new int[mg.Length];

        var tongConLai = new long[mg.Length + 1];
        for (int i = mg.Length - 1; i >= 0; i--)
            tongConLai[i] = tongConLai[i + 1] + mg[i] * coSan[i];

        var thatBai = new HashSet<(int, long)>();

        bool Tim(int idx, long conLai)
        {
            if (conLai == 0) return true;
            if (idx >= mg.Length) return false;
            if (conLai > tongConLai[idx]) return false;
            if (thatBai.Contains((idx, conLai))) return false;

            long toiDa = Math.Min(coSan[idx], conLai / mg[idx]);
            for (long c = toiDa; c >= 0; c--)
            {
                chon[idx] = (int)c;
                if (Tim(idx + 1, conLai - c * mg[idx])) return true;
            }

            chon[idx] = 0;
            thatBai.Add((idx, conLai));
            return false;
        }

        phuongAn = new Dictionary<long, int>();
        if (soTien <= 0 || !Tim(0, soTien)) return false;

        for (int i = 0; i < mg.Length; i++)
            if (chon[i] > 0) phuongAn[mg[i]] = chon[i];
        return true;
    }

    public GiaoDich NopTien(string maGd, long soTien, string ghiChu, IReadOnlyDictionary<long, int> bangKe)
    {
        KiemTraBangKe(soTien, bangKe);
        foreach (var (menhGia, soTo) in bangKe)
            _tonKho[menhGia] += soTo;
        return ThemGiaoDich(HinhThucGiaoDich.NopTien, maGd, soTien, ghiChu, bangKe);
    }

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

    private static void KiemTraBangKe(long soTien, IReadOnlyDictionary<long, int> bangKe)
    {
        long tong = bangKe.Sum(kv => kv.Key * kv.Value);
        if (tong != soTien)
            throw new InvalidOperationException("Tổng bảng kê không khớp với số tiền giao dịch.");
    }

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
