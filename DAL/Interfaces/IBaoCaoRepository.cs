using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IBaoCaoRepository
    {
        // Lấy dữ liệu từ View vw_BaoCaoChuyenCanLop cho Dashboard
        IEnumerable<BaoCaoChuyenCan> GetDashboardChuyenCan(DateTime? ngay, int? lopHocId);

        // Lấy dữ liệu tổng hợp xuất Phiếu điểm (Template phiếu) và đẩy vào CongViecNen
        object? XuatPhieuDiemHocSinh(int hocSinhId, string kyHoc);

        // Xem lịch sử thay đổi Sức khỏe & Chế độ ăn (Versioning)
        IEnumerable<dynamic> GetLichSuSucKhoe(int hocSinhId);
    }
}