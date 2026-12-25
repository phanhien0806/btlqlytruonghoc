using BLL.Interfaces;
using DAL.Interfaces;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class LopHocService : ILopHocService
    {
        private readonly ILopHocRepository _lopHocRepo;

        public LopHocService(ILopHocRepository lopHocRepo)
        {
            _lopHocRepo = lopHocRepo;
        }

        public IEnumerable<LopHoc> GetAll() => _lopHocRepo.GetAll();

        public LopHoc? GetById(int id) => _lopHocRepo.GetById(id);

        public int Create(LopHoc lopHoc)
        {
            // Kiểm tra nghiệp vụ cơ bản
            if (string.IsNullOrWhiteSpace(lopHoc.TenLop))
                throw new ArgumentException("Tên lớp không được để trống.");

            if (lopHoc.CapHoc != "MamNon" && lopHoc.CapHoc != "TieuHoc")
                throw new ArgumentException("Cấp học phải là 'MamNon' hoặc 'TieuHoc'.");

            if (lopHoc.GiaoVienId <= 0)
                throw new ArgumentException("Chưa phân công giáo viên chủ nhiệm hợp lệ.");

            return _lopHocRepo.Create(lopHoc);
        }

        public bool Update(LopHoc lopHoc)
        {
            if (lopHoc.Id <= 0) throw new ArgumentException("ID lớp học không hợp lệ.");
            return _lopHocRepo.Update(lopHoc);
        }

        public bool Delete(int id)
        {
            return _lopHocRepo.SoftDelete(id);
        }
    }
}