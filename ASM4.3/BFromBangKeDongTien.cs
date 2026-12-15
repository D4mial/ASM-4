namespace ASM4._3;

// =====================================================================
// FORM "BẢNG KÊ CÁC LOẠI TIỀN" (hộp thoại)
// Dùng cho 3 trường hợp (xem CheDoBangKe): nộp tiền, rút tiền, thống kê.
// =====================================================================
public partial class BFromBangKeDongTien : Form
{
    private readonly CheDoBangKe _cheDo;   // Chế độ đang hiển thị
    private readonly long _tongTien;       // Tổng số tiền cần kê (số tiền giao dịch / số dư)
    private bool _dangTinh;                // Cờ chống lặp khi chương trình tự ghi giá trị vào ô

    /// <summary>Kết quả bảng kê (mệnh giá -> số tờ) sau khi nhấn Lưu. Form chính sẽ đọc giá trị này.</summary>
    public Dictionary<long, int> KetQua { get; private set; } = new();

    /// <param name="cheDo">Nộp tiền / Rút tiền / Thống kê.</param>
    /// <param name="tongTien">Tổng số tiền cần kê.</param>
    /// <param name="duLieu">Số tờ điền sẵn (rút tiền và thống kê); nộp tiền thì để null.</param>
    public BFromBangKeDongTien(CheDoBangKe cheDo, long tongTien, IReadOnlyDictionary<long, int>? duLieu = null)
    {
        InitializeComponent();

        _cheDo = cheDo;
        _tongTien = tongTien;

        lblTongTien.Text = MenhGiaTien.DinhDang(tongTien);

        // Chỉ chế độ Nộp tiền mới cho sửa cột Số tờ
        colSoTo.ReadOnly = cheDo != CheDoBangKe.NopTien;

        NapDuLieu(duLieu);
        TinhTong();
    }

    /// <summary>Đổ các dòng mệnh giá vào lưới.</summary>
    private void NapDuLieu(IReadOnlyDictionary<long, int>? duLieu)
    {
        foreach (long menhGia in MenhGiaTien.DanhSach)
        {
            // Chỉ hiển thị các tờ có mệnh giá không vượt quá tổng tiền (trừ chế độ thống kê)
            // Ví dụ nộp 300,000 thì không hiện tờ 500,000
            if (_cheDo != CheDoBangKe.ThongKe && menhGia > _tongTien)
                continue;

            int soTo = 0;
            duLieu?.TryGetValue(menhGia, out soTo);   // Lấy số tờ điền sẵn (nếu có)

            // Thêm 1 dòng: Mệnh giá | Số tờ | Thành tiền
            int index = dgvBangKe.Rows.Add(MenhGiaTien.Ten(menhGia), soTo, menhGia * soTo);
            dgvBangKe.Rows[index].Tag = menhGia;      // Lưu giá trị mệnh giá dạng số vào Tag để tính toán
        }
    }

    /// <summary>Đọc số tờ ở một dòng (ô trống coi như 0).</summary>
    private int LaySoTo(DataGridViewRow row)
    {
        object? value = row.Cells[colSoTo.Index].Value;
        return value is null or DBNull ? 0 : Convert.ToInt32(value);
    }

    /// <summary>
    /// Tính lại Thành tiền từng dòng và Tổng cộng, đổi màu Tổng cộng,
    /// bật/tắt nút Lưu/Cập nhật theo từng chế độ.
    /// </summary>
    private void TinhTong()
    {
        _dangTinh = true;
        long tong = 0;

        foreach (DataGridViewRow row in dgvBangKe.Rows)
        {
            long menhGia = (long)row.Tag!;
            long thanhTien = menhGia * LaySoTo(row);          // Thành tiền = mệnh giá x số tờ
            row.Cells[colThanhTien.Index].Value = thanhTien;
            tong += thanhTien;
        }

        lblTongCong.Text = MenhGiaTien.DinhDang(tong);

        // Nộp tiền: vượt quá -> đỏ, chưa đủ -> xanh, đúng -> đen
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

        // Nút Lưu chỉ bật khi tổng cộng đúng bằng tổng số tiền (nộp/rút); chế độ thống kê luôn mờ
        btnLuu.Enabled = _cheDo switch
        {
            CheDoBangKe.NopTien => tong == _tongTien && _tongTien > 0,
            CheDoBangKe.RutTien => tong == _tongTien && _tongTien > 0,
            _ => false
        };

        _dangTinh = false;
    }

    /// <summary>Người dùng sửa số tờ -> tính lại tổng ngay.</summary>
    private void dgvBangKe_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_dangTinh || e.RowIndex < 0 || e.ColumnIndex != colSoTo.Index) return;
        TinhTong();
    }

    /// <summary>Ô Số tờ để trống thì hiểu là 0.</summary>
    private void dgvBangKe_CellParsing(object? sender, DataGridViewCellParsingEventArgs e)
    {
        if (e.ColumnIndex == colSoTo.Index && string.IsNullOrWhiteSpace(e.Value?.ToString()))
        {
            e.Value = 0;
            e.ParsingApplied = true;
        }
    }

    /// <summary>Chỉ cho nhập số nguyên không âm vào cột Số tờ.</summary>
    private void dgvBangKe_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex != colSoTo.Index || colSoTo.ReadOnly) return;

        string text = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;
        if (text.Length == 0) return;

        if (!int.TryParse(text, out int value) || value < 0)
        {
            MessageBox.Show("Số tờ phải là số nguyên không âm.", "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Cancel = true;     // Giữ người dùng lại ô đó để nhập lại
        }
    }

    /// <summary>Bỏ qua lỗi dữ liệu của lưới (ví dụ nhập chữ) để chương trình không bị văng.</summary>
    private void dgvBangKe_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
    }

    /// <summary>
    /// Nút Lưu/Cập nhật: gom số tờ (> 0) vào KetQua, báo kết quả OK cho form chính rồi đóng form.
    /// Form chính sẽ thêm giao dịch và hiện thông báo thành công.
    /// </summary>
    private void btnLuu_Click(object? sender, EventArgs e)
    {
        dgvBangKe.EndEdit();     // Chốt ô đang nhập dở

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
