using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class BaoCaoChuyenCan
    {
        public int LopHocId { get; set; }
        public string? TenLop { get; set; }
        public DateTime Ngay { get; set; }
        public int TongSiSo { get; set; }
        public int SoCoMat { get; set; }
        public int SoNghiCoPhep { get; set; }
        public int SoNghiKhongPhep { get; set; }
        public decimal TiLeChuyenCan { get; set; }
    }
}
