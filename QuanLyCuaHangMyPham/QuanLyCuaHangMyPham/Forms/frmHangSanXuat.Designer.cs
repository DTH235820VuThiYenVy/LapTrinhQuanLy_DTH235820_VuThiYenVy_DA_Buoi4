namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmHangSanXuat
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
            txtXuatXu = new TextBox();
            label3 = new Label();
            txtMaHSX = new TextBox();
            txtTenHSX = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox2 = new GroupBox();
            dgvHSX = new DataGridView();
            MaHSX = new DataGridViewTextBoxColumn();
            TenHSX = new DataGridViewTextBoxColumn();
            XuatXu = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHSX).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtXuatXu);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMaHSX);
            groupBox1.Controls.Add(txtTenHSX);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(876, 184);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hãng sản xuất";
            // 
            // txtXuatXu
            // 
            txtXuatXu.Location = new Point(623, 34);
            txtXuatXu.Name = "txtXuatXu";
            txtXuatXu.Size = new Size(233, 30);
            txtXuatXu.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(520, 37);
            label3.Name = "label3";
            label3.Size = new Size(72, 23);
            label3.TabIndex = 14;
            label3.Text = "Xuất xứ:";
            // 
            // txtMaHSX
            // 
            txtMaHSX.Location = new Point(193, 31);
            txtMaHSX.Name = "txtMaHSX";
            txtMaHSX.Size = new Size(233, 30);
            txtMaHSX.TabIndex = 11;
            // 
            // txtTenHSX
            // 
            txtTenHSX.Location = new Point(193, 80);
            txtTenHSX.Name = "txtTenHSX";
            txtTenHSX.Size = new Size(664, 30);
            txtTenHSX.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 80);
            label2.Name = "label2";
            label2.Size = new Size(153, 23);
            label2.TabIndex = 8;
            label2.Text = "Tên hãng sản xuất:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 38);
            label1.Name = "label1";
            label1.Size = new Size(151, 23);
            label1.TabIndex = 10;
            label1.Text = "Mã hãng sản xuất:";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(759, 137);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(623, 137);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(498, 137);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(376, 137);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(253, 137);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(134, 137);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvHSX);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 218);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(900, 300);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hãng sản xuất";
            // 
            // dgvHSX
            // 
            dgvHSX.AllowUserToAddRows = false;
            dgvHSX.AllowUserToDeleteRows = false;
            dgvHSX.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHSX.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHSX.Columns.AddRange(new DataGridViewColumn[] { MaHSX, TenHSX, XuatXu });
            dgvHSX.Dock = DockStyle.Fill;
            dgvHSX.Location = new Point(3, 26);
            dgvHSX.MultiSelect = false;
            dgvHSX.Name = "dgvHSX";
            dgvHSX.ReadOnly = true;
            dgvHSX.RowHeadersWidth = 51;
            dgvHSX.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHSX.Size = new Size(894, 271);
            dgvHSX.TabIndex = 0;
            // 
            // MaHSX
            // 
            MaHSX.DataPropertyName = "MaHSX";
            MaHSX.HeaderText = "Mã hãng sản xuất";
            MaHSX.MinimumWidth = 6;
            MaHSX.Name = "MaHSX";
            MaHSX.ReadOnly = true;
            // 
            // TenHSX
            // 
            TenHSX.DataPropertyName = "TenHSX";
            TenHSX.HeaderText = "Tên hãng sản xuất";
            TenHSX.MinimumWidth = 6;
            TenHSX.Name = "TenHSX";
            TenHSX.ReadOnly = true;
            // 
            // XuatXu
            // 
            XuatXu.DataPropertyName = "XuatXu";
            XuatXu.HeaderText = "Xuất xứ";
            XuatXu.MinimumWidth = 6;
            XuatXu.Name = "XuatXu";
            XuatXu.ReadOnly = true;
            // 
            // frmHangSanXuat
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 518);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmHangSanXuat";
            Text = "Hãng sản xuất";
            Load += frmHangSanXuat_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHSX).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtMaHSX;
        private TextBox txtTenHSX;
        private Label label2;
        private Label label1;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtXuatXu;
        private Label label3;
        private GroupBox groupBox2;
        private DataGridView dgvHSX;
        private DataGridViewTextBoxColumn MaHSX;
        private DataGridViewTextBoxColumn TenHSX;
        private DataGridViewTextBoxColumn XuatXu;
    }
}