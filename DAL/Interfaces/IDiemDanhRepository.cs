using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IDiemDanhRepository
    {
        // Lấy danh sách học sinh của 1 lớp kèm trạng thái điểm danh trong ngày
        IEnumerable<dynamic> GetDanhSachDiemDanh(int lopHocId, DateTime ngay);

        // Thực hiện điểm danh 1 học sinh
        bool ThucHienDiemDanh(DiemDanh diemDanh);
    }
}