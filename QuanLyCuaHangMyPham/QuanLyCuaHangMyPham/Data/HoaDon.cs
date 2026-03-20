using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangMyPham.Data
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        [StringLength(10)]
        public string MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public string PT_ThanhToan { get; set; }
        public string GhiChu { get; set; }

        [StringLength(10)]
        public string MaNV { get; set; }
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        [StringLength(10)]
        public string MaKH { get; set; }
        [ForeignKey("MaKH")]
        public virtual KhachHang KhachHang { get; set; }

        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> ChiTietHDs { get; } = new();
    }
}
