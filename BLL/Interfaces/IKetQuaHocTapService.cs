using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IKetQuaHocTapService
    {
        IEnumerable<dynamic> GetByLopHoc(int lopHocId, string kyHoc);
        int Create(KetQuaHocTap ketQua);
        bool Update(KetQuaHocTap ketQua);
        bool Delete(int id);
    }
}
