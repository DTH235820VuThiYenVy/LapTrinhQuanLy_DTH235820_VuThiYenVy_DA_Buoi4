namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmPhanCa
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
            cboTenCa = new ComboBox();
            cboHoTenNV = new ComboBox();
            label2 = new Label();
            dtpNgayLam = new DateTimePicker();
            txtGhiChu = new TextBox();
            label5 = new Label();
            label3 = new Label();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvDSPhanCa = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTenNV = new DataGridViewTextBoxColumn();
            TenCa = new DataGridViewTextBoxColumn();
            NgayLam = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            btnTimKiem = new Button();
            textBox1 = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSPhanCa).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTenCa);
            groupBox1.Controls.Add(cboHoTenNV);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dtpNgayLam);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(876, 214);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lịch làm việc";
            // 
            // cboTenCa
            // 
            cboTenCa.FormattingEnabled = true;
            cboTenCa.Location = new Point(148, 79);
            cboTenCa.Name = "cboTenCa";
            cboTenCa.Size = new Size(269, 31);
            cboTenCa.TabIndex = 17;
            // 
            // cboHoTenNV
            // 
            cboHoTenNV.FormattingEnabled = true;
            cboHoTenNV.Location = new Point(148, 42);
            cboHoTenNV.Name = "cboHoTenNV";
            cboHoTenNV.Size = new Size(269, 31);
            cboHoTenNV.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 75);
            label2.Name = "label2";
            label2.Size = new Size(67, 23);
            label2.TabIndex = 15;
            label2.Text = "Ca làm:";
            // 
            // dtpNgayLam
            // 
            dtpNgayLam.Format = DateTimePickerFormat.Short;
            dtpNgayLam.Location = new Point(551, 36);
            dtpNgayLam.Name = "dtpNgayLam";
            dtpNgayLam.ShowUpDown = true;
            dtpNgayLam.Size = new Size(275, 30);
            dtpNgayLam.TabIndex = 14;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(148, 116);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(678, 50);
            txtGhiChu.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 114);
            label5.Name = "label5";
            label5.Size = new Size(73, 23);
            label5.TabIndex = 12;
            label5.Text = "Ghi chú:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(457, 39);
            label3.Name = "label3";
            label3.Size = new Size(87, 23);
            label3.TabIndex = 10;
            label3.Text = "Ngày làm:";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(718, 176);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(582, 176);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(457, 176);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(332, 176);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(212, 176);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(93, 176);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 41);
            label1.Name = "label1";
            label1.Size = new Size(88, 23);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDSPhanCa);
            groupBox2.Location = new Point(13, 294);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(875, 212);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách phân ca";
            // 
            // dgvDSPhanCa
            // 
            dgvDSPhanCa.AllowUserToAddRows = false;
            dgvDSPhanCa.AllowUserToDeleteRows = false;
            dgvDSPhanCa.AllowUserToOrderColumns = true;
            dgvDSPhanCa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDSPhanCa.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTenNV, TenCa, NgayLam, GhiChu });
            dgvDSPhanCa.Dock = DockStyle.Fill;
            dgvDSPhanCa.Location = new Point(3, 26);
            dgvDSPhanCa.Name = "dgvDSPhanCa";
            dgvDSPhanCa.ReadOnly = true;
            dgvDSPhanCa.RowHeadersWidth = 51;
            dgvDSPhanCa.Size = new Size(869, 183);
            dgvDSPhanCa.TabIndex = 0;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Mã nhân viên";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            MaNV.Width = 125;
            // 
            // HoTenNV
            // 
            HoTenNV.DataPropertyName = "HoTenNV";
            HoTenNV.HeaderText = "Họ tên";
            HoTenNV.MinimumWidth = 6;
            HoTenNV.Name = "HoTenNV";
            HoTenNV.ReadOnly = true;
            HoTenNV.Width = 125;
            // 
            // TenCa
            // 
            TenCa.DataPropertyName = "TenCa";
            TenCa.HeaderText = "Tên ca";
            TenCa.MinimumWidth = 6;
            TenCa.Name = "TenCa";
            TenCa.ReadOnly = true;
            TenCa.Width = 125;
            // 
            // NgayLam
            // 
            NgayLam.DataPropertyName = "NgayLam";
            NgayLam.HeaderText = "Ngày làm";
            NgayLam.MinimumWidth = 6;
            NgayLam.Name = "NgayLam";
            NgayLam.ReadOnly = true;
            NgayLam.Width = 125;
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            GhiChu.Width = 125;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(16, 244);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 3;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(141, 245);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(744, 30);
            textBox1.TabIndex = 4;
            // 
            // frmPhanCa
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 518);
            Controls.Add(textBox1);
            Controls.Add(btnTimKiem);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "frmPhanCa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phân ca";
            Load += frmPhanCa_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDSPhanCa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpNgayLam;
        private TextBox txtGhiChu;
        private Label label5;
        private Label label3;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label1;
        private ComboBox cboTenCa;
        private ComboBox cboHoTenNV;
        private Label label2;
        private GroupBox groupBox2;
        private DataGridView dgvDSPhanCa;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTenNV;
        private DataGridViewTextBoxColumn TenCa;
        private DataGridViewTextBoxColumn NgayLam;
        private DataGridViewTextBoxColumn GhiChu;
        private Button btnTimKiem;
        private TextBox textBox1;
    }
}