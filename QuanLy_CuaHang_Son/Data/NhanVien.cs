using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_CuaHang_Son.Data
{
    public class NhanVien
    {
         public int ID { get; set; }
            public string HoVaTen { get; set; } = null!;
            public string? DienThoai { get; set; }
            public string? DiaChi { get; set; }
            public DateTime NgaySinh { get; set; }
            public string HinhThucLamViec { get; set; } = null!;
            public string GioiTinh { get; set; } = null!;
            public string TenDangNhap { get; set; } = null!;
            public string MatKhau { get; set; } = null!;
           // public string QuyenHan { get; set; } = null!;

            public int? VaiTroID { get; set; }
            public virtual VaiTro? VaiTro { get; set; }

            public virtual List<TaiKhoan> TaiKhoan { get; set; } = new List<TaiKhoan>();
            public virtual List<HoaDon> HoaDon { get; set; } = new List<HoaDon>();
        }
    }

