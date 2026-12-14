using System.Globalization;

namespace ASM4._3;

public enum HinhThucGiaoDich
{
    NopTien,
    RutTien
}

public enum CheDoBangKe
{
    NopTien,   // Người dùng nhập số tờ
    RutTien,   // Hiển thị sẵn phương án, không cho sửa
    ThongKe    // Chỉ xem tồn kho từng mệnh giá
}

public class GiaoDich
{
    public int STT { get; init; }
    public string MaGD { get; init; } = string.Empty;
    public HinhThucGiaoDich HinhThuc { get; init; }
    public long SoTien { get; init; }
    public string GhiChu { get; init; } = string.Empty;

    /// <summary>Bảng kê: mệnh giá -> số tờ.</summary>
    public IReadOnlyDictionary<long, int> BangKe { get; init; } = new Dictionary<long, int>();

    public string TenHinhThuc => HinhThuc == HinhThucGiaoDich.NopTien ? "Nộp tiền" : "Rút tiền";
}


public static class MenhGiaTien
{
    /// <summary>Các mệnh giá, sắp xếp từ lớn đến nhỏ.</summary>
    public static readonly long[] DanhSach =
        { 500_000, 200_000, 100_000, 50_000, 20_000, 10_000, 5_000, 2_000, 1_000 };

    public static string Ten(long menhGia) => $"{menhGia}VND";

    public static string DinhDang(long soTien) =>
        soTien.ToString("N0", CultureInfo.InvariantCulture);
}
