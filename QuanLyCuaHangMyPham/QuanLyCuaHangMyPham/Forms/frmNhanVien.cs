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
    public partial class frmNhanVien : Form
    {

        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private bool _xuLyThem = false;
        private string _maNV = "";
        private CoGianGiaoDien _hoTroCoGianForm;
        public frmNhanVien()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);
        }

        /*public void LayChucVuVaoComboBox()
        {
            // Sinh viên tự code dựa vào bài cũ
            cboChucVu.DataSource = _context.ChucVu.ToList();
            cboChucVu.ValueMember = "ID";
            cboChucVu.DisplayMember = "TenChucVu";
        }*/

        public void LayChucVuVaoComboBox()
        {

            /*var dsChucVu = _context.TaiKhoan
                                  .Select(tk => tk.QuyenHan)
                                  .Where(q => q != null && q != "")
                                  .Distinct()
                                  .ToList();

            cboChucVu.DataSource = dsChucVu;*/

            // Lấy danh sách các quyền hạn đang có trong bảng Tài khoản
            var dsChucVu = _context.TaiKhoan
                                  .Select(tk => tk.QuyenHan)
                                  .Where(q => q != null && q != "")
                                  .Distinct() // Quan trọng: Để không bị trùng lặp chức vụ
                                  .ToList();

            // bảng TaiKhoan đang trống thì nạp vô
            if (dsChucVu.Count == 0)
            {
                dsChucVu = new List<string> { "Chủ cửa hàng", "Quản lý", "Nhân viên bán hàng", "Nhân viên kho" };
            }

            cboChucVu.DataSource = dsChucVu;
            cboChucVu.SelectedIndex = -1; // Mặc định không chọn cái nào
        }

        public void LayLuongCoBanVaoComboBox()
        {
            // Lấy danh sách lương cơ bản từ bảng Nhân Viên, bỏ trùng lặp
            var dsLuong = _context.NhanVien
                                  .Select(nv => nv.LuongCoBan)
                                  .Where(l => l != null)
                                  .Distinct()
                                  .ToList();
            cboLuongCoBan.DataSource = dsLuong;
        }
        private void BatTatChucNang(bool giaTri)
        {
            txtHoTenNV.Enabled = giaTri;
            txtSDT.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtEmail.Enabled = giaTri;
            cboChucVu.Enabled = giaTri;
            cboLuongCoBan.Enabled = giaTri;
            dtpNgaySinh.Enabled = giaTri;
            dtpNgayVao.Enabled = giaTri;

            txtMaNV.Enabled = false; // Mã tự sinh luôn khóa

            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void TaiDuLieuLenBang()
        {
            _context = new QLCHMPDbContext(); // Làm mới kết nối
            var ds = _context.NhanVien.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ds;

            dgvDSNhanVien.AutoGenerateColumns = false; // Chặn Grid tự ý thêm cột
            dgvDSNhanVien.DataSource = bindingSource;

            // Xóa Binding cũ
            txtMaNV.DataBindings.Clear();
            txtHoTenNV.DataBindings.Clear();
            txtSDT.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            txtEmail.DataBindings.Clear();
            cboChucVu.DataBindings.Clear();
            cboLuongCoBan.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Clear();
            dtpNgayVao.DataBindings.Clear();

            // Binding mới
            txtMaNV.DataBindings.Add("Text", bindingSource, "MaNV", false, DataSourceUpdateMode.Never);
            txtHoTenNV.DataBindings.Add("Text", bindingSource, "HoTenNV", false, DataSourceUpdateMode.Never);
            txtSDT.DataBindings.Add("Text", bindingSource, "SDT", false, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);
            txtEmail.DataBindings.Add("Text", bindingSource, "Email", false, DataSourceUpdateMode.Never);
            cboChucVu.DataBindings.Add("Text", bindingSource, "ChucVu", false, DataSourceUpdateMode.Never);
            cboLuongCoBan.DataBindings.Add("Text", bindingSource, "LuongCoBan", false, DataSourceUpdateMode.Never);

            dtpNgaySinh.DataBindings.Add("Value", bindingSource, "NgaySinh", true, DataSourceUpdateMode.Never);
            dtpNgayVao.DataBindings.Add("Value", bindingSource, "NgayVao", true, DataSourceUpdateMode.Never);

            dgvDSNhanVien.DataSource = bindingSource;

            dgvDSNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDSNhanVien.Columns["NgayVao"].DefaultCellStyle.Format = "dd/MM/yyyy";

            BatTatChucNang(false);
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {

            TaiDuLieuLenBang();
            LayChucVuVaoComboBox();
            LayLuongCoBanVaoComboBox();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng
            txtHoTenNV.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            cboChucVu.SelectedIndex = -1;
            cboLuongCoBan.SelectedIndex = -1;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgayVao.Value = DateTime.Now;

            // Sinh mã tự động NV001
            var dsMa = _context.NhanVien.Select(n => n.MaNV).ToList();
            txtMaNV.Text = SinhMaTuDong.TuSinhMa(dsMa, "MaNV", "NV", 3);
            txtHoTenNV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDSNhanVien.CurrentRow == null) return;
            _xuLyThem = false;
            BatTatChucNang(true);
            _maNV = dgvDSNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDSNhanVien.CurrentRow == null) return;
            if (MessageBox.Show("Xác nhận xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _maNV = dgvDSNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();
                var nv = _context.NhanVien.Find(_maNV);
                if (nv != null)
                {
                    _context.NhanVien.Remove(nv);
                    _context.SaveChanges();

                    // Clear form
                    txtMaNV.Clear();
                    txtHoTenNV.Clear();
                    TaiDuLieuLenBang();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra ràng buộc 
            if (string.IsNullOrWhiteSpace(txtHoTenNV.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và SĐT nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra năm sinh
            if (dtpNgaySinh.Value.Year >= DateTime.Now.Year - 15) // Ít nhất phải 15 tuổi
            {
                MessageBox.Show("Ngày sinh không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sdt = txtSDT.Text.Trim();
            // Kiểm tra: Phải là số, bắt đầu bằng số 0, đủ 10 chữ số
            if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^0[0-9]{9}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! (Phải có 10 chữ số và bắt đầu bằng số 0)", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus();
                return;
            }

            //EMAIL (Nếu người dùng có nhập thì mới kiểm tra
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(txtEmail.Text);
                    if (addr.Address != txtEmail.Text.Trim()) throw new Exception();
                }
                catch
                {
                    MessageBox.Show("Định dạng Email không hợp lệ! (Ví dụ: abc@gmail.com)", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmail.Focus();
                    return;
                }
            }

            // Kiểm tra chức vụ
            if (cboChucVu.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
            if (tuoi < 18)
            {
                MessageBox.Show("Nhân viên phải từ 18 tuổi trở lên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_xuLyThem)
                {
                    // Kiểm tra trùng SĐT 
                    if (_context.NhanVien.Any(n => n.SDT == sdt))
                    {
                        MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Khởi tạo đối tượng Nhân viên
                    NhanVien nv = new NhanVien
                    {
                        MaNV = txtMaNV.Text,
                        HoTenNV = txtHoTenNV.Text.Trim(),
                        SDT = sdt,
                        DiaChi = txtDiaChi.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        ChucVu = cboChucVu.Text,
                        LuongCoBan = decimal.Parse(cboLuongCoBan.Text),
                        NgaySinh = dtpNgaySinh.Value,
                        NgayVao = dtpNgayVao.Value,
                        GioiTinh = "Nữ"
                    };
                    _context.NhanVien.Add(nv);

                    // Lưu nhân viên trước để xác lập MaNV trong hệ thống
                    _context.SaveChanges();

                    // Sau khi NV đã lưu xong -> tạo Tài khoản
                    TaiKhoan tk = new TaiKhoan
                    {
                        TenDangNhap = nv.MaNV,
                        MatKhau = "123", // Mật khẩu mặc định
                        QuyenHan = nv.ChucVu,
                        MaNV = nv.MaNV
                    };
                    _context.TaiKhoan.Add(tk);

                    // Lưu lần 2 cho bảng Tài khoản
                    _context.SaveChanges();
                }
                else
                {
                    // Chế độ Sửa (Chỉ cần Save 1 lần vì MaNV đã tồn tại sẵn)
                    var nv = _context.NhanVien.Find(_maNV);
                    if (nv != null)
                    {
                        nv.HoTenNV = txtHoTenNV.Text.Trim();
                        nv.SDT = sdt;
                        nv.DiaChi = txtDiaChi.Text.Trim();
                        nv.Email = txtEmail.Text.Trim();
                        nv.ChucVu = cboChucVu.Text;
                        nv.LuongCoBan = decimal.Parse(cboLuongCoBan.Text);
                        nv.NgaySinh = dtpNgaySinh.Value;
                        nv.NgayVao = dtpNgayVao.Value;

                        _context.SaveChanges();
                    }
                }

                TaiDuLieuLenBang();
                MessageBox.Show("Đã lưu dữ liệu và khởi tạo tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi hệ thống: " + msg, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            _xuLyThem = false;
            TaiDuLieuLenBang();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và phím xóa (backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cboChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboChucVu.SelectedIndex != -1 && btnLuu.Enabled == true)
            {
                string cv = cboChucVu.Text;
                cboLuongCoBan.Enabled = true;

                switch (cv)
                {
                    case "Chủ cửa hàng":
                        cboLuongCoBan.Text = "0";
                        cboLuongCoBan.Enabled = false; // Sếp không cần lương
                        break;
                    case "Quản lý":
                        cboLuongCoBan.Text = "500000";
                        break;
                    case "Nhân viên bán hàng":
                        cboLuongCoBan.Text = "300000";
                        break;
                    case "Nhân viên kho":
                        cboLuongCoBan.Text = "250000";
                        break;
                    default:
                        cboLuongCoBan.Text = "200000"; // Mức lương mặc định cho các quyền khác
                        break;
                }
            }
        }
    }
}
