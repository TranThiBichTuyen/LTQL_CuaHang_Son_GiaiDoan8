namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmHoaDon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHoaDon));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            btnTimKiem = new Button();
            btnXoa = new Button();
            btnXuat = new Button();
            btnThoat = new Button();
            btnLapHoaDon = new Button();
            btnInHoaDon = new Button();
            btnSua = new Button();
            groupBox1 = new GroupBox();
            btnLoc = new Button();
            dtpNgay = new DateTimePicker();
            btnHuyBo = new Button();
            groupBox3 = new GroupBox();
            btnNhap = new Button();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            HoVaTenNhanVien = new DataGridViewTextBoxColumn();
            HoVaTenKhachHang = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            TongTienHoaDon = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            label8 = new Label();
            toolTip1 = new ToolTip(components);
            panelTrai = new Panel();
            panelphai = new Panel();
            dtpNgayLap = new DateTimePicker();
            lblChonMa = new Label();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            panelTrai.SuspendLayout();
            panelphai.SuspendLayout();
            SuspendLayout();
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(245, 247, 250);
            btnTimKiem.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnTimKiem.Image = (Image)resources.GetObject("btnTimKiem.Image");
            btnTimKiem.ImageAlign = ContentAlignment.MiddleLeft;
            btnTimKiem.Location = new Point(18, 305);
            btnTimKiem.Margin = new Padding(2);
            btnTimKiem.MinimumSize = new Size(122, 41);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(5, 0, 0, 0);
            btnTimKiem.Size = new Size(154, 41);
            btnTimKiem.TabIndex = 31;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(245, 247, 250);
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(105, 145);
            btnXoa.MinimumSize = new Size(100, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(5, 0, 0, 0);
            btnXoa.Size = new Size(103, 50);
            btnXoa.TabIndex = 30;
            btnXoa.Text = "Xoá ";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnXoa, "⚠️ Hành động nguy hiểm");
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.FromArgb(245, 247, 250);
            btnXuat.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnXuat.FlatAppearance.BorderSize = 0;
            btnXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnXuat.Image = (Image)resources.GetObject("btnXuat.Image");
            btnXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuat.Location = new Point(300, 138);
            btnXuat.Margin = new Padding(2);
            btnXuat.MinimumSize = new Size(100, 35);
            btnXuat.Name = "btnXuat";
            btnXuat.Padding = new Padding(5, 0, 0, 0);
            btnXuat.Size = new Size(166, 57);
            btnXuat.TabIndex = 29;
            btnXuat.Text = "Xuất Excel";
            btnXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(245, 247, 250);
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(407, 305);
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
            // btnLapHoaDon
            // 
            btnLapHoaDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLapHoaDon.BackColor = Color.FromArgb(245, 247, 250);
            btnLapHoaDon.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnLapHoaDon.FlatAppearance.BorderSize = 0;
            btnLapHoaDon.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnLapHoaDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnLapHoaDon.FlatStyle = FlatStyle.Flat;
            btnLapHoaDon.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnLapHoaDon.Image = (Image)resources.GetObject("btnLapHoaDon.Image");
            btnLapHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnLapHoaDon.Location = new Point(54, 57);
            btnLapHoaDon.MinimumSize = new Size(100, 35);
            btnLapHoaDon.Name = "btnLapHoaDon";
            btnLapHoaDon.Padding = new Padding(5, 0, 0, 0);
            btnLapHoaDon.Size = new Size(228, 49);
            btnLapHoaDon.TabIndex = 26;
            btnLapHoaDon.Text = "Lập hóa đơn mới";
            btnLapHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLapHoaDon.UseVisualStyleBackColor = false;
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.BackColor = Color.FromArgb(245, 247, 250);
            btnInHoaDon.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnInHoaDon.FlatAppearance.BorderSize = 0;
            btnInHoaDon.FlatStyle = FlatStyle.Flat;
            btnInHoaDon.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnInHoaDon.Image = (Image)resources.GetObject("btnInHoaDon.Image");
            btnInHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnInHoaDon.Location = new Point(313, 57);
            btnInHoaDon.Margin = new Padding(2);
            btnInHoaDon.MinimumSize = new Size(100, 35);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Padding = new Padding(6, 0, 0, 0);
            btnInHoaDon.Size = new Size(170, 49);
            btnInHoaDon.TabIndex = 27;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInHoaDon.UseVisualStyleBackColor = false;
