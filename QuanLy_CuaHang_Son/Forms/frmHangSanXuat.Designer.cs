namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmHangSanXuat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHangSanXuat));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            label8 = new Label();
            toolTip1 = new ToolTip(components);
            btnXoa = new Button();
            txtDiaChiHangSanXuat = new TextBox();
            btnThoat = new Button();
            btnTimKiem = new Button();
            btnHuyBo = new Button();
            groupBox3 = new GroupBox();
            btnThem = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnNhap = new Button();
            btnXuat = new Button();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            SoDienThoai = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            label4 = new Label();
            cboTinh = new ComboBox();
            label3 = new Label();
            txtSĐTHangSanXuat = new TextBox();
            label1 = new Label();
            txtTenHangSanXuat = new TextBox();
            label2 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(44, 62, 80);
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(1428, 48);
            label8.TabIndex = 12;
            label8.Text = "Hãng sản xuất";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.White;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnXoa.ForeColor = Color.Black;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(58, 199);
            btnXoa.MinimumSize = new Size(100, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(5, 0, 0, 0);
            btnXoa.Size = new Size(120, 49);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xoá";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnXoa, "⚠️ Hành động nguy hiểm");
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtDiaChiHangSanXuat
            // 
            txtDiaChiHangSanXuat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDiaChiHangSanXuat.BorderStyle = BorderStyle.FixedSingle;
            txtDiaChiHangSanXuat.Font = new Font("Segoe UI", 12F);
            txtDiaChiHangSanXuat.Location = new Point(212, 107);
            txtDiaChiHangSanXuat.MinimumSize = new Size(100, 35);
            txtDiaChiHangSanXuat.Name = "txtDiaChiHangSanXuat";
            txtDiaChiHangSanXuat.Size = new Size(302, 35);
            txtDiaChiHangSanXuat.TabIndex = 7;
            toolTip1.SetToolTip(txtDiaChiHangSanXuat, "Bạn có thể chọn Tỉnh/Thành phố");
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
            btnThoat.Location = new Point(395, 297);
            btnThoat.MinimumSize = new Size(100, 35);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(5, 0, 0, 0);
            btnThoat.Size = new Size(120, 49);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnThoat, "Bạn có thể nhấn F5");
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.White;
            btnTimKiem.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnTimKiem.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.Black;
            btnTimKiem.Image = (Image)resources.GetObject("btnTimKiem.Image");
            btnTimKiem.ImageAlign = ContentAlignment.MiddleLeft;
            btnTimKiem.Location = new Point(79, 297);
            btnTimKiem.MinimumSize = new Size(100, 35);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(5, 0, 0, 0);
            btnTimKiem.Size = new Size(149, 49);
            btnTimKiem.TabIndex = 12;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnTimKiem, "Tìm kiếm tên hãng ");
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.White;
            btnHuyBo.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnHuyBo.FlatAppearance.BorderSize = 0;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnHuyBo.ForeColor = Color.Black;
            btnHuyBo.Image = (Image)resources.GetObject("btnHuyBo.Image");
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(247, 297);
            btnHuyBo.MinimumSize = new Size(100, 35);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Padding = new Padding(5, 0, 0, 0);
            btnHuyBo.Size = new Size(136, 49);
            btnHuyBo.TabIndex = 2;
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
            groupBox3.Controls.Add(btnThem);
            groupBox3.Controls.Add(btnXoa);
            groupBox3.Controls.Add(btnLuu);
            groupBox3.Controls.Add(btnSua);
            groupBox3.Controls.Add(btnNhap);
            groupBox3.Controls.Add(btnXuat);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(41, 384);
            groupBox3.MaximumSize = new Size(0, 300);
            groupBox3.MinimumSize = new Size(0, 250);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(521, 261);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tiện ích";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnThem.ForeColor = Color.Black;
            btnThem.Image = (Image)resources.GetObject("btnThem.Image");
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.Location = new Point(58, 39);
            btnThem.MinimumSize = new Size(100, 35);
            btnThem.Name = "btnThem";
            btnThem.Padding = new Padding(5, 0, 0, 0);
            btnThem.Size = new Size(120, 49);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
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
            btnLuu.Location = new Point(293, 39);
            btnLuu.MinimumSize = new Size(100, 35);
            btnLuu.Name = "btnLuu";
            btnLuu.Padding = new Padding(5, 0, 0, 0);
            btnLuu.Size = new Size(106, 49);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.White;
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnSua.ForeColor = Color.Black;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(58, 113);
            btnSua.MinimumSize = new Size(100, 35);
            btnSua.Name = "btnSua";
            btnSua.Padding = new Padding(5, 0, 0, 0);
            btnSua.Size = new Size(120, 49);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa ";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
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
            btnNhap.Location = new Point(293, 199);
            btnNhap.MinimumSize = new Size(100, 35);
            btnNhap.Name = "btnNhap";
            btnNhap.Padding = new Padding(5, 0, 0, 0);
            btnNhap.Size = new Size(169, 49);
            btnNhap.TabIndex = 10;
            btnNhap.Text = "Nhập Excel";
            btnNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.White;
            btnXuat.FlatAppearance.BorderColor = Color.FromArgb(248, 187, 208);
            btnXuat.FlatAppearance.BorderSize = 0;
            btnXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnXuat.ForeColor = Color.Black;
            btnXuat.Image = (Image)resources.GetObject("btnXuat.Image");
            btnXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuat.Location = new Point(293, 113);
            btnXuat.MinimumSize = new Size(100, 35);
            btnXuat.Name = "btnXuat";
            btnXuat.Padding = new Padding(5, 0, 0, 0);
            btnXuat.Size = new Size(161, 49);
            btnXuat.TabIndex = 11;
            btnXuat.Text = "Xuất Excel";
            btnXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(240, 253, 244);
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.FlatStyle = FlatStyle.Flat;
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(842, 703);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hãng sản xuất";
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
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { TenHangSanXuat, DiaChi, SoDienThoai });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle = dataGridViewCellStyle5;
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 30);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(836, 670);
            dataGridView.TabIndex = 0;
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenHangSanXuat.DefaultCellStyle = dataGridViewCellStyle2;
            TenHangSanXuat.HeaderText = "Tên hãng sản xuất";
            TenHangSanXuat.MinimumWidth = 6;
            TenHangSanXuat.Name = "TenHangSanXuat";
            TenHangSanXuat.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DiaChi.DefaultCellStyle = dataGridViewCellStyle3;
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // SoDienThoai
            // 
            SoDienThoai.DataPropertyName = "SoDienThoai";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            SoDienThoai.DefaultCellStyle = dataGridViewCellStyle4;
            SoDienThoai.HeaderText = "Số điện thoại";
            SoDienThoai.MinimumWidth = 6;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = Color.LavenderBlush;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboTinh);
            groupBox1.Controls.Add(txtDiaChiHangSanXuat);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtSĐTHangSanXuat);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTenHangSanXuat);
            groupBox1.Controls.Add(label2);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(35, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(527, 268);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hãng sản xuất";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 13.8F);
            label4.Location = new Point(7, 215);
            label4.MinimumSize = new Size(100, 35);
            label4.Name = "label4";
            label4.Size = new Size(189, 35);
            label4.TabIndex = 9;
            label4.Text = "Tỉnh/ Thành phố:";
            // 
            // cboTinh
            // 
            cboTinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTinh.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTinh.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboTinh.Font = new Font("Segoe UI", 12F);
            cboTinh.FormattingEnabled = true;
            cboTinh.Items.AddRange(new object[] { "Việt Nam", "Hàn Quốc", "Mỹ", "Pháp", "Ý", "Trung Quốc", "Anh", "Thái Lan" });
            cboTinh.Location = new Point(212, 215);
            cboTinh.MinimumSize = new Size(100, 0);
            cboTinh.Name = "cboTinh";
            cboTinh.Size = new Size(302, 36);
            cboTinh.TabIndex = 8;
            cboTinh.SelectedIndexChanged += cboTinh_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(7, 107);
            label3.MinimumSize = new Size(100, 35);
            label3.Name = "label3";
            label3.Size = new Size(160, 35);
            label3.TabIndex = 6;
            label3.Text = "Địa chỉ cụ thể:";
            // 
            // txtSĐTHangSanXuat
            // 
            txtSĐTHangSanXuat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSĐTHangSanXuat.BorderStyle = BorderStyle.FixedSingle;
            txtSĐTHangSanXuat.Font = new Font("Segoe UI", 12F);
            txtSĐTHangSanXuat.Location = new Point(212, 158);
            txtSĐTHangSanXuat.MaxLength = 10;
            txtSĐTHangSanXuat.MinimumSize = new Size(100, 35);
            txtSĐTHangSanXuat.Name = "txtSĐTHangSanXuat";
            txtSĐTHangSanXuat.Size = new Size(302, 35);
            txtSĐTHangSanXuat.TabIndex = 5;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 13.8F);
            label1.Location = new Point(6, 158);
            label1.MinimumSize = new Size(100, 35);
            label1.Name = "label1";
            label1.Size = new Size(185, 35);
            label1.TabIndex = 4;
            label1.Text = "Số điện thoại (*):";
            // 
            // txtTenHangSanXuat
            // 
            txtTenHangSanXuat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenHangSanXuat.BorderStyle = BorderStyle.FixedSingle;
            txtTenHangSanXuat.Font = new Font("Segoe UI", 12F);
            txtTenHangSanXuat.Location = new Point(247, 50);
            txtTenHangSanXuat.MaxLength = 100;
            txtTenHangSanXuat.MinimumSize = new Size(100, 35);
            txtTenHangSanXuat.Name = "txtTenHangSanXuat";
            txtTenHangSanXuat.Size = new Size(267, 35);
            txtTenHangSanXuat.TabIndex = 3;
            txtTenHangSanXuat.TextChanged += txtTenHangSanXuat_TextChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 54);
            label2.MinimumSize = new Size(100, 35);
            label2.Name = "label2";
            label2.Size = new Size(235, 35);
            label2.TabIndex = 0;
            label2.Text = "Tên hãng sản xuất (*):";
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(btnTimKiem);
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(groupBox3);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(842, 48);
            panel1.Name = "panel1";
            panel1.Size = new Size(586, 703);
            panel1.TabIndex = 13;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(842, 703);
            panel2.TabIndex = 14;
            // 
            // frmHangSanXuat
            // 
            BackColor = Color.White;
            ClientSize = new Size(1428, 751);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label8);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "frmHangSanXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hãng Sản Xuất";
            WindowState = FormWindowState.Maximized;
            Load += frmHangSanXuat_Load;
            groupBox3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            // 
            // frmHangSanXuat
            // 
            //            AutoScaleDimensions = new SizeF(8F, 20F);
            //          AutoScaleMode = AutoScaleMode.Font;
            //        ClientSize = new Size(1083, 450);
            //      Name = "frmHangSanXuat";
            //    Text = "frmHangSanXuat";
            //            Load += frmHangSanXuat_Load;
            //            ResumeLayout(false);
        }

        #endregion
        private Label label8;
        private ToolTip toolTip1;
        private GroupBox groupBox3;
        private Button btnThem;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnSua;
        private Button btnNhap;
        private Button btnXuat;
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn SoDienThoai;
        private GroupBox groupBox1;
        private Button btnHuyBo;
        private Button btnTimKiem;
        private Button btnThoat;
        private Label label4;
        private ComboBox cboTinh;
        private TextBox txtDiaChiHangSanXuat;
        private Label label3;
        private TextBox txtSĐTHangSanXuat;
        private Label label1;
        private TextBox txtTenHangSanXuat;
        private Label label2;
        private Panel panel1;
        private Panel panel2;
    }
}