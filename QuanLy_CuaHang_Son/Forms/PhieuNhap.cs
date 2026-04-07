using ClosedXML.Excel;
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
    public partial class frmPhieuNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id; // Lấy mã phiếu nhập (dùng cho Sửa và Xóa)
        bool xulyTimKiem = false;
        public frmPhieuNhap(int maPhieuNhap = 0)
        {
            InitializeComponent();
            id = maPhieuNhap;
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachPhieuNhap> pn = new List<DanhSachPhieuNhap>();
            pn = context.PhieuNhap.Select(r => new DanhSachPhieuNhap
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                NgayLap = r.NgayLap,
                GhiChuPhieuNhap = r.GhiChuPhieuNhap,
                TongTienPhieuNhap = r.PhieuNhap_ChiTiet.Sum(r => r.SoLuongNhap * r.DonGiaNhap),
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = pn;

        }

        private void btnLapPhieuNhap_Click(object sender, EventArgs e)
        {
            using (frmPhieuNhap_ChiTiet chiTiet = new frmPhieuNhap_ChiTiet())
            {
                chiTiet.tienich = "LapPhieuNhap";
                chiTiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmPhieuNhap_ChiTiet chiTiet = new frmPhieuNhap_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int phieuNhapID = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

            DialogResult dr = MessageBox.Show(
                "Xóa phiếu nhập sẽ xóa toàn bộ chi tiết phiếu nhập.\nBạn có chắc không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (dr != DialogResult.Yes) return;

            try
            {
                // 🔹 1. Xóa chi tiết phiếu nhập
                var chiTietList = context.ChiTietPhieuNhap
                    .Where(x => x.PhieuNhapID == phieuNhapID)
                    .ToList();

                context.ChiTietPhieuNhap.RemoveRange(chiTietList);

                // 🔹 2. Xóa phiếu nhập
                var phieuNhap = context.PhieuNhap.Find(phieuNhapID);
                if (phieuNhap != null)
                {
                    context.PhieuNhap.Remove(phieuNhap);
                }

                // 🔹 3. Lưu
                context.SaveChanges();

                MessageBox.Show("Xóa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🔹 4. Reload lại DataGridView
                frmPhieuNhap_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            if (dataGridView.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                int maPhieuNhap = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);

                frmPhieuNhap_ChiTiet frm = new frmPhieuNhap_ChiTiet(maPhieuNhap);
                frm.ShowDialog();
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "PhieuNhap_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[5]
                     {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("NhanVien", typeof(string)),
                        new DataColumn("HangSanXuat", typeof(string)),
                        new DataColumn("NgayLap", typeof(DateTime)),
                        new DataColumn("TongTien", typeof(decimal))
                     });


                    var phieunhap = context.PhieuNhap.ToList();

                    if (phieunhap != null)
                    {
                        foreach (var p in phieunhap)
                        {
                            table.Rows.Add(
                                p.ID,
                                p.NhanVien.HoVaTen,
                                p.HangSanXuat.TenHangSanXuat,
                                p.NgayLap,
                                p.PhieuNhap_ChiTiet.Sum(x => x.SoLuongNhap * x.DonGiaNhap)
                            );
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "PhieuNhap");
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
            using (frmPhieuNhap_ChiTiet chiTiet = new frmPhieuNhap_ChiTiet())
            {
                chiTiet.tienich = "TimKiem";
                chiTiet.ShowDialog();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnLocPhieuNhap_Click(object sender, EventArgs e)
        {
            DateTime ngayChon = dtpNgayNhap.Value.Date;

            List<DanhSachPhieuNhap> pn = context.PhieuNhap
                .Where(r => r.NgayLap >= ngayChon && r.NgayLap < ngayChon.AddDays(1))
                .Select(r => new DanhSachPhieuNhap
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoVaTen,
                    HangSanXuatID = r.HangSanXuatID,
                    TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                    NgayLap = r.NgayLap,
                    GhiChuPhieuNhap = r.GhiChuPhieuNhap,
                    TongTienPhieuNhap = r.PhieuNhap_ChiTiet.Sum(ct => ct.SoLuongNhap * ct.DonGiaNhap),
                    XemChiTiet = "Xem chi tiết"
                })
                .ToList();

            dataGridView.DataSource = pn;
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhieuNhap_Load(sender, e);
        }

        private void frmPhieuNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                btnHuyBo.PerformClick();
            }

        }
    }
}

