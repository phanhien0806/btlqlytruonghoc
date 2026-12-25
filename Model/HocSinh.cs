using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class HocSinh
    {
        public int Id { get; set; }
        public string? MaHocSinh { get; set; }
        public int LopHocId { get; set; }
        public string? HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? GhiChuSucKhoe { get; set; }
        public string? CheDoAn { get; set; }
        public int SoPhienBan { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int? NguoiCapNhat { get; set; }
        public bool DaXoa { get; set; }
    }
}