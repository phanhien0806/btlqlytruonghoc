using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DonXinNghi
    {
        public int Id { get; set; }
        public int HocSinhId { get; set; }
        public int PhuHuynhId { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public string? LyDo { get; set; }
        public string? TrangThai { get; set; } // 'ChoDuyet', 'DaDuyet', 'TuChoi'
        public int? NguoiDuyetId { get; set; }
        public DateTime NgayTao { get; set; }
    }
}