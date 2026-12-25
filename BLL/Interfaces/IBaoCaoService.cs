using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IBaoCaoService
    {
        IEnumerable<BaoCaoChuyenCan> GetDashboardChuyenCan(DateTime? ngay, int? lopHocId);
        object? XuatPhieuDiemHocSinh(int hocSinhId, string kyHoc);
        IEnumerable<dynamic> GetLichSuSucKhoe(int hocSinhId);
    }
}