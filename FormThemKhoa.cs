namespace BAI01_QuanLySinhVien
{
    public partial class FormThemKhoa : Form
    {
        public string? TenKhoaMoi { get; private set; }

        public FormThemKhoa()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            TenKhoaMoi = txtTenKhoa.Text.Trim();
            if (string.IsNullOrWhiteSpace(TenKhoaMoi))
            {
                MessageBox.Show("Vui lòng nhập tên Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
