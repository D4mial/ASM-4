namespace ASM4._3;

public partial class BFromBangKeDongTien : Form
{
    private readonly CheDoBangKe _cheDo;
    private readonly long _tongTien;
    private bool _dangTinh;

    public Dictionary<long, int> KetQua { get; private set; } = new();

    // Hàm khởi tạo form bảng kê: nhận chế độ, tổng tiền, số tờ điền sẵn rồi nạp dữ liệu.
    public BFromBangKeDongTien(CheDoBangKe cheDo, long tongTien, IReadOnlyDictionary<long, int>? duLieu = null)
    {
        InitializeComponent();

        _cheDo = cheDo;
        _tongTien = tongTien;

        lblTongTien.Text = MenhGiaTien.DinhDang(tongTien);

        colSoTo.ReadOnly = cheDo != CheDoBangKe.NopTien;

        NapDuLieu(duLieu);
        TinhTong();
    }

    // Đổ các dòng mệnh giá vào lưới bảng kê.
    private void NapDuLieu(IReadOnlyDictionary<long, int>? duLieu)
    {
        foreach (long menhGia in MenhGiaTien.DanhSach)
        {
            if (_cheDo != CheDoBangKe.ThongKe && menhGia > _tongTien)
                continue;

            int soTo = 0;
            duLieu?.TryGetValue(menhGia, out soTo);

            int index = dgvBangKe.Rows.Add(MenhGiaTien.Ten(menhGia), soTo, menhGia * soTo);
            dgvBangKe.Rows[index].Tag = menhGia;
        }
    }

    // Đọc số tờ của một dòng (ô trống tính là 0).
    private int LaySoTo(DataGridViewRow row)
    {
        object? value = row.Cells[colSoTo.Index].Value;
        return value is null or DBNull ? 0 : Convert.ToInt32(value);
    }

    // Tính thành tiền từng dòng và tổng cộng, đổi màu tổng cộng, bật/tắt nút Lưu.
    private void TinhTong()
    {
        _dangTinh = true;
        long tong = 0;

        foreach (DataGridViewRow row in dgvBangKe.Rows)
        {
            long menhGia = (long)row.Tag!;
            long thanhTien = menhGia * LaySoTo(row);
            row.Cells[colThanhTien.Index].Value = thanhTien;
            tong += thanhTien;
        }

        lblTongCong.Text = MenhGiaTien.DinhDang(tong);

        if (_cheDo == CheDoBangKe.NopTien)
        {
            lblTongCong.ForeColor = tong > _tongTien ? Color.Red
                                  : tong < _tongTien ? Color.Green
                                  : Color.Black;
        }
        else
        {
            lblTongCong.ForeColor = Color.Black;
        }

        btnLuu.Enabled = _cheDo switch
        {
            CheDoBangKe.NopTien => tong == _tongTien && _tongTien > 0,
            CheDoBangKe.RutTien => tong == _tongTien && _tongTien > 0,
            _ => false
        };

        _dangTinh = false;
    }

    // Khi sửa số tờ thì tính lại tổng.
    private void dgvBangKe_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_dangTinh || e.RowIndex < 0 || e.ColumnIndex != colSoTo.Index) return;
        TinhTong();
    }

    // Ô Số tờ để trống thì hiểu là 0.
    private void dgvBangKe_CellParsing(object? sender, DataGridViewCellParsingEventArgs e)
    {
        if (e.ColumnIndex == colSoTo.Index && string.IsNullOrWhiteSpace(e.Value?.ToString()))
        {
            e.Value = 0;
            e.ParsingApplied = true;
        }
    }

    // Chỉ cho nhập số nguyên không âm vào cột Số tờ.
    private void dgvBangKe_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex != colSoTo.Index || colSoTo.ReadOnly) return;

        string text = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;
        if (text.Length == 0) return;

        if (!int.TryParse(text, out int value) || value < 0)
        {
            MessageBox.Show("Số tờ phải là số nguyên không âm.", "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Cancel = true;
        }
    }

    // Bỏ qua lỗi dữ liệu của lưới để chương trình không bị dừng.
    private void dgvBangKe_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
    }

    // Nút Lưu/Cập nhật: lấy kết quả bảng kê, trả OK cho form chính rồi đóng form.
    private void btnLuu_Click(object? sender, EventArgs e)
    {
        dgvBangKe.EndEdit();

        var ketQua = new Dictionary<long, int>();
        foreach (DataGridViewRow row in dgvBangKe.Rows)
        {
            int soTo = LaySoTo(row);
            if (soTo > 0) ketQua[(long)row.Tag!] = soTo;
        }

        KetQua = ketQua;
        DialogResult = DialogResult.OK;
        Close();
    }
}
