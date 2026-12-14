namespace ASM4._2
{
    partial class FormNhapDuLieu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHuongDan = new Label();
            txtDuLieu = new TextBox();
            btnOK = new Button();
            btnHuy = new Button();
            SuspendLayout();
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.AutoSize = true;
            lblHuongDan.Location = new Point(12, 12);
            lblHuongDan.Text = "Nhập dữ liệu cho scanf / cin (cách nhau bằng dấu cách hoặc xuống dòng):";
            txtDuLieu.Name = "txtDuLieu";
            txtDuLieu.Location = new Point(12, 40);
            txtDuLieu.Size = new Size(436, 170);
            txtDuLieu.Multiline = true;
            txtDuLieu.AcceptsReturn = true;
            txtDuLieu.ScrollBars = ScrollBars.Vertical;
            txtDuLieu.Font = new Font("Cascadia Mono", 12F);
            btnOK.Name = "btnOK";
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(256, 222);
            btnOK.Size = new Size(92, 32);
            btnOK.Text = "Chạy";
            btnHuy.Name = "btnHuy";
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(356, 222);
            btnHuy.Size = new Size(92, 32);
            btnHuy.Text = "Hủy";
            Controls.Add(lblHuongDan);
            Controls.Add(txtDuLieu);
            Controls.Add(btnOK);
            Controls.Add(btnHuy);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 266);
            CancelButton = btnHuy;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormNhapDuLieu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dữ liệu nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblHuongDan;
        private TextBox txtDuLieu;
        private Button btnOK;
        private Button btnHuy;
    }
}
