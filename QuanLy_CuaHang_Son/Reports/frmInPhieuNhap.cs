using QuanLy_CuaHang_Son.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_CuaHang_Son.Reports
{
    public partial class frmInPhieuNhap : Form
    {
        int maPhieuNhap;
        public frmInPhieuNhap(int idPhieuNhap)
        {
            InitializeComponent();
            maPhieuNhap = idPhieuNhap;
        }
    }
}
