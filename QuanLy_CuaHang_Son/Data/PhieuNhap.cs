using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_CuaHang_Son.Data
{
    public class PhieuNhap
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public int HangSanXuatID { get; set; }
        public DateTime NgayLap { get; set; }
        public string? GhiChuPhieuNhap { get; set; }
        public virtual ObservableCollectionListSource<PhieuNhap_ChiTiet> PhieuNhap_ChiTiet { get; } = new();
        public virtual HangSanXuat HangSanXuat { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachPhieuNhap
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public string HoVaTenNhanVien { get; set; } // Thêm
        public int HangSanXuatID { get; set; }
        public string TenHangSanXuat { get; set; } // Thêm
        public DateTime NgayLap { get; set; }
        public string? GhiChuPhieuNhap { get; set; }
        public string? XemChiTiet { get; set; } // Thêm
        public double? TongTienPhieuNhap { get; set; } // Thêm
    }
}

