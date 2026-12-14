
namespace ASM4._3;

public partial class FromQLDongTien : Form
{
    private readonly QuanLyDongTienService _service = new();
    private bool _dangDinhDang;

    public FromQLDongTien()
    {
        InitializeComponent();

        cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
        cboHinhThuc.SelectedIndex = 0;
        CapNhatSoDu();
    }

    private HinhThucGiaoDich HinhThucDangChon =>
        cboHinhThuc.SelectedIndex == 0 ? HinhThucGiaoDich.NopTien : HinhThucGiaoDich.RutTien;

    private static string LaySoChuSo(string text) =>
        new(text.Where(char.IsDigit).ToArray());

    private void CapNhatSoDu() => lblSoDu.Text = MenhGiaTien.DinhDang(_service.SoDu);

    // ---- Ô số tiền: chỉ cho nhập số, tự định dạng 1,460,000 ----
    private void txtSoTien_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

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

    // ---- Nút Thêm ----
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

    // ---- Menu Thống kê > Bảng kê các loại tiền (F1) ----
    private void mnuBangKeLoaiTien_Click(object? sender, EventArgs e)
    {
        using var dlg = new BFromBangKeDongTien(CheDoBangKe.ThongKe, _service.SoDu, _service.TonKho);
        dlg.ShowDialog(this);
    }

    private static void Canh(string noiDung) =>
        MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
