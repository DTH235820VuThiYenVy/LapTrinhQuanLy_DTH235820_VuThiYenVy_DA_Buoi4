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
    public partial class frmKhachHang : Form
    {
        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private bool _xuLyThem = false;
        private string _maKH = "";
        private CoGianGiaoDien _hoTroCoGianForm;
        public frmKhachHang()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);
        }

        private void BatTatChucNang(bool giaTri)
        {
            txtHoTenKH.Enabled = giaTri;
            txtSDT.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            dtpNgaySinh.Enabled = giaTri;
            txtDiemTichLuy.Enabled = giaTri;

            txtMaKH.Enabled = false; // Mã tự sinh luôn khóa

            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        // --- HÀM TẢI DỮ LIỆU VÀ BINDING ---
        private void TaiDuLieuLenBang()
        {
            var ds = _context.KhachHang.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ds;

            // Xóa sạch Binding cũ
            txtMaKH.DataBindings.Clear();
            txtHoTenKH.DataBindings.Clear();
            txtSDT.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            txtDiemTichLuy.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Clear();

            // Thiết lập Binding mới (Không cập nhật tức thì để tránh lỗi dữ liệu)
            txtMaKH.DataBindings.Add("Text", bindingSource, "MaKH", false, DataSourceUpdateMode.Never);
            txtHoTenKH.DataBindings.Add("Text", bindingSource, "HoTenKH", false, DataSourceUpdateMode.Never);
            txtSDT.DataBindings.Add("Text", bindingSource, "SDT", false, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);
            txtDiemTichLuy.DataBindings.Add("Text", bindingSource, "DiemTichLuy", false, DataSourceUpdateMode.Never);

            dtpNgaySinh.DataBindings.Add("Value", bindingSource, "NgaySinh", true, DataSourceUpdateMode.Never);

            dgvDSKhachHang.DataSource = bindingSource;
            BatTatChucNang(false);
        }
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            TaiDuLieuLenBang();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng để nhập mới
            txtHoTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtDiemTichLuy.Text = "0"; // Mặc định khách mới có 0 điểm
            dtpNgaySinh.Value = DateTime.Now;

            // Sinh mã tự động KH001
            var dsMa = _context.KhachHang.Select(k => k.MaKH).ToList();
            txtMaKH.Text = SinhMaTuDong.TuSinhMa(dsMa, "MaKH", "KH", 3);

            txtHoTenKH.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDSKhachHang.CurrentRow == null) return;
            _xuLyThem = false;
            BatTatChucNang(true);
            _maKH = dgvDSKhachHang.CurrentRow.Cells["MaKH"].Value.ToString();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTenKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sdt = txtSDT.Text.Trim();
            if (sdt.Length != 10 || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Vui lòng nhập đủ 10 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus();
                return;
            }

            // Năm sinh không được lớn hơn hoặc bằng năm hiện tại
            if (dtpNgaySinh.Value.Year >= DateTime.Now.Year)
            {
                MessageBox.Show("Năm sinh không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpNgaySinh.Focus();
                return;
            }

            string sdtMoi = txtSDT.Text.Trim();
            // Số điện thoại không được trùng
            // Nếu thêm mới: check toàn bảng. Nếu sửa: check toàn bảng trừ chính nó
            bool trungSDT = _context.KhachHang.Any(kh => kh.SDT == sdtMoi && (_xuLyThem || kh.MaKH != _maKH));
            if (trungSDT)
            {
                MessageBox.Show("Số điện thoại này đã thuộc về khách hàng khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus();
                return;
            }

            try
            {
                if (_xuLyThem)
                {
                    KhachHang kh = new KhachHang
                    {
                        MaKH = txtMaKH.Text,
                        HoTenKH = txtHoTenKH.Text,
                        SDT = txtSDT.Text,
                        DiaChi = txtDiaChi.Text,
                        DiemTichLuy = int.Parse(txtDiemTichLuy.Text),
                        NgaySinh = dtpNgaySinh.Value
                    };
                    _context.KhachHang.Add(kh);
                }
                else
                {
                    var kh = _context.KhachHang.Find(_maKH);
                    if (kh != null)
                    {
                        kh.HoTenKH = txtHoTenKH.Text;
                        kh.SDT = txtSDT.Text;
                        kh.DiaChi = txtDiaChi.Text;
                        kh.DiemTichLuy = int.Parse(txtDiemTichLuy.Text);
                        kh.NgaySinh = dtpNgaySinh.Value;
                    }
                }
                _context.SaveChanges();
                TaiDuLieuLenBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDSKhachHang.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _maKH = dgvDSKhachHang.CurrentRow.Cells["MaKH"].Value.ToString();
                var kh = _context.KhachHang.Find(_maKH);
                if (kh != null)
                {
                    _context.KhachHang.Remove(kh);
                    _context.SaveChanges();

                    txtMaKH.Clear();
                    txtHoTenKH.Clear();
                    txtSDT.Clear();
                    txtDiaChi.Clear();
                    txtDiemTichLuy.Clear();
                    dtpNgaySinh.Value = DateTime.Now; // Đưa ngày về hiện tại

                    TaiDuLieuLenBang();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            _xuLyThem = false;
            TaiDuLieuLenBang();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult thoat= MessageBox.Show("Bạn chắc chắn muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
