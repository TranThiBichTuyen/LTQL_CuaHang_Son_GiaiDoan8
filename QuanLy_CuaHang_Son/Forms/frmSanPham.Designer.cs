namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmSanPham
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSanPham));
            label7 = new Label();
            btnDoiAnh = new Button();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            picHinhAnh = new PictureBox();
            txtMoTa = new TextBox();
            label6 = new Label();
            numDonGia = new NumericUpDown();
            numSoLuong = new NumericUpDown();
            label5 = new Label();
            label4 = new Label();
            txtTenSanPham = new TextBox();
            label3 = new Label();
            cboHangSanXuat = new ComboBox();
            cboLoaiSanPham = new ComboBox();
            label1 = new Label();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnThem = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            btnXoa = new Button();
            GroupBox1 = new GroupBox();
            label9 = new Label();
            btnThemAnh = new Button();
            ToolTip = new ToolTip(components);
            label8 = new Label();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            GroupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(35, 82);
            label7.Name = "label7";
            label7.Size = new Size(148, 22);
            label7.TabIndex = 21;
            label7.Text = "Hãng sản xuất(*):";
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDoiAnh.Location = new Point(709, 47);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(106, 28);
            btnDoiAnh.TabIndex = 19;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            btnDoiAnh.Click += btnDoiAnh_Click;
            // 
            // btnXuat
            // 
            btnXuat.Font = new Font("Times New Roman", 12F);
            btnXuat.Location = new Point(709, 131);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(106, 32);
            btnXuat.TabIndex = 18;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Font = new Font("Times New Roman", 12F);
            btnNhap.Location = new Point(563, 131);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(106, 32);
            btnNhap.TabIndex = 17;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Times New Roman", 12F);
            btnTimKiem.Location = new Point(709, 49);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(106, 32);
            btnTimKiem.TabIndex = 16;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.BackColor = Color.White;
            picHinhAnh.Location = new Point(452, 29);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(230, 152);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 15;
            picHinhAnh.TabStop = false;
            // 
            // txtMoTa
            // 
            txtMoTa.AcceptsReturn = true;
            txtMoTa.Location = new Point(207, 284);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(615, 30);
            txtMoTa.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(38, 292);
            label6.Name = "label6";
            label6.Size = new Size(163, 22);
            label6.TabIndex = 13;
            label6.Text = "Mô tả sản phẩm(*):";
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(207, 176);
            numDonGia.Margin = new Padding(3, 7, 3, 7);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Minimum = new decimal(new int[] { 10000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(148, 30);
            numDonGia.TabIndex = 12;
            numDonGia.ThousandsSeparator = true;
            numDonGia.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(207, 122);
            numSoLuong.Margin = new Padding(3, 7, 3, 7);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(148, 30);
            numSoLuong.TabIndex = 11;
            numSoLuong.ThousandsSeparator = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(37, 184);
            label5.Name = "label5";
            label5.Size = new Size(102, 22);
            label5.TabIndex = 10;
            label5.Text = "Đơn giá(*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(37, 130);
            label4.Name = "label4";
            label4.Size = new Size(111, 22);
            label4.TabIndex = 9;
            label4.Text = "Số lượng(*):";
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.AcceptsReturn = true;
            txtTenSanPham.Location = new Point(207, 226);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(615, 30);
            txtTenSanPham.TabIndex = 8;
            txtTenSanPham.TextChanged += txtTenSanPham_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(35, 234);
            label3.Name = "label3";
            label3.Size = new Size(147, 22);
            label3.TabIndex = 7;
            label3.Text = "Tên sản phẩm(*):";
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Location = new Point(207, 82);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(148, 30);
            cboHangSanXuat.TabIndex = 6;
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Location = new Point(207, 33);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(148, 30);
            cboLoaiSanPham.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(37, 33);
            label1.Name = "label1";
            label1.Size = new Size(113, 22);
            label1.TabIndex = 3;
            label1.Text = "Phân loại(*):";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 12F);
            btnThoat.Location = new Point(53, 94);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 32);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Times New Roman", 12F);
            btnHuyBo.Location = new Point(417, 131);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(106, 32);
            btnHuyBo.TabIndex = 2;
            btnHuyBo.Text = "Huỷ Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Times New Roman", 12F);
            btnThem.Location = new Point(271, 49);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 32);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Times New Roman", 12F);
            btnLuu.Location = new Point(271, 131);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(106, 32);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Times New Roman", 12F);
            btnSua.Location = new Point(417, 49);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 32);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(23, 70);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(926, 616);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenLoai, TenHangSanXuat, TenSanPham, SoLuong, DonGia, MoTa, HinhAnh });
            dataGridView.Location = new Point(3, 26);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(920, 587);
            dataGridView.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ID.DefaultCellStyle = dataGridViewCellStyle1;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenLoai.DefaultCellStyle = dataGridViewCellStyle2;
            TenLoai.HeaderText = "Phân loại";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            TenLoai.ReadOnly = true;
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenHangSanXuat.DefaultCellStyle = dataGridViewCellStyle3;
            TenHangSanXuat.HeaderText = "Hãng sản xuất";
            TenHangSanXuat.MinimumWidth = 6;
            TenHangSanXuat.Name = "TenHangSanXuat";
            TenHangSanXuat.ReadOnly = true;
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenSanPham.DefaultCellStyle = dataGridViewCellStyle4;
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "N0";
            dataGridViewCellStyle5.NullValue = null;
            SoLuong.DefaultCellStyle = dataGridViewCellStyle5;
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.NullValue = null;
            DonGia.DefaultCellStyle = dataGridViewCellStyle6;
            DonGia.HeaderText = "Đơn giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            MoTa.DefaultCellStyle = dataGridViewCellStyle7;
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
            // 
            // HinhAnh
            // 
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.ReadOnly = true;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Times New Roman", 12F);
            btnXoa.Location = new Point(563, 49);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 32);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(label9);
            GroupBox1.Controls.Add(btnThemAnh);
            GroupBox1.Controls.Add(label7);
            GroupBox1.Controls.Add(btnDoiAnh);
            GroupBox1.Controls.Add(picHinhAnh);
            GroupBox1.Controls.Add(txtMoTa);
            GroupBox1.Controls.Add(label6);
            GroupBox1.Controls.Add(numDonGia);
            GroupBox1.Controls.Add(numSoLuong);
            GroupBox1.Controls.Add(label5);
            GroupBox1.Controls.Add(label4);
            GroupBox1.Controls.Add(txtTenSanPham);
            GroupBox1.Controls.Add(label3);
            GroupBox1.Controls.Add(cboHangSanXuat);
            GroupBox1.Controls.Add(cboLoaiSanPham);
            GroupBox1.Controls.Add(label1);
            GroupBox1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GroupBox1.Location = new Point(970, 82);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(831, 388);
            GroupBox1.TabIndex = 9;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Thông tin loại sản phẩm";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(499, 184);
            label9.Name = "label9";
            label9.Size = new Size(158, 22);
            label9.TabIndex = 23;
            label9.Text = "Hình ảnh sản phẩm";
            // 
            // btnThemAnh
            // 
            btnThemAnh.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemAnh.Location = new Point(709, 110);
            btnThemAnh.Name = "btnThemAnh";
            btnThemAnh.Size = new Size(106, 29);
            btnThemAnh.TabIndex = 22;
            btnThemAnh.Text = "Thêm ảnh";
            btnThemAnh.UseVisualStyleBackColor = true;
            btnThemAnh.Click += btnThemAnh_Click;
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(44, 62, 80);
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(1813, 67);
            label8.TabIndex = 11;
            label8.Text = "Quản lý sản phẩm ";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnThoat);
            groupBox3.Controls.Add(btnXoa);
            groupBox3.Controls.Add(btnSua);
            groupBox3.Controls.Add(btnXuat);
            groupBox3.Controls.Add(btnLuu);
            groupBox3.Controls.Add(btnNhap);
            groupBox3.Controls.Add(btnThem);
            groupBox3.Controls.Add(btnTimKiem);
            groupBox3.Controls.Add(btnHuyBo);
            groupBox3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(970, 487);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(831, 180);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tiện ích";
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1813, 737);
            Controls.Add(groupBox3);
            Controls.Add(label8);
            Controls.Add(groupBox2);
            Controls.Add(GroupBox1);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "frmSanPham";
            Text = "San Pham";
            Load += frmSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label7;
        private Button btnDoiAnh;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private PictureBox picHinhAnh;
        private TextBox txtMoTa;
        private Label label6;
        private NumericUpDown numDonGia;
        private NumericUpDown numSoLuong;
        private Label label5;
        private Label label4;
        private TextBox txtTenSanPham;
        private Label label3;
        private ComboBox cboHangSanXuat;
        private ComboBox cboLoaiSanPham;
        private Label label1;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnThem;
        private Button btnLuu;
        private Button btnSua;
        private GroupBox groupBox2;
        private Button btnXoa;
        private GroupBox GroupBox1;
        private Button btnThemAnh;
        private ToolTip toolTipCanhBaoQuyen;
        private ToolTip ToolTip;
        private Label label8;
        private GroupBox groupBox3;
        private Label label9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxCol;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn MoTa;
        private DataGridViewImageColumn HinhAnh;
    }
}