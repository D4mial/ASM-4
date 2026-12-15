#nullable disable
// GIAO DIỆN FORM BẢNG KÊ CÁC LOẠI TIỀN
// (File do Form Designer tạo ra - nên chỉnh giao diện bằng cách kéo thả trong Designer.)
namespace ASM4._3;

partial class BFromBangKeDongTien
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblTongTienLabel = new Label();
        lblTongTien = new Label();
        dgvBangKe = new DataGridView();
        colMenhGia = new DataGridViewTextBoxColumn();
        colSoTo = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        btnLuu = new Button();
        lblTongCongLabel = new Label();
        lblTongCong = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvBangKe).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.Blue;
        lblTitle.Location = new Point(0, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(620, 45);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Bảng kê các loại tiền";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTongTienLabel
        // 
        lblTongTienLabel.AutoSize = true;
        lblTongTienLabel.Location = new Point(190, 68);
        lblTongTienLabel.Name = "lblTongTienLabel";
        lblTongTienLabel.Size = new Size(83, 20);
        lblTongTienLabel.TabIndex = 1;
        lblTongTienLabel.Text = "Tổng số tiền:";
        // 
        // lblTongTien
        // 
        lblTongTien.BackColor = SystemColors.Control;
        lblTongTien.BorderStyle = BorderStyle.Fixed3D;
        lblTongTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblTongTien.Location = new Point(290, 64);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.Size = new Size(160, 28);
        lblTongTien.TabIndex = 2;
        lblTongTien.Text = "0";
        lblTongTien.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dgvBangKe
        // 
        dgvBangKe.AllowUserToAddRows = false;
        dgvBangKe.AllowUserToDeleteRows = false;
        dgvBangKe.AllowUserToResizeRows = false;
        dgvBangKe.BackgroundColor = Color.DarkGray;
        dgvBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvBangKe.Columns.AddRange(new DataGridViewColumn[] { colMenhGia, colSoTo, colThanhTien });
        dgvBangKe.Location = new Point(20, 105);
        dgvBangKe.MultiSelect = false;
        dgvBangKe.Name = "dgvBangKe";
        dgvBangKe.RowHeadersWidth = 30;
        dgvBangKe.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgvBangKe.Size = new Size(580, 365);
        dgvBangKe.TabIndex = 3;
        dgvBangKe.CellParsing += dgvBangKe_CellParsing;
        dgvBangKe.CellValidating += dgvBangKe_CellValidating;
        dgvBangKe.CellValueChanged += dgvBangKe_CellValueChanged;
        dgvBangKe.DataError += dgvBangKe_DataError;
        // 
        // colMenhGia
        // 
        colMenhGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colMenhGia.FillWeight = 40F;
        colMenhGia.HeaderText = "Mệnh giá";
        colMenhGia.Name = "colMenhGia";
        colMenhGia.ReadOnly = true;
        colMenhGia.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colSoTo
        // 
        colSoTo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colSoTo.FillWeight = 25F;
        colSoTo.HeaderText = "Số tờ";
        colSoTo.Name = "colSoTo";
        colSoTo.SortMode = DataGridViewColumnSortMode.NotSortable;
        colSoTo.ValueType = typeof(int);
        // 
        // colThanhTien
        // 
        colThanhTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colThanhTien.FillWeight = 35F;
        colThanhTien.HeaderText = "Thành Tiền";
        colThanhTien.Name = "colThanhTien";
        colThanhTien.ReadOnly = true;
        colThanhTien.SortMode = DataGridViewColumnSortMode.NotSortable;
        colThanhTien.ValueType = typeof(long);
        // 
        // btnLuu
        // 
        btnLuu.Enabled = false;
        btnLuu.Location = new Point(20, 490);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(130, 35);
        btnLuu.TabIndex = 4;
        btnLuu.Text = "Lưu / Cập nhật";
        btnLuu.UseVisualStyleBackColor = true;
        btnLuu.Click += btnLuu_Click;
        // 
        // lblTongCongLabel
        // 
        lblTongCongLabel.AutoSize = true;
        lblTongCongLabel.Location = new Point(330, 497);
        lblTongCongLabel.Name = "lblTongCongLabel";
        lblTongCongLabel.Size = new Size(74, 20);
        lblTongCongLabel.TabIndex = 5;
        lblTongCongLabel.Text = "Tổng cộng:";
        // 
        // lblTongCong
        // 
        lblTongCong.BorderStyle = BorderStyle.Fixed3D;
        lblTongCong.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblTongCong.Location = new Point(410, 493);
        lblTongCong.Name = "lblTongCong";
        lblTongCong.Size = new Size(190, 28);
        lblTongCong.TabIndex = 6;
        lblTongCong.Text = "0";
        lblTongCong.TextAlign = ContentAlignment.MiddleRight;
        // 
        // BFromBangKeDongTien
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(620, 545);
        Controls.Add(lblTongCong);
        Controls.Add(lblTongCongLabel);
        Controls.Add(btnLuu);
        Controls.Add(dgvBangKe);
        Controls.Add(lblTongTien);
        Controls.Add(lblTongTienLabel);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "BFromBangKeDongTien";
        StartPosition = FormStartPosition.CenterParent;
        Text = "BangKeCacLoaiTien";
        ((System.ComponentModel.ISupportInitialize)dgvBangKe).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle; // Tiêu đề "Bảng kê các loại tiền"
    private Label lblTongTienLabel; // Nhãn "Tổng số tiền:"
    private Label lblTongTien; // Hiển thị tổng số tiền cần kê
    private DataGridView dgvBangKe; // Lưới bảng kê các mệnh giá
    private DataGridViewTextBoxColumn colMenhGia; // Cột Mệnh giá (chỉ đọc)
    private DataGridViewTextBoxColumn colSoTo; // Cột Số tờ (nhập ở chế độ nộp tiền)
    private DataGridViewTextBoxColumn colThanhTien; // Cột Thành tiền = mệnh giá x số tờ (chỉ đọc)
    private Button btnLuu; // Nút Lưu / Cập nhật
    private Label lblTongCongLabel; // Nhãn "Tổng cộng:"
    private Label lblTongCong; // Hiển thị tổng cộng các thành tiền
}
