using ClosedXML.Excel;
using OfficeOpenXml;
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

namespace QuanLy_CuaHang_Son.Forms
{
    public partial class frmNhanVien : Form
    {

        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL 
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không? 
        bool xuLyTimKiem = false;
        int id; // Lấy mã nhân viên (dùng cho Sửa và Xóa)
        public frmNhanVien()
        {
            InitializeComponent();

        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri || xuLyTimKiem;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;
            dtpNgaySinh.Enabled = giaTri;
            cboHinhThucLamViec.Enabled = giaTri;
            cboGioiTinh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            dataGridView.AutoGenerateColumns = false;

            List<NhanVien> nv = new List<NhanVien>();
            nv = context.NhanVien.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = nv;

            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", false, DataSourceUpdateMode.Never);

            txtMatKhau.DataBindings.Clear();
            txtMatKhau.DataBindings.Add("Text", bindingSource, "MatKhau", false, DataSourceUpdateMode.Never);

            cboQuyenHan.DataBindings.Clear();
            cboQuyenHan.DataBindings.Add("SelectedIndex", bindingSource, "QuyenHan", false, DataSourceUpdateMode.Never);

            dtpNgaySinh.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Add("Value", bindingSource, "NgaySinh", false, DataSourceUpdateMode.Never);

            cboHinhThucLamViec.DataBindings.Clear();
            cboHinhThucLamViec.DataBindings.Add("Text", bindingSource, "HinhThucLamViec", false, DataSourceUpdateMode.Never);

            cboGioiTinh.DataBindings.Clear();
            cboGioiTinh.DataBindings.Add("Text", bindingSource, "GioiTinh", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            xuLyTimKiem = false;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            cboHinhThucLamViec.Text = "";
            cboGioiTinh.Text = "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            xuLyTimKiem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
             bool trungSDT = false;
              string sdt = txtDienThoai.Text.Trim();
              //kiểm tra nhập dữ liệu bị thiếu
              if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                  MessageBox.Show("Vui lòng nhập họ và tên nhân viên?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
              else if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                  MessageBox.Show("Vui lòng nhập tên đăng nhập?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
              else if (string.IsNullOrWhiteSpace(cboQuyenHan.Text))
                  MessageBox.Show("Vui lòng chọn quyền hạn cho nhân viên?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
              else if (string.IsNullOrWhiteSpace(dtpNgaySinh.Text))
                  MessageBox.Show("Vui lòng chọn ngày sinh cho nhân viên?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

              // sđt có ký tự chữ
              else if (string.IsNullOrEmpty(sdt))
              {
                  MessageBox.Show("Vui lòng nhập số điện thoại!", "Lỗi");
                  txtDienThoai.Focus();

              }

              // sđt không đủ hoặc hơn 10 số
              else if (txtDienThoai.Text.Length != 10)
              {
                  MessageBox.Show("Số điện thoại phải đúng 10 chữ số!", "Lỗi");
                  txtDienThoai.Focus();
              }
              else
              {
                  // Kiểm tra trùng SĐT
                  if (xuLyThem)
                  {
                      trungSDT = context.NhanVien.Any(nv => nv.DienThoai == txtDienThoai.Text);
                  }
                  else
                  {
                      trungSDT = context.NhanVien.Any(nv => nv.DienThoai == txtDienThoai.Text && nv.ID != id);
                  }

                  if (trungSDT)
                  {
                      MessageBox.Show("Số điện thoại đã tồn tại!", "Lỗi");
                  }
                  else
                  {
                      // Lưu dữ liệu
                      if (xuLyThem)
                      {
                          if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                          {
                              MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi");
                          }
                          else
                          {
                              NhanVien nv = new NhanVien();
                              nv.HoVaTen = txtHoVaTen.Text;
                              nv.DienThoai = txtDienThoai.Text;
                              nv.DiaChi = txtDiaChi.Text;
                              nv.TenDangNhap = txtTenDangNhap.Text;
                              nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);
                             // nv.QuyenHan = cboQuyenHan.SelectedIndex == 0;
                              nv.NgaySinh = dtpNgaySinh.Value;
                              nv.HinhThucLamViec = cboHinhThucLamViec.Text;
                              nv.GioiTinh = cboGioiTinh.Text;
                               nv.VaiTroID = cboQuyenHan.SelectedIndex == 0 ? 1 : 2; // Giả sử VaiTroID 1 là Admin, 2 là User
                            context.NhanVien.Add(nv);
                              context.SaveChanges();
                          }
                      }
                      else
                      {
                          NhanVien nv = context.NhanVien.Find(id);
                          if (nv != null)
                          {
                              nv.HoVaTen = txtHoVaTen.Text;
                              nv.DienThoai = txtDienThoai.Text;
                              nv.DiaChi = txtDiaChi.Text;
                              nv.TenDangNhap = txtTenDangNhap.Text;
                             nv.NgaySinh = dtpNgaySinh.Value;
                              nv.HinhThucLamViec = cboHinhThucLamViec.Text;
                              nv.GioiTinh = cboGioiTinh.Text;
                                nv.VaiTroID = cboQuyenHan.SelectedIndex == 0 ? 1 : 2; // Giả sử VaiTroID 1 là Admin, 2 là User

                            if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                                  nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);

                              context.SaveChanges();
                          }
                      }

                      frmNhanVien_Load(sender, e);
                  }
              }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa nhân viên " + txtHoVaTen.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                }
                context.SaveChanges();

                frmNhanVien_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            xuLyTimKiem = true;
            xuLyThem = false;
            BatTatChucNang(false);
            txtHoVaTen.Enabled = true;
            txtHoVaTen.Focus();
        }

        private void txtHoVaTen_TextChanged(object sender, EventArgs e)
        {
            if (xuLyTimKiem)
            {
                string key = txtHoVaTen.Text.Trim();

                if (string.IsNullOrEmpty(key))
                {
                    dataGridView.DataSource = context.NhanVien.ToList();
                }
                else
                {
                    dataGridView.DataSource = context.NhanVien
                        .Where(nv => nv.HoVaTen.Contains(key))
                        .ToList();
                }
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên) 
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo) 
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                NhanVien nv = new NhanVien();

                                nv.HoVaTen = r["HoVaTen"].ToString();
                                nv.DienThoai = r["DienThoai"].ToString();
                                nv.DiaChi = r["DiaChi"].ToString();
                                nv.TenDangNhap = r["TenDangNhap"].ToString();
                                nv.MatKhau = r["MatKhau"].ToString();
                                nv.NgaySinh = Convert.ToDateTime(r["NgaySinh"]);
                                nv.HinhThucLamViec = r["HinhThucLamViec"].ToString();
                                nv.GioiTinh = r["GioiTinh"].ToString();
                                nv.VaiTroID = Convert.ToInt32(r["VaiTroID"]);
                                context.NhanVien.Add(nv);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmNhanVien_Load(sender, e);
                        }
                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
        private void btnXuat_Click(object sender, EventArgs e)
        {
             SaveFileDialog saveFileDialog = new SaveFileDialog();
             saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
             saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
             saveFileDialog.FileName = "NhanVien.xlsx";

             if (saveFileDialog.ShowDialog() == DialogResult.OK)
             {
                 try
                 {
                     DataTable table = new DataTable();
                     // có thể để cột "HoVaTen" thành "Họ và tên"
                     table.Columns.AddRange(new DataColumn[9] {
                     new DataColumn("HoVaTen", typeof(string)),
                     new DataColumn("DienThoai", typeof(string)),
                     new DataColumn("DiaChi", typeof(string)),
                     new DataColumn("TenDangNhap", typeof(string)),
                     new DataColumn("MatKhau", typeof(string)),
                     new DataColumn("QuyenHan", typeof(bool)),
                     new DataColumn("NgaySinh", typeof(DateTime)),
                     new DataColumn("HinhThucLamViec", typeof(string)),
                     new DataColumn("GioiTinh", typeof(string))

                     });

                     var nhanVien = context.NhanVien.ToList();

                     foreach (var p in nhanVien)
                     {
                         table.Rows.Add(
                             p.HoVaTen,
                             p.DienThoai,
                             p.DiaChi,
                             p.TenDangNhap,
                             p.MatKhau,
                             p.NgaySinh,
                             p.HinhThucLamViec,
                             p.GioiTinh,
                             p.VaiTroID
                         );
                     }

                     using (XLWorkbook wb = new XLWorkbook())
                     {
                         var sheet = wb.Worksheets.Add(table, "nhanVien");
                         sheet.Columns().AdjustToContents();
                         wb.SaveAs(saveFileDialog.FileName);
                     }

                     MessageBox.Show("Xuất Excel thành công!");
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show(ex.Message);
                 }
             }
         }
     }
        }
  