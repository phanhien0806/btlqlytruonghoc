using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
namespace DAL
{
    public class DiemDanhRepository : IDiemDanhRepository
    {
        private readonly string _connectionString;

        public DiemDanhRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<dynamic> GetDanhSachDiemDanh(int lopHocId, DateTime ngay)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                // LEFT JOIN để lấy toàn bộ học sinh trong lớp, những em chưa điểm danh sẽ có TrangThai là 'ChuaDiemDanh'
                string sql = @"
                    SELECT hs.Id AS HocSinhId, hs.MaHocSinh, hs.HoTen, 
                           ISNULL(dd.TrangThai, 'ChuaDiemDanh') AS TrangThai,
                           dd.LyDoNghi
                    FROM HocSinh hs
                    LEFT JOIN DiemDanh dd ON hs.Id = dd.HocSinhId AND dd.Ngay = @Ngay
                    WHERE hs.LopHocId = @LopHocId AND hs.DaXoa = 0";

                return db.Query<dynamic>(sql, new { LopHocId = lopHocId, Ngay = ngay.Date });
            }
        }

        public bool ThucHienDiemDanh(DiemDanh diemDanh)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    IF EXISTS (SELECT 1 FROM DiemDanh WHERE HocSinhId = @HocSinhId AND Ngay = @Ngay)
                    BEGIN
                        UPDATE DiemDanh 
                        SET TrangThai = @TrangThai, LyDoNghi = @LyDoNghi, NguoiDiemDanh = @NguoiDiemDanh
                        WHERE HocSinhId = @HocSinhId AND Ngay = @Ngay
                    END
                    ELSE
                    BEGIN
                        INSERT INTO DiemDanh (HocSinhId, Ngay, TrangThai, LyDoNghi, NguoiDiemDanh)
                        VALUES (@HocSinhId, @Ngay, @TrangThai, @LyDoNghi, @NguoiDiemDanh)
                    END";

                return db.Execute(sql, diemDanh) > 0;
            }
        }
    }
}