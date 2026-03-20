namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmXacThuc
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
            groupBox1 = new GroupBox();
            checkBox1 = new CheckBox();
            label4 = new Label();
            label3 = new Label();
            btnHuy = new Button();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            linkLabel1 = new LinkLabel();
            btnDangNhap = new Button();
            label1 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(txtTenDangNhap);
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(linkLabel1);
            groupBox1.Controls.Add(btnDangNhap);
            groupBox1.Location = new Point(453, 154);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(435, 352);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(273, 306);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(144, 27);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Hiện mật khẩu";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 129);
            label4.Name = "label4";
            label4.Size = new Size(82, 23);
            label4.TabIndex = 5;
            label4.Text = "Mật khẩu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 26);
            label3.Name = "label3";
            label3.Size = new Size(82, 23);
            label3.TabIndex = 3;
            label3.Text = "Tài khoản\r\n";
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(240, 240);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(177, 42);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(31, 67);
            txtTenDangNhap.Multiline = true;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(386, 42);
            txtTenDangNhap.TabIndex = 0;
            txtTenDangNhap.Text = "Nhập tài khoản";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(31, 174);
            txtMatKhau.Multiline = true;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(386, 42);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.Text = "Nhập mật khẩu";
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(31, 310);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(137, 23);
            linkLabel1.TabIndex = 3;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Quên mật khẩu?";
            // 
            // btnDangNhap
            // 
            btnDangNhap.Location = new Point(31, 240);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(177, 42);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Pristina", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(624, 35);
            label1.Name = "label1";
            label1.Size = new Size(104, 61);
            label1.TabIndex = 1;
            label1.Text = "Elvie";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(518, 96);
            label2.Name = "label2";
            label2.Size = new Size(334, 23);
            label2.TabIndex = 2;
            label2.Text = "Đăng nhập để làm việc với Elvie Cosmetics";
            // 
            // frmXacThuc
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 518);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "frmXacThuc";
            Text = "frmXacThuc";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private Label label1;
        private Button btnHuy;
        private LinkLabel linkLabel1;
        private Button btnDangNhap;
        private Label label2;
        private Label label4;
        private Label label3;
        private CheckBox checkBox1;
    }
}