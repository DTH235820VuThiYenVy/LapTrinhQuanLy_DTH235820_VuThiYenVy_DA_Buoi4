using QuanLyCuaHangMyPham.Data;
using QuanLyCuaHangMyPham.TienIch;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangMyPham.Forms
{
    public partial class frmHangSanXuat : Form
    {
        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private bool _xuLyThem = false;
        private string _maHSX; // Dùng để lưu mã Loại SP khi Sửa/Xóa
        private CoGianGiaoDien _hoTroCoGianForm;
        public frmHangSanXuat()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtTenHSX.Enabled = giaTri;
            txtMaHSX.Enabled = false; // Mã loại tự sinh, không dc sửa
            txtXuatXu.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void TaiDuLieuLenBang()
        {
            // 1. Lấy danh sách Loại sản phẩm từ CSDL 
            List<HangSanXuat> hsx = _context.HangSanXuat.ToList();

            // 2. Thiết lập BindingSource để đồng bộ hóa dữ liệu 
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = hsx;

            // 3. Xóa các liên kết cũ để tránh lỗi chồng chéo 
            txtMaHSX.DataBindings.Clear();
            txtTenHSX.DataBindings.Clear();
            txtXuatXu.DataBindings.Clear();

            // 4. Thiết lập DataBindings cho các TextBox 
            txtMaHSX.DataBindings.Add("Text", bindingSource, "MaHSX", false, DataSourceUpdateMode.Never);
            txtTenHSX.DataBindings.Add("Text", bindingSource, "TenHSX", false, DataSourceUpdateMode.Never);
            txtXuatXu.DataBindings.Add("Text", bindingSource, "XuatXu", false, DataSourceUpdateMode.Never);

            // 5. Đổ dữ liệu lên lưới hiển thị
            dgvHSX.DataSource = bindingSource;
            BatTatChucNang(false);
        }
        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            TaiDuLieuLenBang();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _xuLyThem = true;
            BatTatChucNang(true);
            txtTenHSX.Clear();
            txtXuatXu.Clear();
            txtTenHSX.Focus();


            var dsMa = _context.HangSanXuat.Select(c => c.MaHSX).ToList();
            txtMaHSX.Text = SinhMaTuDong.TuSinhMa(dsMa, "MaHSX", "HSX", 3);
            txtMaHSX.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHSX.CurrentRow == null) return;
            _xuLyThem = false;
            BatTatChucNang(true);
            _maHSX = Convert.ToString(dgvHSX.CurrentRow.Cells["MaHSX"].Value); // Lấy mã để sửa
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHSX.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hãng sản xuất!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_xuLyThem) // Trường hợp thêm mới 
            {
                HangSanXuat hsx = new HangSanXuat
                {
                    TenHSX = txtTenHSX.Text,
                    MaHSX = txtMaHSX.Text,
                    XuatXu = txtXuatXu.Text
                };
                _context.HangSanXuat.Add(hsx);
            }
            else // Trường hợp sửa 
            {
                var hsx = _context.HangSanXuat.Find(_maHSX);
                if (hsx != null)
                {
                    hsx.TenHSX = txtTenHSX.Text;
                    hsx.XuatXu = txtXuatXu.Text;
                    _context.HangSanXuat.Update(hsx);
                }
            }
            _context.SaveChanges();
            TaiDuLieuLenBang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHSX.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa hãng sản xuất này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _maHSX = Convert.ToString(dgvHSX.CurrentRow.Cells["MaHSX"].Value);
                var hsx = _context.HangSanXuat.Find(_maHSX);
                if (hsx != null)
                {
                    _context.HangSanXuat.Remove(hsx);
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
