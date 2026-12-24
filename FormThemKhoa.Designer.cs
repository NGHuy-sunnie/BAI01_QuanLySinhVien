namespace BAI01_QuanLySinhVien
{
    partial class FormThemKhoa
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
            lblTieuDe = new Label();
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.SkyBlue;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = SystemColors.Highlight;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(384, 52);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THÊM KHOA MỚI";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(24, 78);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(71, 20);
            lblTenKhoa.TabIndex = 1;
            lblTenKhoa.Text = "Tên Khoa:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(27, 105);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(330, 27);
            txtTenKhoa.TabIndex = 2;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.SeaGreen;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(125, 152);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(110, 36);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Gray;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(247, 152);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(110, 36);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormThemKhoa
            // 
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(384, 211);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtTenKhoa);
            Controls.Add(lblTenKhoa);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm Khoa Mới";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;
    }
}
