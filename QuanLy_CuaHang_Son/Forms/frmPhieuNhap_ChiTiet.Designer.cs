namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmPhieuNhap_ChiTiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhieuNhap_ChiTiet));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dataGridView = new DataGridView();
            btnXoa = new Button();
            btnXacNhanNhap = new Button();
            numSoLuongNhap = new NumericUpDown();
            label5 = new Label();
            numDonGiaNhap = new NumericUpDown();
            btnThoat = new Button();
            btnLuuPhieuNhap = new Button();
            btnInPhieuNhap = new Button();
            groupBox2 = new GroupBox();
            cboSanPham = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            toolTip1 = new ToolTip(components);
            label8 = new Label();
            groupBox1 = new GroupBox();
            dtpNgayNhap = new DateTimePicker();
            lblChonMa = new Label();
            cboHangSanXuat = new ComboBox();
            label6 = new Label();
            txtGhiChuPhieuNhap = new TextBox();
            label1 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            cboNhanVien = new ComboBox();
            SanPhamID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaNhap = new DataGridViewTextBoxColumn();
            SoLuongNhap = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            HanSuDung = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaNhap).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToOrderColumns = true;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { SanPhamID, TenSanPham, DonGiaNhap, SoLuongNhap, ThanhTien, HanSuDung });
            dataGridView.Location = new Point(7, 45);
            dataGridView.Margin = new Padding(4, 3, 4, 3);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(772, 535);
            dataGridView.TabIndex = 0;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new Point(499, 117);
            btnXoa.MinimumSize = new Size(100, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(118, 38);
            btnXoa.TabIndex = 31;
            btnXoa.Text = "Xoá";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanNhap
            // 
            btnXacNhanNhap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXacNhanNhap.Image = (Image)resources.GetObject("btnXacNhanNhap.Image");
            btnXacNhanNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnXacNhanNhap.Location = new Point(455, 53);
            btnXacNhanNhap.MinimumSize = new Size(100, 35);
            btnXacNhanNhap.Name = "btnXacNhanNhap";
            btnXacNhanNhap.Size = new Size(162, 38);
            btnXacNhanNhap.TabIndex = 28;
            btnXacNhanNhap.Text = "Xác nhận nhập";
            btnXacNhanNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXacNhanNhap.UseVisualStyleBackColor = true;
            btnXacNhanNhap.Click += btnXacNhanNhap_Click;
            // 
            // numSoLuongNhap
            // 
            numSoLuongNhap.Location = new Point(166, 127);
            numSoLuongNhap.Margin = new Padding(3, 9, 3, 9);
            numSoLuongNhap.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongNhap.Name = "numSoLuongNhap";
            numSoLuongNhap.Size = new Size(218, 30);
            numSoLuongNhap.TabIndex = 20;
            numSoLuongNhap.ThousandsSeparator = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(14, 125);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(158, 22);
            label5.TabIndex = 19;
            label5.Text = "Số lượng nhập (*):";
            // 
            // numDonGiaNhap
            // 
            numDonGiaNhap.Location = new Point(166, 78);
            numDonGiaNhap.Margin = new Padding(3, 9, 3, 9);
            numDonGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaNhap.Name = "numDonGiaNhap";
            numDonGiaNhap.Size = new Size(218, 30);
            numDonGiaNhap.TabIndex = 18;
            numDonGiaNhap.ThousandsSeparator = true;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(1400, 575);
            btnThoat.MinimumSize = new Size(100, 35);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(118, 38);
            btnThoat.TabIndex = 41;
            btnThoat.Text = "Thoát";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuuPhieuNhap
            // 
            btnLuuPhieuNhap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuuPhieuNhap.Image = (Image)resources.GetObject("btnLuuPhieuNhap.Image");
            btnLuuPhieuNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuuPhieuNhap.Location = new Point(972, 575);
            btnLuuPhieuNhap.MinimumSize = new Size(100, 35);
            btnLuuPhieuNhap.Name = "btnLuuPhieuNhap";
            btnLuuPhieuNhap.Padding = new Padding(5, 0, 0, 0);
            btnLuuPhieuNhap.Size = new Size(170, 38);
            btnLuuPhieuNhap.TabIndex = 42;
            btnLuuPhieuNhap.Text = "Lưu phiếu nhập";
            btnLuuPhieuNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuuPhieuNhap.UseVisualStyleBackColor = true;
            btnLuuPhieuNhap.Click += btnLuuPhieuNhap_Click;
            // 
            // btnInPhieuNhap
            // 
            btnInPhieuNhap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInPhieuNhap.Image = (Image)resources.GetObject("btnInPhieuNhap.Image");
            btnInPhieuNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnInPhieuNhap.Location = new Point(1192, 575);
            btnInPhieuNhap.MinimumSize = new Size(100, 35);
            btnInPhieuNhap.Name = "btnInPhieuNhap";
            btnInPhieuNhap.Size = new Size(172, 38);
            btnInPhieuNhap.TabIndex = 43;
            btnInPhieuNhap.Text = "In phiếu nhập...";
            btnInPhieuNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInPhieuNhap.UseVisualStyleBackColor = true;
            btnInPhieuNhap.Click += btnInPhieuNhap_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnXacNhanNhap);
            groupBox2.Controls.Add(numSoLuongNhap);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(numDonGiaNhap);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(877, 372);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(657, 197);
            groupBox2.TabIndex = 40;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chi tiết nhập hàng";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboSanPham.Location = new Point(166, 36);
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
            label4.Location = new Point(15, 81);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(149, 22);
            label4.TabIndex = 6;
            label4.Text = "Đơn giá nhập (*):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 39);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(120, 22);
            label3.TabIndex = 4;
            label3.Text = "Sản phẩm (*):";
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
            label8.Size = new Size(1547, 77);
            label8.TabIndex = 46;
            label8.Text = "Quản lý chi tiết phiếu nhập";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView);
            groupBox1.Location = new Point(0, 91);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(810, 534);
            groupBox1.TabIndex = 45;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chi tiết phiếu nhập";
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.CustomFormat = "dd/MM/yy";
            dtpNgayNhap.Format = DateTimePickerFormat.Custom;
            dtpNgayNhap.Location = new Point(223, 191);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(304, 27);
            dtpNgayNhap.TabIndex = 21;
            dtpNgayNhap.Value = new DateTime(2026, 4, 1, 0, 0, 0, 0);
            // 
            // lblChonMa
            // 
            lblChonMa.AutoSize = true;
            lblChonMa.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChonMa.Location = new Point(22, 191);
            lblChonMa.Margin = new Padding(4, 0, 4, 0);
            lblChonMa.Name = "lblChonMa";
            lblChonMa.Size = new Size(194, 22);
            lblChonMa.TabIndex = 20;
            lblChonMa.Text = "Mã phiếu nhập cần tìm:";
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboHangSanXuat.Location = new Point(206, 89);
            cboHangSanXuat.Margin = new Padding(4, 3, 4, 3);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(304, 28);
            cboHangSanXuat.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(22, 89);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(153, 22);
            label6.TabIndex = 11;
            label6.Text = "Hãng sản xuất (*):\r\n";
            // 
            // txtGhiChuPhieuNhap
            // 
            txtGhiChuPhieuNhap.Location = new Point(206, 133);
            txtGhiChuPhieuNhap.Margin = new Padding(4, 3, 4, 3);
            txtGhiChuPhieuNhap.Name = "txtGhiChuPhieuNhap";
            txtGhiChuPhieuNhap.Size = new Size(304, 27);
            txtGhiChuPhieuNhap.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 136);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(168, 22);
            label1.TabIndex = 4;
            label1.Text = "Ghi chú phiếu nhập:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 45);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(154, 22);
            label2.TabIndex = 0;
            label2.Text = "Nhân viên lập (*):";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dtpNgayNhap);
            groupBox3.Controls.Add(lblChonMa);
            groupBox3.Controls.Add(cboHangSanXuat);
            groupBox3.Controls.Add(cboNhanVien);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(txtGhiChuPhieuNhap);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(label2);
            groupBox3.Location = new Point(837, 125);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(657, 241);
            groupBox3.TabIndex = 44;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông tin phiếu nhập";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboNhanVien.Location = new Point(206, 45);
            cboNhanVien.Margin = new Padding(4, 3, 4, 3);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(304, 28);
            cboNhanVien.TabIndex = 17;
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
            // DonGiaNhap
            // 
            DonGiaNhap.DataPropertyName = "DonGiaNhap";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            DonGiaNhap.DefaultCellStyle = dataGridViewCellStyle1;
            DonGiaNhap.HeaderText = "Đơn giá nhập";
            DonGiaNhap.MinimumWidth = 6;
            DonGiaNhap.Name = "DonGiaNhap";
            // 
            // SoLuongNhap
            // 
            SoLuongNhap.DataPropertyName = "SoLuongNhap";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = null;
            SoLuongNhap.DefaultCellStyle = dataGridViewCellStyle2;
            SoLuongNhap.HeaderText = "Số lượng nhập";
            SoLuongNhap.MinimumWidth = 6;
            SoLuongNhap.Name = "SoLuongNhap";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Blue;
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.NullValue = null;
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // HanSuDung
            // 
            HanSuDung.DataPropertyName = "HanSuDung";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            HanSuDung.DefaultCellStyle = dataGridViewCellStyle4;
            HanSuDung.HeaderText = "Hạn sử dụng";
            HanSuDung.MinimumWidth = 6;
            HanSuDung.Name = "HanSuDung";
            // 
            // frmPhieuNhap_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1547, 659);
            Controls.Add(btnThoat);
            Controls.Add(btnLuuPhieuNhap);
            Controls.Add(btnInPhieuNhap);
            Controls.Add(groupBox2);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            KeyPreview = true;
            Name = "frmPhieuNhap_ChiTiet";
            Text = "frmPhieuNhap_ChiTiet";
            Load += frmPhieuNhap_ChiTiet_Load;
            KeyDown += frmPhieuNhap_ChiTiet_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaNhap).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView;
        private Button btnXoa;
        private Button btnXacNhanNhap;
        private NumericUpDown numSoLuongNhap;
        private Label label5;
        private NumericUpDown numDonGiaNhap;
        private Button btnThoat;
        private Button btnLuuPhieuNhap;
        private Button btnInPhieuNhap;
        private GroupBox groupBox2;
        private ComboBox cboSanPham;
        private Label label4;
        private Label label3;
        private ToolTip toolTip1;
        private Label label8;
        private GroupBox groupBox1;
        private DateTimePicker dtpNgayNhap;
        private Label lblChonMa;
        private ComboBox cboHangSanXuat;
        private Label label6;
        private TextBox txtGhiChuPhieuNhap;
        private Label label1;
        private Label label2;
        private GroupBox groupBox3;
        public ComboBox cboNhanVien;
        private DataGridViewTextBoxColumn SanPhamID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaNhap;
        private DataGridViewTextBoxColumn SoLuongNhap;
        private DataGridViewTextBoxColumn ThanhTien;
        private DataGridViewTextBoxColumn HanSuDung;
    }
}