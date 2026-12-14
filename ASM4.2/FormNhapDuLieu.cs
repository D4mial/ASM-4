namespace ASM4._2
{
    public partial class FormNhapDuLieu : Form
    {
        public string DuLieu => txtDuLieu.Text;

        public FormNhapDuLieu(string duLieuCu)
        {
            InitializeComponent();
            txtDuLieu.Text = duLieuCu;
        }
    }
}
