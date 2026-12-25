using DAL.Interfaces;
using Model;
using BLL.Interfaces;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class SuKienService : ISuKienService
    {
        private readonly ISuKienRepository _suKienRepo;

        public SuKienService(ISuKienRepository suKienRepo)
        {
            _suKienRepo = suKienRepo;
        }

        public IEnumerable<dynamic> GetDanhSachSuKien(int? lopHocId)
        {
            return _suKienRepo.GetDanhSachSuKien(lopHocId);
        }

        public int CreateSuKien(SuKien suKien)
        {
            if (string.IsNullOrWhiteSpace(suKien.TieuDe))
                throw new ArgumentException("Tiêu đề sự kiện không được để trống.");

            return _suKienRepo.CreateSuKien(suKien);
        }

        public bool DeleteSuKien(int id)
        {
            return _suKienRepo.DeleteSuKien(id);
        }

        public IEnumerable<ThongBao> GetThongBaoTheoNguoiDung(int nguoiDungId)
        {
            if (nguoiDungId <= 0)
                throw new ArgumentException("ID người dùng không hợp lệ.");

            return _suKienRepo.GetThongBaoTheoNguoiDung(nguoiDungId);
        }

        public bool DanhDauDaDocThongBao(long id)
        {
            return _suKienRepo.DanhDauDaDocThongBao(id);
        }
    }
}