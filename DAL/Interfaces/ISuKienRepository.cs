using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ISuKienRepository
    {
        // Lấy sự kiện (Bao gồm sự kiện toàn trường + sự kiện riêng của lớp nếu truyền lopHocId)
        IEnumerable<dynamic> GetDanhSachSuKien(int? lopHocId);
        int CreateSuKien(SuKien suKien);
        bool DeleteSuKien(int id);

        // Lấy danh sách thông báo của 1 người dùng (Phụ huynh / Giáo viên)
        IEnumerable<ThongBao> GetThongBaoTheoNguoiDung(int nguoiDungId);
        bool DanhDauDaDocThongBao(long id);
    }
}
