using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class KetQuaHocTap
    {
        public int Id { get; set; }
        public int HocSinhId { get; set; }
        public string? KyHoc { get; set; }
        public string? MonHoc { get; set; }
        public decimal? DiemSo { get; set; }
        public string? NhanXet { get; set; }
        public int GiaoVienId { get; set; }
    }
}