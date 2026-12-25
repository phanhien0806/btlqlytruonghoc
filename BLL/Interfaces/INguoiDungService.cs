using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface INguoiDungService
    {
        object? DangNhap(string email, string matKhau);
        IEnumerable<dynamic> GetDanhSach(string? vaiTro);
        IEnumerable<dynamic> GetHocSinhCuaPhuHuynh(int phuHuynhId);
    }
}