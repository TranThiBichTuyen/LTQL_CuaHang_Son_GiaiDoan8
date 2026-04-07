using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_CuaHang_Son.Data
{
    public class NhatKy_HoaDon
    {
            public int ID { get; set; }

            public int HoaDonID { get; set; }

            public int TaiKhoanID { get; set; }
        
            [MaxLength(50)]
            public string HanhDong { get; set; } = null!;
        // Them / Sua / Xoa, vẫn dùng string dc nhưng nó sẽ tạo nvarchar(max)-> kh tôi ưu
             public DateTime ThoiGian { get; set; }

            public string? GhiChu { get; set; }

            public string? NoiDungCu { get; set; }
            public string? NoiDungMoi { get; set; }
             public virtual HoaDon HoaDon { get; set; } = null!;
            public virtual TaiKhoan TaiKhoan { get; set; } = null!;

            
    }
    }
