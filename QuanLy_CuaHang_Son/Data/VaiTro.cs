using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_CuaHang_Son.Data
{
    public class VaiTro
    {
        public int ID { get; set; }
        public string TenVaiTro { get; set; } = null!;

        // 1 vai trò có thể gán cho nhiều nhân viên
        public virtual List<NhanVien> NhanVien { get; set; } = new List<NhanVien>();
    }
}