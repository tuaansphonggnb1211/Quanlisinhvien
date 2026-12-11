using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class LopBLL
    {
        private readonly LopDAL dal = new LopDAL();
        private readonly KhoaDAL khoaDal = new KhoaDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable GetByKhoa(string maKhoa)
        {
            return dal.GetByKhoa(maKhoa);
        }

        private string Validate(LopDTO lop)
        {
            string err = InputValidator.Required(lop.MaLop, "Mã lớp", 10);
            if (err != "") return err;
            err = InputValidator.Required(lop.TenLop, "Tên lớp", 100);
            if (err != "") return err;
            err = InputValidator.Required(lop.MaKhoa, "Khoa");
            if (err != "") return err;
            if (!khoaDal.Exists(lop.MaKhoa.Trim())) return "Khoa '" + lop.MaKhoa + "' không tồn tại.";
            return "";
        }

        public string Insert(LopDTO lop)
        {
            string err = Validate(lop);
            if (err != "") return err;
            lop.MaLop = lop.MaLop.Trim();
            lop.TenLop = lop.TenLop.Trim();
            lop.MaKhoa = lop.MaKhoa.Trim();
            if (dal.Exists(lop.MaLop)) return "Mã lớp '" + lop.MaLop + "' đã tồn tại.";
            dal.Insert(lop);
            return "";
        }

        public string Update(LopDTO lop)
        {
            string err = Validate(lop);
            if (err != "") return err;
            lop.MaLop = lop.MaLop.Trim();
            lop.TenLop = lop.TenLop.Trim();
            lop.MaKhoa = lop.MaKhoa.Trim();
            if (!dal.Exists(lop.MaLop)) return "Lớp '" + lop.MaLop + "' không tồn tại.";
            dal.Update(lop);
            return "";
        }

        /// <summary>Chặn xóa khi lớp còn sinh viên.</summary>
        public string Delete(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop)) return "Vui lòng chọn lớp cần xóa.";
            maLop = maLop.Trim();
            if (!dal.Exists(maLop)) return "Lớp '" + maLop + "' không tồn tại.";
            int soSV = dal.CountSinhVien(maLop);
            if (soSV > 0)
                return "Không thể xóa lớp '" + maLop + "' vì còn " + soSV + " sinh viên thuộc lớp này.";
            dal.Delete(maLop);
            return "";
        }
    }
}
