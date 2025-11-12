using Microsoft.Reporting.WinForms;
using QuanLyBanSach.Data;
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

namespace QuanLyBanSach.Reports
{
    public partial class frmThongKeSach : Form
    {
        public frmThongKeSach()
        {
            InitializeComponent();
            string helpUrl = ConfigurationManager.AppSettings["HelpURL"]!.ToString();
            helpProvider1.HelpNamespace = helpUrl + "thongkesanpham.html";
        }
        QLBHDbContext context = new QLBHDbContext();
        QLBSDataSet.DanhMucSachDataTable ds = new QLBSDataSet.DanhMucSachDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");
        public void LayTheLoaiVaoComboBox()
        {
            cboTheLoai.DataSource = context.TheLoai.ToList();
            cboTheLoai.ValueMember = "ID";
            cboTheLoai.DisplayMember = "TenTheLoai";
        }

        public void LayNhaXuatBanVaoComboBox()
        {
            cboNhaXuatBan.DataSource = context.NhaXuatBan.ToList();
            cboNhaXuatBan.ValueMember = "ID";
            cboNhaXuatBan.DisplayMember = "TenNhaXuatBan";
        }
        public void LayTacGiaVaoComboBox()
        {
            cboTacGia.DataSource = context.TacGia.ToList();
            cboTacGia.ValueMember = "ID";
            cboTacGia.DisplayMember = "TenTacGia";
        }
        private void frmThongKeSach_Load(object sender, EventArgs e)
        {
            LayTheLoaiVaoComboBox();
            LayNhaXuatBanVaoComboBox();
            LayTacGiaVaoComboBox();
            var danhSachSanPham = context.Sach.Select(r => new
            {
                r.ID,
                r.NhaXuatBanID,
                r.NhaXuatBan.TenNhaXuatBan,
                r.TacGiaID,
                r.TacGia.TenTacGia,
                r.TheLoaiID,
                r.TheLoai.TenTheLoai,
                r.TenSach,
                r.DonGia,
                r.SoLuong,
                r.HinhAnh
            }).ToList();

            ds.Clear();
            foreach (var row in danhSachSanPham)
            {
                ds.AddDanhMucSachRow(row.ID,
                    row.NhaXuatBanID,
                    row.TenNhaXuatBan,
                    row.TacGiaID,
                    row.TenTacGia,
                    row.TheLoaiID,
                    row.TenTheLoai,
                    row.TenSach,
                    row.DonGia,
                    row.SoLuong,
                    row.HinhAnh);
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "dsSach";
            reportDataSource.Value = ds;

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSach.rdlc");

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả sản phẩm)");
            reportViewer1.LocalReport.SetParameters(reportParameter);

            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;

            reportViewer1.RefreshReport();
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            if (cboNhaXuatBan.Text == "" && cboTacGia.Text == "" && cboTheLoai.Text == "")
            {
                // Nếu cả 3 ComboBox đều bỏ trống thì hiển thị tất cả 
                frmThongKeSach_Load(sender, e);
            }
            else
            {
                var danhSachSanPham = context.Sach.Select(r => new
                {
                    r.ID,
                    r.NhaXuatBanID,
                    r.NhaXuatBan.TenNhaXuatBan,
                    r.TacGiaID,
                    r.TacGia.TenTacGia,
                    r.TheLoaiID,
                    r.TheLoai.TenTheLoai,
                    r.TenSach,
                    r.DonGia,
                    r.SoLuong,
                    r.HinhAnh
                });

                string nhaXuatBan = null;
                string tacGia = null;
                string theLoai = null;

                if (cboNhaXuatBan.Text != "")
                {
                    int nhaXuatBanID = Convert.ToInt32(cboNhaXuatBan.SelectedValue?.ToString());
                    nhaXuatBan = "Nhà xuất bản: " + cboNhaXuatBan.Text;
                    danhSachSanPham = danhSachSanPham.Where(r => r.NhaXuatBanID == nhaXuatBanID);
                }
                if (cboTacGia.Text != "")
                {
                    int tacGiaID = Convert.ToInt32(cboTacGia.SelectedValue?.ToString());
                    tacGia += "Tác giả: " + cboTacGia.Text;
                    danhSachSanPham = danhSachSanPham.Where(r => r.TacGiaID == tacGiaID);
                }
                if (cboTheLoai.Text != "")
                {
                    int theLoaiID = Convert.ToInt32(cboTheLoai.SelectedValue?.ToString());
                    theLoai += "Thể loại: " + cboTheLoai.Text;
                    danhSachSanPham = danhSachSanPham.Where(r => r.TheLoaiID == theLoaiID);
                }

                ds.Clear();
                foreach (var row in danhSachSanPham)
                {
                    ds.AddDanhMucSachRow(row.ID,
                        row.NhaXuatBanID,
                        row.TenNhaXuatBan,
                        row.TacGiaID,
                        row.TenTacGia,
                        row.TheLoaiID,
                        row.TenTheLoai,
                        row.TenSach,
                        row.DonGia,
                        row.SoLuong,
                        row.HinhAnh);
                }

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "dsSach";
                reportDataSource.Value = ds;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSach.rdlc");

                ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(" + nhaXuatBan + " " + tacGia + " " + theLoai + ")");
                reportViewer1.LocalReport.SetParameters(reportParameter);

                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;

                reportViewer1.RefreshReport();
            }
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            frmThongKeSach_Load(sender, e);
        }
    }
}
