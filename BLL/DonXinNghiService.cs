using DAL.Interfaces;
using Model;
using BLL.Interfaces;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class DonXinNghiService : IDonXinNghiService
    {
        private readonly IDonXinNghiRepository _donXinNghiRepo;

        public DonXinNghiService(IDonXinNghiRepository donXinNghiRepo)
        {
            _donXinNghiRepo = donXinNghiRepo;
        }

        public IEnumerable<dynamic> GetDanhSach(int? lopHocId, string? trangThai)
        {
            return _donXinNghiRepo.GetDanhSach(lopHocId, trangThai);
        }

        public int TaoDon(DonXinNghi don)
        {
            // Kiểm tra các ràng buộc logic
            if (don.HocSinhId <= 0 || don.PhuHuynhId <= 0)
                throw new ArgumentException("Thông tin học sinh hoặc phụ huynh không hợp lệ.");

            if (string.IsNullOrWhiteSpace(don.LyDo))
                throw new ArgumentException("Lý do xin nghỉ không được để trống.");

            if (don.DenNgay.Date < don.TuNgay.Date)
                throw new ArgumentException("Đến ngày không được nhỏ hơn Từ ngày.");

            return _donXinNghiRepo.TaoDon(don);
        }

        public bool DuyetDon(int id, string trangThai, int nguoiDuyetId)
        {
            if (trangThai != "DaDuyet" && trangThai != "TuChoi")
                throw new ArgumentException("Trạng thái duyệt không hợp lệ. Chỉ chấp nhận 'DaDuyet' hoặc 'TuChoi'.");

            if (nguoiDuyetId <= 0)
                throw new ArgumentException("ID người duyệt không hợp lệ.");

            return _donXinNghiRepo.DuyetDon(id, trangThai, nguoiDuyetId);
        }
    }
}