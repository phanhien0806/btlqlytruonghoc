using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class NguoiDung
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? MatKhauHash { get; set; }
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public bool HoatDong { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class DangNhapRequest
    {
        public string? Email { get; set; }
        public string? MatKhau { get; set; }
    }
}