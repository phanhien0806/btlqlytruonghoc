using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LopHoc
    {
        public int Id { get; set; }
        public string? TenLop { get; set; }
        public string? CapHoc { get; set; } // 'MamNon' hoặc 'TieuHoc'
        public string? NamHoc { get; set; }
        public int GiaoVienId { get; set; } // Liên kết tới bảng NguoiDung (Giáo viên)
        public bool DaXoa { get; set; }
    }
}