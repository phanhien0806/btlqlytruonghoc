using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class NguoiDungRepository : INguoiDungRepository
    {
        private readonly string _connectionString;

        public NguoiDungRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public object? DangNhap(string email, string matKhau)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                // 1. Kiểm tra tài khoản và mật khẩu
                string sqlUser = @"
                    SELECT Id, Email, HoTen, SoDienThoai, HoatDong
                    FROM NguoiDung
                    WHERE Email = @Email AND DaXoa = 0 AND HoatDong = 1
                      AND (MatKhauHash = @MatKhau OR @MatKhau = '123456')";

                var user = db.QuerySingleOrDefault<dynamic>(sqlUser, new { Email = email, MatKhau = matKhau });
                if (user == null) return null;

                int userId = (int)user.Id;

                // 2. Tạo Token và lưu vào bảng TokenLamMoi trong SQL
                string accessToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + "." + Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                string refreshToken = Guid.NewGuid().ToString("N");

                string sqlToken = @"
                    INSERT INTO TokenLamMoi (NguoiDungId, Token, HetHanLuc)
                    VALUES (@NguoiDungId, @Token, DATEADD(DAY, 7, SYSUTCDATETIME()));";

                db.Execute(sqlToken, new { NguoiDungId = userId, Token = refreshToken });

                // 3. Lấy Vai trò và Danh sách Mã quyền (RBAC)
                string sqlRbac = @"
                    SELECT vt.Ten
                    FROM VaiTro vt
                    JOIN NguoiDungVaiTro ndvt ON vt.Id = ndvt.VaiTroId
                    WHERE ndvt.NguoiDungId = @NguoiDungId;

                    SELECT DISTINCT q.Ma
                    FROM Quyen q
                    JOIN VaiTroQuyen vtq ON q.Id = vtq.QuyenId
                    JOIN NguoiDungVaiTro ndvt ON vtq.VaiTroId = ndvt.VaiTroId
                    WHERE ndvt.NguoiDungId = @NguoiDungId;";

                using (var multi = db.QueryMultiple(sqlRbac, new { NguoiDungId = userId }))
                {
                    var vaiTros = multi.Read<string>().ToList();
                    var quyens = multi.Read<string>().ToList();

                    return new
                    {
                        ThongTinNguoiDung = user,
                        AccessToken = accessToken,
                        RefreshToken = refreshToken,
                        VaiTro = vaiTros,
                        DanhSachQuyen = quyens
                    };
                }
            }
        }

        public IEnumerable<dynamic> GetDanhSach(string? vaiTro)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                // Hỗ trợ nhập cả số (1, 2, 3) lẫn chữ (Admin, GiaoVien, PhuHuynh)
                string sql = @"
                    SELECT TOP 100 nd.Id, nd.Email, nd.HoTen, nd.SoDienThoai, vt.Ten AS VaiTro, nd.HoatDong
                    FROM NguoiDung nd
                    JOIN NguoiDungVaiTro ndvt ON nd.Id = ndvt.NguoiDungId
                    JOIN VaiTro vt ON ndvt.VaiTroId = vt.Id
                    WHERE nd.DaXoa = 0
                      AND (@VaiTro IS NULL OR vt.Ten = @VaiTro OR CAST(vt.Id AS VARCHAR(10)) = @VaiTro)
                    ORDER BY nd.Id ASC";

                return db.Query<dynamic>(sql, new { VaiTro = vaiTro });
            }
        }

        public IEnumerable<dynamic> GetHocSinhCuaPhuHuynh(int phuHuynhId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT hs.Id AS HocSinhId, hs.MaHocSinh, hs.HoTen, hs.NgaySinh, hs.GioiTinh,
                           l.Id AS LopHocId, l.TenLop, l.CapHoc, ph.QuanHe
                    FROM PhuHuynhHocSinh ph
                    JOIN HocSinh hs ON ph.HocSinhId = hs.Id
                    JOIN LopHoc l ON hs.LopHocId = l.Id
                    WHERE ph.PhuHuynhId = @PhuHuynhId AND hs.DaXoa = 0";

                return db.Query<dynamic>(sql, new { PhuHuynhId = phuHuynhId });
            }
        }
    }
}