using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL.Interfaces
{
    public interface IKetQuaHocTapRepository
    {
        // Lấy bảng điểm của cả 1 lớp theo kỳ học
        IEnumerable<dynamic> GetByLopHoc(int lopHocId, string kyHoc);
        int Create(KetQuaHocTap ketQua);
        bool Update(KetQuaHocTap ketQua);
        bool Delete(int id);
    }
}