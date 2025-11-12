using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanSach.Data
{
    public class ChiTietPhieuNhap
    {
        public int ID { get; set; }
        public int PhieuNhapID { get; set; }
        public int SachID { get; set; }
        public int SoLuongNhap { get; set; }
        public int DonGiaNhap { get; set; }

        public virtual PhieuNhap PhieuNhap { get; set; } = null!;
        public virtual Sach Sach { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachPhieuNhap_ChiTiet
    {
        public int ID { get; set; }
        public int PhieuNhapID { get; set; }
        public int SachID { get; set; }
        public string TenSach { get; set; } = null!; 
        public int SoLuongNhap { get; set; }
        public int DonGiaNhap { get; set; }
        public double ThanhTien { get; set; }   
    }
}
