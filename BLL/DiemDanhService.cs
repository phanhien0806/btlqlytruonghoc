using DAL.Interfaces;
using Model;
using BLL.Interfaces;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class DiemDanhService : IDiemDanhService
    {
        private readonly IDiemDanhRepository _diemDanhRepo;

        public DiemDanhService(IDiemDanhRepository diemDanhRepo)
        {
            _diemDanhRepo = diemDanhRepo;
        }

        public IEnumerable<dynamic> GetDanhSachDiemDanh(int lopHocId, DateTime ngay)
        {
            return _diemDanhRepo.GetDanhSachDiemDanh(lopHocId, ngay);
        }

        public bool ThucHienDiemDanh(DiemDanh diemDanh)
        {
            if (diemDanh.HocSinhId <= 0)
                throw new ArgumentException("ID Học sinh không hợp lệ.");

            if (string.IsNullOrEmpty(diemDanh.TrangThai))
                diemDanh.TrangThai = "CoMat"; // Mặc định là có mặt nếu không truyền

            // Xóa thời gian, chỉ giữ lại phần Ngày để so sánh chính xác trong DB
            diemDanh.Ngay = diemDanh.Ngay.Date;

            return _diemDanhRepo.ThucHienDiemDanh(diemDanh);
        }
    }
}