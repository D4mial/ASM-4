using System.Globalization;

namespace ASM4._3;

// =====================================================================
// FILE NÀY CHỨA CÁC KIỂU DỮ LIỆU DÙNG CHUNG CHO TOÀN BỘ CHƯƠNG TRÌNH
// =====================================================================

/// <summary>Hình thức giao dịch: nộp tiền hoặc rút tiền.</summary>
public enum HinhThucGiaoDich
{
    NopTien,
    RutTien
}

/// <summary>
/// Chế độ hoạt động của form "Bảng kê các loại tiền".
/// Cùng một form nhưng hiển thị khác nhau tùy chế độ.
/// </summary>
public enum CheDoBangKe
{
    NopTien,   // Người dùng tự nhập số tờ cho từng mệnh giá
    RutTien,   // Chương trình điền sẵn số tờ, không cho sửa
    ThongKe    // Chỉ xem số tờ tiền đang có (menu Thống kê - F1)
}

/// <summary>Một giao dịch (một dòng trong lưới ở form chính).</summary>
public class GiaoDich
{
    public int STT { get; init; }                               // Số thứ tự giao dịch
    public string MaGD { get; init; } = string.Empty;           // Mã giao dịch (MGD)
    public HinhThucGiaoDich HinhThuc { get; init; }             // Nộp hay rút
    public long SoTien { get; init; }                           // Số tiền giao dịch
    public string GhiChu { get; init; } = string.Empty;         // Ghi chú

    /// <summary>Bảng kê của giao dịch: mệnh giá -> số tờ.</summary>
    public IReadOnlyDictionary<long, int> BangKe { get; init; } = new Dictionary<long, int>();

    /// <summary>Tên hình thức để hiển thị lên giao diện.</summary>
    public string TenHinhThuc => HinhThuc == HinhThucGiaoDich.NopTien ? "Nộp tiền" : "Rút tiền";
}

/// <summary>Các hàm/hằng liên quan đến mệnh giá tiền.</summary>
public static class MenhGiaTien
{
    /// <summary>Danh sách mệnh giá, xếp từ lớn đến nhỏ (đúng thứ tự hiển thị trong bảng kê).</summary>
    public static readonly long[] DanhSach =
        { 500_000, 200_000, 100_000, 50_000, 20_000, 10_000, 5_000, 2_000, 1_000 };

    /// <summary>Tên hiển thị của mệnh giá, ví dụ 500000 -> "500000VND".</summary>
    public static string Ten(long menhGia) => $"{menhGia}VND";

    /// <summary>Định dạng số tiền có dấu phẩy ngăn cách, ví dụ 1460000 -> "1,460,000".</summary>
    public static string DinhDang(long soTien) =>
        soTien.ToString("N0", CultureInfo.InvariantCulture);
}
