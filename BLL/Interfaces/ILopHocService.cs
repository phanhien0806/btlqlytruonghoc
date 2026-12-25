using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface ILopHocService
    {
        IEnumerable<LopHoc> GetAll();
        LopHoc? GetById(int id);
        int Create(LopHoc lopHoc);
        bool Update(LopHoc lopHoc);
        bool Delete(int id);
    }
}
