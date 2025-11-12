namespace QuanLyBanSach.Forms
{
    partial class frmChiTietPhieuNhap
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            btnXoa = new Button();
            btnXacNhan = new Button();
            numSoLuongNhap = new NumericUpDown();
            numDonGiaNhap = new NumericUpDown();
            cboSach = new ComboBox();
            label5 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnThoat = new Button();
            btnLuuPhieuNhap = new Button();
            btnInPhieuNhap = new Button();
            panel2 = new Panel();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            SachID = new DataGridViewTextBoxColumn();
            TenSach = new DataGridViewTextBoxColumn();
            SoLuongNhap = new DataGridViewTextBoxColumn();
            DonGiaNhap = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            cboNhanVien = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)numSoLuongNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaNhap).BeginInit();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(915, 66);
            btnXoa.Margin = new Padding(2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(164, 40);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.Blue;
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(915, 20);
            btnXacNhan.Margin = new Padding(2);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(164, 40);
            btnXacNhan.TabIndex = 3;
            btnXacNhan.Text = "Xác nhận ";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // numSoLuongNhap
            // 
            numSoLuongNhap.Location = new Point(622, 78);
            numSoLuongNhap.Margin = new Padding(2);
            numSoLuongNhap.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongNhap.Name = "numSoLuongNhap";
            numSoLuongNhap.Size = new Size(208, 31);
            numSoLuongNhap.TabIndex = 2;
            numSoLuongNhap.ThousandsSeparator = true;
            // 
            // numDonGiaNhap
            // 
            numDonGiaNhap.Location = new Point(249, 78);
            numDonGiaNhap.Margin = new Padding(2);
            numDonGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaNhap.Name = "numDonGiaNhap";
            numDonGiaNhap.Size = new Size(208, 31);
            numDonGiaNhap.TabIndex = 1;
            numDonGiaNhap.ThousandsSeparator = true;
            // 
            // cboSach
            // 
            cboSach.FormattingEnabled = true;
            cboSach.Location = new Point(249, 19);
            cboSach.Margin = new Padding(2);
            cboSach.Name = "cboSach";
            cboSach.Size = new Size(208, 33);
            cboSach.TabIndex = 0;
            cboSach.SelectionChangeCommitted += cboSach_SelectionChangeCommitted;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(95, 79);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(147, 25);
            label5.TabIndex = 2;
            label5.Text = "Đơn giá nhập (*):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(125, 19);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(105, 25);
            label3.TabIndex = 0;
            label3.Text = "Tên sách (*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(471, 79);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(157, 25);
            label4.TabIndex = 0;
            label4.Text = "Số lượng nhập (*):";
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.BackColor = Color.Red;
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(753, 22);
            btnThoat.Margin = new Padding(2);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(136, 36);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuuPhieuNhap
            // 
            btnLuuPhieuNhap.Anchor = AnchorStyles.Top;
            btnLuuPhieuNhap.BackColor = Color.FromArgb(0, 192, 0);
            btnLuuPhieuNhap.ForeColor = Color.White;
            btnLuuPhieuNhap.Location = new Point(433, 22);
            btnLuuPhieuNhap.Margin = new Padding(2);
            btnLuuPhieuNhap.Name = "btnLuuPhieuNhap";
            btnLuuPhieuNhap.Size = new Size(136, 36);
            btnLuuPhieuNhap.TabIndex = 0;
            btnLuuPhieuNhap.Text = "Lưu phiếu nhập...";
            btnLuuPhieuNhap.UseVisualStyleBackColor = false;
            btnLuuPhieuNhap.Click += btnLuuPhieuNhap_Click;
            // 
            // btnInPhieuNhap
            // 
            btnInPhieuNhap.Anchor = AnchorStyles.Top;
            btnInPhieuNhap.BackColor = Color.Blue;
            btnInPhieuNhap.ForeColor = Color.White;
            btnInPhieuNhap.Location = new Point(586, 22);
            btnInPhieuNhap.Margin = new Padding(2);
            btnInPhieuNhap.Name = "btnInPhieuNhap";
            btnInPhieuNhap.Size = new Size(155, 36);
            btnInPhieuNhap.TabIndex = 1;
            btnInPhieuNhap.Text = "In phiếu nhập… \r\n";
            btnInPhieuNhap.UseVisualStyleBackColor = false;
            btnInPhieuNhap.Click += btnInPhieuNhap_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(btnThoat);
            panel2.Controls.Add(btnLuuPhieuNhap);
            panel2.Controls.Add(btnInPhieuNhap);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(2, 380);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1324, 80);
            panel2.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(panel2);
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Controls.Add(panel1);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 100);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(1328, 462);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết phiếu nhập";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { SachID, TenSach, SoLuongNhap, DonGiaNhap, ThanhTien });
            dataGridView.Dock = DockStyle.Top;
            dataGridView.Location = new Point(2, 152);
            dataGridView.Margin = new Padding(2);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 62;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1324, 225);
            dataGridView.TabIndex = 0;
            // 
            // SachID
            // 
            SachID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            SachID.DataPropertyName = "SachID";
            SachID.HeaderText = "ID";
            SachID.MinimumWidth = 8;
            SachID.Name = "SachID";
            SachID.ReadOnly = true;
            SachID.Width = 90;
            // 
            // TenSach
            // 
            TenSach.DataPropertyName = "TenSach";
            TenSach.HeaderText = "Tên sách";
            TenSach.MinimumWidth = 8;
            TenSach.Name = "TenSach";
            TenSach.ReadOnly = true;
            // 
            // SoLuongNhap
            // 
            SoLuongNhap.DataPropertyName = "SoLuongNhap";
            SoLuongNhap.HeaderText = "Số lượng nhập";
            SoLuongNhap.MinimumWidth = 8;
            SoLuongNhap.Name = "SoLuongNhap";
            SoLuongNhap.ReadOnly = true;
            // 
            // DonGiaNhap
            // 
            DonGiaNhap.DataPropertyName = "DonGiaNhap";
            DonGiaNhap.HeaderText = "Đơn giá nhập";
            DonGiaNhap.MinimumWidth = 8;
            DonGiaNhap.Name = "DonGiaNhap";
            DonGiaNhap.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Blue;
            dataGridViewCellStyle1.Format = "N0";
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle1;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 8;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnXacNhan);
            panel1.Controls.Add(numSoLuongNhap);
            panel1.Controls.Add(numDonGiaNhap);
            panel1.Controls.Add(cboSach);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(2, 26);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1324, 126);
            panel1.TabIndex = 0;
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(235, 38);
            cboNhanVien.Margin = new Padding(2);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(356, 33);
            cboNhanVien.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 40);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(196, 25);
            label1.TabIndex = 1;
            label1.Text = "Nhân viên lập phiếu (*):";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(1328, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phiếu nhập";
            // 
            // frmChiTietPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1328, 562);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "frmChiTietPhieuNhap";
            Text = "Chi tiết phiếu nhập";
            WindowState = FormWindowState.Maximized;
            Load += frmChiTietPhieuNhap_Load;
            ((System.ComponentModel.ISupportInitialize)numSoLuongNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaNhap).EndInit();
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnXoa;
        private Button btnXacNhan;
        private NumericUpDown numSoLuongNhap;
        private NumericUpDown numDonGiaNhap;
        private ComboBox cboSach;
        private Label label5;
        private Label label3;
        private Label label4;
        private Button btnThoat;
        private Button btnLuuPhieuNhap;
        private Button btnInPhieuNhap;
        private Panel panel2;
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private Panel panel1;
        private ComboBox cboNhanVien;
        private Label label1;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn SachID;
        private DataGridViewTextBoxColumn TenSach;
        private DataGridViewTextBoxColumn SoLuongNhap;
        private DataGridViewTextBoxColumn DonGiaNhap;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}