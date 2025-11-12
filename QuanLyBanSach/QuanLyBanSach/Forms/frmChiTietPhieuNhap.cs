using DocumentFormat.OpenXml.Office2010.Excel;
using QuanLyBanSach.Data;
using QuanLyBanSach.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanSach.Forms
{
    public partial class frmChiTietPhieuNhap : Form
    {
        public frmChiTietPhieuNhap(int maPhieuNhap = 0)
        {
            InitializeComponent();
            id = maPhieuNhap;
        }
        QLBHDbContext context = new QLBHDbContext();
        int id;
        BindingList<DanhSachPhieuNhap_ChiTiet> phieuNhap_ChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>();
        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
        }

        public void LaySachVaoComboBox()
        {
            cboSach.DataSource = context.Sach.ToList();
            cboSach.ValueMember = "ID";
            cboSach.DisplayMember = "TenSach";
        }
        public void BatTatChucNang()
        {
            // Bật tắt chức năng khi Thêm hóa đơn 
            if (id == 0 && dataGridView.Rows.Count == 0)
            {
                // Xóa trắng các trường 

                cboNhanVien.Text = "";
                cboSach.Text = "";
                numSoLuongNhap.Value = 1;
                numDonGiaNhap.Value = 0;
            }

            // Nút lưu và xóa chỉ sáng khi có sản phẩm 
            btnLuuPhieuNhap.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }
        private void frmChiTietPhieuNhap_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;

            LayNhanVienVaoComboBox();
            LaySachVaoComboBox();

            if (id != 0) // Đã tồn tại chi tiết 
            {
                var pn = context.PhieuNhap.Find(id)!;
                cboNhanVien.SelectedValue = pn.NhanVienID;

                var ct = context.ChiTietPhieuNhap.Where(r => r.PhieuNhapID == id).Select(r => new DanhSachPhieuNhap_ChiTiet
                {
                    ID = r.ID,
                    PhieuNhapID = r.PhieuNhapID,
                    SachID = r.SachID,
                    TenSach = r.Sach.TenSach,
                    SoLuongNhap = r.SoLuongNhap,
                    DonGiaNhap = r.DonGiaNhap,
                    ThanhTien = r.SoLuongNhap * r.DonGiaNhap
                }).ToList();

                phieuNhap_ChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>(ct);
            }
            dataGridView.DataSource = phieuNhap_ChiTiet;
            BatTatChucNang();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboSach.Text))
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuongNhap.Value <= 0)
                MessageBox.Show("Số lượng nhập phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGiaNhap.Value <= 0)
                MessageBox.Show("Đơn giá nhập sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                int maSach = Convert.ToInt32(cboSach.SelectedValue.ToString());
                var chiTiet = phieuNhap_ChiTiet.FirstOrDefault(x => x.SachID == maSach);

                // Nếu đã tồn tại sản phẩm thì cập nhật thông tin  
                if (chiTiet != null)
                {
                    chiTiet.SoLuongNhap = Convert.ToInt16(numSoLuongNhap.Value);
                    chiTiet.DonGiaNhap = Convert.ToInt32(numDonGiaNhap.Value);
                    chiTiet.ThanhTien = Convert.ToInt32(numSoLuongNhap.Value * numDonGiaNhap.Value);
                    dataGridView.Refresh();
                }
                else // Nếu chưa có sản phẩm thì thêm vào 
                {
                    // Nếu chưa có sản phẩm nào 
                    DanhSachPhieuNhap_ChiTiet ct = new DanhSachPhieuNhap_ChiTiet
                    {
                        ID = 0,
                        PhieuNhapID = id,
                        SachID = maSach,
                        TenSach = cboSach.Text,
                        SoLuongNhap = Convert.ToInt16(numSoLuongNhap.Value),
                        DonGiaNhap = Convert.ToInt32(numDonGiaNhap.Value),
                        ThanhTien = Convert.ToInt32(numSoLuongNhap.Value * numDonGiaNhap.Value)
                    };
                    phieuNhap_ChiTiet.Add(ct);
                }
                BatTatChucNang();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int maSach = Convert.ToInt32(dataGridView.CurrentRow.Cells["SachID"].Value.ToString());
                var chiTiet = phieuNhap_ChiTiet.FirstOrDefault(x => x.SachID == maSach)!;
                if (chiTiet != null)
                {
                    phieuNhap_ChiTiet.Remove(chiTiet);
                }
                BatTatChucNang();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuuPhieuNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboNhanVien.Text))
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu nhập sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (id != 0) // Đã tồn tại chi tiết thì chỉ cập nhật 
                {
                    PhieuNhap pn = context.PhieuNhap.Find(id)!;
                    if (pn != null)
                    {
                        // Cập nhật lại hóa đơn 
                        pn.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue?.ToString());
                        context.PhieuNhap.Update(pn);

                        // Xóa chi tiết cũ 
                        var old = context.ChiTietPhieuNhap.Where(r => r.PhieuNhapID == id).ToList();
                        context.ChiTietPhieuNhap.RemoveRange(old);

                        // Thêm lại chi tiết mới 
                        foreach (var item in phieuNhap_ChiTiet.ToList())
                        {
                            ChiTietPhieuNhap ct = new ChiTietPhieuNhap();
                            ct.PhieuNhapID = id;
                            ct.SachID = item.SachID;
                            ct.SoLuongNhap = item.SoLuongNhap;
                            ct.DonGiaNhap = item.DonGiaNhap;
                            context.ChiTietPhieuNhap.Add(ct);
                        }

                        context.SaveChanges();
                    }
                }
                else // Thêm mới 
                {
                    // Thêm hóa đơn 
                    PhieuNhap pn = new PhieuNhap();
                    pn.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue?.ToString());
                    pn.NgayNhap = DateTime.Now;

                    context.PhieuNhap.Add(pn);
                    context.SaveChanges();

                    // Thêm chi tiết 
                    foreach (var item in phieuNhap_ChiTiet.ToList())
                    {
                        ChiTietPhieuNhap ct = new ChiTietPhieuNhap();
                        ct.PhieuNhapID = pn.ID;
                        ct.SachID = item.SachID;
                        ct.SoLuongNhap = item.SoLuongNhap;
                        ct.DonGiaNhap = item.DonGiaNhap;
                        context.ChiTietPhieuNhap.Add(ct);
                    }
                    context.SaveChanges();
                }
                MessageBox.Show("Đã lưu thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnInPhieuNhap_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow?.Cells[0].Value?.ToString());
                using (frmInPhieuNhap inPhieuNhap = new frmInPhieuNhap(id))
                {
                    inPhieuNhap.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để in hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboSach_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSach.SelectedValue != null)
            {
                int maSach = Convert.ToInt32(cboSach.SelectedValue?.ToString());
                var sach = context.Sach.Find(maSach)!;
                numDonGiaNhap.Value = sach.DonGia;
            }
        }
    }
}
