using QuanLyCuaHangMyPham.Data;
using QuanLyCuaHangMyPham.TienIch;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangMyPham.Forms
{
    public partial class frmLoaiSanPham : Form
    {
        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private bool _xuLyThem = false;
        private string _maLoai; // Dùng để lưu mã Loại SP khi Sửa/Xóa
        private CoGianGiaoDien _hoTroCoGianForm;


        public frmLoaiSanPham()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);

        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtTenLoai.Enabled = giaTri;
            txtMaLoai.Enabled= false; // Mã loại tự sinh, không dc sửa

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void TaiDuLieuLenBang()
        {
            // 1. Lấy danh sách Loại sản phẩm từ CSDL 
            List<LoaiSanPham> lsp = _context.LoaiSanPham.ToList();

            // 2. Thiết lập BindingSource để đồng bộ hóa dữ liệu 
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = lsp;

            // 3. Xóa các liên kết cũ để tránh lỗi chồng chéo 
            txtMaLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Clear();

            // 4. Thiết lập DataBindings cho các TextBox 
            txtMaLoai.DataBindings.Add("Text", bindingSource, "MaLoai", false, DataSourceUpdateMode.Never);
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoai", false, DataSourceUpdateMode.Never);

            // 5. Đổ dữ liệu lên lưới hiển thị [cite: 334]
            dgvLoaiSanPham.DataSource = bindingSource;
            BatTatChucNang(false);
        }


        private void frmLoaiSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            TaiDuLieuLenBang();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _xuLyThem = true;
            BatTatChucNang(true);
            txtTenLoai.Clear();
            txtTenLoai.Focus();

            var dsMa = _context.LoaiSanPham.Select(c => c.MaLoai).ToList();
            txtMaLoai.Text = SinhMaTuDong.TuSinhMa(dsMa, "MaLoai", "LSP", 3);
            txtMaLoai.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvLoaiSanPham.CurrentRow == null) return;
            _xuLyThem = false;
            BatTatChucNang(true);
            _maLoai = Convert.ToString(dgvLoaiSanPham.CurrentRow.Cells["MaLoai"].Value); // Lấy mã để sửa 
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_xuLyThem) // Trường hợp thêm mới 
            {
                LoaiSanPham lsp = new LoaiSanPham 
                {
                    TenLoai = txtTenLoai.Text,
                    MaLoai = txtMaLoai.Text
                };
                _context.LoaiSanPham.Add(lsp);
            }
            else // Trường hợp sửa 
            {
                var lsp = _context.LoaiSanPham.Find(_maLoai);
                if (lsp != null)
                {
                    lsp.TenLoai = txtTenLoai.Text;
                    _context.LoaiSanPham.Update(lsp);
                }
            }
            _context.SaveChanges();
            TaiDuLieuLenBang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLoaiSanPham.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa loại sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _maLoai = Convert.ToString(dgvLoaiSanPham.CurrentRow.Cells["MaLoai"].Value);
                var lsp = _context.LoaiSanPham.Find(_maLoai);
                if (lsp != null)
                {
                    _context.LoaiSanPham.Remove(lsp);
                    _context.SaveChanges();
                    TaiDuLieuLenBang();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show("Bạn chắc chắn muốn hủy bỏ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ketQua == DialogResult.Yes)
            {
                _xuLyThem = false;
                TaiDuLieuLenBang();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn chắc chắn muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
