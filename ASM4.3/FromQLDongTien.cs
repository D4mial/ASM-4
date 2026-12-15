namespace ASM4._3;

// =====================================================================
// FORM CHÍNH: "Quản lý dòng tiền giao dịch"
// Nhập hình thức / MGD / số tiền / ghi chú, bấm Thêm để mở bảng kê,
// hiển thị danh sách giao dịch và số dư.
// =====================================================================
public partial class FromQLDongTien : Form
{
    // Đối tượng xử lý nghiệp vụ (lưu giao dịch, số dư, tồn kho tiền)
    private readonly QuanLyDongTienService _service = new();

    // Cờ chống lặp vô hạn khi tự định dạng ô số tiền (gán Text sẽ gọi lại TextChanged)
    private bool _dangDinhDang;

    public FromQLDongTien()
    {
        InitializeComponent();

        // Nạp 2 lựa chọn cho combobox Hình thức và chọn mặc định "Nộp tiền"
        cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
        cboHinhThuc.SelectedIndex = 0;
        CapNhatSoDu();
    }

    /// <summary>Hình thức đang chọn trong combobox.</summary>
    private HinhThucGiaoDich HinhThucDangChon =>
        cboHinhThuc.SelectedIndex == 0 ? HinhThucGiaoDich.NopTien : HinhThucGiaoDich.RutTien;

    /// <summary>Lọc ra chỉ các ký tự số trong chuỗi, ví dụ "1,460,000" -> "1460000".</summary>
    private static string LaySoChuSo(string text) =>
        new(text.Where(char.IsDigit).ToArray());

    /// <summary>Hiển thị số dư hiện tại lên nhãn Số dư.</summary>
    private void CapNhatSoDu() => lblSoDu.Text = MenhGiaTien.DinhDang(_service.SoDu);

    // ---------------------------------------------------------------
    // Ô SỐ TIỀN: chỉ cho nhập số và tự định dạng dạng 1,460,000
    // ---------------------------------------------------------------

    /// <summary>Chặn mọi ký tự không phải chữ số (vẫn cho phím điều khiển như Backspace).</summary>
    private void txtSoTien_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    /// <summary>Mỗi khi nội dung ô thay đổi: lọc số, giới hạn 12 chữ số, thêm dấu phẩy.</summary>
    private void txtSoTien_TextChanged(object? sender, EventArgs e)
    {
        if (_dangDinhDang) return;     // Đang tự định dạng thì bỏ qua
        _dangDinhDang = true;

        string digits = LaySoChuSo(txtSoTien.Text);
        if (digits.Length > 12) digits = digits[..12];     // Tránh tràn số

        txtSoTien.Text = digits.Length == 0
            ? string.Empty
            : MenhGiaTien.DinhDang(long.Parse(digits));
        txtSoTien.SelectionStart = txtSoTien.TextLength;   // Đưa con trỏ về cuối ô

        _dangDinhDang = false;
    }

    // ---------------------------------------------------------------
    // NÚT THÊM: kiểm tra -> mở bảng kê -> lưu giao dịch
    // ---------------------------------------------------------------
    private void btnThem_Click(object? sender, EventArgs e)
    {
        string maGd = txtMaGd.Text.Trim();
        string chuoiSo = LaySoChuSo(txtSoTien.Text);

        // 1. MGD và Số tiền không được để trống
        if (maGd.Length == 0)
        {
            Canh("MGD không được để trống.");
            txtMaGd.Focus();
            return;
        }
        if (chuoiSo.Length == 0)
        {
            Canh("Số tiền không được để trống.");
            txtSoTien.Focus();
            return;
        }

        long soTien = long.Parse(chuoiSo);
        var hinhThuc = HinhThucDangChon;

        // 2. Kiểm tra bội số 1000, trùng mã, rút vượt số dư...
        string? loi = _service.KiemTra(hinhThuc, maGd, soTien);
        if (loi != null)
        {
            Canh(loi);
            return;
        }

        string ghiChu = txtGhiChu.Text.Trim();
        GiaoDich gd;

        if (hinhThuc == HinhThucGiaoDich.NopTien)
        {
            // 3a. NỘP TIỀN: mở bảng kê cho người dùng tự nhập số tờ
            using var dlg = new BFromBangKeDongTien(CheDoBangKe.NopTien, soTien);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;   // Đóng form mà không Lưu -> hủy
            gd = _service.NopTien(maGd, soTien, ghiChu, dlg.KetQua);
        }
        else
        {
            // 3b. RÚT TIỀN: đủ tiền nhưng phải có đúng số tờ/mệnh giá để trả
            if (!_service.TryLapPhuongAnRut(soTien, out var phuongAn))
            {
                Canh("Số lượng tờ và mệnh giá hiện có không đáp ứng được số tiền cần rút.");
                return;
            }

            // Mở bảng kê với số tờ điền sẵn, không cho sửa
            using var dlg = new BFromBangKeDongTien(CheDoBangKe.RutTien, soTien, phuongAn);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            gd = _service.RutTien(maGd, soTien, ghiChu, dlg.KetQua);
        }

        // 4. Thêm dòng giao dịch mới vào lưới và chọn dòng đó
        dgvGiaoDich.Rows.Add(gd.STT, gd.MaGD, gd.TenHinhThuc, MenhGiaTien.DinhDang(gd.SoTien));
        dgvGiaoDich.CurrentCell = dgvGiaoDich.Rows[^1].Cells[0];

        // 5. Cập nhật số dư, xóa trắng ô nhập để nhập giao dịch tiếp theo
        CapNhatSoDu();
        txtMaGd.Clear();
        txtSoTien.Clear();
        txtGhiChu.Clear();
        txtMaGd.Focus();

        MessageBox.Show($"{gd.TenHinhThuc} thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------------------------------------------------------------
    // MENU THỐNG KÊ > BẢNG KÊ CÁC LOẠI TIỀN (phím F1)
    // Hiển thị số tờ tiền đang có của từng mệnh giá (chỉ xem)
    // ---------------------------------------------------------------
    private void mnuBangKeLoaiTien_Click(object? sender, EventArgs e)
    {
        using var dlg = new BFromBangKeDongTien(CheDoBangKe.ThongKe, _service.SoDu, _service.TonKho);
        dlg.ShowDialog(this);
    }

    /// <summary>Hiện hộp thoại cảnh báo.</summary>
    private static void Canh(string noiDung) =>
        MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
