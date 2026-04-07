namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmTrangChinh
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
            mnuHoaDon = new ToolStripMenuItem();
            mnuThongKeSanPham = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuTonKho = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            mnuThongTinSanPham = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            timer1 = new System.Windows.Forms.Timer(components);
            lblLienKet = new ToolStripStatusLabel();
            lblTrangThai = new ToolStripStatusLabel();
            statusStrip = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            statusStrip1 = new StatusStrip();
            mnuPhieuNhap = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuNhatKyHoaDon = new ToolStripMenuItem();
            mnuNhatKySanPham = new ToolStripMenuItem();
            mnuHoaDonChiTiet = new ToolStripMenuItem();
            mnuPhieuNhapChiTiet = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            nbuThoat = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuHeThong = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            menuStrip = new MenuStrip();
            mnuQuanLy = new ToolStripMenuItem();
            mnuHangSanXuat = new ToolStripMenuItem();
            mnuLoaiSanPham = new ToolStripMenuItem();
            mnuSanPham = new ToolStripMenuItem();
            giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem = new ToolStripMenuItem();
            mnuGioiThieu = new ToolStripMenuItem();
            timer2 = new System.Windows.Forms.Timer(components);
            toolTip1 = new ToolTip(components);
            statusStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(277, 30);
            mnuHoaDon.Text = "Hoá đơn bán hàng";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // 
            // mnuThongKeSanPham
            // 
            mnuThongKeSanPham.Name = "mnuThongKeSanPham";
            mnuThongKeSanPham.Size = new Size(290, 30);
            mnuThongKeSanPham.Text = "Thống kê sản phẩm";
            mnuThongKeSanPham.Click += mnuThongKeSanPham_Click;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(290, 30);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // mnuTonKho
            // 
            mnuTonKho.Name = "mnuTonKho";
            mnuTonKho.Size = new Size(290, 30);
            mnuTonKho.Text = "Tồn kho";
            mnuTonKho.Click += mnuTonKho_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinSanPham });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(108, 47);
            mnuTroGiup.Text = "Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(377, 30);
            mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng";
            mnuHuongDanSuDung.Click += mnuHuongDanSuDung_Click;
            // 
            // mnuThongTinSanPham
            // 
            mnuThongTinSanPham.Name = "mnuThongTinSanPham";
            mnuThongTinSanPham.Size = new Size(377, 30);
            mnuThongTinSanPham.Text = "Thông tin sản phẩm";
            mnuThongTinSanPham.Click += mnuThongTinSanPham_Click;
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSanPham, mnuThongKeDoanhThu, mnuTonKho });
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(214, 47);
            mnuBaoCaoThongKe.Text = "Báo cáo - Thống kê";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 50;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(238, 20);
            lblLienKet.Text = "© 2026 Beauty Store Management";
            lblLienKet.Click += lblLienKet_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(118, 20);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip.Location = new Point(0, 456);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1270, 26);
            statusStrip.TabIndex = 24;
            statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(899, 20);
            toolStripStatusLabel1.Spring = true;
            toolStripStatusLabel1.Text = "Đang hoạt động";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 482);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1270, 22);
            statusStrip1.TabIndex = 22;
            statusStrip1.Text = "statusStrip1";
            // 
            // mnuPhieuNhap
            // 
            mnuPhieuNhap.Name = "mnuPhieuNhap";
            mnuPhieuNhap.Size = new Size(277, 30);
            mnuPhieuNhap.Text = "Phiếu nhập";
            mnuPhieuNhap.Click += mnuPhieuNhap_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(277, 30);
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuNhatKyHoaDon
            // 
            mnuNhatKyHoaDon.Name = "mnuNhatKyHoaDon";
            mnuNhatKyHoaDon.Size = new Size(277, 30);
            mnuNhatKyHoaDon.Text = "Nhật ký hoá đơn";
            mnuNhatKyHoaDon.Click += mnuNhatKyHoaDon_Click;
            // 
            // mnuNhatKySanPham
            // 
            mnuNhatKySanPham.Name = "mnuNhatKySanPham";
            mnuNhatKySanPham.Size = new Size(277, 30);
            mnuNhatKySanPham.Text = "Nhật ký sản phẩm";
            mnuNhatKySanPham.Click += mnuNhatKySanPham_Click;
            // 
            // mnuHoaDonChiTiet
            // 
            mnuHoaDonChiTiet.Name = "mnuHoaDonChiTiet";
            mnuHoaDonChiTiet.Size = new Size(277, 30);
            mnuHoaDonChiTiet.Text = "Hoá đơn chi tiết";
            mnuHoaDonChiTiet.Click += mnuHoaDonChiTiet_Click;
            // 
            // mnuPhieuNhapChiTiet
            // 
            mnuPhieuNhapChiTiet.Name = "mnuPhieuNhapChiTiet";
            mnuPhieuNhapChiTiet.Size = new Size(277, 30);
            mnuPhieuNhapChiTiet.Text = "Phiếu nhập chi tiết";
            mnuPhieuNhapChiTiet.Click += mnuPhieuNhapChiTiet_Click;
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(277, 30);
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // nbuThoat
            // 
            nbuThoat.Name = "nbuThoat";
            nbuThoat.ShortcutKeys = Keys.Control | Keys.F4;
            nbuThoat.Size = new Size(241, 30);
            nbuThoat.Text = "Thoát";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(241, 30);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(241, 30);
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, nbuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(113, 47);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(241, 30);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // menuStrip
            // 
            menuStrip.AutoSize = false;
            menuStrip.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuTroGiup, giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1270, 51);
            menuStrip.TabIndex = 23;
            menuStrip.Text = "menuStrip1";
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuHangSanXuat, mnuLoaiSanPham, mnuSanPham, mnuKhachHang, mnuNhanVien, mnuHoaDon, mnuHoaDonChiTiet, mnuPhieuNhap, mnuPhieuNhapChiTiet, mnuNhatKyHoaDon, mnuNhatKySanPham });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(102, 47);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuHangSanXuat
            // 
            mnuHangSanXuat.Name = "mnuHangSanXuat";
            mnuHangSanXuat.Size = new Size(277, 30);
            mnuHangSanXuat.Text = "Hãng sản xuất";
            mnuHangSanXuat.Click += mnuHangSanXuat_Click;
            // 
            // mnuLoaiSanPham
            // 
            mnuLoaiSanPham.Name = "mnuLoaiSanPham";
            mnuLoaiSanPham.Size = new Size(277, 30);
            mnuLoaiSanPham.Text = "Loại sản phẩm";
            mnuLoaiSanPham.Click += mnuLoaiSanPham_Click;
            // 
            // mnuSanPham
            // 
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.Size = new Size(277, 30);
            mnuSanPham.Text = "Sản phẩm";
            mnuSanPham.Click += mnuSanPham_Click;
            // 
            // giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem
            // 
            giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuGioiThieu });
            giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem.Name = "giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem";
            giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem.Size = new Size(325, 47);
            giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem.Text = "Giới thiệu_Mục tiêu_Tiên quyết";
            // 
            // mnuGioiThieu
            // 
            mnuGioiThieu.Name = "mnuGioiThieu";
            mnuGioiThieu.Size = new Size(192, 30);
            mnuGioiThieu.Text = "Giới thiệu";
            mnuGioiThieu.Click += mnuGioiThieu_Click;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 50;
            // 
            // frmTrangChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1270, 504);
            Controls.Add(statusStrip);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            Name = "frmTrangChinh";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmTrangChinh";
            Load += frmTrangChinh_Load;
            HelpRequested += frmTrangChinh_HelpRequested;
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuThongKeSanPham;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuTonKho;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripMenuItem mnuThongTinSanPham;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private System.Windows.Forms.Timer timer1;
        private ToolStripStatusLabel lblLienKet;
        private ToolStripStatusLabel lblTrangThai;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private StatusStrip statusStrip1;
        private ToolStripMenuItem mnuPhieuNhap;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuNhatKyHoaDon;
        private ToolStripMenuItem mnuNhatKySanPham;
        private ToolStripMenuItem mnuHoaDonChiTiet;
        private ToolStripMenuItem mnuPhieuNhapChiTiet;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem nbuThoat;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDoiMatKhau;
        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuLoaiSanPham;
        private ToolStripMenuItem mnuHangSanXuat;
        private ToolStripMenuItem mnuSanPham;
        private System.Windows.Forms.Timer timer2;
        private ToolStripMenuItem giớiThiệuMụcTiêuTiênQuyếtToolStripMenuItem;
        private ToolStripMenuItem mnuGioiThieu;
        private ToolTip toolTip1;
    }
}