using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class MonHocBLL
    {
        private readonly MonHocDAL dal = new MonHocDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        private static string Validate(MonHocDTO mon)
        {
            string err = InputValidator.Required(mon.MaMon, "Mã môn", 10);
            if (err != "") return err;
            err = InputValidator.Required(mon.TenMon, "Tên môn", 100);
            if (err != "") return err;
            return InputValidator.InRange(mon.SoTinChi, 1, 10, "Số tín chỉ");
        }

        public string Insert(MonHocDTO mon)
        {
            string err = Validate(mon);
            if (err != "") return err;
            mon.MaMon = mon.MaMon.Trim();
            mon.TenMon = mon.TenMon.Trim();
            if (dal.Exists(mon.MaMon)) return "Mã môn '" + mon.MaMon + "' đã tồn tại.";
            dal.Insert(mon);
            return "";
        }

        public string Update(MonHocDTO mon)
        {
            string err = Validate(mon);
            if (err != "") return err;
            mon.MaMon = mon.MaMon.Trim();
            mon.TenMon = mon.TenMon.Trim();
            if (!dal.Exists(mon.MaMon)) return "Môn học '" + mon.MaMon + "' không tồn tại.";
            dal.Update(mon);
            return "";
        }

        /// <summary>Chặn xóa khi môn học đã có điểm.</summary>
        public string Delete(string maMon)
        {
            if (string.IsNullOrWhiteSpace(maMon)) return "Vui lòng chọn môn học cần xóa.";
            maMon = maMon.Trim();
            if (!dal.Exists(maMon)) return "Môn học '" + maMon + "' không tồn tại.";
            int soKQ = dal.CountKetQua(maMon);
            if (soKQ > 0)
                return "Không thể xóa môn học '" + maMon + "' vì đã có " + soKQ + " kết quả học tập.";
            dal.Delete(maMon);
            return "";
        }
    }
}
