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
    public partial class frmSanPham : Form
    {
        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private bool _xuLyThem = false;
        private List<string> _listPaths = new List<string>(); // Danh sách đường dẫn ảnh tạm
        private CoGianGiaoDien _hoTroCoGianForm;
        private string _maSP = "";
        private string _pathHienTai = "";
        public frmSanPham()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);
        }

        private void BatTatChucNang(bool giaTri)
        {
            txtTenSP.Enabled = giaTri;
            cboLoaiSP.Enabled = giaTri;
            cboHangSX.Enabled = giaTri;
            numSLTon.Enabled = giaTri;
            numGiaNhap.Enabled = giaTri;
            numGiaBan.Enabled = giaTri;
            ckbTrangThai.Enabled = giaTri;
            btnThemAnh.Enabled = giaTri;

            txtMaSP.Enabled = false; // Mã tự sinh luôn khóa

            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void LayDuLieuVaoComboBox()
        {
            cboLoaiSP.DataSource = _context.LoaiSanPham.ToList();
            cboLoaiSP.DisplayMember = "TenLoai";
            cboLoaiSP.ValueMember = "MaLoai";
            cboLoaiSP.SelectedIndex = -1;

            cboHangSX.DataSource = _context.HangSanXuat.ToList();
            cboHangSX.DisplayMember = "TenHSX";
            cboHangSX.ValueMember = "MaHSX";
            cboHangSX.SelectedIndex = -1;
        }
        private void TaiDuLieuLenBang()
        {
            _context = new QLCHMPDbContext(); // Làm mới kết nối
            var ds = _context.SanPham.Select(p => new
            {
                p.MaSP,
                p.TenSP,
                TenLoai = p.LoaiSanPham.TenLoai,
                TenHSX = p.HangSanXuat.TenHSX,
                p.SLTon,
                p.GiaNhap,
                p.GiaBan,
                TrangThai = p.TrangThai ? "Đang kinh doanh" : "Ngừng kinh doanh",
                p.HinhAnh
            }).ToList();

            dgvDSSanPham.DataSource = ds;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            TaiDuLieuLenBang();

            LayDuLieuVaoComboBox();

            BatTatChucNang(false);

        }

        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Multiselect = true, Filter = "Image Files|*.jpg;*.png;*.jpeg" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string path in ofd.FileNames) //  đường dẫn ảnh
                {
                    if (!_listPaths.Contains(path))
                    {
                        _listPaths.Add(path);
                        PictureBox pic = new PictureBox { Size = new Size(65, 65), SizeMode = PictureBoxSizeMode.Zoom, Image = Image.FromFile(path), Cursor = Cursors.Hand };

                        // Khi click vào ảnh nhỏ mới thêm
                        pic.Click += (s, ev) => {
                            picHinhAnh.Image = pic.Image;
                            _pathHienTai = path; 
                        };
                        flpHinhAnh.Controls.Add(pic);
                    }
                }
                // Sau khi chọn xong, tự động ghim tấm cuối cùng hoặc tấm đầu tiên vào màn hình to
                if (ofd.FileNames.Length > 0)
                {
                    _pathHienTai = ofd.FileNames[0];
                    picHinhAnh.Image = Image.FromFile(_pathHienTai);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _xuLyThem = true;
            BatTatChucNang(true);

            txtMaSP.Clear();
            txtTenSP.Clear();
            numSLTon.Value = numGiaNhap.Value = numGiaBan.Value = 0;
            flpHinhAnh.Controls.Clear();
            _listPaths.Clear();
            picHinhAnh.Image = null;

            // Lấy danh sách tất cả các mã đang có trong Database
            var dsMaHienTai = _context.SanPham.Select(s => s.MaSP).ToList();
            txtMaSP.Text = SinhMaTuDong.TuSinhMa(dsMaHienTai, "MaSP", "SP", 3);

            txtTenSP.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maSP))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo");
                return;
            }
            _xuLyThem = false;
            BatTatChucNang(true);
            txtTenSP.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maSP)) return;

            if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {_maSP}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var sp = _context.SanPham.Find(_maSP);
                if (sp != null)
                {
                    _context.SanPham.Remove(sp);
                    _context.SaveChanges();
                    TaiDuLieuLenBang();
                    _maSP = "";

                    // Clear form
                    txtMaSP.Clear();
                    txtTenSP.Clear();
                    numSLTon.Value = numGiaNhap.Value = numGiaBan.Value = 0;
                    flpHinhAnh.Controls.Clear();
                    _listPaths.Clear();
                    picHinhAnh.Image = null;

                    txtMaSP.Focus();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiSP.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSX.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSP.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSLTon.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numGiaNhap.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numGiaBan.Value <= 0)
                MessageBox.Show("Đơn giá bán phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            // --- RÀNG BUỘC DỮ LIỆU ---
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Mã sản phẩm không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Tên sản phẩm không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            

            try
            {
                if (_xuLyThem) 
                {
                    if (_context.SanPham.Any(s => s.MaSP == txtMaSP.Text.Trim()))
                    {
                        MessageBox.Show("Mã sản phẩm đã tồn tại!", "Lỗi");
                        return;
                    }

                    SanPham sp = new SanPham
                    {
                        MaSP = txtMaSP.Text.Trim(),
                        TenSP = txtTenSP.Text.Trim(),
                        MaLoai = cboLoaiSP.SelectedValue.ToString(),
                        MaHSX = cboHangSX.SelectedValue.ToString(),
                        SLTon = (int)numSLTon.Value,
                        GiaNhap = numGiaNhap.Value,
                        GiaBan = numGiaBan.Value,
                        TrangThai = ckbTrangThai.Checked,
                        HinhAnh = string.Join(",", _listPaths)
                    };
                    _context.SanPham.Add(sp);
                }
                else 
                {
                    var sp = _context.SanPham.Find(_maSP); 
                    if (sp != null)
                    {
                        sp.TenSP = txtTenSP.Text.Trim();
                        sp.MaLoai = cboLoaiSP.SelectedValue.ToString();
                        sp.MaHSX = cboHangSX.SelectedValue.ToString();
                        sp.SLTon = (int)numSLTon.Value;
                        sp.GiaNhap = numGiaNhap.Value;
                        sp.GiaBan = numGiaBan.Value;
                        sp.TrangThai = ckbTrangThai.Checked;
                        sp.HinhAnh = string.Join(",", _listPaths);
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Lưu thành công!", "Thông báo");
                TaiDuLieuLenBang();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDSSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BatTatChucNang(false);

            try
            {
                var row = dgvDSSanPham.Rows[e.RowIndex];
                _maSP = row.Cells["MaSP"].Value?.ToString() ?? "";

                txtMaSP.Text = _maSP;
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString() ?? "";

                cboLoaiSP.Text = row.Cells["TenLoai"].Value?.ToString();
                cboHangSX.Text = row.Cells["TenHSX"].Value?.ToString();

                numSLTon.Value = Convert.ToDecimal(row.Cells["SLTon"].Value ?? 0);
                numGiaNhap.Value = Convert.ToDecimal(row.Cells["GiaNhap"].Value ?? 0);
                numGiaBan.Value = Convert.ToDecimal(row.Cells["GiaBan"].Value ?? 0);

                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
                ckbTrangThai.Checked = (trangThai == "Đang kinh doanh");


                flpHinhAnh.Controls.Clear();
                picHinhAnh.Image = null; // Xóa ảnh cũ đi trước
                _listPaths.Clear();

                string fullPath = row.Cells["HinhAnh"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(fullPath))
                {
                    _listPaths = fullPath.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    foreach (var p in _listPaths)
                    {
                        if (File.Exists(p))
                        {
                            PictureBox picSmall = new PictureBox { Size = new Size(65, 65), SizeMode = PictureBoxSizeMode.Zoom, Image = Image.FromFile(p), Cursor = Cursors.Hand };
                            picSmall.Click += (s, ev) => {
                                picHinhAnh.Image = picSmall.Image;
                                _pathHienTai = p;
                            };
                            flpHinhAnh.Controls.Add(picSmall);
                        }
                    }
                    if (_listPaths.Count > 0 && File.Exists(_listPaths[0]))
                    {
                        _pathHienTai = _listPaths[0];
                        picHinhAnh.Image = Image.FromFile(_pathHienTai);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message);
            }
        }

        private void dgvDSSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDSSanPham.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string pathStr = e.Value.ToString();
                // Lấy tấm ảnh đầu tiên trong chuỗi dấu phẩy
                string firstPath = pathStr.Split(',')[0];

                if (System.IO.File.Exists(firstPath))
                {
                    e.Value = Image.FromFile(firstPath); // Biến chuỗi thành Ảnh thật
                }
                else
                {
                    e.Value = null; // Hoặc một tấm ảnh mặc định "No Image"
                }
            }
        }

        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có ảnh nào đang hiển thị để xóa không
            if (picHinhAnh.Image == null || _listPaths.Count == 0)
            {
                MessageBox.Show("Không có ảnh nào để xóa!", "Thông báo");
                return;
            }

            // Xác nhận xóa cho chắc ăn
            if (MessageBox.Show("Bạn có muốn xóa ảnh đang chọn này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Tìm đường dẫn của ảnh đang hiển thị trong PictureBox to
                // Vì mỗi khi click ảnh nhỏ, đã gán Image cho picHinhAnh
                // tìm cái Image đó tương ứng với Path nào trong _listPaths

                string pathCanXoa = "";

                foreach (var path in _listPaths)
                {
                    // so sánh file name hoặc dùng Tag
                    // logic: ảnh đang hiện ở picHinhAnh là tấm mình muốn bỏ
                    // Để chính xác nhất, lưu Path đang chọn vào 1 biến toàn cục
                    // xóa theo cơ chế "Xóa tấm đang xem":

                    // Nếu muốn xóa tấm hiện tại, cần biết index của nó.
                    // Tạm thời sẽ xóa tấm đầu tiên nếu không ghim biến, 
                   
                }

                //  click vào ảnh nào đó,-> biến: private string _pathHienTai;
                if (!string.IsNullOrEmpty(_pathHienTai))
                {
                    // Xóa khỏi danh sách String
                    _listPaths.Remove(_pathHienTai);

                    // Xóa khỏi giao diện (FlowLayoutPanel)
                    flpHinhAnh.Controls.Clear();
                    foreach (string p in _listPaths)
                    {
                        if (File.Exists(p))
                        {
                            PictureBox pic = new PictureBox { Size = new Size(65, 65), SizeMode = PictureBoxSizeMode.Zoom, Image = Image.FromFile(p), Cursor = Cursors.Hand };
                            pic.Click += (s, ev) => {
                                picHinhAnh.Image = pic.Image;
                                _pathHienTai = p; // Ghim lại tấm vừa click
                            };
                            flpHinhAnh.Controls.Add(pic);
                        }
                    }

                    // Hiển thị lại tấm đầu tiên hoặc xóa trắng nếu hết ảnh
                    if (_listPaths.Count > 0)
                    {
                        _pathHienTai = _listPaths[0];
                        picHinhAnh.Image = Image.FromFile(_pathHienTai);
                    }
                    else
                    {
                        _pathHienTai = "";
                        picHinhAnh.Image = null;
                    }
                }

                else
                {
                    _pathHienTai = "";
                    picHinhAnh.Image = null;
                }

                if (!_xuLyThem && !string.IsNullOrEmpty(_maSP))
                {
                    var sp = _context.SanPham.Find(_maSP);
                    if (sp != null)
                    {
                        // Cập nhật lại chuỗi ảnh mới (đã mất tấm vừa xóa)
                        sp.HinhAnh = string.Join(",", _listPaths);
                        _context.SaveChanges();

                        //  Tải lại bảng để cột "Hình ảnh" cập nhật tấm ảnh đại diện mới
                        TaiDuLieuLenBang();
                        MessageBox.Show("Đã cập nhật danh sách ảnh sản phẩm!", "Thông báo");
                    }
                }
                else
                {
                    // Nếu đang thêm mới thì chỉ cần báo đã xóa khỏi danh sách tạm
                    MessageBox.Show("Đã xóa ảnh khỏi danh sách chờ lưu!", "Thông báo");
                }
            }
        }
    }

}
