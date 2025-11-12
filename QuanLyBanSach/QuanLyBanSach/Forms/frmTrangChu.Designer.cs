namespace QuanLyBanSach.Forms
{
    partial class frmTrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrangChu));
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhaXuatBan = new ToolStripMenuItem();
            mnuTacGia = new ToolStripMenuItem();
            mnuTheLoai = new ToolStripMenuItem();
            mnuSach = new ToolStripMenuItem();
            mnuHoaDon = new ToolStripMenuItem();
            mnuPhieuNhap = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuThongKeSanPham = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuThongTinPhanMem = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.Dock = DockStyle.Left;
            menuStrip1.ImageScalingSize = new Size(50, 50);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuTroGiup });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(219, 1050);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.AutoSize = false;
            mnuHeThong.BackColor = Color.LightGray;
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuHeThong.ForeColor = Color.Black;
            mnuHeThong.Image = (Image)resources.GetObject("mnuHeThong.Image");
            mnuHeThong.ImageTransparentColor = Color.FromArgb(255, 192, 192);
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(170, 220);
            mnuHeThong.Text = "Hệ thống";
            mnuHeThong.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuDangNhap.Image = (Image)resources.GetObject("mnuDangNhap.Image");
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(298, 60);
            mnuDangNhap.Text = "Đăng nhập...";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuDangXuat.Image = (Image)resources.GetObject("mnuDangXuat.Image");
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(298, 60);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuDoiMatKhau.Image = (Image)resources.GetObject("mnuDoiMatKhau.Image");
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(298, 60);
            mnuDoiMatKhau.Text = "Đổi mật khẩu...";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuThoat.Image = (Image)resources.GetObject("mnuThoat.Image");
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(298, 60);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.AutoSize = false;
            mnuQuanLy.BackColor = Color.LightGreen;
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien, mnuKhachHang, mnuNhaXuatBan, mnuTacGia, mnuTheLoai, mnuSach, mnuHoaDon, mnuPhieuNhap });
            mnuQuanLy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuQuanLy.Image = (Image)resources.GetObject("mnuQuanLy.Image");
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(170, 240);
            mnuQuanLy.Text = "Quản lý";
            mnuQuanLy.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Image = (Image)resources.GetObject("mnuNhanVien.Image");
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(307, 60);
            mnuNhanVien.Text = "Nhân viên...";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Image = (Image)resources.GetObject("mnuKhachHang.Image");
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(307, 60);
            mnuKhachHang.Text = "Khách hàng...";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuNhaXuatBan
            // 
            mnuNhaXuatBan.Image = (Image)resources.GetObject("mnuNhaXuatBan.Image");
            mnuNhaXuatBan.Name = "mnuNhaXuatBan";
            mnuNhaXuatBan.Size = new Size(307, 60);
            mnuNhaXuatBan.Text = "Nhà xuất bản...";
            mnuNhaXuatBan.Click += mnuNhaXuatBan_Click;
            // 
            // mnuTacGia
            // 
            mnuTacGia.Image = (Image)resources.GetObject("mnuTacGia.Image");
            mnuTacGia.Name = "mnuTacGia";
            mnuTacGia.Size = new Size(307, 60);
            mnuTacGia.Text = "Tác giả...";
            mnuTacGia.Click += mnuTacGia_Click;
            // 
            // mnuTheLoai
            // 
            mnuTheLoai.Image = (Image)resources.GetObject("mnuTheLoai.Image");
            mnuTheLoai.Name = "mnuTheLoai";
            mnuTheLoai.Size = new Size(307, 60);
            mnuTheLoai.Text = "Thể loại...";
            mnuTheLoai.Click += mnuTheLoai_Click;
            // 
            // mnuSach
            // 
            mnuSach.Image = (Image)resources.GetObject("mnuSach.Image");
            mnuSach.Name = "mnuSach";
            mnuSach.Size = new Size(307, 60);
            mnuSach.Text = "Sản phẩm sách...";
            mnuSach.Click += mnuSach_Click;
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Image = (Image)resources.GetObject("mnuHoaDon.Image");
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(307, 60);
            mnuHoaDon.Text = "Hóa đơn...";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // 
            // mnuPhieuNhap
            // 
            mnuPhieuNhap.Image = (Image)resources.GetObject("mnuPhieuNhap.Image");
            mnuPhieuNhap.Name = "mnuPhieuNhap";
            mnuPhieuNhap.Size = new Size(307, 60);
            mnuPhieuNhap.Text = "Phiếu nhập...";
            mnuPhieuNhap.Click += mnuPhieuNhap_Click;
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.AutoSize = false;
            mnuBaoCaoThongKe.BackColor = Color.Tan;
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSanPham, mnuThongKeDoanhThu });
            mnuBaoCaoThongKe.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuBaoCaoThongKe.Image = (Image)resources.GetObject("mnuBaoCaoThongKe.Image");
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(170, 220);
            mnuBaoCaoThongKe.Text = "Báo cáo - Thống kê";
            mnuBaoCaoThongKe.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // mnuThongKeSanPham
            // 
            mnuThongKeSanPham.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuThongKeSanPham.Image = (Image)resources.GetObject("mnuThongKeSanPham.Image");
            mnuThongKeSanPham.Name = "mnuThongKeSanPham";
            mnuThongKeSanPham.Size = new Size(341, 38);
            mnuThongKeSanPham.Text = "Thống kê sản phẩm...";
            mnuThongKeSanPham.Click += mnuThongKeSanPham_Click;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuThongKeDoanhThu.Image = (Image)resources.GetObject("mnuThongKeDoanhThu.Image");
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(341, 38);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu...";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.AutoSize = false;
            mnuTroGiup.BackColor = Color.SteelBlue;
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuThongTinPhanMem, mnuHuongDanSuDung });
            mnuTroGiup.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mnuTroGiup.Image = (Image)resources.GetObject("mnuTroGiup.Image");
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(170, 220);
            mnuTroGiup.Text = "Trợ giúp";
            mnuTroGiup.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // mnuThongTinPhanMem
            // 
            mnuThongTinPhanMem.Image = Properties.Resources.thông_tin__removebg_preview1;
            mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
            mnuThongTinPhanMem.Size = new Size(419, 38);
            mnuThongTinPhanMem.Text = "Thông tin phần mềm...";
            mnuThongTinPhanMem.Click += mnuThongTinPhanMem_Click;
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Image = (Image)resources.GetObject("mnuHuongDanSuDung.Image");
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(419, 38);
            mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng...";
            mnuHuongDanSuDung.Click += mnuHuongDanSuDung_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip1.Location = new Point(219, 1018);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(991, 32);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(144, 25);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(645, 25);
            toolStripStatusLabel1.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(187, 25);
            lblLienKet.Text = "© Khoa CNTT - ĐHAG";
            lblLienKet.Click += lblLienKet_Click;
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1210, 1050);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            Margin = new Padding(2);
            Name = "frmTrangChu";
            Text = "Trang chủ";
            WindowState = FormWindowState.Maximized;
            Load += frmTrangChu_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhaXuatBan;
        private ToolStripMenuItem mnuTacGia;
        private ToolStripMenuItem mnuTheLoai;
        private ToolStripMenuItem mnuSach;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuPhieuNhap;
        private ToolStripMenuItem mnuThongKeSanPham;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuThongTinPhanMem;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblLienKet;
    }
}