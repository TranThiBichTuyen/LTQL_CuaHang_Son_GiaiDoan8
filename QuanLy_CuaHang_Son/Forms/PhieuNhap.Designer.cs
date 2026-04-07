namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmPhieuNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhieuNhap));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            toolTip1 = new ToolTip(components);
            btnHuyBo = new Button();
            btnXoa = new Button();
            btnLocPhieuNhap = new Button();
            dtpNgayNhap = new DateTimePicker();
            btnThoat = new Button();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            HoVaTenNhanVien = new DataGridViewTextBoxColumn();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            TongTienHoaDon = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            groupBox3 = new GroupBox();
            btnNhap = new Button();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnSua = new Button();
            groupBox1 = new GroupBox();
            btnInPhieuNhap = new Button();
            btnLapPhieuNhap = new Button();
            label8 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.FromArgb(245, 247, 250);
            btnHuyBo.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnHuyBo.FlatAppearance.BorderSize = 3;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI", 12F);
            btnHuyBo.Image = (Image)resources.GetObject("btnHuyBo.Image");
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(317, 43);
            btnHuyBo.MinimumSize = new Size(100, 35);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Padding = new Padding(5, 0, 0, 0);
            btnHuyBo.Size = new Size(145, 42);
            btnHuyBo.TabIndex = 31;
            btnHuyBo.Text = "Huỷ Bỏ";
            btnHuyBo.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnHuyBo, "Bạn có thể nhấn F5");
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(245, 247, 250);
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnXoa.FlatAppearance.BorderSize = 3;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 12F);
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(179, 42);
            btnXoa.MinimumSize = new Size(100, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(5, 0, 0, 0);
            btnXoa.Size = new Size(132, 45);
            btnXoa.TabIndex = 30;
            btnXoa.Text = "Xoá ";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnXoa, "⚠️ Hành động nguy hiểm");
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLocPhieuNhap
            // 
            btnLocPhieuNhap.BackColor = Color.FromArgb(245, 247, 250);
            btnLocPhieuNhap.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnLocPhieuNhap.FlatAppearance.BorderSize = 3;
            btnLocPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnLocPhieuNhap.Font = new Font("Segoe UI", 12F);
            btnLocPhieuNhap.Image = (Image)resources.GetObject("btnLocPhieuNhap.Image");
            btnLocPhieuNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnLocPhieuNhap.Location = new Point(7, 129);
            btnLocPhieuNhap.MinimumSize = new Size(100, 35);
            btnLocPhieuNhap.Name = "btnLocPhieuNhap";
            btnLocPhieuNhap.Padding = new Padding(5, 0, 0, 0);
            btnLocPhieuNhap.Size = new Size(199, 46);
            btnLocPhieuNhap.TabIndex = 32;
            btnLocPhieuNhap.Text = "Lọc phiếu nhập";
            btnLocPhieuNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnLocPhieuNhap, "Vui lòng chọn ngày muốn lọc");
            btnLocPhieuNhap.UseVisualStyleBackColor = false;
            btnLocPhieuNhap.Click += btnLocPhieuNhap_Click;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Format = DateTimePickerFormat.Custom;
            dtpNgayNhap.Location = new Point(249, 129);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(250, 34);
            dtpNgayNhap.TabIndex = 28;
            toolTip1.SetToolTip(dtpNgayNhap, "MM/DD/YY");
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(245, 247, 250);
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnThoat.FlatAppearance.BorderSize = 3;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 12F);
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(180, 120);
            btnThoat.Margin = new Padding(2);
            btnThoat.MinimumSize = new Size(122, 41);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(6, 0, 0, 0);
            btnThoat.Size = new Size(122, 41);
            btnThoat.TabIndex = 25;
            btnThoat.Text = "Thoát ";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(240, 253, 244);
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(23, 101);
            groupBox2.Margin = new Padding(4, 2, 4, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 2, 4, 2);
            groupBox2.Size = new Size(832, 589);
            groupBox2.TabIndex = 39;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hóa đơn";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToOrderColumns = true;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTenNhanVien, TenHangSanXuat, NgayLap, TongTienHoaDon, XemChiTiet });
            dataGridView.Location = new Point(4, 29);
            dataGridView.Margin = new Padding(4, 3, 4, 3);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(824, 620);
            dataGridView.TabIndex = 1;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ID.DefaultCellStyle = dataGridViewCellStyle1;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // HoVaTenNhanVien
            // 
            HoVaTenNhanVien.DataPropertyName = "HoVaTenNhanVien";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            HoVaTenNhanVien.DefaultCellStyle = dataGridViewCellStyle2;
            HoVaTenNhanVien.HeaderText = "Nhân viên";
            HoVaTenNhanVien.MinimumWidth = 6;
            HoVaTenNhanVien.Name = "HoVaTenNhanVien";
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.NullValue = null;
            TenHangSanXuat.DefaultCellStyle = dataGridViewCellStyle3;
            TenHangSanXuat.HeaderText = "Hãng sản xuất";
            TenHangSanXuat.MinimumWidth = 6;
            TenHangSanXuat.Name = "TenHangSanXuat";
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            dataGridViewCellStyle4.NullValue = null;
            NgayLap.DefaultCellStyle = dataGridViewCellStyle4;
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            // 
            // TongTienHoaDon
            // 
            TongTienHoaDon.DataPropertyName = "TongTienHoaDon";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Blue;
            dataGridViewCellStyle5.Format = "N0";
            dataGridViewCellStyle5.NullValue = null;
            TongTienHoaDon.DefaultCellStyle = dataGridViewCellStyle5;
            TongTienHoaDon.HeaderText = "Tổng tiền";
            TongTienHoaDon.MinimumWidth = 6;
            TongTienHoaDon.Name = "TongTienHoaDon";
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            XemChiTiet.DefaultCellStyle = dataGridViewCellStyle6;
            XemChiTiet.HeaderText = "Chi tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            XemChiTiet.Resizable = DataGridViewTriState.True;
            XemChiTiet.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.LavenderBlush;
            groupBox3.Controls.Add(btnNhap);
            groupBox3.Controls.Add(btnThoat);
            groupBox3.Controls.Add(btnHuyBo);
            groupBox3.Controls.Add(btnXuat);
            groupBox3.Controls.Add(btnTimKiem);
            groupBox3.Controls.Add(btnSua);
            groupBox3.Controls.Add(btnXoa);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(923, 403);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(592, 240);
            groupBox3.TabIndex = 38;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tiện ích";
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.White;
            btnNhap.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnNhap.FlatAppearance.BorderSize = 0;
            btnNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnNhap.FlatStyle = FlatStyle.Flat;
            btnNhap.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnNhap.ForeColor = Color.Black;
            btnNhap.Image = (Image)resources.GetObject("btnNhap.Image");
            btnNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhap.Location = new Point(287, 166);
            btnNhap.MinimumSize = new Size(100, 35);
            btnNhap.Name = "btnNhap";
            btnNhap.Padding = new Padding(5, 0, 0, 0);
            btnNhap.Size = new Size(175, 51);
            btnNhap.TabIndex = 32;
            btnNhap.Text = "Nhập Excel";
            btnNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.FromArgb(245, 247, 250);
            btnXuat.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnXuat.FlatAppearance.BorderSize = 3;
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.Font = new Font("Segoe UI", 12F);
            btnXuat.Image = (Image)resources.GetObject("btnXuat.Image");
            btnXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuat.Location = new Point(317, 120);
            btnXuat.Margin = new Padding(2);
            btnXuat.MinimumSize = new Size(122, 41);
            btnXuat.Name = "btnXuat";
            btnXuat.Padding = new Padding(5, 0, 0, 0);
            btnXuat.Size = new Size(145, 41);
            btnXuat.TabIndex = 29;
            btnXuat.Text = "Xuất Excel";
            btnXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(245, 247, 250);
            btnTimKiem.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnTimKiem.FlatAppearance.BorderSize = 3;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 12F);
            btnTimKiem.Image = (Image)resources.GetObject("btnTimKiem.Image");
            btnTimKiem.ImageAlign = ContentAlignment.MiddleLeft;
            btnTimKiem.Location = new Point(19, 120);
            btnTimKiem.Margin = new Padding(2);
            btnTimKiem.MinimumSize = new Size(122, 41);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(5, 0, 0, 0);
            btnTimKiem.Size = new Size(144, 41);
            btnTimKiem.TabIndex = 31;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(245, 247, 250);
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnSua.FlatAppearance.BorderSize = 3;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 12F);
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(19, 43);
            btnSua.MinimumSize = new Size(100, 35);
            btnSua.Name = "btnSua";
            btnSua.Padding = new Padding(5, 0, 0, 0);
            btnSua.Size = new Size(144, 46);
            btnSua.TabIndex = 28;
            btnSua.Text = "Sửa ";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LavenderBlush;
            groupBox1.Controls.Add(btnLocPhieuNhap);
            groupBox1.Controls.Add(dtpNgayNhap);
            groupBox1.Controls.Add(btnInPhieuNhap);
            groupBox1.Controls.Add(btnLapPhieuNhap);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(923, 137);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(592, 189);
            groupBox1.TabIndex = 37;
            groupBox1.TabStop = false;
            groupBox1.Text = "Quản lý phiếu nhập";
            // 
            // btnInPhieuNhap
            // 
            btnInPhieuNhap.BackColor = Color.FromArgb(245, 247, 250);
            btnInPhieuNhap.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnInPhieuNhap.FlatAppearance.BorderSize = 3;
            btnInPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnInPhieuNhap.Font = new Font("Segoe UI", 12F);
            btnInPhieuNhap.Image = (Image)resources.GetObject("btnInPhieuNhap.Image");
            btnInPhieuNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnInPhieuNhap.Location = new Point(258, 61);
            btnInPhieuNhap.Margin = new Padding(2);
            btnInPhieuNhap.MinimumSize = new Size(122, 41);
            btnInPhieuNhap.Name = "btnInPhieuNhap";
            btnInPhieuNhap.Padding = new Padding(6, 0, 0, 0);
            btnInPhieuNhap.Size = new Size(176, 41);
            btnInPhieuNhap.TabIndex = 27;
            btnInPhieuNhap.Text = "In phiếu nhập";
            btnInPhieuNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInPhieuNhap.UseVisualStyleBackColor = false;
            // 
            // btnLapPhieuNhap
            // 
            btnLapPhieuNhap.BackColor = Color.FromArgb(245, 247, 250);
            btnLapPhieuNhap.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnLapPhieuNhap.FlatAppearance.BorderSize = 3;
            btnLapPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnLapPhieuNhap.Font = new Font("Segoe UI", 12F);
            btnLapPhieuNhap.Image = (Image)resources.GetObject("btnLapPhieuNhap.Image");
            btnLapPhieuNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnLapPhieuNhap.Location = new Point(7, 61);
            btnLapPhieuNhap.MinimumSize = new Size(100, 35);
            btnLapPhieuNhap.Name = "btnLapPhieuNhap";
            btnLapPhieuNhap.Padding = new Padding(5, 0, 0, 0);
            btnLapPhieuNhap.Size = new Size(199, 42);
            btnLapPhieuNhap.TabIndex = 26;
            btnLapPhieuNhap.Text = "Lập phiếu nhập";
            btnLapPhieuNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLapPhieuNhap.UseVisualStyleBackColor = false;
            btnLapPhieuNhap.Click += btnLapPhieuNhap_Click;
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(44, 62, 80);
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(0, 0);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(1603, 77);
            label8.TabIndex = 40;
            label8.Text = "Phiếu nhập hàng";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // frmPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1603, 655);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Name = "frmPhieuNhap";
            Text = "Phiếu nhập";
            Load += frmPhieuNhap_Load;
            KeyDown += frmPhieuNhap_KeyDown;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnLocPhieuNhap;
        private DateTimePicker dtpNgayNhap;
        private Button btnThoat;
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private GroupBox groupBox3;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnSua;
        private GroupBox groupBox1;
        private Button btnInPhieuNhap;
        private Button btnLapPhieuNhap;
        private Label label8;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn HoVaTenNhanVien;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn TongTienHoaDon;
        private DataGridViewLinkColumn XemChiTiet;
        private Button btnNhap;
    }
}