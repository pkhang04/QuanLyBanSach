using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QuanLyBanSach.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanSach.Reports
{
    public partial class frmInPhieuNhap : Form
    {
        public frmInPhieuNhap(int maPhieuNhap = 0)
        {
            InitializeComponent();
            id = maPhieuNhap;
        }
        QLBHDbContext context = new QLBHDbContext();
        QLBSDataSet.DanhSachPhieuNhap_ChiTietDataTable danhsachChiTietPhieuNhapDataTable = new QLBSDataSet.DanhSachPhieuNhap_ChiTietDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");
        int id; 
        private void frmInPhieuNhap_Load(object sender, EventArgs e)
        {
            var phieuNhap = context.PhieuNhap.Include(r => r.NhanVien).Include(r => r.ChiTietPhieuNhap)
                .Where(r => r.ID == id).SingleOrDefault();

            if (phieuNhap != null)
            {
                var phieuNhapChiTiet = context.ChiTietPhieuNhap.Where(r => r.PhieuNhapID == id).Select(r => new DanhSachPhieuNhap_ChiTiet
                {
                    ID = r.ID,
                    PhieuNhapID = r.PhieuNhapID,
                    SachID = r.SachID,
                    TenSach = r.Sach.TenSach,
                    SoLuongNhap = r.SoLuongNhap,
                    DonGiaNhap = r.DonGiaNhap,
                    ThanhTien = r.SoLuongNhap * r.DonGiaNhap
                }).ToList();

                danhsachChiTietPhieuNhapDataTable.Clear();
                foreach (var row in phieuNhapChiTiet)
                {
                    danhsachChiTietPhieuNhapDataTable.AddDanhSachPhieuNhap_ChiTietRow(row.ID,
                        row.PhieuNhapID,
                        row.SachID,
                        row.TenSach,
                        row.SoLuongNhap,
                        row.DonGiaNhap,
                        row.ThanhTien);
                }

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "dsChiTietPhieuNhap";
                reportDataSource.Value = danhsachChiTietPhieuNhapDataTable;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptInPhieuNhap.rdlc");

                IList<ReportParameter> param = new List<ReportParameter>
                {
                    new ReportParameter("NgayNhap", string.Format("Ngày {0} Tháng {1} Năm {2}",
                        phieuNhap.NgayNhap.Day,
                        phieuNhap.NgayNhap.Month,
                        phieuNhap.NgayNhap.Year)),

                    new ReportParameter("NoiBan_Ten", "CÔNG TY PHÁT HÀNH SÁCH TP HỒ CHÍ MINH"),
                    new ReportParameter("NoiBan_DiaChi", "Mỹ Xuyên, TP. Long Xuyên, An Giang"),
                   
                    new ReportParameter("NhanVien_Ten", phieuNhap.NhanVien.HoVaTen),
                    new ReportParameter("NhanVien_DiaChi", phieuNhap.NhanVien.DiaChi),
                    
                    new ReportParameter("TongTien", phieuNhap.ChiTietPhieuNhap.Sum(r => r.SoLuongNhap * r.DonGiaNhap).ToString())
                };
                reportViewer1.LocalReport.SetParameters(param);

                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;

                reportViewer1.RefreshReport();
            }
        }
    }
}
