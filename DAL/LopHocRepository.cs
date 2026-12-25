using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL
{
    public class LopHocRepository : ILopHocRepository
    {
        private readonly string _connectionString;

        public LopHocRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<LopHoc> GetAll()
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM LopHoc WHERE DaXoa = 0";
                return db.Query<LopHoc>(sql);
            }
        }

        public LopHoc? GetById(int id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM LopHoc WHERE Id = @Id AND DaXoa = 0";
                return db.QuerySingleOrDefault<LopHoc>(sql, new { Id = id });
            }
        }

        public int Create(LopHoc lopHoc)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO LopHoc (TenLop, CapHoc, NamHoc, GiaoVienId) 
                    VALUES (@TenLop, @CapHoc, @NamHoc, @GiaoVienId);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                return db.QuerySingle<int>(sql, lopHoc);
            }
        }

        public bool Update(LopHoc lopHoc)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    UPDATE LopHoc 
                    SET TenLop = @TenLop, CapHoc = @CapHoc, NamHoc = @NamHoc, GiaoVienId = @GiaoVienId
                    WHERE Id = @Id AND DaXoa = 0";
                return db.Execute(sql, lopHoc) > 0;
            }
        }

        public bool SoftDelete(int id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE LopHoc SET DaXoa = 1 WHERE Id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
    }
}