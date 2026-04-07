namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmThemKhachNhanh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThemKhachNhanh));
            cboTinh = new ComboBox();
            label4 = new Label();
            txtDiaChi = new TextBox();
            label3 = new Label();
            txtDienThoai = new TextBox();
            label1 = new Label();
            txtHoVaTen = new TextBox();
            label2 = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // cboTinh
            // 
            cboTinh.FormattingEnabled = true;
            cboTinh.Items.AddRange(new object[] { "An Giang", "", "Bạc Liêu", "", "Bà Rịa – Vũng Tàu", "", "Bến Tre", "", "Bình Dương", "", "Bình Phước", "", "Cà Mau", "", "Đồng Nai", "", "Đồng Tháp", "", "Hậu Giang", "", "Kiên Giang", "", "Long An", "", "Sóc Trăng", "", "Tây Ninh", "", "Tiền Giang", "", "TP. Cần Thơ", "", "TP. Hồ Chí Minh", "", "Trà Vinh", "", "Vĩnh Long" });
            cboTinh.Location = new Point(608, 64);
            cboTinh.Margin = new Padding(4, 2, 4, 2);
            cboTinh.Name = "cboTinh";
            cboTinh.Size = new Size(170, 28);
            cboTinh.TabIndex = 20;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(456, 68);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(150, 22);
            label4.TabIndex = 19;
            label4.Text = "Tỉnh/ Thành phố: ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(125, 70);
            txtDiaChi.Margin = new Padding(4, 2, 4, 2);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(273, 27);
            txtDiaChi.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(2, 74);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(125, 22);
            label3.TabIndex = 17;
            label3.Text = "Địa chỉ cụ thể:";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(608, 22);
            txtDienThoai.Margin = new Padding(4, 2, 4, 2);
            txtDienThoai.MaxLength = 10;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(220, 27);
            txtDienThoai.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(456, 26);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(120, 22);
            label1.TabIndex = 15;
            label1.Text = "Số điện thoại:";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(125, 24);
            txtHoVaTen.Margin = new Padding(4, 2, 4, 2);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(273, 27);
            txtHoVaTen.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(2, 28);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(120, 22);
            label2.TabIndex = 13;
            label2.Text = "Họ và tên (*):";
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.FromArgb(245, 247, 250);
            btnHuyBo.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnHuyBo.FlatAppearance.BorderSize = 0;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnHuyBo.Image = (Image)resources.GetObject("btnHuyBo.Image");
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(498, 148);
            btnHuyBo.MinimumSize = new Size(100, 35);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Padding = new Padding(5, 0, 0, 0);
            btnHuyBo.Size = new Size(145, 42);
            btnHuyBo.TabIndex = 32;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.White;
            btnLuu.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnLuu.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnLuu.ForeColor = Color.Black;
            btnLuu.Image = (Image)resources.GetObject("btnLuu.Image");
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(404, 201);
            btnLuu.MinimumSize = new Size(100, 35);
            btnLuu.Name = "btnLuu";
            btnLuu.Padding = new Padding(5, 0, 0, 0);
            btnLuu.Size = new Size(106, 49);
            btnLuu.TabIndex = 33;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.White;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnThoat.ForeColor = Color.Black;
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(523, 259);
            btnThoat.MinimumSize = new Size(100, 35);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(5, 0, 0, 0);
            btnThoat.Size = new Size(120, 49);
            btnThoat.TabIndex = 34;
            btnThoat.Text = "Thoát";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThoat.UseVisualStyleBackColor = false;
            // 
            // frmThemKhachNhanh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnLuu);
            Controls.Add(btnHuyBo);
            Controls.Add(cboTinh);
            Controls.Add(label4);
            Controls.Add(txtDiaChi);
            Controls.Add(label3);
            Controls.Add(txtDienThoai);
            Controls.Add(label1);
            Controls.Add(txtHoVaTen);
            Controls.Add(label2);
            Name = "frmThemKhachNhanh";
            Text = "frmThemKhachNhanh";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboTinh;
        private Label label4;
        private TextBox txtDiaChi;
        private Label label3;
        private TextBox txtDienThoai;
        private Label label1;
        private TextBox txtHoVaTen;
        private Label label2;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnThoat;
    }
}