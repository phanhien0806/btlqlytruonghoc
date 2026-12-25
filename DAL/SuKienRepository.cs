using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL
{
    public class SuKienRepository : ISuKienRepository
    {
        private readonly string _connectionString;

        public SuKienRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<dynamic> GetDanhSachSuKien(int? lopHocId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT sk.Id, sk.TieuDe, sk.NoiDung, sk.NgayDienRa, sk.LopHocId,
                           ISNULL(l.TenLop, N'Toàn trường') AS PhamVi
                    FROM SuKien sk
                    LEFT JOIN LopHoc l ON sk.LopHocId = l.Id
                    WHERE @LopHocId IS NULL 
                       OR sk.LopHocId IS NULL 
                       OR sk.LopHocId = @LopHocId
                    ORDER BY sk.NgayDienRa ASC";

                return db.Query<dynamic>(sql, new { LopHocId = lopHocId });
            }
        }

        public int CreateSuKien(SuKien suKien)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO SuKien (TieuDe, NoiDung, NgayDienRa, LopHocId)
                    VALUES (@TieuDe, @NoiDung, @NgayDienRa, @LopHocId);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return db.QuerySingle<int>(sql, suKien);
            }
        }

        public bool DeleteSuKien(int id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM SuKien WHERE Id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }

        public IEnumerable<ThongBao> GetThongBaoTheoNguoiDung(int nguoiDungId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT * FROM ThongBao
                    WHERE NguoiDungId = @NguoiDungId
                    ORDER BY DaDoc ASC, NgayTao DESC";

                return db.Query<ThongBao>(sql, new { NguoiDungId = nguoiDungId });
            }
        }

        public bool DanhDauDaDocThongBao(long id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE ThongBao SET DaDoc = 1 WHERE Id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
    }
}