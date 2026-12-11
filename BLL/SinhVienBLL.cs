using System;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL dal = new SinhVienDAL();
        private readonly LopDAL lopDal = new LopDAL();

        /// <summary>Tìm kiếm theo Mã SV/Họ tên và lọc theo Khoa/Lớp (rỗng = không lọc).</summary>
        public DataTable Search(string keyword, string maKhoa, string maLop)
        {
            string kw = string.IsNullOrWhiteSpace(keyword) ? "" : keyword.Trim();
            string khoa = string.IsNullOrWhiteSpace(maKhoa) ? null : maKhoa.Trim();
            string lop = string.IsNullOrWhiteSpace(maLop) ? null : maLop.Trim();
            return dal.Search(kw, khoa, lop);
        }

        private string Validate(SinhVienDTO sv)
        {
            string err = InputValidator.Required(sv.MaSV, "Mã sinh viên", 15);
            if (err != "") return err;
            err = InputValidator.Required(sv.HoTen, "Họ tên", 100);
            if (err != "") return err;
            err = InputValidator.DateNotInFuture(sv.NgaySinh, "Ngày sinh");
            if (err != "") return err;
            if (sv.GioiTinh != "Nam" && sv.GioiTinh != "Nữ") return "Giới tính phải là Nam hoặc Nữ.";
            err = InputValidator.MaxLength(sv.DiaChi, 200, "Địa chỉ");
            if (err != "") return err;
            err = InputValidator.Phone(sv.SDT);
            if (err != "") return err;
            err = InputValidator.Email(sv.Email);
            if (err != "") return err;
            err = InputValidator.Required(sv.MaLop, "Lớp");
            if (err != "") return err;
            if (!lopDal.Exists(sv.MaLop.Trim())) return "Lớp '" + sv.MaLop + "' không tồn tại.";
            return "";
        }

        private static void Normalize(SinhVienDTO sv)
        {
            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();
            sv.MaLop = sv.MaLop.Trim();
        }

        public string Insert(SinhVienDTO sv)
        {
            string err = Validate(sv);
            if (err != "") return err;
            Normalize(sv);
            if (dal.Exists(sv.MaSV)) return "Mã sinh viên '" + sv.MaSV + "' đã tồn tại.";
            dal.Insert(sv);
            return "";
        }

        public string Update(SinhVienDTO sv)
        {
            string err = Validate(sv);
            if (err != "") return err;
            Normalize(sv);
            if (!dal.Exists(sv.MaSV)) return "Sinh viên '" + sv.MaSV + "' không tồn tại.";
            dal.Update(sv);
            return "";
        }

        /// <summary>Chặn xóa khi sinh viên đã có kết quả học tập.</summary>
        public string Delete(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV)) return "Vui lòng chọn sinh viên cần xóa.";
            maSV = maSV.Trim();
            if (!dal.Exists(maSV)) return "Sinh viên '" + maSV + "' không tồn tại.";
            int soKQ = dal.CountKetQua(maSV);
            if (soKQ > 0)
                return "Không thể xóa sinh viên '" + maSV + "' vì đã có " + soKQ + " kết quả học tập.";
            dal.Delete(maSV);
            return "";
        }
    }
}
