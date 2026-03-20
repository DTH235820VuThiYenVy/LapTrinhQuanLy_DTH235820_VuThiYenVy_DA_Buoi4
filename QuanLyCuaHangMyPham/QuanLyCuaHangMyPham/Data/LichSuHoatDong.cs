using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangMyPham.Data
{
    [Table("LichSuHoatDong")]
    public class LichSuHoatDong
    {
        [Key]
        public int MaLS { get; set; }
        [StringLength(10)]

        //public string MaTK { get; set; }
        //[ForeignKey("MaTK")]
        public int MaTK { get; set; }

        [ForeignKey("MaTK")]
        public virtual TaiKhoan TaiKhoan { get; set; }

        //public virtual TaiKhoan TaiKhoan { get; set; }
        public DateTime TG_DangNhap { get; set; }
        public DateTime? TG_DangXuat { get; set; }
    }
}
