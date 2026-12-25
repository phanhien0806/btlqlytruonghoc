using DAL.Interfaces;
using Model;
using BLL.Interfaces;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class BaoCaoService : IBaoCaoService
    {
        private readonly IBaoCaoRepository _baoCaoRepo;

        public BaoCaoService(IBaoCaoRepository baoCaoRepo)
        {
            _baoCaoRepo = baoCaoRepo;
        }

        public IEnumerable<BaoCaoChuyenCan> GetDashboardChuyenCan(DateTime? ngay, int? lopHocId)
        {
            return _baoCaoRepo.GetDashboardChuyenCan(ngay, lopHocId);
        }

        public object? XuatPhieuDiemHocSinh(int hocSinhId, string kyHoc)
        {
            if (hocSinhId <= 0 || string.IsNullOrWhiteSpace(kyHoc))
                throw new ArgumentException("ID học sinh và Kỳ học không hợp lệ.");

            return _baoCaoRepo.XuatPhieuDiemHocSinh(hocSinhId, kyHoc);
        }

        public IEnumerable<dynamic> GetLichSuSucKhoe(int hocSinhId)
        {
            if (hocSinhId <= 0) throw new ArgumentException("ID học sinh không hợp lệ.");
            return _baoCaoRepo.GetLichSuSucKhoe(hocSinhId);
        }
    }
}