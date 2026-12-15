namespace ASM4._3;

public partial class FromQLDongTien : Form
{
    private readonly QuanLyDongTienService _service = new();

    private bool _dangDinhDang;

    // Hàm khởi tạo form chính: nạp combobox Hình thức và hiển thị số dư.
    public FromQLDongTien()
    {
        InitializeComponent();

        cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
        cboHinhThuc.SelectedIndex = 0;
        CapNhatSoDu();
    }

    private HinhThucGiaoDich HinhThucDangChon =>
        cboHinhThuc.SelectedIndex == 0 ? HinhThucGiaoDich.NopTien : HinhThucGiaoDich.RutTien;

    // Lọc chuỗi chỉ giữ lại các chữ số.
    private static string LaySoChuSo(string text) =>
        new(text.Where(char.IsDigit).ToArray());

    // Hiển thị số dư hiện tại lên nhãn Số dư.
    private void CapNhatSoDu() => lblSoDu.Text = MenhGiaTien.DinhDang(_service.SoDu);

    // Chỉ cho nhập chữ số vào ô Số tiền.
    private void txtSoTien_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    // Tự định dạng ô Số tiền có dấu phẩy (ví dụ 1,460,000).
    private void txtSoTien_TextChanged(object? sender, EventArgs e)
    {
        if (_dangDinhDang) return;
        _dangDinhDang = true;

        string digits = LaySoChuSo(txtSoTien.Text);
        if (digits.Length > 12) digits = digits[..12];

        txtSoTien.Text = digits.Length == 0
            ? string.Empty
            : MenhGiaTien.DinhDang(long.Parse(digits));
        txtSoTien.SelectionStart = txtSoTien.TextLength;

        _dangDinhDang = false;
    }

    // Nút Thêm: kiểm tra dữ liệu, mở bảng kê, lưu giao dịch và cập nhật số dư.
    private void btnThem_Click(object? sender, EventArgs e)
    {
        string maGd = txtMaGd.Text.Trim();
        string chuoiSo = LaySoChuSo(txtSoTien.Text);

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
            using var dlg = new BFromBangKeDongTien(CheDoBangKe.NopTien, soTien);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            gd = _service.NopTien(maGd, soTien, ghiChu, dlg.KetQua);
        }
        else
        {
            if (!_service.TryLapPhuongAnRut(soTien, out var phuongAn))
            {
                Canh("Số lượng tờ và mệnh giá hiện có không đáp ứng được số tiền cần rút.");
                return;
            }

            using var dlg = new BFromBangKeDongTien(CheDoBangKe.RutTien, soTien, phuongAn);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            gd = _service.RutTien(maGd, soTien, ghiChu, dlg.KetQua);
        }

        dgvGiaoDich.Rows.Add(gd.STT, gd.MaGD, gd.TenHinhThuc, MenhGiaTien.DinhDang(gd.SoTien));
        dgvGiaoDich.CurrentCell = dgvGiaoDich.Rows[^1].Cells[0];

        CapNhatSoDu();
        txtMaGd.Clear();
        txtSoTien.Clear();
        txtGhiChu.Clear();
        txtMaGd.Focus();

        MessageBox.Show($"{gd.TenHinhThuc} thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Menu Thống kê (F1): mở bảng kê số tờ tiền đang có.
    private void mnuBangKeLoaiTien_Click(object? sender, EventArgs e)
    {
        using var dlg = new BFromBangKeDongTien(CheDoBangKe.ThongKe, _service.SoDu, _service.TonKho);
        dlg.ShowDialog(this);
    }

    // Hiện hộp thoại cảnh báo.
    private static void Canh(string noiDung) =>
        MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
