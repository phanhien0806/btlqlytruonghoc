using DAL.Interfaces;
using Model;
using BLL.Interfaces;
using System;
using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class KetQuaHocTapService : IKetQuaHocTapService
    {
        private readonly IKetQuaHocTapRepository _ketQuaRepo;
        private readonly IHocSinhRepository _hocSinhRepo;
        private readonly ILopHocRepository _lopHocRepo;

        // Gọi thêm Repo của Học sinh và Lớp học vào để lấy thông tin Cấp học
        public KetQuaHocTapService(IKetQuaHocTapRepository ketQuaRepo, IHocSinhRepository hocSinhRepo, ILopHocRepository lopHocRepo)
        {
            _ketQuaRepo = ketQuaRepo;
            _hocSinhRepo = hocSinhRepo;
            _lopHocRepo = lopHocRepo;
        }

        public IEnumerable<dynamic> GetByLopHoc(int lopHocId, string kyHoc)
        {
            if (lopHocId <= 0 || string.IsNullOrWhiteSpace(kyHoc))
                throw new ArgumentException("Lớp học và Kỳ học không hợp lệ.");

            return _ketQuaRepo.GetByLopHoc(lopHocId, kyHoc);
        }

        public int Create(KetQuaHocTap kq)
        {
            ValidateKetQua(kq);
            return _ketQuaRepo.Create(kq);
        }

        public bool Update(KetQuaHocTap kq)
        {
            if (kq.Id <= 0) throw new ArgumentException("ID kết quả không hợp lệ.");
            ValidateKetQua(kq);
            return _ketQuaRepo.Update(kq);
        }

        public bool Delete(int id)
        {
            return _ketQuaRepo.Delete(id);
        }

        // Hàm kiểm tra nghiệp vụ phân tách rõ Mầm non và Tiểu học
        private void ValidateKetQua(KetQuaHocTap kq)
        {
            if (kq.HocSinhId <= 0)
                throw new ArgumentException("ID Học sinh không hợp lệ.");

            if (string.IsNullOrWhiteSpace(kq.KyHoc) || string.IsNullOrWhiteSpace(kq.MonHoc))
                throw new ArgumentException("Kỳ học và Môn học (hoặc Lĩnh vực đánh giá) không được để trống.");

            // Lấy thông tin học sinh và lớp học để biết Cấp học
            var hocSinh = _hocSinhRepo.GetById(kq.HocSinhId);
            if (hocSinh == null) throw new ArgumentException("Không tìm thấy học sinh trong hệ thống.");

            var lopHoc = _lopHocRepo.GetById(hocSinh.LopHocId);
            if (lopHoc == null) throw new ArgumentException("Học sinh chưa được xếp lớp hợp lệ.");

            // Áp dụng luật cho MẦM NON
            if (lopHoc.CapHoc == "MamNon")
            {
                if (kq.DiemSo.HasValue)
                    throw new ArgumentException("LỖI NGHIỆP VỤ: Trẻ mầm non không chấm điểm số, chỉ được phép ghi nhận xét.");

                if (string.IsNullOrWhiteSpace(kq.NhanXet))
                    throw new ArgumentException("Phải nhập nhận xét đánh giá cho trẻ mầm non.");
            }
            // Áp dụng luật cho TIỂU HỌC
            else if (lopHoc.CapHoc == "TieuHoc")
            {
                if (kq.DiemSo.HasValue && (kq.DiemSo < 0 || kq.DiemSo > 10))
                    throw new ArgumentException("Điểm số tiểu học phải nằm trong khoảng từ 0 đến 10.");

                if (!kq.DiemSo.HasValue && string.IsNullOrWhiteSpace(kq.NhanXet))
                    throw new ArgumentException("Tiểu học phải có Điểm số hoặc Nhận xét.");
            }
        }
    }
}