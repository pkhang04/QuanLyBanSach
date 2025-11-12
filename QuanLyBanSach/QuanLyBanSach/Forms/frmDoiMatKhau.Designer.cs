namespace QuanLyBanSach.Forms
{
    partial class frmDoiMatKhau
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
            txtMatKhauMoi = new TextBox();
            txtXacNhanMatKhau = new TextBox();
            txtMatKhauCu = new TextBox();
            groupBox1 = new GroupBox();
            chkHienMatKhau = new CheckBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnXacNhan = new Button();
            btnHuyBo = new Button();
            label4 = new Label();
            helpProvider1 = new HelpProvider();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(167, 73);
            txtMatKhauMoi.Margin = new Padding(2, 2, 2, 2);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.PasswordChar = '*';
            txtMatKhauMoi.Size = new Size(181, 27);
            txtMatKhauMoi.TabIndex = 1;
            // 
            // txtXacNhanMatKhau
            // 
            txtXacNhanMatKhau.Location = new Point(167, 114);
            txtXacNhanMatKhau.Margin = new Padding(2, 2, 2, 2);
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.PasswordChar = '*';
            txtXacNhanMatKhau.Size = new Size(181, 27);
            txtXacNhanMatKhau.TabIndex = 2;
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Location = new Point(167, 34);
            txtMatKhauCu.Margin = new Padding(2, 2, 2, 2);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.PasswordChar = '*';
            txtMatKhauCu.Size = new Size(181, 27);
            txtMatKhauCu.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.Controls.Add(chkHienMatKhau);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtMatKhauCu);
            groupBox1.Controls.Add(txtXacNhanMatKhau);
            groupBox1.Controls.Add(txtMatKhauMoi);
            groupBox1.Location = new Point(147, 78);
            groupBox1.Margin = new Padding(2, 2, 2, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 2, 2, 2);
            groupBox1.Size = new Size(370, 198);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Location = new Point(205, 144);
            chkHienMatKhau.Margin = new Padding(2, 2, 2, 2);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(148, 24);
            chkHienMatKhau.TabIndex = 3;
            chkHienMatKhau.Text = "Hiển thị mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 114);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(137, 20);
            label3.TabIndex = 2;
            label3.Text = "Xác nhận mật khẩu:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 73);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 1;
            label2.Text = "Mật khẩu mới:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 34);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(126, 20);
            label1.TabIndex = 0;
            label1.Text = "Mật khẩu hiện tại:";
            // 
            // btnXacNhan
            // 
            btnXacNhan.Anchor = AnchorStyles.Top;
            btnXacNhan.BackColor = Color.Blue;
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(183, 291);
            btnXacNhan.Margin = new Padding(2, 2, 2, 2);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(110, 34);
            btnXacNhan.TabIndex = 2;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.BackColor = Color.Red;
            btnHuyBo.ForeColor = Color.White;
            btnHuyBo.Location = new Point(366, 291);
            btnHuyBo.Margin = new Padding(2, 2, 2, 2);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(110, 34);
            btnHuyBo.TabIndex = 3;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(246, 38);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(196, 26);
            label4.TabIndex = 0;
            label4.Text = "ĐỔI MẬT KHẨU";
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 360);
            Controls.Add(label4);
            Controls.Add(btnHuyBo);
            Controls.Add(btnXacNhan);
            Controls.Add(groupBox1);
            helpProvider1.SetHelpKeyword(this, "F1");
            Margin = new Padding(2, 2, 2, 2);
            Name = "frmDoiMatKhau";
            helpProvider1.SetShowHelp(this, true);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi mật khẩu";
            WindowState = FormWindowState.Maximized;
            Load += frmDoiMatKhau_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhanMatKhau;
        private TextBox txtMatKhauCu;
        private GroupBox groupBox1;
        private Button btnXacNhan;
        private Button btnHuyBo;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private CheckBox chkHienMatKhau;
        private HelpProvider helpProvider1;
    }
}