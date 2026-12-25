using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface INguoiDungRepository
    {
        // Đăng nhập và lấy kèm VaiTrò + Danh sách Quyền (RBAC)
        object? DangNhap(string email, string matKhau);

        // Lấy danh sách người dùng (lọc theo tên vai trò: Admin, GiaoVien, PhuHuynh)
        IEnumerable<dynamic> GetDanhSach(string? vaiTro);

        // Lấy danh sách con (học sinh) của 1 phụ huynh
        IEnumerable<dynamic> GetHocSinhCuaPhuHuynh(int phuHuynhId);
    }
}
