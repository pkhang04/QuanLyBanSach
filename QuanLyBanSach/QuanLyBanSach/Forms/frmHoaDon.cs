using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyBanSach.Data;
using QuanLyBanSach.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanSach.Forms
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
            string helpUrl = ConfigurationManager.AppSettings["HelpURL"]!.ToString();
            helpProvider1.HelpNamespace = helpUrl + "hoadonbanhang.html";
        }
        QLBHDbContext context = new QLBHDbContext();    // Khởi tạo biến ngữ cảnh CSDL 
        int id;
        public void BatTatChucNang()
        {
            // Nút In hóa đơn, Sửa và Xóa chỉ sáng khi có hóa đơn 
            btnInHoaDon.Enabled = dataGridView.Rows.Count > 0;
            btnSua.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (frmChiTietHoaDon chiTiet = new frmChiTietHoaDon())
            {
                chiTiet.ShowDialog();
            }

        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            try
            {
                var hd = context.HoaDon.Select(r => new
                {
                    r.ID,
                    r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoVaTen,
                    r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang.HoVaTen,
                    r.NgayLap,
                    TongTienHoaDon = r.ChiTietHoaDon.Sum(r => (r.SoLuongBan) * r.DonGiaBan),
                    XemChiTiet = "Xem chi tiết"
                }).ToList();
                dataGridView.DataSource = hd;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            BatTatChucNang();

        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow?.Cells[0].Value?.ToString());
                using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
                {
                    inHoaDon.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để in hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow?.Cells[0].Value?.ToString());
                using (frmChiTietHoaDon chiTiet = new frmChiTietHoaDon(id))
                {
                    chiTiet.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                if (MessageBox.Show("Xác nhận xóa hóa đơn đang chọn?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dataGridView.CurrentRow?.Cells[0].Value?.ToString());
                    HoaDon hd = context.HoaDon.Find(id)!;
                    if (hd != null)
                    {
                        // Xóa các chi tiết hóa đơn 
                        var ct = context.ChiTietHoaDon.Where(r => r.HoaDonID == id).ToList()!;
                        context.ChiTietHoaDon.RemoveRange(ct);

                        // Xóa hóa đơn 
                        context.HoaDon.Remove(hd);
                        context.SaveChanges();
                    }
                    frmHoaDon_Load(sender, e);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        // Xử lý sheet Hóa đơn (Sheet 1)
                        IXLWorksheet sheet1 = workbook.Worksheet(1);
                        bool firstRowHoaDon = true;
                        string readRangeHoaDon = "";
                        DataTable tableHoaDon = new DataTable();
                        // Đọc Sheet 1 và lưu dữ liệu vào một bảng tạm
                        foreach (IXLRow row in sheet1.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên)
                            if (firstRowHoaDon)
                            {
                                readRangeHoaDon = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRangeHoaDon))
                                    tableHoaDon.Columns.Add(cell.Value.ToString());
                                firstRowHoaDon = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
                            {
                                tableHoaDon.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRangeHoaDon))
                                {
                                    tableHoaDon.Rows[tableHoaDon.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        // Đọc dữ liệu từ bảng tạm và lưu vào CSDL
                        if (tableHoaDon.Rows.Count > 0)
                        {
                            using (var transaction = context.Database.BeginTransaction())
                            {
                                foreach (DataRow r in tableHoaDon.Rows)
                                {
                                    HoaDon hd = new HoaDon();
                                    hd.ID = Convert.ToInt32(r["ID"].ToString());
                                    hd.NhanVienID = Convert.ToInt32(r["NhanVienID"].ToString());
                                    hd.KhachHangID = Convert.ToInt32(r["KhachHangID"].ToString());
                                    hd.NgayLap = Convert.ToDateTime(r["NgayLap"].ToString());
                                    context.HoaDon.Add(hd);
                                }
                                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT HoaDon ON");
                                context.SaveChanges();
                                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT HoaDon OFF");
                                transaction.Commit();
                            }
                            // Xử lý sheet Chi tiết hóa đơn (Sheet 2)
                            IXLWorksheet sheet2 = workbook.Worksheet(2);
                            bool firstRowChiTietHoaDon = true;
                            string readRangeChiTietHoaDon = "";
                            DataTable tableChiTietHoaDon = new DataTable();
                            // Đọc Sheet 2 và lưu dữ liệu vào một bảng tạm
                            foreach (IXLRow row in sheet2.RowsUsed())
                            {
                                // Đọc dòng tiêu đề (dòng đầu tiên)
                                if (firstRowChiTietHoaDon)
                                {
                                    readRangeChiTietHoaDon = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                    foreach (IXLCell cell in row.Cells(readRangeChiTietHoaDon))
                                        tableChiTietHoaDon.Columns.Add(cell.Value.ToString());
                                    firstRowChiTietHoaDon = false;
                                }
                                else // Đọc các dòng nội dung (các dòng tiếp theo)
                                {
                                    tableChiTietHoaDon.Rows.Add();
                                    int cellIndex = 0;
                                    foreach (IXLCell cell in row.Cells(readRangeChiTietHoaDon))
                                    {
                                        tableChiTietHoaDon.Rows[tableChiTietHoaDon.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                        cellIndex++;
                                    }
                                }
                            }
                            // Đọc dữ liệu từ bảng tạm và lưu vào CSDL
                            if (tableChiTietHoaDon.Rows.Count > 0)
                            {
                                foreach (DataRow r in tableChiTietHoaDon.Rows)
                                {
                                    ChiTietHoaDon ct = new ChiTietHoaDon();
                                    ct.HoaDonID = Convert.ToInt32(r["HoaDonID"].ToString());
                                    ct.SachID = Convert.ToInt32(r["SachID"].ToString());
                                    ct.SoLuongBan = Convert.ToInt32(r["SoLuongBan"].ToString());
                                    ct.DonGiaBan = Convert.ToInt32(r["DonGiaBan"].ToString());
                                    context.ChiTietHoaDon.Add(ct);
                                }
                                context.SaveChanges();
                                MessageBox.Show("Đã nhập thành công " + tableHoaDon.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                frmHoaDon_Load(sender, e);
                            }
                        }
                        else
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
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Xuất dữ liệu Hóa đơn ra Sheet 1 (HoaDon)
                    DataTable tableHoaDon = new DataTable();
                    tableHoaDon.Columns.AddRange(new DataColumn[4] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("NhanVienID", typeof(int)),
                        new DataColumn("KhachHangID", typeof(int)),
                        new DataColumn("NgayLap", typeof(DateTime))
                    });
                    var hd = context.HoaDon.ToList();
                    if (hd != null)
                    {
                        foreach (var p in hd)
                            tableHoaDon.Rows.Add(p.ID, p.NhanVienID, p.KhachHangID, p.NgayLap);
                    }
                    // Xuất dữ liệu Hóa đơn chi tiết ra Sheet 2 (HoaDon_ChiTiet)
                    DataTable tableHoaDonChiTiet = new DataTable();
                    tableHoaDonChiTiet.Columns.AddRange(new DataColumn[5] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("HoaDonID", typeof(int)),
                        new DataColumn("SachID", typeof(int)),
                        new DataColumn("SoLuongBan", typeof(int)),
                        new DataColumn("DonGiaBan", typeof(int))
                    });
                    var ct = context.ChiTietHoaDon.ToList();
                    if (ct != null)
                    {
                        foreach (var p in ct)
                            tableHoaDonChiTiet.Rows.Add(p.ID, p.HoaDonID, p.SachID, p.SoLuongBan, p.DonGiaBan);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet1 = wb.Worksheets.Add(tableHoaDon, "HoaDon");
                        sheet1.Columns().AdjustToContents();
                        var sheet2 = wb.Worksheets.Add(tableHoaDonChiTiet, "ChiTietHoaDon");
                        sheet2.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            var lsp = context.HoaDon
               .Where(r => r.KhachHang.HoVaTen.Contains(txtTuKhoa.Text) || r.NhanVien.HoVaTen.Contains(txtTuKhoa.Text))
               .Select(r => new
               {
                   r.ID,
                   r.NhanVienID,
                   HoVaTenNhanVien = r.NhanVien.HoVaTen,
                   r.KhachHangID,
                   HoVaTenKhachHang = r.KhachHang.HoVaTen,
                   r.NgayLap,
                   TongTienHoaDon = r.ChiTietHoaDon.Sum(r => (r.SoLuongBan) * r.DonGiaBan),
                   XemChiTiet = "Xem chi tiết"
               })
               .ToList();
            dataGridView.DataSource = lsp;

        }

        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
            }

        }
    }
}

