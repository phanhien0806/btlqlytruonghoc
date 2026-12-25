using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IHocSinhRepository
    {
        IEnumerable<HocSinh> GetAll();
        HocSinh GetById(int id);
        int Create(HocSinh hocSinh);
        bool Update(HocSinh hocSinh);
        bool SoftDelete(int id, int nguoiCapNhat);
        IEnumerable<dynamic> Search(string tuKhoa, int? lopHocId, string sapXep, bool tangDan, int soTrang, int kichThuocTrang);
    }
}