using QuanLy_CuaHang_Son.Forms;
using QuanLy_CuaHang_Son.Reports;

namespace QuanLy_CuaHang_Son
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new Form1());
            // Application.Run(new Forms.frmLoaiSanPham());
            //Application.Run(new Forms.frmHangSanXuat());
            //Application.Run(new Forms.frmKhachHang());
            //Application.Run(new Forms.frmNhanVien());
           // Application.Run(new Forms.frmSanPham());
            Application.Run(new Forms.frmHoaDon());
           //  Application.Run(new frmTrangChinh());
           // Application.Run(new Forms.frmDangNhap()); 
         //  Application.Run(new frmThongKeSanPham());
           //Application.Run(new frmThongKeDoanhThu());
          // Application.Run(new frmPhieuNhap());
          


        }
    }
    }
