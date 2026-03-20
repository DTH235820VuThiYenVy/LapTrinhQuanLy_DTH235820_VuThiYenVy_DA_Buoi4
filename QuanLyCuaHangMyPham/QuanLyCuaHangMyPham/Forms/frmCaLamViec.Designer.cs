namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmCaLamViec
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
            dtpGioKetThuc = new DateTimePicker();
            dtpGioBatDau = new DateTimePicker();
            txtGhiChu = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTenCa = new TextBox();
            label2 = new Label();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtMaCa = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvCaLamViec = new DataGridView();
            MaCa = new DataGridViewTextBoxColumn();
            TenCa = new DataGridViewTextBoxColumn();
            GioBatDau = new DataGridViewTextBoxColumn();
            GioKetThuc = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCaLamViec).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpGioKetThuc);
            groupBox1.Controls.Add(dtpGioBatDau);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenCa);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtMaCa);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(876, 207);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin ca làm việc";
            // 
            // dtpGioKetThuc
            // 
            dtpGioKetThuc.Format = DateTimePickerFormat.Time;
            dtpGioKetThuc.Location = new Point(541, 60);
            dtpGioKetThuc.Name = "dtpGioKetThuc";
            dtpGioKetThuc.ShowUpDown = true;
            dtpGioKetThuc.Size = new Size(275, 30);
            dtpGioKetThuc.TabIndex = 15;
            // 
            // dtpGioBatDau
            // 
            dtpGioBatDau.Format = DateTimePickerFormat.Time;
            dtpGioBatDau.Location = new Point(541, 24);
            dtpGioBatDau.Name = "dtpGioBatDau";
            dtpGioBatDau.ShowUpDown = true;
            dtpGioBatDau.Size = new Size(275, 30);
            dtpGioBatDau.TabIndex = 14;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(106, 95);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(710, 50);
            txtGhiChu.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 95);
            label5.Name = "label5";
            label5.Size = new Size(73, 23);
            label5.TabIndex = 12;
            label5.Text = "Ghi chú:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(415, 66);
            label4.Name = "label4";
            label4.Size = new Size(107, 23);
            label4.TabIndex = 11;
            label4.Text = "Giờ kết thúc:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(415, 23);
            label3.Name = "label3";
            label3.Size = new Size(104, 23);
            label3.TabIndex = 10;
            label3.Text = "Giờ bắt đầu:";
            // 
            // txtTenCa
            // 
            txtTenCa.Location = new Point(106, 59);
            txtTenCa.Name = "txtTenCa";
            txtTenCa.Size = new Size(268, 30);
            txtTenCa.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 26);
            label2.Name = "label2";
            label2.Size = new Size(60, 23);
            label2.TabIndex = 8;
            label2.Text = "Mã ca:";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(708, 151);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(572, 151);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(447, 151);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(322, 151);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(202, 151);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(83, 151);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtMaCa
            // 
            txtMaCa.Location = new Point(106, 23);
            txtMaCa.Name = "txtMaCa";
            txtMaCa.ReadOnly = true;
            txtMaCa.Size = new Size(268, 30);
            txtMaCa.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 59);
            label1.Name = "label1";
            label1.Size = new Size(62, 23);
            label1.TabIndex = 0;
            label1.Text = "Tên ca:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvCaLamViec);
            groupBox2.Location = new Point(12, 236);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(876, 270);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách ca làm việc";
            // 
            // dgvCaLamViec
            // 
            dgvCaLamViec.AllowUserToAddRows = false;
            dgvCaLamViec.AllowUserToDeleteRows = false;
            dgvCaLamViec.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCaLamViec.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCaLamViec.Columns.AddRange(new DataGridViewColumn[] { MaCa, TenCa, GioBatDau, GioKetThuc, GhiChu });
            dgvCaLamViec.Dock = DockStyle.Fill;
            dgvCaLamViec.Location = new Point(3, 26);
            dgvCaLamViec.MultiSelect = false;
            dgvCaLamViec.Name = "dgvCaLamViec";
            dgvCaLamViec.RowHeadersWidth = 51;
            dgvCaLamViec.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCaLamViec.Size = new Size(870, 241);
            dgvCaLamViec.TabIndex = 0;
            // 
            // MaCa
            // 
            MaCa.DataPropertyName = "MaCa";
            MaCa.HeaderText = "Mã ca";
            MaCa.MinimumWidth = 6;
            MaCa.Name = "MaCa";
            // 
            // TenCa
            // 
            TenCa.DataPropertyName = "TenCa";
            TenCa.HeaderText = "Tên ca";
            TenCa.MinimumWidth = 6;
            TenCa.Name = "TenCa";
            // 
            // GioBatDau
            // 
            GioBatDau.DataPropertyName = "GioBatDau";
            GioBatDau.HeaderText = "Giờ bắt đầu";
            GioBatDau.MinimumWidth = 6;
            GioBatDau.Name = "GioBatDau";
            // 
            // GioKetThuc
            // 
            GioKetThuc.DataPropertyName = "GioKetThuc";
            GioKetThuc.HeaderText = "Giờ kết thúc";
            GioKetThuc.MinimumWidth = 6;
            GioKetThuc.Name = "GioKetThuc";
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            // 
            // frmCaLamViec
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 518);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "frmCaLamViec";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ca làm việc";
            Load += frmCaLamViec_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCaLamViec).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtMaCa;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dgvCaLamViec;
        private TextBox txtTenCa;
        private Label label2;
        private TextBox txtGhiChu;
        private Label label5;
        private Label label4;
        private Label label3;
        private DateTimePicker dtpGioKetThuc;
        private DateTimePicker dtpGioBatDau;
        private DataGridViewTextBoxColumn MaCa;
        private DataGridViewTextBoxColumn TenCa;
        private DataGridViewTextBoxColumn GioBatDau;
        private DataGridViewTextBoxColumn GioKetThuc;
        private DataGridViewTextBoxColumn GhiChu;
    }
}