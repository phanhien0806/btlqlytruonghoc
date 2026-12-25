using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ILienLacRepository
    {
        // Lấy hộp thư đến của 1 người dùng (Giáo viên hoặc Phụ huynh)
        IEnumerable<dynamic> GetHopThuDen(int nguoiNhanId);

        // Xem lịch sử trao đổi liên quan đến 1 học sinh cụ thể
        IEnumerable<dynamic> GetTheoHocSinh(int hocSinhId);

        // Gửi tin nhắn mới
        long GuiTinNhan(LienLacPhuHuynh lienLac);

        // Đánh dấu tin nhắn đã đọc
        bool DanhDauDaDoc(long id);
    }
}