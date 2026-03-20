namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmSanPham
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            btnXoaAnh = new Button();
            flpHinhAnh = new FlowLayoutPanel();
            btnThemAnh = new Button();
            picHinhAnh = new PictureBox();
            numGiaBan = new NumericUpDown();
            numGiaNhap = new NumericUpDown();
            label5 = new Label();
            ckbTrangThai = new CheckBox();
            numSLTon = new NumericUpDown();
            label9 = new Label();
            cboHangSX = new ComboBox();
            label8 = new Label();
            cboLoaiSP = new ComboBox();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnThoat = new Button();
            btnHuy = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnThem = new Button();
            label6 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMaSP = new TextBox();
            txtTenSP = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvDSSanPham = new DataGridView();
            MaSP = new DataGridViewTextBoxColumn();
            TenSP = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            TenHSX = new DataGridViewTextBoxColumn();
            SLTon = new DataGridViewTextBoxColumn();
            GiaNhap = new DataGridViewTextBoxColumn();
            GiaBan = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSLTon).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSSanPham).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXoaAnh);
            groupBox1.Controls.Add(flpHinhAnh);
            groupBox1.Controls.Add(btnThemAnh);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(numGiaBan);
            groupBox1.Controls.Add(numGiaNhap);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(ckbTrangThai);
            groupBox1.Controls.Add(numSLTon);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(cboHangSX);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cboLoaiSP);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtMaSP);
            groupBox1.Controls.Add(txtTenSP);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1337, 368);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sản phẩm";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnXoaAnh
            // 
            btnXoaAnh.Location = new Point(1202, 94);
            btnXoaAnh.Name = "btnXoaAnh";
            btnXoaAnh.Size = new Size(129, 29);
            btnXoaAnh.TabIndex = 39;
            btnXoaAnh.Text = "Xóa ảnh";
            btnXoaAnh.UseVisualStyleBackColor = true;
            btnXoaAnh.Click += btnXoaAnh_Click;
            // 
            // flpHinhAnh
            // 
            flpHinhAnh.AutoScroll = true;
            flpHinhAnh.Location = new Point(834, 267);
            flpHinhAnh.Name = "flpHinhAnh";
            flpHinhAnh.Size = new Size(398, 72);
            flpHinhAnh.TabIndex = 38;
            // 
            // btnThemAnh
            // 
            btnThemAnh.Location = new Point(1202, 34);
            btnThemAnh.Name = "btnThemAnh";
            btnThemAnh.Size = new Size(129, 29);
            btnThemAnh.TabIndex = 37;
            btnThemAnh.Text = "Thêm ảnh";
            btnThemAnh.UseVisualStyleBackColor = true;
            btnThemAnh.Click += btnThemAnh_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Location = new Point(868, 19);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(299, 231);
            picHinhAnh.TabIndex = 36;
            picHinhAnh.TabStop = false;
            // 
            // numGiaBan
            // 
            numGiaBan.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numGiaBan.Location = new Point(633, 124);
            numGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiaBan.Name = "numGiaBan";
            numGiaBan.Size = new Size(196, 30);
            numGiaBan.TabIndex = 35;
            numGiaBan.ThousandsSeparator = true;
            // 
            // numGiaNhap
            // 
            numGiaNhap.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numGiaNhap.Location = new Point(633, 80);
            numGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiaNhap.Name = "numGiaNhap";
            numGiaNhap.Size = new Size(196, 30);
            numGiaNhap.TabIndex = 34;
            numGiaNhap.ThousandsSeparator = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(492, 129);
            label5.Name = "label5";
            label5.Size = new Size(73, 23);
            label5.TabIndex = 33;
            label5.Text = "Giá bán:";
            // 
            // ckbTrangThai
            // 
            ckbTrangThai.AutoSize = true;
            ckbTrangThai.Location = new Point(633, 172);
            ckbTrangThai.Name = "ckbTrangThai";
            ckbTrangThai.Size = new Size(164, 27);
            ckbTrangThai.TabIndex = 32;
            ckbTrangThai.Text = "Đang kinh doanh";
            ckbTrangThai.UseVisualStyleBackColor = true;
            // 
            // numSLTon
            // 
            numSLTon.Location = new Point(633, 36);
            numSLTon.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSLTon.Name = "numSLTon";
            numSLTon.Size = new Size(196, 30);
            numSLTon.TabIndex = 31;
            numSLTon.ThousandsSeparator = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(492, 171);
            label9.Name = "label9";
            label9.Size = new Size(91, 23);
            label9.TabIndex = 29;
            label9.Text = "Trạng thái:";
            // 
            // cboHangSX
            // 
            cboHangSX.FormattingEnabled = true;
            cboHangSX.Location = new Point(153, 168);
            cboHangSX.Name = "cboHangSX";
            cboHangSX.Size = new Size(305, 31);
            cboHangSX.TabIndex = 28;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 167);
            label8.Name = "label8";
            label8.Size = new Size(124, 23);
            label8.TabIndex = 26;
            label8.Text = "Hãng sản xuất:";
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(153, 121);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(305, 31);
            cboLoaiSP.TabIndex = 24;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(253, 291);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 22;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(253, 221);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 20;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(253, 260);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 21;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(137, 292);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(137, 257);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(18, 291);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(18, 257);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(137, 222);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(18, 222);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 120);
            label6.Name = "label6";
            label6.Size = new Size(85, 23);
            label6.TabIndex = 18;
            label6.Text = "Phân loại:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(492, 84);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 12;
            label3.Text = "Giá nhập:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(492, 38);
            label4.Name = "label4";
            label4.Size = new Size(113, 23);
            label4.TabIndex = 14;
            label4.Text = "Số lượng tồn:";
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(153, 34);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(308, 30);
            txtMaSP.TabIndex = 11;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(153, 77);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(308, 30);
            txtTenSP.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 80);
            label2.Name = "label2";
            label2.Size = new Size(120, 23);
            label2.TabIndex = 8;
            label2.Text = "Tên sản phẩm:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(118, 23);
            label1.TabIndex = 10;
            label1.Text = "Mã sản phẩm:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDSSanPham);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 375);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1361, 247);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách sản phẩm";
            // 
            // dgvDSSanPham
            // 
            dgvDSSanPham.AllowUserToAddRows = false;
            dgvDSSanPham.AllowUserToDeleteRows = false;
            dgvDSSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDSSanPham.Columns.AddRange(new DataGridViewColumn[] { MaSP, TenSP, TenLoai, TenHSX, SLTon, GiaNhap, GiaBan, TrangThai, HinhAnh });
            dgvDSSanPham.Dock = DockStyle.Fill;
            dgvDSSanPham.Location = new Point(3, 26);
            dgvDSSanPham.MultiSelect = false;
            dgvDSSanPham.Name = "dgvDSSanPham";
            dgvDSSanPham.RowHeadersWidth = 51;
            dgvDSSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSSanPham.Size = new Size(1355, 218);
            dgvDSSanPham.TabIndex = 0;
            dgvDSSanPham.CellClick += dgvDSSanPham_CellClick;
            dgvDSSanPham.CellFormatting += dgvDSSanPham_CellFormatting;
            // 
            // MaSP
            // 
            MaSP.DataPropertyName = "MaSP";
            MaSP.HeaderText = "Mã sản phẩm";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            // 
            // TenSP
            // 
            TenSP.DataPropertyName = "TenSP";
            TenSP.HeaderText = "Tên sản phẩm";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.HeaderText = "Phân loại";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            // 
            // TenHSX
            // 
            TenHSX.DataPropertyName = "TenHSX";
            TenHSX.HeaderText = "Hãng sản xuất";
            TenHSX.MinimumWidth = 6;
            TenHSX.Name = "TenHSX";
            // 
            // SLTon
            // 
            SLTon.DataPropertyName = "SLTon";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            SLTon.DefaultCellStyle = dataGridViewCellStyle1;
            SLTon.HeaderText = "Số lượng tồn";
            SLTon.MinimumWidth = 6;
            SLTon.Name = "SLTon";
            // 
            // GiaNhap
            // 
            GiaNhap.DataPropertyName = "GiaNhap";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            GiaNhap.DefaultCellStyle = dataGridViewCellStyle2;
            GiaNhap.HeaderText = "Giá nhập";
            GiaNhap.MinimumWidth = 6;
            GiaNhap.Name = "GiaNhap";
            // 
            // GiaBan
            // 
            GiaBan.DataPropertyName = "GiaBan";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            GiaBan.DefaultCellStyle = dataGridViewCellStyle3;
            GiaBan.HeaderText = "Giá bán";
            GiaBan.MinimumWidth = 6;
            GiaBan.Name = "GiaBan";
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            // 
            // HinhAnh
            // 
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.Resizable = DataGridViewTriState.True;
            HinhAnh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1361, 622);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "frmSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sản phẩm";
            Load += frmSanPham_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSLTon).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDSSanPham).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label9;
        private ComboBox cboHangSX;
        private Label label8;
        private ComboBox cboLoaiSP;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnThem;
        private Label label6;
        private Label label3;
        private Label label4;
        private TextBox txtMaSP;
        private TextBox txtTenSP;
        private Label label2;
        private Label label1;
        private Label label5;
        private CheckBox ckbTrangThai;
        private NumericUpDown numSLTon;
        private NumericUpDown numGiaBan;
        private NumericUpDown numGiaNhap;
        private PictureBox picHinhAnh;
        private FlowLayoutPanel flpHinhAnh;
        private GroupBox groupBox2;
        private DataGridView dgvDSSanPham;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn TenHSX;
        private DataGridViewTextBoxColumn SLTon;
        private DataGridViewTextBoxColumn GiaNhap;
        private DataGridViewTextBoxColumn GiaBan;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewImageColumn HinhAnh;
        private Button btnXoaAnh;
        private Button btnThemAnh;
    }
}