//            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(245, 247, 250);
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(96, 64);
            btnSua.MinimumSize = new Size(100, 35);
            btnSua.Name = "btnSua";
            btnSua.Padding = new Padding(5, 0, 0, 0);
            btnSua.Size = new Size(112, 55);
            btnSua.TabIndex = 28;
            btnSua.Text = "Sửa ";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = Color.LavenderBlush;
            groupBox1.Controls.Add(btnLoc);
            groupBox1.Controls.Add(dtpNgay);
            groupBox1.Controls.Add(btnInHoaDon);
            groupBox1.Controls.Add(btnLapHoaDon);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(18, 3);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(511, 211);
            groupBox1.TabIndex = 32;
            groupBox1.TabStop = false;
            groupBox1.Text = "Quản lý hoá đơn";
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.FromArgb(245, 247, 250);
            btnLoc.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnLoc.FlatAppearance.BorderSize = 0;
            btnLoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnLoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnLoc.FlatStyle = FlatStyle.Flat;
            btnLoc.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnLoc.Image = (Image)resources.GetObject("btnLoc.Image");
            btnLoc.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoc.Location = new Point(54, 125);
            btnLoc.MinimumSize = new Size(100, 35);
            btnLoc.Name = "btnLoc";
            btnLoc.Padding = new Padding(5, 0, 0, 0);
            btnLoc.Size = new Size(228, 49);
            btnLoc.TabIndex = 32;
            btnLoc.Text = "Lọc hoá đơn ";
            btnLoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnLoc, "Vui lòng chọn ngày muốn lọc");
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // dtpNgay
            // 
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.Location = new Point(313, 130);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(170, 34);
            dtpNgay.TabIndex = 28;
            toolTip1.SetToolTip(dtpNgay, "MM/DD/YY");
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
            btnHuyBo.Location = new Point(217, 304);
            btnHuyBo.MinimumSize = new Size(100, 35);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Padding = new Padding(5, 0, 0, 0);
            btnHuyBo.Size = new Size(145, 42);
            btnHuyBo.TabIndex = 31;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnHuyBo, "Bạn có thể nhấn F5");
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox3.BackColor = Color.LavenderBlush;
            groupBox3.Controls.Add(btnNhap);
            groupBox3.Controls.Add(btnXuat);
            groupBox3.Controls.Add(btnSua);
            groupBox3.Controls.Add(btnXoa);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(18, 381);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(511, 204);
            groupBox3.TabIndex = 33;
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
            btnNhap.Location = new Point(300, 64);
            btnNhap.MinimumSize = new Size(100, 35);
            btnNhap.Name = "btnNhap";
            btnNhap.Padding = new Padding(5, 0, 0, 0);
            btnNhap.Size = new Size(166, 55);
            btnNhap.TabIndex = 31;
            btnNhap.Text = "Nhập Excel";
            btnNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(240, 253, 244);
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Dock = DockStyle.Left;
            groupBox2.Font = new Font("Segoe UI", 12F);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Margin = new Padding(4, 2, 4, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 2, 4, 2);
            groupBox2.Size = new Size(1305, 723);
            groupBox2.TabIndex = 35;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hóa đơn";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.LightGray;
            dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTenNhanVien, HoVaTenKhachHang, NgayLap, TongTienHoaDon, XemChiTiet });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(4, 29);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(1297, 692);
            dataGridView.TabIndex = 2;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ID.DefaultCellStyle = dataGridViewCellStyle2;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // HoVaTenNhanVien
            // 
            HoVaTenNhanVien.DataPropertyName = "HoVaTenNhanVien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            HoVaTenNhanVien.DefaultCellStyle = dataGridViewCellStyle3;
            HoVaTenNhanVien.HeaderText = "Nhân viên";
            HoVaTenNhanVien.MinimumWidth = 6;
            HoVaTenNhanVien.Name = "HoVaTenNhanVien";
            HoVaTenNhanVien.ReadOnly = true;
            // 
            // HoVaTenKhachHang
            // 
            HoVaTenKhachHang.DataPropertyName = "HoVaTenKhachHang";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "N0";
            dataGridViewCellStyle4.NullValue = null;
            HoVaTenKhachHang.DefaultCellStyle = dataGridViewCellStyle4;
            HoVaTenKhachHang.HeaderText = "Khách hàng";
            HoVaTenKhachHang.MinimumWidth = 6;
            HoVaTenKhachHang.Name = "HoVaTenKhachHang";
            HoVaTenKhachHang.ReadOnly = true;
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "dd/MM/yyyy";
            dataGridViewCellStyle5.NullValue = null;
            NgayLap.DefaultCellStyle = dataGridViewCellStyle5;
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            NgayLap.ReadOnly = true;
            // 
            // TongTienHoaDon
            // 
            TongTienHoaDon.DataPropertyName = "TongTienHoaDon";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.Blue;
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.NullValue = null;
            TongTienHoaDon.DefaultCellStyle = dataGridViewCellStyle6;
            TongTienHoaDon.HeaderText = "Tổng tiền";
            TongTienHoaDon.MinimumWidth = 6;
            TongTienHoaDon.Name = "TongTienHoaDon";
            TongTienHoaDon.ReadOnly = true;
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            XemChiTiet.DefaultCellStyle = dataGridViewCellStyle7;
            XemChiTiet.HeaderText = "Chi tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            XemChiTiet.ReadOnly = true;
            XemChiTiet.Resizable = DataGridViewTriState.True;
            XemChiTiet.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(44, 62, 80);
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(0, 0);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(1924, 50);
            label8.TabIndex = 36;
            label8.Text = " Hoá đơn bán hàng";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // panelTrai
            // 
            panelTrai.Controls.Add(groupBox2);
            panelTrai.Dock = DockStyle.Fill;
            panelTrai.Location = new Point(0, 50);
            panelTrai.Name = "panelTrai";
            panelTrai.Size = new Size(1924, 723);
            panelTrai.TabIndex = 38;
            // 
            // panelphai
            // 
            panelphai.Controls.Add(dtpNgayLap);
            panelphai.Controls.Add(lblChonMa);
            panelphai.Controls.Add(btnThoat);
            panelphai.Controls.Add(groupBox1);
            panelphai.Controls.Add(btnHuyBo);
            panelphai.Controls.Add(btnTimKiem);
            panelphai.Controls.Add(groupBox3);
            panelphai.Dock = DockStyle.Right;
            panelphai.Location = new Point(1369, 50);
            panelphai.Name = "panelphai";
            panelphai.Size = new Size(555, 723);
            panelphai.TabIndex = 39;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.CustomFormat = "dd/MM/yy";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(217, 236);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(304, 30);
            dtpNgayLap.TabIndex = 23;
            dtpNgayLap.Value = new DateTime(2026, 4, 1, 0, 0, 0, 0);
            // 
            // lblChonMa
            // 
            lblChonMa.AutoSize = true;
            lblChonMa.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChonMa.Location = new Point(18, 242);
            lblChonMa.Margin = new Padding(4, 0, 4, 0);
            lblChonMa.Name = "lblChonMa";
            lblChonMa.Size = new Size(172, 22);
            lblChonMa.TabIndex = 22;
            lblChonMa.Text = "Mã hoá đơn cần tìm:";
            // 
            // frmHoaDon
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.White;
            ClientSize = new Size(1924, 773);
            Controls.Add(panelphai);
            Controls.Add(panelTrai);
            Controls.Add(label8);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hoá đơn";
            WindowState = FormWindowState.Maximized;
            Load += frmHoaDon_Load;
            KeyDown += frmHoaDon_KeyDown;
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            panelTrai.ResumeLayout(false);
            panelphai.ResumeLayout(false);
            panelphai.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnTimKiem;
        private Button btnXoa;
        private Button btnXuat;
        private Button btnThoat;
        private Button btnLapHoaDon;
        private Button btnInHoaDon;
        private Button btnSua;
        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private Button btnHuyBo;
        private Label label8;
        private Button btnLoc;
        private DateTimePicker dtpNgay;
        private ToolTip toolTip1;
        private Panel panelTrai;
        private Panel panelphai;
        private Button btnNhap;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn HoVaTenNhanVien;
        private DataGridViewTextBoxColumn HoVaTenKhachHang;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn TongTienHoaDon;
        private DataGridViewLinkColumn XemChiTiet;
        private DateTimePicker dtpNgayLap;
        private Label lblChonMa;
    }
}