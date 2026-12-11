using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL dal = new KhoaDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        private static string Validate(KhoaDTO khoa)
        {
            string err = InputValidator.Required(khoa.MaKhoa, "Mã khoa", 10);
            if (err != "") return err;
            return InputValidator.Required(khoa.TenKhoa, "Tên khoa", 100);
        }

        public string Insert(KhoaDTO khoa)
        {
            string err = Validate(khoa);
            if (err != "") return err;
            khoa.MaKhoa = khoa.MaKhoa.Trim();
            khoa.TenKhoa = khoa.TenKhoa.Trim();
            if (dal.Exists(khoa.MaKhoa)) return "Mã khoa '" + khoa.MaKhoa + "' đã tồn tại.";
            dal.Insert(khoa);
            return "";
        }

        public string Update(KhoaDTO khoa)
        {
            string err = Validate(khoa);
            if (err != "") return err;
            khoa.MaKhoa = khoa.MaKhoa.Trim();
            khoa.TenKhoa = khoa.TenKhoa.Trim();
            if (!dal.Exists(khoa.MaKhoa)) return "Khoa '" + khoa.MaKhoa + "' không tồn tại.";
            dal.Update(khoa);
            return "";
        }

        /// <summary>Chặn xóa khi khoa còn lớp.</summary>
        public string Delete(string maKhoa)
        {
            if (string.IsNullOrWhiteSpace(maKhoa)) return "Vui lòng chọn khoa cần xóa.";
            maKhoa = maKhoa.Trim();
            if (!dal.Exists(maKhoa)) return "Khoa '" + maKhoa + "' không tồn tại.";
            int soLop = dal.CountLop(maKhoa);
            if (soLop > 0)
                return "Không thể xóa khoa '" + maKhoa + "' vì còn " + soLop + " lớp thuộc khoa này.";
            dal.Delete(maKhoa);
            return "";
        }
    }
}
