using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LienLacPhuHuynh
    {
        public long Id { get; set; }
        public int NguoiGuiId { get; set; }
        public int NguoiNhanId { get; set; }
        public int? HocSinhId { get; set; }
        public string? NoiDung { get; set; }
        public bool DaDoc { get; set; }
        public DateTime NgayGui { get; set; }
    }
}
