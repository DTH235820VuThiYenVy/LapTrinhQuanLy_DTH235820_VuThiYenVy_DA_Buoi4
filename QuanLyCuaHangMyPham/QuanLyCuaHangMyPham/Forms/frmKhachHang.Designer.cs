namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmKhachHang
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            dtpNgaySinh = new DateTimePicker();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            txtDiemTichLuy = new TextBox();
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
            txtMaKH = new TextBox();
            txtHoTenKH = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvDSKhachHang = new DataGridView();
            MaKH = new DataGridViewTextBoxColumn();
            HoTenKH = new DataGridViewTextBoxColumn();
            SDT = new DataGridViewTextBoxColumn();
            DiemTichLuy = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSKhachHang).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(txtDiemTichLuy);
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
            groupBox1.Controls.Add(txtMaKH);
            groupBox1.Controls.Add(txtHoTenKH);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1271, 162);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin khách hàng";
            // 
            // dtpNgaySinh
            // 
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
            // txtDiemTichLuy
            // 
            txtDiemTichLuy.Location = new Point(153, 117);
            txtDiemTichLuy.Name = "txtDiemTichLuy";
            txtDiemTichLuy.Size = new Size(308, 30);
            txtDiemTichLuy.TabIndex = 19;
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
            label6.Size = new Size(114, 23);
            label6.TabIndex = 18;
            label6.Text = "Điểm tích lũy:";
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
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(591, 80);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(308, 30);
            txtDiaChi.TabIndex = 13;
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(153, 34);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(308, 30);
            txtMaKH.TabIndex = 11;
            // 
            // txtHoTenKH
            // 
            txtHoTenKH.Location = new Point(153, 77);
            txtHoTenKH.Name = "txtHoTenKH";
            txtHoTenKH.Size = new Size(308, 30);
            txtHoTenKH.TabIndex = 9;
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
            label1.Size = new Size(132, 23);
            label1.TabIndex = 10;
            label1.Text = "Mã khách hàng:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDSKhachHang);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 196);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1290, 322);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách khách hàng";
            // 
            // dgvDSKhachHang
            // 
            dgvDSKhachHang.AllowUserToAddRows = false;
            dgvDSKhachHang.AllowUserToDeleteRows = false;
            dgvDSKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDSKhachHang.Columns.AddRange(new DataGridViewColumn[] { MaKH, HoTenKH, SDT, DiemTichLuy, NgaySinh });
            dgvDSKhachHang.Dock = DockStyle.Fill;
            dgvDSKhachHang.Location = new Point(3, 26);
            dgvDSKhachHang.MultiSelect = false;
            dgvDSKhachHang.Name = "dgvDSKhachHang";
            dgvDSKhachHang.RowHeadersWidth = 51;
            dgvDSKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSKhachHang.Size = new Size(1284, 293);
            dgvDSKhachHang.TabIndex = 0;
            // 
            // MaKH
            // 
            MaKH.DataPropertyName = "MaKH";
            MaKH.HeaderText = "Mã khách hàng";
            MaKH.MinimumWidth = 6;
            MaKH.Name = "MaKH";
            // 
            // HoTenKH
            // 
            HoTenKH.DataPropertyName = "HoTenKH";
            HoTenKH.HeaderText = "Họ và tên";
            HoTenKH.MinimumWidth = 6;
            HoTenKH.Name = "HoTenKH";
            // 
            // SDT
            // 
            SDT.DataPropertyName = "SDT";
            SDT.HeaderText = "Điện thoại";
            SDT.MinimumWidth = 6;
            SDT.Name = "SDT";
            // 
            // DiemTichLuy
            // 
            DiemTichLuy.DataPropertyName = "DiemTichLuy";
            DiemTichLuy.HeaderText = "Điểm tích lũy";
            DiemTichLuy.MinimumWidth = 6;
            DiemTichLuy.Name = "DiemTichLuy";
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            NgaySinh.DefaultCellStyle = dataGridViewCellStyle2;
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.MinimumWidth = 6;
            NgaySinh.Name = "NgaySinh";
            // 
            // frmKhachHang
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1290, 518);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Khách hàng";
            Load += frmKhachHang_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDSKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtMaKH;
        private TextBox txtHoTenKH;
        private Label label2;
        private Label label1;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtSDT;
        private TextBox txtDiaChi;
        private Label label3;
        private Label label4;
        private TextBox txtDiemTichLuy;
        private Label label5;
        private Label label6;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private GroupBox groupBox2;
        private DataGridView dgvDSKhachHang;
        private DataGridViewTextBoxColumn MaKH;
        private DataGridViewTextBoxColumn HoTenKH;
        private DataGridViewTextBoxColumn SDT;
        private DataGridViewTextBoxColumn DiemTichLuy;
        private DataGridViewTextBoxColumn NgaySinh;
        private DateTimePicker dtpNgaySinh;
    }
}