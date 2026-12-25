using DAL.Interfaces;
using Model;
using BLL.Interfaces;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class LienLacService : ILienLacService
    {
        private readonly ILienLacRepository _lienLacRepo;

        public LienLacService(ILienLacRepository lienLacRepo)
        {
            _lienLacRepo = lienLacRepo;
        }

        public IEnumerable<dynamic> GetHopThuDen(int nguoiNhanId)
        {
            if (nguoiNhanId <= 0) throw new ArgumentException("ID người nhận không hợp lệ.");
            return _lienLacRepo.GetHopThuDen(nguoiNhanId);
        }

        public IEnumerable<dynamic> GetTheoHocSinh(int hocSinhId)
        {
            if (hocSinhId <= 0) throw new ArgumentException("ID học sinh không hợp lệ.");
            return _lienLacRepo.GetTheoHocSinh(hocSinhId);
        }

        public long GuiTinNhan(LienLacPhuHuynh lienLac)
        {
            if (lienLac.NguoiGuiId <= 0 || lienLac.NguoiNhanId <= 0)
                throw new ArgumentException("Người gửi và người nhận không hợp lệ.");

            if (lienLac.NguoiGuiId == lienLac.NguoiNhanId)
                throw new ArgumentException("Không thể tự gửi tin nhắn cho chính mình.");

            if (string.IsNullOrWhiteSpace(lienLac.NoiDung))
                throw new ArgumentException("Nội dung tin nhắn không được để trống.");

            return _lienLacRepo.GuiTinNhan(lienLac);
        }

        public bool DanhDauDaDoc(long id)
        {
            return _lienLacRepo.DanhDauDaDoc(id);
        }
    }
}