using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;
using DAL.Interfaces;
using System;
using System.Collections.Generic;

namespace DAL
{
    public class BaoCaoRepository : IBaoCaoRepository
    {
        private readonly string _connectionString;

        public BaoCaoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IEnumerable<BaoCaoChuyenCan> GetDashboardChuyenCan(DateTime? ngay, int? lopHocId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT * FROM vw_BaoCaoChuyenCanLop
                    WHERE (@Ngay IS NULL OR Ngay = @Ngay)
                      AND (@LopHocId IS NULL OR LopHocId = @LopHocId)
                    ORDER BY Ngay DESC, LopHocId ASC";

                return db.Query<BaoCaoChuyenCan>(sql, new { Ngay = ngay?.Date, LopHocId = lopHocId });
            }
        }

        public object? XuatPhieuDiemHocSinh(int hocSinhId, string kyHoc)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    -- 1. Thông tin học sinh & lớp
                    SELECT hs.Id, hs.MaHocSinh, hs.HoTen, hs.NgaySinh, hs.GioiTinh, 
                           hs.GhiChuSucKhoe, hs.CheDoAn, l.TenLop, l.CapHoc, l.NamHoc,
                           nd.HoTen AS GiaoVienChuNhiem
                    FROM HocSinh hs
                    JOIN LopHoc l ON hs.LopHocId = l.Id
                    JOIN NguoiDung nd ON l.GiaoVienId = nd.Id
                    WHERE hs.Id = @HocSinhId AND hs.DaXoa = 0;

                    -- 2. Thống kê chuyên cần của học sinh
                    SELECT 
                        SUM(CASE WHEN TrangThai = 'CoMat' THEN 1 ELSE 0 END) AS TongBuoiCoMat,
                        SUM(CASE WHEN TrangThai = 'NghiCoPhep' THEN 1 ELSE 0 END) AS TongNghiCoPhep,
                        SUM(CASE WHEN TrangThai = 'NghiKhongPhep' THEN 1 ELSE 0 END) AS TongNghiKhongPhep
                    FROM DiemDanh
                    WHERE HocSinhId = @HocSinhId;

                    -- 3. Bảng điểm / Nhận xét trong kỳ học
                    SELECT MonHoc, DiemSo, NhanXet
                    FROM KetQuaHocTap
                    WHERE HocSinhId = @HocSinhId AND KyHoc = @KyHoc;

                    -- 4. Ghi nhận job xuất PDF vào bảng CongViecNen
                    INSERT INTO CongViecNen (LoaiCongViec, DuLieu, TrangThai)
                    VALUES ('XuatPhieuDiemPDF', CONCAT('{""hocSinhId"":', @HocSinhId, ',""kyHoc"":""', @KyHoc, '""}'), 'HoanThanh');";

                using (var multi = db.QueryMultiple(sql, new { HocSinhId = hocSinhId, KyHoc = kyHoc }))
                {
                    var thongTin = multi.ReadSingleOrDefault<dynamic>();
                    if (thongTin == null) return null;

                    var chuyenCan = multi.ReadSingleOrDefault<dynamic>();
                    var ketQua = multi.Read<dynamic>();

                    return new
                    {
                        ThongTinHocSinh = thongTin,
                        KyHoc = kyHoc,
                        ThongKeChuyenCan = chuyenCan,
                        KetQuaHocTap = ketQua
                    };
                }
            }
        }

        public IEnumerable<dynamic> GetLichSuSucKhoe(int hocSinhId)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"
                    SELECT ls.Id, ls.HocSinhId, ls.SoPhienBan, ls.GhiChuSucKhoe, 
                           ls.CheDoAn, l.TenLop, ls.ThayDoiLuc, nd.HoTen AS NguoiThayDoi
                    FROM LichSuPhienBanHocSinh ls
                    JOIN LopHoc l ON ls.LopHocId = l.Id
                    LEFT JOIN NguoiDung nd ON ls.NguoiThayDoi = nd.Id
                    WHERE ls.HocSinhId = @HocSinhId
                    ORDER BY ls.SoPhienBan DESC";

                return db.Query<dynamic>(sql, new { HocSinhId = hocSinhId });
            }
        }
    }
}