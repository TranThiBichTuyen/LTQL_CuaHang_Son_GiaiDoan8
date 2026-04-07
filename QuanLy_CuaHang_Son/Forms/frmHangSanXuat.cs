using ClosedXML.Excel;
using QuanLy_CuaHang_Son.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLy_CuaHang_Son.Forms
{
    public partial class frmHangSanXuat : Form
    {

        //khai báo biến toàn cục
        QLBHDbContext context = new QLBHDbContext(); //Khởi tạo biến ngữ cảnh CSDL
        bool xulyThem = false;                  // kiểm tra có nhấn vào nút thêm hay không
        bool xulyTimKiem = false;               //kiểm tra có nhấn vào nút tìm kiếm hay không
        int id;                                 //lấy mã hãng sản xuất dùng cho sửa, xóa
        public frmHangSanXuat()
        {
            InitializeComponent();

        }
        //các sự kiện
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            txtTenHangSanXuat.Enabled = giaTri || xulyTimKiem;
            txtSĐTHangSanXuat.Enabled = giaTri;
            txtDiaChiHangSanXuat.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
        }

        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            xulyThem = false;
            xulyTimKiem = false;

            BatTatChucNang(false);
            //Load hang sản xuất
            List<HangSanXuat> hsx = new List<HangSanXuat>();
            hsx = context.HangSanXuat.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = hsx;

            txtTenHangSanXuat.DataBindings.Clear();
            txtTenHangSanXuat.DataBindings.Add("Text", bindingSource, "TenHangSanXuat", false, DataSourceUpdateMode.Never);

            txtSĐTHangSanXuat.DataBindings.Clear();
            txtSĐTHangSanXuat.DataBindings.Add("Text", bindingSource, "SoDienThoai", false, DataSourceUpdateMode.Never);

            txtDiaChiHangSanXuat.DataBindings.Clear();
            txtDiaChiHangSanXuat.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);


            dataGridView.DataSource = bindingSource;
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            xulyThem = true;
            xulyTimKiem = false;
            BatTatChucNang(true);
            txtTenHangSanXuat.Clear();
            txtTenHangSanXuat.Clear();
            txtSĐTHangSanXuat.Clear();
            txtDiaChiHangSanXuat.Clear();
            cboTinh.SelectedIndex = -1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xulyThem = false;
            xulyTimKiem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Xác nhận xoá hãng sản xuất?", "Xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                Data.HangSanXuat hsx = context.HangSanXuat.Find(id);
                if (hsx != null)
                {
                    context.HangSanXuat.Remove(hsx);
                }
                context.SaveChanges();

                frmHangSanXuat_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {

            frmHangSanXuat_Load(sender, e);

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void cboTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTinh.SelectedItem != null)
            {
                txtDiaChiHangSanXuat.Text = cboTinh.SelectedItem.ToString();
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
                                HangSanXuat hsx = new HangSanXuat();
                                hsx.TenHangSanXuat = r["TenHangSanXuat"].ToString();
                                hsx.DiaChi = r["DiaChi"].ToString();
                                hsx.SoDienThoai = r["SoDienThoai"].ToString();
                                context.HangSanXuat.Add(hsx);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmHangSanXuat_Load(sender, e);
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
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HangSanXuat_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[4]
                    {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenHangSanXuat", typeof(string)),
                        new DataColumn("DiaChi", typeof(string)),
                        new DataColumn("SoDienThoai", typeof(string))
                    });

                    var hangSanXuat = context.HangSanXuat.ToList();
                    if (hangSanXuat != null)
                    {
                        foreach (var p in hangSanXuat)
                            table.Rows.Add(p.ID, p.TenHangSanXuat, p.DiaChi, p.SoDienThoai);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HangSanXuat");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            xulyTimKiem = true;
            xulyThem = false;
            BatTatChucNang(true);
            txtTenHangSanXuat.Enabled = true;
            txtTenHangSanXuat.Focus();
        }

        private void txtTenHangSanXuat_TextChanged(object sender, EventArgs e)
        {
            if (xulyTimKiem)
            {
                string key = txtTenHangSanXuat.Text.Trim();

                if (string.IsNullOrEmpty(key))
                {
                    dataGridView.DataSource = context.HangSanXuat.ToList();
                }
                else
                {
                    dataGridView.DataSource = context.HangSanXuat
                        .Where(hsx => hsx.TenHangSanXuat.Contains(key))
                        .ToList();
                }
            }
        }

        
        private void btnLuu_Click(object sender, EventArgs e)
        {
           // 1. Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(txtTenHangSanXuat.Text) ||
                string.IsNullOrWhiteSpace(txtSĐTHangSanXuat.Text) ||
                cboTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và chọn tỉnh!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Giới hạn độ dài
            if (txtTenHangSanXuat.Text.Length > 100)
            {
                MessageBox.Show("Tên hãng quá dài, tối đa 100 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenHangSanXuat.Focus();
                return;
            }

            if (txtSĐTHangSanXuat.Text.Length != 10 || !txtSĐTHangSanXuat.Text.All(char.IsDigit))
            {
                MessageBox.Show("SĐT phải đúng 10 chữ số và chỉ chứa số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSĐTHangSanXuat.Focus();
                return;
            }

            // 3. Kiểm tra trùng SĐT và tên
            bool trungSDT = false;
            bool trungTen = false;

            if (xulyThem)
            {
                trungSDT = context.HangSanXuat.Any(hsx => hsx.SoDienThoai == txtSĐTHangSanXuat.Text);
                trungTen = context.HangSanXuat.Any(hsx => hsx.TenHangSanXuat == txtTenHangSanXuat.Text);
            }
            else
            {
                trungSDT = context.HangSanXuat.Any(hsx => hsx.SoDienThoai == txtSĐTHangSanXuat.Text && hsx.ID != id);
                trungTen = context.HangSanXuat.Any(hsx => hsx.TenHangSanXuat == txtTenHangSanXuat.Text && hsx.ID != id);
            }

            if (trungSDT)
            {
                MessageBox.Show("Số điện thoại đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (trungTen)
            {
                MessageBox.Show("Tên hãng đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Lưu
            if (xulyThem)
            {
                HangSanXuat hsx = new HangSanXuat
                {
                    TenHangSanXuat = txtTenHangSanXuat.Text,
                    SoDienThoai = txtSĐTHangSanXuat.Text,
                    DiaChi = txtDiaChiHangSanXuat.Text
                };
                context.HangSanXuat.Add(hsx);
            }
            else
            {
                HangSanXuat hsx = context.HangSanXuat.Find(id);
                if (hsx != null)
                {
                    hsx.TenHangSanXuat = txtTenHangSanXuat.Text;
                    hsx.SoDienThoai = txtSĐTHangSanXuat.Text;
                    hsx.DiaChi = txtDiaChiHangSanXuat.Text;
                }
                else
                {
                    MessageBox.Show("Dữ liệu đã bị xóa hoặc không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    frmHangSanXuat_Load(sender, e);
                    return;
                }
            }

            try
            {
                context.SaveChanges();
                MessageBox.Show("Lưu dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmHangSanXuat_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
