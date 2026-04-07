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
    public partial class frmThemKhachNhanh : Form
    {
        // Biến này để form chính (Form bán hàng) lấy được ID sau khi thêm thành công
        public string MaKhachHangMoi { get; set; }
        public frmThemKhachNhanh()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra tên không được để trống (xoá khoảng trắng 2 đầu bằng Trim)
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoVaTen.Focus(); // Trỏ con trỏ chuột lại ô tên
                return; // Dừng lại, không chạy code lưu bên dưới nữa
            }

            // 2. Lấy giá trị số điện thoại và loại bỏ khoảng trắng dư thừa
            string sdt = txtDienThoai.Text.Trim();

            // 3. KIỂM TRA SỐ ĐIỆN THOẠI (Yêu cầu: 10 ký tự VÀ tất cả đều là số)
            // sdt.Length != 10: Kiểm tra độ dài
            // !sdt.All(char.IsDigit): Kiểm tra xem có ký tự nào KHÔNG phải là số không
            if (sdt.Length != 10 || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!\nVui lòng nhập đúng 10 chữ số và không chứa ký tự khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus(); // Trỏ con trỏ chuột lại ô nhập SĐT
                return;
            }
            int insertedId = 0;
            try
            {
                this.MaKhachHangMoi = insertedId.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm khách hàng: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

