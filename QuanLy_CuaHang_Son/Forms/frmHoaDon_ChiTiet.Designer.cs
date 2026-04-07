namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmHoaDon_ChiTiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHoaDon_ChiTiet));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            cboNhanVien = new ComboBox();
            groupBox3 = new GroupBox();
            btnThemKhach = new Button();
            dtpNgayLap = new DateTimePicker();
            lblChonMa = new Label();
            cboKhachHang = new ComboBox();
            label6 = new Label();
            txtGhiChuHoaDon = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            numSoLuongBan = new NumericUpDown();
            label5 = new Label();
            numDonGiaBan = new NumericUpDown();
            cboSanPham = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            ThanhTien = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            dataGridView = new DataGridView();
            SanPhamID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            btnThoat = new Button();
            btnLuuHoaDon = new Button();
            btnInHoaDon = new Button();
            groupBox2 = new GroupBox();
            btnHuyBo = new Button();
            btnCapNhat = new Button();
            toolTip1 = new ToolTip(components);
            groupBox1 = new GroupBox();
            label8 = new Label();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboNhanVien.Location = new Point(206, 45);
            cboNhanVien.Margin = new Padding(4, 3, 4, 3);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(304, 30);
            cboNhanVien.TabIndex = 17;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnThemKhach);
            groupBox3.Controls.Add(dtpNgayLap);
            groupBox3.Controls.Add(lblChonMa);
            groupBox3.Controls.Add(cboKhachHang);
            groupBox3.Controls.Add(cboNhanVien);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(txtGhiChuHoaDon);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(label2);
            groupBox3.Location = new Point(993, 135);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(657, 241);
            groupBox3.TabIndex = 37;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông tin hóa đơn";
            // 
            // btnThemKhach
            // 
            btnThemKhach.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhach.Location = new Point(533, 46);
            btnThemKhach.Name = "btnThemKhach";
            btnThemKhach.Size = new Size(73, 29);
            btnThemKhach.TabIndex = 22;
            btnThemKhach.Text = "...";
            btnThemKhach.UseVisualStyleBackColor = true;
            btnThemKhach.Click += btnThemKhach_Click;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.CustomFormat = "dd/MM/yy";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(206, 185);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(304, 30);
            dtpNgayLap.TabIndex = 21;
            dtpNgayLap.Value = new DateTime(2026, 4, 1, 0, 0, 0, 0);
            dtpNgayLap.ValueChanged += dtpNgayLap_ValueChanged;
            // 
            // lblChonMa
            // 
            lblChonMa.AutoSize = true;
            lblChonMa.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChonMa.Location = new Point(21, 191);
            lblChonMa.Margin = new Padding(4, 0, 4, 0);
            lblChonMa.Name = "lblChonMa";
            lblChonMa.Size = new Size(172, 22);
            lblChonMa.TabIndex = 20;
            lblChonMa.Text = "Mã hoá đơn cần tìm:";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboKhachHang.Location = new Point(206, 89);
            cboKhachHang.Margin = new Padding(4, 3, 4, 3);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(304, 30);
            cboKhachHang.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 89);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(135, 22);
            label6.TabIndex = 11;
            label6.Text = "Khách hàng (*):\r\n";
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(206, 133);
            txtGhiChuHoaDon.Margin = new Padding(4, 3, 4, 3);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(304, 30);
            txtGhiChuHoaDon.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 136);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(146, 22);
            label1.TabIndex = 4;
            label1.Text = "Ghi chú hóa đơn:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 45);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(154, 22);
            label2.TabIndex = 0;
            label2.Text = "Nhân viên lập (*):";
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new Point(499, 144);
            btnXoa.MinimumSize = new Size(100, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(118, 38);
            btnXoa.TabIndex = 31;
            btnXoa.Text = "Xoá";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXacNhanBan.Image = (Image)resources.GetObject("btnXacNhanBan.Image");
            btnXacNhanBan.ImageAlign = ContentAlignment.MiddleLeft;
            btnXacNhanBan.Location = new Point(470, 53);
            btnXacNhanBan.MinimumSize = new Size(100, 35);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(147, 38);
            btnXacNhanBan.TabIndex = 28;
            btnXacNhanBan.Text = "Xác nhận bán";
            btnXacNhanBan.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(161, 127);
            numSoLuongBan.Margin = new Padding(3, 9, 3, 9);
            numSoLuongBan.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(218, 30);
            numSoLuongBan.TabIndex = 20;
            numSoLuongBan.ThousandsSeparator = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 125);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(149, 22);
            label5.TabIndex = 19;
            label5.Text = "Số lượng bán (*):";
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(161, 79);
            numDonGiaBan.Margin = new Padding(3, 9, 3, 9);
            numDonGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(218, 30);
            numDonGiaBan.TabIndex = 18;
            numDonGiaBan.ThousandsSeparator = true;
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboSanPham.Location = new Point(161, 36);
            cboSanPham.Margin = new Padding(4, 3, 4, 3);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(218, 30);
            cboSanPham.TabIndex = 17;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(14, 81);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(140, 22);
            label4.TabIndex = 6;
            label4.Text = "Đơn giá bán (*):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 39);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(120, 22);
            label3.TabIndex = 4;
            label3.Text = "Sản phẩm (*):";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Blue;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle1;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = null;
            SoLuongBan.DefaultCellStyle = dataGridViewCellStyle2;
            SoLuongBan.HeaderText = "Số lượng bán";
            SoLuongBan.MinimumWidth = 6;
            SoLuongBan.Name = "SoLuongBan";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToOrderColumns = true;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { SanPhamID, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 26);
            dataGridView.Margin = new Padding(4, 3, 4, 3);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(907, 621);
            dataGridView.TabIndex = 0;
            // 
            // SanPhamID
            // 
            SanPhamID.DataPropertyName = "SanPhamID";
            SanPhamID.HeaderText = "ID";
            SanPhamID.MinimumWidth = 6;
            SanPhamID.Name = "SanPhamID";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.NullValue = null;
            DonGiaBan.DefaultCellStyle = dataGridViewCellStyle3;
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(1425, 382);
            btnThoat.MinimumSize = new Size(100, 35);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(118, 35);
            btnThoat.TabIndex = 34;
            btnThoat.Text = "Thoát";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuuHoaDon.Image = (Image)resources.GetObject("btnLuuHoaDon.Image");
            btnLuuHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuuHoaDon.Location = new Point(1013, 382);
            btnLuuHoaDon.MinimumSize = new Size(100, 35);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Padding = new Padding(5, 0, 0, 0);
            btnLuuHoaDon.Size = new Size(151, 35);
            btnLuuHoaDon.TabIndex = 35;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInHoaDon.Image = (Image)resources.GetObject("btnInHoaDon.Image");
            btnInHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnInHoaDon.Location = new Point(1217, 382);
            btnInHoaDon.MinimumSize = new Size(100, 35);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(155, 35);
            btnInHoaDon.TabIndex = 36;
            btnInHoaDon.Text = "In hóa đơn...";
            btnInHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnHuyBo);
            groupBox2.Controls.Add(btnCapNhat);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnXacNhanBan);
            groupBox2.Controls.Add(numSoLuongBan);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(numDonGiaBan);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(993, 448);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(657, 275);
            groupBox2.TabIndex = 33;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chi tiết bán hàng";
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
            btnHuyBo.Location = new Point(274, 191);
            btnHuyBo.MinimumSize = new Size(100, 35);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Padding = new Padding(5, 0, 0, 0);
            btnHuyBo.Size = new Size(145, 42);
            btnHuyBo.TabIndex = 33;
            btnHuyBo.Text = "Huỷ đơn";
            btnHuyBo.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnHuyBo, "Bạn có thể nhấn F5");
            btnHuyBo.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCapNhat.Image = (Image)resources.GetObject("btnCapNhat.Image");
            btnCapNhat.ImageAlign = ContentAlignment.MiddleLeft;
            btnCapNhat.Location = new Point(470, 97);
            btnCapNhat.MinimumSize = new Size(100, 35);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(147, 38);
            btnCapNhat.TabIndex = 32;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView);
            groupBox1.Location = new Point(8, 109);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(913, 650);
            groupBox1.TabIndex = 38;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chi tiết hoá đơn";
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(44, 62, 80);
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(5, 0);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(1786, 77);
            label8.TabIndex = 39;
            label8.Text = "Quản lý chi tiết hoá đơn";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1791, 762);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            Controls.Add(btnThoat);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(btnInHoaDon);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmHoaDon_ChiTiet";
            Padding = new Padding(5, 0, 0, 0);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HoaDon_ChiTiet";
            Load += frmHoaDon_ChiTiet_Load;
            KeyDown += frmHoaDon_ChiTiet_KeyDown;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox3;
        private ComboBox cboKhachHang;
        private Label label6;
        private TextBox txtGhiChuHoaDon;
        private Label label1;
        private Label label2;
        private Button btnXoa;
        private Button btnXacNhanBan;
        private NumericUpDown numSoLuongBan;
        private Label label5;
        private NumericUpDown numDonGiaBan;
        private ComboBox cboSanPham;
        private Label label4;
        private Label label3;
        private DataGridViewTextBoxColumn ThanhTien;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn SanPhamID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private Button btnThoat;
        private Button btnLuuHoaDon;
        private Button btnInHoaDon;
        private GroupBox groupBox2;
        public ComboBox cboNhanVien;
        private Label lblChonMa;
        private DateTimePicker dtpNgayLap;
        private ToolTip toolTip1;
        private GroupBox groupBox1;
        private Label label8;
        private Button btnCapNhat;
        private Button btnHuyBo;
        private Button btnThemKhach;
    }
}