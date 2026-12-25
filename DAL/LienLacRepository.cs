using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL
{
    public class LienLacRepository : ILienLacRepository
    {
        private readonly string _connectionString;

        public LienLacRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<dynamic> GetHopThuDen(int nguoiNhanId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT ll.Id, ll.NguoiGuiId, ndGui.HoTen AS TenNguoiGui,
                           ll.NguoiNhanId, ll.HocSinhId, hs.HoTen AS TenHocSinh,
                           ll.NoiDung, ll.DaDoc, ll.NgayGui
                    FROM LienLacPhuHuynh ll
                    JOIN NguoiDung ndGui ON ll.NguoiGuiId = ndGui.Id
                    LEFT JOIN HocSinh hs ON ll.HocSinhId = hs.Id
                    WHERE ll.NguoiNhanId = @NguoiNhanId
                    ORDER BY ll.DaDoc ASC, ll.NgayGui DESC";

                return db.Query<dynamic>(sql, new { NguoiNhanId = nguoiNhanId });
            }
        }

        public IEnumerable<dynamic> GetTheoHocSinh(int hocSinhId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT ll.Id, ll.NguoiGuiId, ndGui.HoTen AS TenNguoiGui,
                           ll.NguoiNhanId, ndNhan.HoTen AS TenNguoiNhan,
                           ll.HocSinhId, hs.HoTen AS TenHocSinh,
                           ll.NoiDung, ll.DaDoc, ll.NgayGui
                    FROM LienLacPhuHuynh ll
                    JOIN NguoiDung ndGui ON ll.NguoiGuiId = ndGui.Id
                    JOIN NguoiDung ndNhan ON ll.NguoiNhanId = ndNhan.Id
                    JOIN HocSinh hs ON ll.HocSinhId = hs.Id
                    WHERE ll.HocSinhId = @HocSinhId
                    ORDER BY ll.NgayGui DESC";

                return db.Query<dynamic>(sql, new { HocSinhId = hocSinhId });
            }
        }

        public long GuiTinNhan(LienLacPhuHuynh lienLac)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO LienLacPhuHuynh (NguoiGuiId, NguoiNhanId, HocSinhId, NoiDung, DaDoc)
                    VALUES (@NguoiGuiId, @NguoiNhanId, @HocSinhId, @NoiDung, 0);
                    SELECT CAST(SCOPE_IDENTITY() as bigint);";

                return db.QuerySingle<long>(sql, lienLac);
            }
        }

        public bool DanhDauDaDoc(long id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE LienLacPhuHuynh SET DaDoc = 1 WHERE Id = @Id";
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }
    }
}