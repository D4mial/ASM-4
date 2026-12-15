#nullable disable
// GIAO DIỆN FORM CHÍNH (Quản lý dòng tiền giao dịch)
// (File do Form Designer tạo ra - nên chỉnh giao diện bằng cách kéo thả trong Designer.)
namespace ASM4._3;

partial class FromQLDongTien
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
        DataGridViewCellStyle rightStyle = new DataGridViewCellStyle();
        menuStrip1 = new MenuStrip();
        mnuThongKe = new ToolStripMenuItem();
        mnuBangKeLoaiTien = new ToolStripMenuItem();
        lblTitle = new Label();
        lblHinhThuc = new Label();
        cboHinhThuc = new ComboBox();
        lblMaGd = new Label();
        txtMaGd = new TextBox();
        lblSoTien = new Label();
        txtSoTien = new TextBox();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        btnThem = new Button();
        dgvGiaoDich = new DataGridView();
        colSTT = new DataGridViewTextBoxColumn();
        colMaGD = new DataGridViewTextBoxColumn();
        colHinhThuc = new DataGridViewTextBoxColumn();
        colSoTien = new DataGridViewTextBoxColumn();
        lblSoDuLabel = new Label();
        lblSoDu = new Label();
        menuStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.ImageScalingSize = new Size(20, 20);
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuThongKe });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(900, 28);
        menuStrip1.TabIndex = 0;
        menuStrip1.Text = "menuStrip1";
        // 
        // mnuThongKe
        // 
        mnuThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuBangKeLoaiTien });
        mnuThongKe.Name = "mnuThongKe";
        mnuThongKe.Size = new Size(77, 24);
        mnuThongKe.Text = "Thống kê";
        // 
        // mnuBangKeLoaiTien
        // 
        mnuBangKeLoaiTien.Name = "mnuBangKeLoaiTien";
        mnuBangKeLoaiTien.ShortcutKeys = Keys.F1;
        mnuBangKeLoaiTien.Size = new Size(250, 26);
        mnuBangKeLoaiTien.Text = "Bảng kê các loại tiền";
        mnuBangKeLoaiTien.Click += mnuBangKeLoaiTien_Click;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.Blue;
        lblTitle.Location = new Point(0, 40);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(900, 45);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Quản lý dòng tiền giao dịch";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHinhThuc
        // 
        lblHinhThuc.AutoSize = true;
        lblHinhThuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblHinhThuc.Location = new Point(20, 105);
        lblHinhThuc.Name = "lblHinhThuc";
        lblHinhThuc.Size = new Size(76, 20);
        lblHinhThuc.TabIndex = 2;
        lblHinhThuc.Text = "Hình thức";
        // 
        // cboHinhThuc
        // 
        cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHinhThuc.FormattingEnabled = true;
        cboHinhThuc.Location = new Point(110, 102);
        cboHinhThuc.Name = "cboHinhThuc";
        cboHinhThuc.Size = new Size(230, 28);
        cboHinhThuc.TabIndex = 3;
        // 
        // lblMaGd
        // 
        lblMaGd.AutoSize = true;
        lblMaGd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblMaGd.Location = new Point(20, 150);
        lblMaGd.Name = "lblMaGd";
        lblMaGd.Size = new Size(41, 20);
        lblMaGd.TabIndex = 4;
        lblMaGd.Text = "MGD";
        // 
        // txtMaGd
        // 
        txtMaGd.Location = new Point(110, 147);
        txtMaGd.Name = "txtMaGd";
        txtMaGd.Size = new Size(230, 27);
        txtMaGd.TabIndex = 5;
        // 
        // lblSoTien
        // 
        lblSoTien.AutoSize = true;
        lblSoTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblSoTien.Location = new Point(20, 195);
        lblSoTien.Name = "lblSoTien";
        lblSoTien.Size = new Size(63, 20);
        lblSoTien.TabIndex = 6;
        lblSoTien.Text = "Số tiền:";
        // 
        // txtSoTien
        // 
        txtSoTien.Location = new Point(110, 192);
        txtSoTien.Name = "txtSoTien";
        txtSoTien.Size = new Size(230, 27);
        txtSoTien.TabIndex = 7;
        txtSoTien.TextAlign = HorizontalAlignment.Right;
        txtSoTien.TextChanged += txtSoTien_TextChanged;
        txtSoTien.KeyPress += txtSoTien_KeyPress;
        // 
        // lblGhiChu
        // 
        lblGhiChu.AutoSize = true;
        lblGhiChu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblGhiChu.Location = new Point(20, 240);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Size = new Size(64, 20);
        lblGhiChu.TabIndex = 8;
        lblGhiChu.Text = "Ghi Chú";
        // 
        // txtGhiChu
        // 
        txtGhiChu.Location = new Point(110, 237);
        txtGhiChu.Multiline = true;
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.ScrollBars = ScrollBars.Vertical;
        txtGhiChu.Size = new Size(230, 140);
        txtGhiChu.TabIndex = 9;
        // 
        // btnThem
        // 
        btnThem.Location = new Point(110, 395);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(100, 35);
        btnThem.TabIndex = 10;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = true;
        btnThem.Click += btnThem_Click;
        // 
        // dgvGiaoDich
        // 
        dgvGiaoDich.AllowUserToAddRows = false;
        dgvGiaoDich.AllowUserToDeleteRows = false;
        dgvGiaoDich.AllowUserToResizeRows = false;
        dgvGiaoDich.BackgroundColor = Color.DarkGray;
        dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaGD, colHinhThuc, colSoTien });
        dgvGiaoDich.Location = new Point(370, 100);
        dgvGiaoDich.MultiSelect = false;
        dgvGiaoDich.Name = "dgvGiaoDich";
        dgvGiaoDich.ReadOnly = true;
        dgvGiaoDich.RowHeadersWidth = 30;
        dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGiaoDich.Size = new Size(510, 340);
        dgvGiaoDich.TabIndex = 11;
        // 
        // colSTT
        // 
        colSTT.FillWeight = 12F;
        colSTT.HeaderText = "STT";
        colSTT.Name = "colSTT";
        colSTT.ReadOnly = true;
        // 
        // colMaGD
        // 
        colMaGD.FillWeight = 28F;
        colMaGD.HeaderText = "Mã GD";
        colMaGD.Name = "colMaGD";
        colMaGD.ReadOnly = true;
        // 
        // colHinhThuc
        // 
        colHinhThuc.FillWeight = 25F;
        colHinhThuc.HeaderText = "Hình thức";
        colHinhThuc.Name = "colHinhThuc";
        colHinhThuc.ReadOnly = true;
        // 
        // colSoTien
        // 
        rightStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colSoTien.DefaultCellStyle = rightStyle;
        colSoTien.FillWeight = 35F;
        colSoTien.HeaderText = "Số tiền";
        colSoTien.Name = "colSoTien";
        colSoTien.ReadOnly = true;
        // 
        // lblSoDuLabel
        // 
        lblSoDuLabel.AutoSize = true;
        lblSoDuLabel.Location = new Point(650, 457);
        lblSoDuLabel.Name = "lblSoDuLabel";
        lblSoDuLabel.Size = new Size(52, 20);
        lblSoDuLabel.TabIndex = 12;
        lblSoDuLabel.Text = "Số dư:";
        // 
        // lblSoDu
        // 
        lblSoDu.BorderStyle = BorderStyle.Fixed3D;
        lblSoDu.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblSoDu.Location = new Point(710, 453);
        lblSoDu.Name = "lblSoDu";
        lblSoDu.Size = new Size(170, 28);
        lblSoDu.TabIndex = 13;
        lblSoDu.Text = "0";
        lblSoDu.TextAlign = ContentAlignment.MiddleRight;
        // 
        // FromQLDongTien
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Controls.Add(lblSoDu);
        Controls.Add(lblSoDuLabel);
        Controls.Add(dgvGiaoDich);
        Controls.Add(btnThem);
        Controls.Add(txtGhiChu);
        Controls.Add(lblGhiChu);
        Controls.Add(txtSoTien);
        Controls.Add(lblSoTien);
        Controls.Add(txtMaGd);
        Controls.Add(lblMaGd);
        Controls.Add(cboHinhThuc);
        Controls.Add(lblHinhThuc);
        Controls.Add(lblTitle);
        Controls.Add(menuStrip1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MainMenuStrip = menuStrip1;
        MaximizeBox = false;
        Name = "FromQLDongTien";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý dòng tiền";
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1; // Thanh menu
    private ToolStripMenuItem mnuThongKe; // Menu "Thống kê"
    private ToolStripMenuItem mnuBangKeLoaiTien; // Mục "Bảng kê các loại tiền" (F1)
    private Label lblTitle; // Tiêu đề form
    private Label lblHinhThuc; // Nhãn "Hình thức"
    private ComboBox cboHinhThuc; // Chọn Nộp tiền / Rút tiền
    private Label lblMaGd; // Nhãn "MGD"
    private TextBox txtMaGd; // Nhập mã giao dịch
    private Label lblSoTien; // Nhãn "Số tiền"
    private TextBox txtSoTien; // Nhập số tiền (tự định dạng)
    private Label lblGhiChu; // Nhãn "Ghi Chú"
    private TextBox txtGhiChu; // Ghi chú nhiều dòng
    private Button btnThem; // Nút Thêm giao dịch
    private DataGridView dgvGiaoDich; // Lưới danh sách giao dịch
    private DataGridViewTextBoxColumn colSTT; // Cột STT
    private DataGridViewTextBoxColumn colMaGD; // Cột Mã GD
    private DataGridViewTextBoxColumn colHinhThuc; // Cột Hình thức
    private DataGridViewTextBoxColumn colSoTien; // Cột Số tiền
    private Label lblSoDuLabel; // Nhãn "Số dư:"
    private Label lblSoDu; // Hiển thị số dư hiện tại
}
