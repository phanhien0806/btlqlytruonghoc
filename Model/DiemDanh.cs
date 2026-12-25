using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DiemDanh
    {
        public long Id { get; set; }
        public int HocSinhId { get; set; }
        public DateTime Ngay { get; set; }
        public string? TrangThai { get; set; } // 'CoMat', 'NghiCoPhep', 'NghiKhongPhep'
        public string? LyDoNghi { get; set; }
        public int? NguoiDiemDanh { get; set; }
    }
}