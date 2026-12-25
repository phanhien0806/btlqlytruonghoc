using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL
{
    public class DonXinNghiRepository : IDonXinNghiRepository
    {
        private readonly string _connectionString;

        public DonXinNghiRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<dynamic> GetDanhSach(int? lopHocId, string? trangThai)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                // Dùng JOIN để lấy thêm Tên học sinh hiển thị cho Giáo viên xem
                string sql = @"
                    SELECT d.Id, d.HocSinhId, hs.HoTen AS TenHocSinh, hs.MaHocSinh,
                           d.TuNgay, d.DenNgay, d.LyDo, d.TrangThai, d.NgayTao
                    FROM DonXinNghi d
                    JOIN HocSinh hs ON d.HocSinhId = hs.Id
                    WHERE (@LopHocId IS NULL OR hs.LopHocId = @LopHocId)
                      AND (@TrangThai IS NULL OR d.TrangThai = @TrangThai)
                    ORDER BY d.NgayTao DESC";

                return db.Query<dynamic>(sql, new { LopHocId = lopHocId, TrangThai = trangThai });
            }
        }

        public int TaoDon(DonXinNghi don)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO DonXinNghi (HocSinhId, PhuHuynhId, TuNgay, DenNgay, LyDo, TrangThai)
                    VALUES (@HocSinhId, @PhuHuynhId, @TuNgay, @DenNgay, @LyDo, 'ChoDuyet');
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                return db.QuerySingle<int>(sql, don);
            }
        }

        public bool DuyetDon(int id, string trangThai, int nguoiDuyetId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                // Chỉ cho phép duyệt những đơn đang ở trạng thái 'ChoDuyet'
                string sql = @"
                    UPDATE DonXinNghi 
                    SET TrangThai = @TrangThai, NguoiDuyetId = @NguoiDuyetId 
                    WHERE Id = @Id AND TrangThai = 'ChoDuyet'";
                return db.Execute(sql, new { Id = id, TrangThai = trangThai, NguoiDuyetId = nguoiDuyetId }) > 0;
            }
        }
    }
}