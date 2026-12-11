using System;
using System.Data;

namespace DAL
{
    /// <summary>Các truy vấn tổng hợp (GROUP BY, COUNT, AVG) cho FrmThongKe.</summary>
    public class ThongKeDAL
    {
        public DataTable SoLuongTheoKhoa()
        {
            string sql =
                "SELECT k.MaKhoa AS [Mã khoa], k.TenKhoa AS [Tên khoa], " +
                "       COUNT(DISTINCT l.MaLop) AS [Số lớp], COUNT(sv.MaSV) AS [Số sinh viên] " +
                "FROM Khoa k " +
                "LEFT JOIN Lop l ON l.MaKhoa = k.MaKhoa " +
                "LEFT JOIN SinhVien sv ON sv.MaLop = l.MaLop " +
                "GROUP BY k.MaKhoa, k.TenKhoa " +
                "ORDER BY k.MaKhoa";
            return DBConnect.GetDataTable(sql);
        }

        public DataTable SoLuongTheoLop()
        {
            string sql =
                "SELECT l.MaLop AS [Mã lớp], l.TenLop AS [Tên lớp], k.TenKhoa AS [Khoa], " +
                "       COUNT(sv.MaSV) AS [Số sinh viên] " +
                "FROM Lop l " +
                "INNER JOIN Khoa k ON l.MaKhoa = k.MaKhoa " +
                "LEFT JOIN SinhVien sv ON sv.MaLop = l.MaLop " +
                "GROUP BY l.MaLop, l.TenLop, k.TenKhoa " +
                "ORDER BY l.MaLop";
            return DBConnect.GetDataTable(sql);
        }

        /// <summary>Tỷ lệ qua môn theo từng môn học (qua môn: điểm tổng kết &gt;= 4.0).</summary>
        public DataTable TyLeQuaMon()
        {
            string sql =
                "SELECT m.MaMon AS [Mã môn], m.TenMon AS [Tên môn], " +
                "       COUNT(kq.MaSV) AS [Số SV có điểm], " +
                "       SUM(CASE WHEN kq.DiemTongKet >= 4.0 THEN 1 ELSE 0 END) AS [Số SV qua môn], " +
                "       CASE WHEN COUNT(kq.MaSV) = 0 THEN 0 " +
                "            ELSE ROUND(100.0 * SUM(CASE WHEN kq.DiemTongKet >= 4.0 THEN 1 ELSE 0 END) / COUNT(kq.MaSV), 2) " +
                "       END AS [Tỷ lệ qua môn (%)], " +
                "       ROUND(AVG(kq.DiemTongKet), 2) AS [Điểm TB] " +
                "FROM MonHoc m " +
                "LEFT JOIN KetQuaHocTap kq ON kq.MaMon = m.MaMon " +
                "GROUP BY m.MaMon, m.TenMon " +
                "ORDER BY m.MaMon";
            return DBConnect.GetDataTable(sql);
        }

        public DataTable DanhSachSinhVien()
        {
            string sql =
                "SELECT sv.MaSV AS [Mã SV], sv.HoTen AS [Họ tên], sv.NgaySinh AS [Ngày sinh], " +
                "       sv.GioiTinh AS [Giới tính], sv.DiaChi AS [Địa chỉ], sv.SDT AS [SĐT], sv.Email AS [Email], " +
                "       l.TenLop AS [Lớp], k.TenKhoa AS [Khoa] " +
                "FROM SinhVien sv " +
                "INNER JOIN Lop l ON sv.MaLop = l.MaLop " +
                "INNER JOIN Khoa k ON l.MaKhoa = k.MaKhoa " +
                "ORDER BY sv.MaSV";
            return DBConnect.GetDataTable(sql);
        }

        public DataTable BangDiem()
        {
            string sql =
                "SELECT sv.MaSV AS [Mã SV], sv.HoTen AS [Họ tên], l.TenLop AS [Lớp], " +
                "       m.TenMon AS [Môn học], kq.DiemQuaTrinh AS [Điểm quá trình], kq.DiemThi AS [Điểm thi], " +
                "       kq.DiemTongKet AS [Điểm tổng kết], kq.XepLoai AS [Xếp loại] " +
                "FROM KetQuaHocTap kq " +
                "INNER JOIN SinhVien sv ON kq.MaSV = sv.MaSV " +
                "INNER JOIN Lop l ON sv.MaLop = l.MaLop " +
                "INNER JOIN MonHoc m ON kq.MaMon = m.MaMon " +
                "ORDER BY sv.MaSV, m.MaMon";
            return DBConnect.GetDataTable(sql);
        }
    }
}
