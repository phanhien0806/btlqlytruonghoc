using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface ISuKienService
    {
        IEnumerable<dynamic> GetDanhSachSuKien(int? lopHocId);
        int CreateSuKien(SuKien suKien);
        bool DeleteSuKien(int id);
        IEnumerable<ThongBao> GetThongBaoTheoNguoiDung(int nguoiDungId);
        bool DanhDauDaDocThongBao(long id);
    }
}