using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class KetQuaHocTapBLL
    {
        private readonly KetQuaHocTapDAL dal = new KetQuaHocTapDAL();

        public const double TyLeQuaTrinh = 0.3;   // 30% điểm quá trình
        public const double TyLeThi = 0.7;        // 70% điểm thi

        public DataTable GetBangDiem(string maLop, string maMon)
        {
            return dal.GetBangDiem(maLop, maMon);
        }

        /// <summary>Điểm tổng kết (hệ 10) = 30% điểm quá trình + 70% điểm thi, làm tròn 2 chữ số.</summary>
        public static double TinhDiemTongKet(double diemQuaTrinh, double diemThi)
        {
            return Math.Round(diemQuaTrinh * TyLeQuaTrinh + diemThi * TyLeThi, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>Xếp loại: A &gt;= 8.5; B &gt;= 7.0; C &gt;= 5.5; D &gt;= 4.0; còn lại F.</summary>
        public static string XepLoai(double diemTongKet)
        {
            if (diemTongKet >= 8.5) return "A";
            if (diemTongKet >= 7.0) return "B";
            if (diemTongKet >= 5.5) return "C";
            if (diemTongKet >= 4.0) return "D";
            return "F";
        }

        /// <summary>Kiểm tra điểm 0-10, tính lại điểm tổng kết + xếp loại rồi lưu.</summary>
        public string Save(List<KetQuaHocTapDTO> list)
        {
            if (list == null || list.Count == 0) return "Không có điểm nào để lưu.";

            foreach (KetQuaHocTapDTO kq in list)
            {
                string err = InputValidator.InRange(kq.DiemQuaTrinh, 0, 10, "Điểm quá trình của " + kq.MaSV);
                if (err != "") return err;
                err = InputValidator.InRange(kq.DiemThi, 0, 10, "Điểm thi của " + kq.MaSV);
                if (err != "") return err;

                kq.DiemTongKet = TinhDiemTongKet(kq.DiemQuaTrinh, kq.DiemThi);
                kq.XepLoai = XepLoai(kq.DiemTongKet);
            }

            dal.SaveList(list);
            return "";
        }
    }
}
