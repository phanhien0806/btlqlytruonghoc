using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class HocSinhRepository : IHocSinhRepository
    {
        private readonly string _connectionString;

        public HocSinhRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<HocSinh> GetAll()
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM HocSinh WHERE DaXoa = 0";
                return db.Query<HocSinh>(sql);
            }
        }

        public HocSinh GetById(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM HocSinh WHERE Id = @Id AND DaXoa = 0";
                return db.QuerySingleOrDefault<HocSinh>(sql, new { Id = id });
            }
        }

        public int Create(HocSinh hocSinh)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO HocSinh (MaHocSinh, LopHocId, HoTen, NgaySinh, GioiTinh, GhiChuSucKhoe, CheDoAn, NguoiCapNhat) 
                    VALUES (@MaHocSinh, @LopHocId, @HoTen, @NgaySinh, @GioiTinh, @GhiChuSucKhoe, @CheDoAn, @NguoiCapNhat);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                return db.QuerySingle<int>(sql, hocSinh);
            }
        }

        public bool Update(HocSinh hocSinh)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                // Trigger trg_HocSinh_PhienBan trong SQL sẽ tự động tăng SoPhienBan và lưu lịch sử
                string sql = @"
                    UPDATE HocSinh 
                    SET LopHocId = @LopHocId, HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, 
                        GhiChuSucKhoe = @GhiChuSucKhoe, CheDoAn = @CheDoAn, NguoiCapNhat = @NguoiCapNhat
                    WHERE Id = @Id AND DaXoa = 0";
                return db.Execute(sql, hocSinh) > 0;
            }
        }

        public bool SoftDelete(int id, int nguoiCapNhat)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                db.Open();
                using (var tran = db.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
                            DELETE FROM LichSuPhienBanHocSinh WHERE HocSinhId = @Id;
                            DELETE FROM PhuHuynhHocSinh       WHERE HocSinhId = @Id;
                            DELETE FROM DiemDanh              WHERE HocSinhId = @Id;
                            DELETE FROM DonXinNghi            WHERE HocSinhId = @Id;
                            DELETE FROM KetQuaHocTap          WHERE HocSinhId = @Id;
                            DELETE FROM LienLacPhuHuynh       WHERE HocSinhId = @Id;
                            DELETE FROM HocSinh               WHERE Id = @Id;";

                        int rows = db.Execute(sql, new { Id = id }, tran);
                        tran.Commit();
                        return rows > 0;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public IEnumerable<dynamic> Search(string tuKhoa, int? lopHocId, string sapXep, bool tangDan, int soTrang, int kichThuocTrang)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TuKhoa", tuKhoa);
                parameters.Add("@LopHocId", lopHocId);
                parameters.Add("@SapXep", sapXep ?? "HoTen");
                parameters.Add("@TangDan", tangDan);
                parameters.Add("@SoTrang", soTrang);
                parameters.Add("@KichThuocTrang", kichThuocTrang);

                // Dapper hỗ trợ query nhiều result set, nhưng ở đây ta lấy bảng kết quả chính
                using (var multi = db.QueryMultiple("sp_TimKiemHocSinh", parameters, commandType: CommandType.StoredProcedure))
                {
                    var tongSoBanGhi = multi.ReadSingle<int>(); // Đọc bảng chứa Tổng số bản ghi trước
                    var danhSach = multi.Read<dynamic>(); // Đọc bảng danh sách học sinh
                    return danhSach;
                }
            }
        }
    }
}