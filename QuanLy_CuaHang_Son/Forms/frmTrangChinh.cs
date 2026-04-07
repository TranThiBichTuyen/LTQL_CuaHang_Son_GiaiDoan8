using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using QuanLy_CuaHang_Son.Data;
using QuanLy_CuaHang_Son.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_CuaHang_Son.Forms
{
    public partial class frmTrangChinh : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Ngữ cảnh DB

        // Các form con
        frmDangNhap dangNhap = null;
        frmDangNhap dangXuat = null;
        //frmDoiMatKhau doiMatKhau = null;
        frmHangSanXuat hangSanXuat = null;
        frmLoaiSanPham loaiSanPham = null;
        frmSanPham sanPham = null;
        frmNhanVien nhanVien = null;
        frmKhachHang khachHang = null;
        frmHoaDon hoaDon = null;
        frmHoaDon_ChiTiet hoaDon_ChiTiet = null;
        frmPhieuNhap phieuNhap = null;
        frmPhieuNhap_ChiTiet phieuNhapChiTiet = null;
        //  frmNhatKy_HoaDon nhatKyHoaDon = null;
        //  frmNhatKy_SanPham nhatKySanPham = null;
        frmThongKeDoanhThu thongKeDoanhThu = null;
        frmThongKeSanPham thongKeSanPham = null;
        frmTrangGioiThieu gioiThieu = null;


        string hoVaTenNhanVien = ""; // Hiển thị trên status bar

        public frmTrangChinh()
        {
            InitializeComponent();
        }

        private void mnuLoaiSanPham_Click(object sender, EventArgs e)
        {
            if (loaiSanPham == null || loaiSanPham.IsDisposed) { loaiSanPham = new frmLoaiSanPham(); loaiSanPham.MdiParent = this; loaiSanPham.Show(); }
            else loaiSanPham.Activate();
        }

        private void mnuHangSanXuat_Click(object sender, EventArgs e)
        {
            if (hangSanXuat == null || hangSanXuat.IsDisposed) { hangSanXuat = new frmHangSanXuat(); hangSanXuat.MdiParent = this; hangSanXuat.Show(); }
            else hangSanXuat.Activate();
        }
        private void mnuSanPham_Click(object sender, EventArgs e)
        {
            if (sanPham == null || sanPham.IsDisposed) { sanPham = new frmSanPham(); sanPham.MdiParent = this; sanPham.Show(); }
            else sanPham.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed) { khachHang = new frmKhachHang(); khachHang.MdiParent = this; khachHang.Show(); }
            else khachHang.Activate();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed) { nhanVien = new frmNhanVien(); nhanVien.MdiParent = this; nhanVien.Show(); }
            else nhanVien.Activate();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDon == null || hoaDon.IsDisposed) { hoaDon = new frmHoaDon(); hoaDon.MdiParent = this; hoaDon.Show(); }
            else hoaDon.Activate();
        }

        private void mnuNhatKyHoaDon_Click(object sender, EventArgs e)
        {
            // if (nhatKyHoaDon == null || nhatKyHoaDon.IsDisposed) { nhatKyHoaDon = new frmNhatKyHoaDon(); nhatKyHoaDon.MdiParent = this; nhatKyHoaDon.Show(); }
            //else nhatKyHoaDon.Activate();
        }
        private void mnuPhieuNhap_Click(object sender, EventArgs e)
        {
            if (phieuNhap == null || phieuNhap.IsDisposed) { phieuNhap = new frmPhieuNhap(); phieuNhap.MdiParent = this; phieuNhap.Show(); }
            else phieuNhap.Activate();
        }



        private void mnuNhatKySanPham_Click(object sender, EventArgs e)
        {
            //if (nhatKySanPham == null || nhatKySanPham.IsDisposed) { nhatKySanPham = new frmNhatKySanPham(); nhatKySanPham.MdiParent = this; nhatKySanPham.Show(); }
            //else nhatKySanPham.Activate();
        }

        private void mnuHoaDonChiTiet_Click(object sender, EventArgs e)
        {
            if (hoaDon_ChiTiet == null || hoaDon_ChiTiet.IsDisposed) { hoaDon_ChiTiet = new frmHoaDon_ChiTiet(); hoaDon_ChiTiet.MdiParent = this; hoaDon_ChiTiet.Show(); }
            else hoaDon_ChiTiet.Activate();

        }

        private void mnuPhieuNhapChiTiet_Click(object sender, EventArgs e)
        {
            if (phieuNhapChiTiet == null || phieuNhapChiTiet.IsDisposed) { phieuNhapChiTiet = new frmPhieuNhap_ChiTiet(); phieuNhapChiTiet.MdiParent = this; phieuNhapChiTiet.Show(); }
            else phieuNhapChiTiet.Activate();
        }

        private void mnuThongBao_Click(object sender, EventArgs e)
        {
            //if (thongBao == null || thongBao.IsDisposed) { thongBao = new frmThongBao(); thongBao.MdiParent = this; thongBao.Show(); }
            // else thongBao.Activate();
        }

        private void mnuThongKeSanPham_Click(object sender, EventArgs e)
        {
            if (thongKeSanPham == null || thongKeSanPham.IsDisposed) { thongKeSanPham = new frmThongKeSanPham(); thongKeSanPham.MdiParent = this; thongKeSanPham.Show(); }
            else thongKeSanPham.Activate();

        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            if (thongKeDoanhThu == null || thongKeDoanhThu.IsDisposed) { thongKeDoanhThu = new frmThongKeDoanhThu(); thongKeDoanhThu.MdiParent = this; thongKeDoanhThu.Show(); }
            else thongKeDoanhThu.Activate();

        }

        private void mnuTonKho_Click(object sender, EventArgs e)
        {
            //if (tonKho == null || tonKho.IsDisposed) { tonKho = new frmTonKho(); tonKho.MdiParent = this; tonKho.Show(); }
            //  else tonKho.Activate();

        }

        private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
        {
            //if (huongDanSuDung == null || huongDanSuDung.IsDisposed) { thongTinSanPham = new frmThongTinSanPham(); thongTinSanPham.MdiParent = this; thongTinSanPham.Show(); }
            //  else thongTinSanPham.Activate();
        }

        private void mnuThongTinSanPham_Click(object sender, EventArgs e)
        {
            //if (thongTinSanPham == null || thongTinSanPham.IsDisposed) { thongTinSanPham = new frmThongTinSanPham(); thongTinSanPham.MdiParent = this; thongTinSanPham.Show(); }
            //else thongTinSanPham.Activate();
        }




        private void lblLienKet_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://fit.agu.edu.vn",
                UseShellExecute = true
            });
        }

        // ==================== ĐĂNG NHẬP ====================
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var nhanVien = context.NhanVien.FirstOrDefault(r => r.TenDangNhap == tenDangNhap);
                    if (nhanVien == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BCrypt.Net.BCrypt.Verify(matKhau, nhanVien.MatKhau))
                        {
                            hoVaTenNhanVien = nhanVien.HoVaTen;

                            if (nhanVien.VaiTroID == 1)
                                QuyenAdmin();
                            else if (nhanVien.VaiTroID == 2)
                                QuyenKho();
                            else if (nhanVien.VaiTroID == 3)
                                QuyenBan();
                            else
                                ChuaDangNhap();
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }
        // ==================== QUYỀN ====================
        private void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;

            mnuLoaiSanPham.Enabled = false;
            mnuHangSanXuat.Enabled = false;
            mnuSanPham.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuHoaDon.Enabled = false;

            mnuThongKeSanPham.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập";
        }

        private void QuyenAdmin()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuLoaiSanPham.Enabled = true;
            mnuHangSanXuat.Enabled = true;
            mnuSanPham.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;

            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            lblTrangThai.Text = "Admin: " + hoVaTenNhanVien;
        }

        private void QuyenKho()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuLoaiSanPham.Enabled = false;
            mnuHangSanXuat.Enabled = true;
            mnuSanPham.Enabled = true;
            mnuNhanVien.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuHoaDon.Enabled = false;

            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            lblTrangThai.Text = "Quản lý kho: " + hoVaTenNhanVien;
        }

        private void QuyenBan()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuLoaiSanPham.Enabled = false;
            mnuHangSanXuat.Enabled = false;
            mnuSanPham.Enabled = true;
            mnuNhanVien.Enabled = false;
            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;

            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            lblTrangThai.Text = "Quản lý bán: " + hoVaTenNhanVien;
        }

        private void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuLoaiSanPham.Enabled = false;
            mnuHangSanXuat.Enabled = false;
            mnuSanPham.Enabled = false;
            mnuNhanVien.Enabled = false;

            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;

            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        // ==================== SỰ KIỆN MENU ====================
        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }
        private void frmTrangChinh_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();         // mở login

        }
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
                child.Close();

            ChuaDangNhap();
            
        }


        private void frmTrangChinh_HelpRequested(object sender, HelpEventArgs hlpevent)
        {

            string helpPath = Path.Combine(Application.StartupPath, "Help", "TrangChinh.html");

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = helpPath,
                UseShellExecute = true  // Mở bằng trình duyệt mặc định
            });

            hlpevent.Handled = true;
        }


        private void mnuGioiThieu_Click(object sender, EventArgs e)
        {

        }

       
    }
}

    