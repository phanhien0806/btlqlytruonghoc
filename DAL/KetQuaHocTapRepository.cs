using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL
{
    public class KetQuaHocTapRepository : IKetQuaHocTapRepository
    {
        private readonly string _connectionString;

        public KetQuaHocTapRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<dynamic> GetByLopHoc(int lopHocId, string kyHoc)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                // JOIN với bảng Học sinh để hiển thị Tên và Mã học sinh
                string sql = @"
                    SELECT kq.Id, kq.HocSinhId, hs.MaHocSinh, hs.HoTen, 
                           kq.KyHoc, kq.MonHoc, kq.DiemSo, kq.NhanXet, kq.GiaoVienId
                    FROM KetQuaHocTap kq
                    JOIN HocSinh hs ON kq.HocSinhId = hs.Id
                    WHERE hs.LopHocId = @LopHocId AND kq.KyHoc = @KyHoc AND hs.DaXoa = 0
                    ORDER BY hs.HoTen, kq.MonHoc";
                
                return db.Query<dynamic>(sql, new { LopHocId = lopHocId, KyHoc = kyHoc });
            }
        }

        public int Create(KetQuaHocTap kq)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO KetQuaHocTap (HocSinhId, KyHoc, MonHoc, DiemSo, NhanXet, GiaoVienId)
                    VALUES (@HocSinhId, @KyHoc, @MonHoc, @DiemSo, @NhanXet, @GiaoVienId);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                return db.QuerySingle<int>(sql, kq);
            }
        }

        public bool Update(KetQuaHocTap kq)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    UPDATE KetQuaHocTap 
                    SET MonHoc = @MonHoc, DiemSo = @DiemSo, NhanXet = @NhanXet, GiaoVienId = @GiaoVienId
                    WHERE Id = @Id";
                return db.Execute(sql, kq) > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM KetQuaHocTap WHERE Id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
    }
}