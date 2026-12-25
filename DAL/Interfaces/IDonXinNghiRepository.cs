using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IDonXinNghiRepository
    {
        // Lấy danh sách đơn (có thể lọc theo Lớp và Trạng thái)
        IEnumerable<dynamic> GetDanhSach(int? lopHocId, string? trangThai);

        // Phụ huynh tạo đơn mới
        int TaoDon(DonXinNghi don);

        // Giáo viên duyệt/từ chối đơn
        bool DuyetDon(int id, string trangThai, int nguoiDuyetId);
    }
}