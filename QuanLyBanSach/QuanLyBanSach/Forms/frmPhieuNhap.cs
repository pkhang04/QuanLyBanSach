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
    public partial class frmPhieuNhap : Form
    {
        public frmPhieuNhap()
        {
            InitializeComponent();
            string helpUrl = ConfigurationManager.AppSettings["HelpURL"]!.ToString();
            helpProvider1.HelpNamespace = helpUrl + "phieunhaphang.html";
        }
        QLBHDbContext context = new QLBHDbContext();
        int id;
        public void BatTatChucNang()
        {

            btnInPhieuNhap.Enabled = dataGridView.Rows.Count > 0;
            btnSua.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            try
            {
                var hd = context.PhieuNhap.Select(r => new
                {
                    r.ID,
                    r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoVaTen,
                    r.NgayNhap,
                    TongTienPhieuNhap = r.ChiTietPhieuNhap.Sum(r => (r.SoLuongNhap) * r.DonGiaNhap),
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (frmChiTietPhieuNhap chiTiet = new frmChiTietPhieuNhap())
            {
                chiTiet.ShowDialog();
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

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow?.Cells[0].Value?.ToString());
                using (frmChiTietPhieuNhap chiTiet = new frmChiTietPhieuNhap(id))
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
                    PhieuNhap pn = context.PhieuNhap.Find(id)!;
                    if (pn != null)
                    {
                        var ct = context.ChiTietPhieuNhap.Where(r => r.PhieuNhapID == id).ToList()!;
                        context.ChiTietPhieuNhap.RemoveRange(ct);

                        context.PhieuNhap.Remove(pn);
                        context.SaveChanges();
                    }
                    frmPhieuNhap_Load(sender, e);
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
                        bool firstRowPhieuNhap = true;
                        string readRangePhieuNhap = "";
                        DataTable tablePhieuNhap = new DataTable();
                        // Đọc Sheet 1 và lưu dữ liệu vào một bảng tạm
                        foreach (IXLRow row in sheet1.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên)
                            if (firstRowPhieuNhap)
                            {
                                readRangePhieuNhap = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRangePhieuNhap))
                                    tablePhieuNhap.Columns.Add(cell.Value.ToString());
                                firstRowPhieuNhap = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
                            {
                                tablePhieuNhap.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRangePhieuNhap))
                                {
                                    tablePhieuNhap.Rows[tablePhieuNhap.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        // Đọc dữ liệu từ bảng tạm và lưu vào CSDL
                        if (tablePhieuNhap.Rows.Count > 0)
                        {
                            using (var transaction = context.Database.BeginTransaction())
                            {
                                foreach (DataRow r in tablePhieuNhap.Rows)
                                {
                                    PhieuNhap pn = new PhieuNhap();
                                    pn.ID = Convert.ToInt32(r["ID"].ToString());
                                    pn.NhanVienID = Convert.ToInt32(r["NhanVienID"].ToString());
                                    pn.NgayNhap = Convert.ToDateTime(r["NgayNhap"].ToString());
                                    context.PhieuNhap.Add(pn);
                                }
                                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT PhieuNhap ON");
                                context.SaveChanges();
                                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT PhieuNhap OFF");
                                transaction.Commit();
                            }
                            // Xử lý sheet Chi tiết hóa đơn (Sheet 2)
                            IXLWorksheet sheet2 = workbook.Worksheet(2);
                            bool firstRowChiTietPhieuNhap = true;
                            string readRangeChiTietPhieuNhap = "";
                            DataTable tableChiTietPhieuNhap = new DataTable();
                            // Đọc Sheet 2 và lưu dữ liệu vào một bảng tạm
                            foreach (IXLRow row in sheet2.RowsUsed())
                            {
                                // Đọc dòng tiêu đề (dòng đầu tiên)
                                if (firstRowChiTietPhieuNhap)
                                {
                                    readRangeChiTietPhieuNhap = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                    foreach (IXLCell cell in row.Cells(readRangeChiTietPhieuNhap))
                                        tableChiTietPhieuNhap.Columns.Add(cell.Value.ToString());
                                    firstRowChiTietPhieuNhap = false;
                                }
                                else // Đọc các dòng nội dung (các dòng tiếp theo)
                                {
                                    tableChiTietPhieuNhap.Rows.Add();
                                    int cellIndex = 0;
                                    foreach (IXLCell cell in row.Cells(readRangeChiTietPhieuNhap))
                                    {
                                        tableChiTietPhieuNhap.Rows[tableChiTietPhieuNhap.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                        cellIndex++;
                                    }
                                }
                            }
                            // Đọc dữ liệu từ bảng tạm và lưu vào CSDL
                            if (tableChiTietPhieuNhap.Rows.Count > 0)
                            {
                                foreach (DataRow r in tableChiTietPhieuNhap.Rows)
                                {
                                    ChiTietPhieuNhap ct = new ChiTietPhieuNhap();
                                    ct.PhieuNhapID = Convert.ToInt32(r["PhieuNhapID"].ToString());
                                    ct.SachID = Convert.ToInt32(r["SachID"].ToString());
                                    ct.SoLuongNhap = Convert.ToInt32(r["SoLuongNhap"].ToString());
                                    ct.DonGiaNhap = Convert.ToInt32(r["DonGiaNhap"].ToString());
                                    context.ChiTietPhieuNhap.Add(ct);
                                }
                                context.SaveChanges();
                                MessageBox.Show("Đã nhập thành công " + tablePhieuNhap.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                frmPhieuNhap_Load(sender, e);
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
            saveFileDialog.FileName = "PhieuNhap_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Xuất dữ liệu Hóa đơn ra Sheet 1 (HoaDon)
                    DataTable tablePhieuNhap = new DataTable();
                    tablePhieuNhap.Columns.AddRange(new DataColumn[3] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("NhanVienID", typeof(int)),
                        new DataColumn("NgayNhap", typeof(DateTime))
                    });
                    var pn = context.PhieuNhap.ToList();
                    if (pn != null)
                    {
                        foreach (var p in pn)
                            tablePhieuNhap.Rows.Add(p.ID, p.NhanVienID, p.NgayNhap);
                    }
                    // Xuất dữ liệu Hóa đơn chi tiết ra Sheet 2 (HoaDon_ChiTiet)
                    DataTable tableChiTietPhieuNhap = new DataTable();
                    tableChiTietPhieuNhap.Columns.AddRange(new DataColumn[5] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("PhieuNhapID", typeof(int)),
                        new DataColumn("SachID", typeof(int)),
                        new DataColumn("SoLuongNhap", typeof(int)),
                        new DataColumn("DonGiaNhap", typeof(int))
                    });
                    var ct = context.ChiTietPhieuNhap.ToList();
                    if (ct != null)
                    {
                        foreach (var p in ct)
                            tableChiTietPhieuNhap.Rows.Add(p.ID, p.PhieuNhapID, p.SachID, p.SoLuongNhap, p.DonGiaNhap);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet1 = wb.Worksheets.Add(tablePhieuNhap, "PhieuNhap");
                        sheet1.Columns().AdjustToContents();
                        var sheet2 = wb.Worksheets.Add(tableChiTietPhieuNhap, "ChiTietPhieuNhap");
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
            var lsp = context.PhieuNhap
               .Where(r => r.NhanVien.HoVaTen.Contains(txtTuKhoa.Text))
               .Select(r => new
               {
                   r.ID,
                   r.NhanVienID,
                   HoVaTenNhanVien = r.NhanVien.HoVaTen,
                   r.NgayNhap,
                   TongTienHoaDon = r.ChiTietPhieuNhap.Sum(r => (r.SoLuongNhap) * r.DonGiaNhap),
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
