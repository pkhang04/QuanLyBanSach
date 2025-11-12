namespace QuanLyBanSach.Reports
{
    partial class frmThongKeSach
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
            panel1 = new Panel();
            btnHienTatCa = new Button();
            cboTheLoai = new ComboBox();
            cboTacGia = new ComboBox();
            cboNhaXuatBan = new ComboBox();
            label3 = new Label();
            btnLocKetQua = new Button();
            label2 = new Label();
            label1 = new Label();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            helpProvider1 = new HelpProvider();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnHienTatCa);
            panel1.Controls.Add(cboTheLoai);
            panel1.Controls.Add(cboTacGia);
            panel1.Controls.Add(cboNhaXuatBan);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnLocKetQua);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1339, 87);
            panel1.TabIndex = 0;
            // 
            // btnHienTatCa
            // 
            btnHienTatCa.Anchor = AnchorStyles.Top;
            btnHienTatCa.Location = new Point(1154, 20);
            btnHienTatCa.Name = "btnHienTatCa";
            btnHienTatCa.Size = new Size(131, 47);
            btnHienTatCa.TabIndex = 7;
            btnHienTatCa.Text = "Hiện tất cả";
            btnHienTatCa.UseVisualStyleBackColor = true;
            btnHienTatCa.Click += btnHienTatCa_Click;
            // 
            // cboTheLoai
            // 
            cboTheLoai.Anchor = AnchorStyles.Top;
            cboTheLoai.FormattingEnabled = true;
            cboTheLoai.Location = new Point(824, 28);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(171, 33);
            cboTheLoai.TabIndex = 6;
            // 
            // cboTacGia
            // 
            cboTacGia.Anchor = AnchorStyles.Top;
            cboTacGia.FormattingEnabled = true;
            cboTacGia.Location = new Point(536, 25);
            cboTacGia.Name = "cboTacGia";
            cboTacGia.Size = new Size(209, 33);
            cboTacGia.TabIndex = 5;
            // 
            // cboNhaXuatBan
            // 
            cboNhaXuatBan.Anchor = AnchorStyles.Top;
            cboNhaXuatBan.FormattingEnabled = true;
            cboNhaXuatBan.Location = new Point(170, 25);
            cboNhaXuatBan.Name = "cboNhaXuatBan";
            cboNhaXuatBan.Size = new Size(290, 33);
            cboNhaXuatBan.TabIndex = 4;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(751, 31);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 3;
            label3.Text = "Thể loại:";
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.Anchor = AnchorStyles.Top;
            btnLocKetQua.Location = new Point(1010, 20);
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new Size(134, 47);
            btnLocKetQua.TabIndex = 2;
            btnLocKetQua.Text = "Lọc kết quả";
            btnLocKetQua.UseVisualStyleBackColor = true;
            btnLocKetQua.Click += btnLocKetQua_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(472, 27);
            label2.Name = "label2";
            label2.Size = new Size(69, 25);
            label2.TabIndex = 1;
            label2.Text = "Tác giả:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(53, 25);
            label1.Name = "label1";
            label1.Size = new Size(121, 25);
            label1.TabIndex = 0;
            label1.Text = "Nhà xuất bản:";
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 87);
            reportViewer1.Name = "ReportViewer";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(1339, 434);
            reportViewer1.TabIndex = 0;
            // 
            // frmThongKeSach
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1339, 521);
            Controls.Add(reportViewer1);
            Controls.Add(panel1);
            helpProvider1.SetHelpKeyword(this, "F1");
            Name = "frmThongKeSach";
            helpProvider1.SetShowHelp(this, true);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông kê sách";
            WindowState = FormWindowState.Maximized;
            Load += frmThongKeSach_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private ComboBox cboTheLoai;
        private ComboBox cboTacGia;
        private ComboBox cboNhaXuatBan;
        private Label label3;
        private Button btnLocKetQua;
        private Label label2;
        private Label label1;
        private Button btnHienTatCa;
        private HelpProvider helpProvider1;
    }
}