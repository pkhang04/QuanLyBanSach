using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanSach.Data
{
    public class PhieuNhap
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public DateTime NgayNhap { get; set; }

        public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhap { get; } = new List<ChiTietPhieuNhap>();
        public virtual NhanVien NhanVien { get; set; } = null!;
    }
}
