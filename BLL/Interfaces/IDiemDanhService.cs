using Model;
using System;
using System.Collections.Generic;

namespace BLL.Interfaces
{
    public interface IDiemDanhService
    {
        IEnumerable<dynamic> GetDanhSachDiemDanh(int lopHocId, DateTime ngay);
        bool ThucHienDiemDanh(DiemDanh diemDanh);
    }
}