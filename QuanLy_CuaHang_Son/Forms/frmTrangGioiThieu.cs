using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_CuaHang_Son.Forms
{
    public partial class frmTrangGioiThieu : Form
    {
        string fullText = "📈 XU HƯỚNG: Black Rouge A12 đang là sản phẩm bán chạy nhất của cửa hàng. Hãy ưu tiên tư vấn dòng này cho khách mới! " +
                 "\n📢 THÔNG BÁO: Kiểm kê kho định kỳ vào sáng Thứ Hai. " +
                 " \n🕒 LỊCH TRỰC: Ca làm việc của nhân viên bắt đầu lúc 08:00. " +
                 //"\n ⚠️ CẢNH BÁO TỒN KHO: Sản phẩm [Son Gạo Handmade] và [3CE Velvet] đã chạm mốc dưới 5 thỏi. Vui lòng kiểm tra và tạo Phiếu Nhập ngay! " +
                 "\n 📊 CHỈ SỐ MỖI NGÀY: Hoàn thành 15 đơn hàng mỗi ngày. Hãy cố gắng hoàn thành mục tiêu để đạt KPI ngày! " +
                 // "\n 💸 DOANH THU: Tổng doanh thu hiện tại đạt 8.500.000 VNĐ. " +
                 "\n📝 GHI CHÚ: Luôn kiểm tra kỹ hạn sử dụng (HSD) trước khi đóng gói cho khách. " +
                 "\n🧴 VỆ SINH: Vệ sinh kệ trưng bày dòng High-end (Dior, Gucci) trước 9:00 sáng hàng ngày. " +
                 "\n📦 GIAO HÀNG: Đơn hàng giao trong ngày phải được đóng gói trước 16:00. " +
                 "\nSỨ MỆNH: Cùng nhau tạo nên trải nghiệm mua sắm tuyệt vời cho khách hàng! " +
                 "\n🚀 Chúc đội ngũ quản lý một ngày làm việc hiệu quả!  ";
        // Khoảng trắng cuối cùng giúp chữ không bị dính vào đầu khi lặp lại
        int index = 0;
        public frmTrangGioiThieu()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (index < fullText.Length)
            {
                lblRunText.Text += fullText[index].ToString();
                index++;
            }
            else
            {
                // Khi chạy hết chữ thì đợi 2 giây rồi chạy lại từ đầu (nếu muốn)
                index = 0;
                lblRunText.Text = "";
            }
        }
    }
    }

