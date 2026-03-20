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
    public partial class frmKhoiDong : Form
    {
        // Khai báo biến toàn cục có dấu _ để lưu quyền hạn dùng cho toàn Form
        private int _quyenHan;

        // Sửa hàm này để nhận tham số kiểu int
        public frmKhoiDong(int quyenHan)
        {
            InitializeComponent();
            _quyenHan = quyenHan; // Gán giá trị nhận được vào biến toàn cục
        }

        private void frmKhoiDong_Load(object sender, EventArgs e)
        {
            // Mốt mình sẽ viết code ẩn/hiện các nút Menu dựa vào biến _quyenHan ở đây nè
            PhanQuyenHeThong();
        }
        private void PhanQuyenHeThong()
        {
            // 0: Chủ cửa hàng -> Không cần làm gì, để hiện hết
            if (_quyenHan == 0) return;

            // 1: Quản lý -> Thường ẩn phần cấu hình hệ thống sâu hoặc xóa dữ liệu nhạy cảm
            if (_quyenHan == 1)
            {
                // Ví dụ: btnXoaLichSu.Visible = false;
            }

            // 2: Thu ngân / Bán hàng
            if (_quyenHan == 2)
            {
                //btnNhanVien.Enabled = false; // Không được xem nhân viên
                //btnNhapHang.Visible = false;  // Không được nhập hàng
                //btnDoanhThu.Visible = false;  // Không được xem doanh thu gốc
            }

            // 3: Thủ kho
            if (_quyenHan == 3)
            {
                //btnBanHang.Enabled = false;   // Không được bán hàng
                //btnDoanhThu.Visible = false;  // Không được xem doanh thu
                //btnKhachHang.Visible = false; // Không cần quản lý khách hàng
            }
        }

    }
}
