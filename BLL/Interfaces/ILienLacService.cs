using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface ILienLacService
    {
        IEnumerable<dynamic> GetHopThuDen(int nguoiNhanId);
        IEnumerable<dynamic> GetTheoHocSinh(int hocSinhId);
        long GuiTinNhan(LienLacPhuHuynh lienLac);
        bool DanhDauDaDoc(long id);
    }
}