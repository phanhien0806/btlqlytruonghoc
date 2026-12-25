using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SuKien
    {
        public int Id { get; set; }
        public string? TieuDe { get; set; }
        public string? NoiDung { get; set; }
        public DateTime NgayDienRa { get; set; }
        public int? LopHocId { get; set; } // NULL = Sự kiện toàn trường
    }

    public class ThongBao
    {
        public long Id { get; set; }
        public int NguoiDungId { get; set; }
        public string? KenhGui { get; set; } // 'Email', 'SMS', 'InApp'
        public string? TieuDe { get; set; }
        public string? NoiDung { get; set; }
        public bool DaDoc { get; set; }
        public DateTime NgayTao { get; set; }
    }
}