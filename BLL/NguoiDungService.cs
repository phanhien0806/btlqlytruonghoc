using BLL.Interfaces;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class NguoiDungService : INguoiDungService
    {
        private readonly INguoiDungRepository _nguoiDungRepo;

        public NguoiDungService(INguoiDungRepository nguoiDungRepo)
        {
            _nguoiDungRepo = nguoiDungRepo;
        }

        public object? DangNhap(string email, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
                throw new ArgumentException("Email và mật khẩu không được để trống.");

            return _nguoiDungRepo.DangNhap(email, matKhau);
        }

        public IEnumerable<dynamic> GetDanhSach(string? vaiTro)
        {
            return _nguoiDungRepo.GetDanhSach(vaiTro);
        }

        public IEnumerable<dynamic> GetHocSinhCuaPhuHuynh(int phuHuynhId)
        {
            if (phuHuynhId <= 0)
                throw new ArgumentException("ID phụ huynh không hợp lệ.");

            return _nguoiDungRepo.GetHocSinhCuaPhuHuynh(phuHuynhId);
        }
    }
}
