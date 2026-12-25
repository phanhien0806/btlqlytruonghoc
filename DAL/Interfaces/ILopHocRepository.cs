using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ILopHocRepository
    {
        IEnumerable<LopHoc> GetAll();
        LopHoc? GetById(int id);
        int Create(LopHoc lopHoc);
        bool Update(LopHoc lopHoc);
        bool SoftDelete(int id);
    }
}