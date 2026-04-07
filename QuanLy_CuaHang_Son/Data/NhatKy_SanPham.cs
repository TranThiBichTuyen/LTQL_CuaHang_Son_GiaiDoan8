using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_CuaHang_Son.Data
{
    public class NhatKy_SanPham
    {
            public int ID { get; set; }

            public int SanPhamID { get; set; }

            public int TaiKhoanID { get; set; }

            [MaxLength(50)]
            public string HanhDong { get; set; } = null!;
        // Them / Sua / Xoa, vẫn dùng string dc nhưng nó sẽ tạo nvarchar(max)-> kh tôi ưu

        public DateTime ThoiGian { get; set; }

            // Lưu JSON hoặc text mô tả dữ liệu trước khi sửa
            public string? NoiDungCu { get; set; }

            // Lưu JSON hoặc text sau khi thay đổi
            public string? NoiDungMoi { get; set; }

        public virtual SanPham SanPham { get; set; } = null!;
            public virtual TaiKhoan TaiKhoan { get; set; } = null!;
        }
    }

