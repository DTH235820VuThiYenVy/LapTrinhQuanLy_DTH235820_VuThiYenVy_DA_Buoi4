namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmNhanVien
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            label9 = new Label();
            txtEmail = new TextBox();
            cboLuongCoBan = new ComboBox();
            dtpNgayVao = new DateTimePicker();
            label7 = new Label();
            label8 = new Label();
            cboChucVu = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnThoat = new Button();
            btnHuy = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnThem = new Button();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtSDT = new TextBox();
            txtDiaChi = new TextBox();
            txtMaNV = new TextBox();
            txtHoTenNV = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvDSNhanVien = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTenNV = new DataGridViewTextBoxColumn();
            ChucVu = new DataGridViewTextBoxColumn();
            SDT = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            NgayVao = new DataGridViewTextBoxColumn();
            LuongCoBan = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSNhanVien).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(cboLuongCoBan);
            groupBox1.Controls.Add(dtpNgayVao);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cboChucVu);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(txtMaNV);
            groupBox1.Controls.Add(txtHoTenNV);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1271, 230);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhân viên";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(844, 175);
            label9.Name = "label9";
            label9.Size = new Size(55, 23);
            label9.TabIndex = 29;
            label9.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(939, 172);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(308, 30);
            txtEmail.TabIndex = 30;
            // 
            // cboLuongCoBan
            // 
            cboLuongCoBan.FormattingEnabled = true;
            cboLuongCoBan.Location = new Point(153, 168);
            cboLuongCoBan.Name = "cboLuongCoBan";
            cboLuongCoBan.Size = new Size(221, 31);
            cboLuongCoBan.TabIndex = 28;
            // 
            // dtpNgayVao
            // 
            dtpNgayVao.CustomFormat = "dd/MM/yyyy";
            dtpNgayVao.Format = DateTimePickerFormat.Custom;
            dtpNgayVao.Location = new Point(497, 169);
            dtpNgayVao.Name = "dtpNgayVao";
            dtpNgayVao.Size = new Size(305, 30);
            dtpNgayVao.TabIndex = 27;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(393, 171);
            label7.Name = "label7";
            label7.Size = new Size(86, 23);
            label7.TabIndex = 25;
            label7.Text = "Ngày vào:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 167);
            label8.Name = "label8";
            label8.Size = new Size(119, 23);
            label8.TabIndex = 26;
            label8.Text = "Lương cơ bản:";
            // 
            // cboChucVu
            // 
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Location = new Point(153, 121);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(305, 31);
            cboChucVu.TabIndex = 24;
            cboChucVu.SelectedIndexChanged += cboChucVu_SelectedIndexChanged;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(591, 124);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(305, 30);
            dtpNgaySinh.TabIndex = 23;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(1153, 120);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 22;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(1153, 34);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 20;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(1153, 80);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 21;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(1037, 121);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(1037, 77);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(918, 120);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(918, 77);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(1037, 35);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(918, 35);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(497, 124);
            label5.Name = "label5";
            label5.Size = new Size(90, 23);
            label5.TabIndex = 16;
            label5.Text = "Ngày sinh:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 120);
            label6.Name = "label6";
            label6.Size = new Size(76, 23);
            label6.TabIndex = 18;
            label6.Text = "Chức vụ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(497, 80);
            label3.Name = "label3";
            label3.Size = new Size(66, 23);
            label3.TabIndex = 12;
            label3.Text = "Địa chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(492, 38);
            label4.Name = "label4";
            label4.Size = new Size(93, 23);
            label4.TabIndex = 14;
            label4.Text = "Điện thoại:";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(591, 34);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(308, 30);
            txtSDT.TabIndex = 15;
            txtSDT.KeyPress += txtSDT_KeyPress;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(591, 80);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(308, 30);
            txtDiaChi.TabIndex = 13;
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(153, 34);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(308, 30);
            txtMaNV.TabIndex = 11;
            // 
            // txtHoTenNV
            // 
            txtHoTenNV.Location = new Point(153, 77);
            txtHoTenNV.Name = "txtHoTenNV";
            txtHoTenNV.Size = new Size(308, 30);
            txtHoTenNV.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 80);
            label2.Name = "label2";
            label2.Size = new Size(88, 23);
            label2.TabIndex = 8;
            label2.Text = "Họ và tên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(118, 23);
            label1.TabIndex = 10;
            label1.Text = "Mã nhân viên:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDSNhanVien);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 248);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1292, 270);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách nhân viên";
            // 
            // dgvDSNhanVien
            // 
            dgvDSNhanVien.AllowUserToAddRows = false;
            dgvDSNhanVien.AllowUserToDeleteRows = false;
            dgvDSNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDSNhanVien.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTenNV, ChucVu, SDT, DiaChi, NgaySinh, NgayVao, LuongCoBan, Email });
            dgvDSNhanVien.Dock = DockStyle.Fill;
            dgvDSNhanVien.Location = new Point(3, 26);
            dgvDSNhanVien.MultiSelect = false;
            dgvDSNhanVien.Name = "dgvDSNhanVien";
            dgvDSNhanVien.RowHeadersWidth = 51;
            dgvDSNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSNhanVien.Size = new Size(1286, 241);
            dgvDSNhanVien.TabIndex = 0;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Mã nhân viên";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            // 
            // HoTenNV
            // 
            HoTenNV.DataPropertyName = "HoTenNV";
            HoTenNV.HeaderText = "Họ và tên";
            HoTenNV.MinimumWidth = 6;
            HoTenNV.Name = "HoTenNV";
            // 
            // ChucVu
            // 
            ChucVu.DataPropertyName = "ChucVu";
            ChucVu.HeaderText = "Chức vụ";
            ChucVu.MinimumWidth = 6;
            ChucVu.Name = "ChucVu";
            // 
            // SDT
            // 
            SDT.DataPropertyName = "SDT";
            SDT.HeaderText = "Điện thoai";
            SDT.MinimumWidth = 6;
            SDT.Name = "SDT";
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy";
            NgaySinh.DefaultCellStyle = dataGridViewCellStyle1;
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.MinimumWidth = 6;
            NgaySinh.Name = "NgaySinh";
            // 
            // NgayVao
            // 
            NgayVao.DataPropertyName = "NgayVao";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy";
            NgayVao.DefaultCellStyle = dataGridViewCellStyle2;
            NgayVao.HeaderText = "Ngày vào";
            NgayVao.MinimumWidth = 6;
            NgayVao.Name = "NgayVao";
            // 
            // LuongCoBan
            // 
            LuongCoBan.DataPropertyName = "LuongCoBan";
            LuongCoBan.HeaderText = "Lương cơ bản";
            LuongCoBan.MinimumWidth = 6;
            LuongCoBan.Name = "LuongCoBan";
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1292, 518);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhân viên";
            Load += frmNhanVien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDSNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpNgaySinh;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnThem;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label4;
        private TextBox txtSDT;
        private TextBox txtDiaChi;
        private TextBox txtMaNV;
        private TextBox txtHoTenNV;
        private Label label2;
        private Label label1;
        private ComboBox cboChucVu;
        private ComboBox cboLuongCoBan;
        private DateTimePicker dtpNgayVao;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtEmail;
        private GroupBox groupBox2;
        private DataGridView dgvDSNhanVien;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTenNV;
        private DataGridViewTextBoxColumn ChucVu;
        private DataGridViewTextBoxColumn SDT;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn NgayVao;
        private DataGridViewTextBoxColumn LuongCoBan;
        private DataGridViewTextBoxColumn Email;
    }
}