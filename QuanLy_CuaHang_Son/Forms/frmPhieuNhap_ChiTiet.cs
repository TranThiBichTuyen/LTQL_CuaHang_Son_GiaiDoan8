using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using QuanLy_CuaHang_Son.Data;
using QuanLy_CuaHang_Son.Reports;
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
    public partial class frmPhieuNhap_ChiTiet : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int id;
        BindingList<DanhSachPhieuNhap_ChiTiet> phieuNhapChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>();
        public string tienich; //dùng để tim kiem hoặc tạo hoa đơn
        public frmPhieuNhap_ChiTiet(int maPhieuNhap = 0)
        {
            InitializeComponent();
            id = maPhieuNhap;
        }
        void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
        }

        void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        void LaySanPhamVaoComboBox()
        {
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0)
            {
                cboNhanVien.Text = "";
                cboHangSanXuat.Text = "";
                cboSanPham.Text = "";
                numDonGiaNhap.Value = 0;
                numSoLuongNhap.Value = 1;
            }
            btnLuuPhieuNhap.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;

        }

        private void frmPhieuNhap_ChiTiet_Load(object sender, EventArgs e)
        {
            LayNhanVienVaoComboBox();
            LayHangSanXuatVaoComboBox();
            LaySanPhamVaoComboBox();

            dataGridView.AutoGenerateColumns = false;
            if (id != 0) // Đã tồn tại chi tiết
            {
                var phieuNhap = context.PhieuNhap.Where(r => r.ID == id).SingleOrDefault();
                cboNhanVien.SelectedValue = phieuNhap.NhanVienID;
                cboHangSanXuat.SelectedValue = phieuNhap.HangSanXuatID;
                txtGhiChuPhieuNhap.Text = phieuNhap.GhiChuPhieuNhap;

                var ct = context.ChiTietPhieuNhap.Where(r => r.PhieuNhapID == id).Select(r => new DanhSachPhieuNhap_ChiTiet
                {
                    ID = r.ID,
                    PhieuNhapID = r.PhieuNhapID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham.TenSanPham,
                    SoLuongNhap = r.SoLuongNhap,
                    DonGiaNhap = r.DonGiaNhap,
                    ThanhTien = Convert.ToInt32(r.SoLuongNhap * r.DonGiaNhap)
                }).ToList();
                phieuNhapChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>(ct);
            }
            dataGridView.DataSource = phieuNhapChiTiet;
            BatTatChucNang();


            // Kiểm tra tiện ích để hiển thị nút chức năng phù hợp
            if (tienich == "LapHoaDon")
            {
                // 👉 Lập hóa đơn
                dtpNgayNhap.Visible = false;
                lblChonMa.Visible = false;
                btnXacNhanNhap.Enabled = true;
                btnXoa.Enabled = true;
            }
            else if (tienich == "TimKiem")
            {
                // 👉 Tìm kiếm
                dtpNgayNhap.Visible = true;
                lblChonMa.Visible = true;

                btnXacNhanNhap.Enabled = false;
                btnXoa.Enabled = false;
                cboNhanVien.Enabled = false;
                cboHangSanXuat.Enabled = false;
                cboSanPham.Enabled = false;
                txtGhiChuPhieuNhap.Enabled = false;
                btnInPhieuNhap.Enabled = false;
                btnLuuPhieuNhap.Enabled = false;
                numDonGiaNhap.Enabled = false;
                numSoLuongNhap.Enabled = false;



            }
        }

        private void btnXacNhanNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboSanPham.Text))
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuongNhap.Value <= 0)
                MessageBox.Show("Số lượng nhập phải lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGiaNhap.Value <= 0)
                MessageBox.Show("Đơn giá nhập sản phẩm phải lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue.ToString());
                var chiTiet = phieuNhapChiTiet.FirstOrDefault(r => r.SanPhamID == maSanPham);
                if (chiTiet != null)
                {
                    chiTiet.SoLuongNhap = Convert.ToInt32(numSoLuongNhap.Value);
                    chiTiet.DonGiaNhap = Convert.ToInt32(numDonGiaNhap.Value);
                    chiTiet.ThanhTien = Convert.ToInt32(numDonGiaNhap.Value * numSoLuongNhap.Value);
                    dataGridView.Refresh();
                }
                else // Nếu chưa có sản phẩm thì thêm vào
                {
                    // Nếu chưa có sản phẩm nào
                    DanhSachPhieuNhap_ChiTiet ct = new DanhSachPhieuNhap_ChiTiet
                    {
                        ID = 0,
                        PhieuNhapID = id,
                        SanPhamID = maSanPham,
                        TenSanPham = cboSanPham.Text,
                        SoLuongNhap = Convert.ToInt32(numSoLuongNhap.Value),
                        DonGiaNhap = Convert.ToInt32(numDonGiaNhap.Value),
                        ThanhTien = Convert.ToInt32(numSoLuongNhap.Value * numDonGiaNhap.Value)

                    };
                    phieuNhapChiTiet.Add(ct);

                }
                BatTatChucNang();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult trloi = MessageBox.Show("Xác nhận xoá chi tiết phiếu nhập " + cboSanPham.Text + " của " + cboHangSanXuat.Text + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (trloi == DialogResult.Yes)
            {
                int maSanPham = Convert.ToInt32(dataGridView.CurrentRow.Cells["SanPhamID"].Value.ToString());
                var chiTiet = phieuNhapChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);
                if (chiTiet != null)
                {
                    phieuNhapChiTiet.Remove(chiTiet);
                }
                BatTatChucNang();
            }

        }

        private void btnLuuPhieuNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboNhanVien.Text))
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {

                if (id != 0)// Đã tồn tại chi tiết thì chỉ cập nhật
                {
                    PhieuNhap pn = context.PhieuNhap.Find(id);
                    if (pn != null)
                    {
                        pn.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue.ToString());
                        pn.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue.ToString());
                        pn.GhiChuPhieuNhap = txtGhiChuPhieuNhap.Text;
                        context.PhieuNhap.Update(pn);
                        // Xoá chi tiết cũ
                        var old = context.ChiTietPhieuNhap.Where(r => r.PhieuNhapID == id).ToList();
                        context.ChiTietPhieuNhap.RemoveRange(old);

                        // Thêm lại chi tiết mới
                        foreach (var item in phieuNhapChiTiet.ToList())
                        {
                            PhieuNhap_ChiTiet ct = new PhieuNhap_ChiTiet();
                            ct.PhieuNhapID = id;
                            ct.SanPhamID = item.SanPhamID;
                            ct.SoLuongNhap = item.SoLuongNhap;
                            ct.DonGiaNhap = item.DonGiaNhap;
                            context.ChiTietPhieuNhap.Add(ct);
                        }
                        context.SaveChanges();
                    }

                }
                else // Thêm mới
                {
                    PhieuNhap pn = new PhieuNhap();
                    pn.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue.ToString());
                    pn.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue.ToString());
                    pn.NgayLap = DateTime.Now;
                    pn.GhiChuPhieuNhap = txtGhiChuPhieuNhap.Text;
                    context.PhieuNhap.Add(pn);
                    context.SaveChanges();

                    foreach (var item in phieuNhapChiTiet.ToList())
                    {
                        PhieuNhap_ChiTiet ct = new PhieuNhap_ChiTiet();
                        ct.PhieuNhapID = pn.ID;
                        ct.SanPhamID = item.SanPhamID;
                        ct.SoLuongNhap = item.SoLuongNhap;
                        ct.DonGiaNhap = item.DonGiaNhap;
                        context.ChiTietPhieuNhap.Add(ct);
                    }
                    context.SaveChanges();

                }
                MessageBox.Show("Đã lưu thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue.ToString());
            var sanPham = context.SanPham.Find(maSanPham);

            if (sanPham != null) // kiểm tra tránh lỗi null
                numDonGiaNhap.Value = sanPham.DonGia;
            else
                numDonGiaNhap.Value = 0; // nếu sản phẩm không tồn tại, gán 0
        }
        void LoadPhieuNhapTheoNgay(DateTime ngay)
        {
            var ct = context.ChiTietPhieuNhap
    .Where(r => r.PhieuNhap.NgayLap.Date == ngay)
    .Select(r => new DanhSachPhieuNhap_ChiTiet
    {
        ID = r.ID,
        PhieuNhapID = r.PhieuNhapID,
        SanPhamID = r.SanPhamID,
        TenSanPham = r.SanPham.TenSanPham,
        SoLuongNhap = r.SoLuongNhap,
        DonGiaNhap = r.DonGiaNhap,
        ThanhTien = r.SoLuongNhap * r.DonGiaNhap
    }).ToList();
            phieuNhapChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>(ct);
            dataGridView.DataSource = phieuNhapChiTiet;
        }
        private void dtpNgayLap_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngay = dtpNgayNhap.Value.Date;
            LoadPhieuNhapTheoNgay(ngay);

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnInPhieuNhap_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem DataGridView có dòng nào được chọn không
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu có dòng được chọn, lấy ID và in
            int maPN = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            frmInPhieuNhap fIn = new frmInPhieuNhap(maPN);
            fIn.ShowDialog();
        }

        private void frmPhieuNhap_ChiTiet_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}