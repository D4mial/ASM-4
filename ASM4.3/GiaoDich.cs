using System.Globalization;

namespace ASM4._3;

public enum HinhThucGiaoDich
{
    NopTien,
    RutTien
}

public enum CheDoBangKe
{
    NopTien,
    RutTien,
    ThongKe
}

public class GiaoDich
{
    public int STT { get; init; }
    public string MaGD { get; init; } = string.Empty;
    public HinhThucGiaoDich HinhThuc { get; init; }
    public long SoTien { get; init; }
    public string GhiChu { get; init; } = string.Empty;

    public IReadOnlyDictionary<long, int> BangKe { get; init; } = new Dictionary<long, int>();

    public string TenHinhThuc => HinhThuc == HinhThucGiaoDich.NopTien ? "Nộp tiền" : "Rút tiền";
}

public static class MenhGiaTien
{
    public static readonly long[] DanhSach =
        { 500_000, 200_000, 100_000, 50_000, 20_000, 10_000, 5_000, 2_000, 1_000 };

    // Trả về tên mệnh giá để hiển thị, ví dụ 500000 -> "500000VND".
    public static string Ten(long menhGia) => $"{menhGia}VND";

    // Định dạng số tiền có dấu phẩy, ví dụ 1460000 -> "1,460,000".
    public static string DinhDang(long soTien) =>
        soTien.ToString("N0", CultureInfo.InvariantCulture);
}
