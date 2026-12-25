using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class HocSinhService : IHocSinhService
    {
        private readonly IHocSinhRepository _hocSinhRepository;

        public HocSinhService(IHocSinhRepository hocSinhRepository)
        {
            _hocSinhRepository = hocSinhRepository;
        }

        public IEnumerable<HocSinh> GetAll() => _hocSinhRepository.GetAll();

        public HocSinh GetById(int id) => _hocSinhRepository.GetById(id);

        public int Create(HocSinh hocSinh)
        {
            if (string.IsNullOrWhiteSpace(hocSinh.MaHocSinh) || string.IsNullOrWhiteSpace(hocSinh.HoTen))
            {
                throw new ArgumentException("Mã học sinh và Họ tên không được để trống.");
            }
            if (hocSinh.LopHocId <= 0)
            {
                throw new ArgumentException("Lớp học không hợp lệ.");
            }

            return _hocSinhRepository.Create(hocSinh);
        }

        public bool Update(HocSinh hocSinh)
        {
            if (hocSinh.Id <= 0) throw new ArgumentException("ID học sinh không hợp lệ.");
            return _hocSinhRepository.Update(hocSinh);
        }

        public bool Delete(int id, int nguoiCapNhat)
        {
            return _hocSinhRepository.SoftDelete(id, nguoiCapNhat);
        }

        public IEnumerable<dynamic> Search(string tuKhoa, int? lopHocId, string sapXep, bool tangDan, int soTrang, int kichThuocTrang)
        {
            if (soTrang < 1) soTrang = 1;
            if (kichThuocTrang < 1) kichThuocTrang = 20;

            return _hocSinhRepository.Search(tuKhoa, lopHocId, sapXep, tangDan, soTrang, kichThuocTrang);
        }
    }
}