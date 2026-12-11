using System;
using System.Data;
using DTO;

namespace DAL
{
    public class SinhVienDAL
    {
        /// <summary>
        /// Tìm kiếm theo Mã SV / Họ tên và lọc theo Khoa, Lớp (tham số null = không lọc).
        /// </summary>
        public DataTable Search(string keyword, string maKhoa, string maLop)
        {
            string sql =
                "SELECT sv.MaSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiaChi, sv.SDT, sv.Email, " +
                "       sv.MaLop, l.TenLop, l.MaKhoa, k.TenKhoa " +
                "FROM SinhVien sv " +
                "INNER JOIN Lop l ON sv.MaLop = l.MaLop " +
                "INNER JOIN Khoa k ON l.MaKhoa = k.MaKhoa " +
                "WHERE (@Keyword = N'' OR sv.MaSV LIKE N'%' + @Keyword + N'%' OR sv.HoTen LIKE N'%' + @Keyword + N'%') " +
                "  AND (@MaKhoa IS NULL OR l.MaKhoa = @MaKhoa) " +
                "  AND (@MaLop IS NULL OR sv.MaLop = @MaLop) " +
                "ORDER BY sv.MaSV";
            return DBConnect.GetDataTable(sql,
                DBConnect.Param("@Keyword", keyword ?? ""),
                DBConnect.Param("@MaKhoa", maKhoa),
                DBConnect.Param("@MaLop", maLop));
        }

        public bool Exists(string maSV)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM SinhVien WHERE MaSV = @MaSV",
                DBConnect.Param("@MaSV", maSV));
            return Convert.ToInt32(o) > 0;
        }

        public int CountKetQua(string maSV)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM KetQuaHocTap WHERE MaSV = @MaSV",
                DBConnect.Param("@MaSV", maSV));
            return Convert.ToInt32(o);
        }

        public int Insert(SinhVienDTO sv)
        {
            string sql = "INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop) " +
                         "VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @Email, @MaLop)";
            return DBConnect.ExecuteNonQuery(sql,
                DBConnect.Param("@MaSV", sv.MaSV),
                DBConnect.Param("@HoTen", sv.HoTen),
                DBConnect.Param("@NgaySinh", sv.NgaySinh),
                DBConnect.Param("@GioiTinh", sv.GioiTinh),
                DBConnect.Param("@DiaChi", DBConnect.NullIfEmpty(sv.DiaChi)),
                DBConnect.Param("@SDT", DBConnect.NullIfEmpty(sv.SDT)),
                DBConnect.Param("@Email", DBConnect.NullIfEmpty(sv.Email)),
                DBConnect.Param("@MaLop", sv.MaLop));
        }

        public int Update(SinhVienDTO sv)
        {
            string sql = "UPDATE SinhVien SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, " +
                         "DiaChi = @DiaChi, SDT = @SDT, Email = @Email, MaLop = @MaLop WHERE MaSV = @MaSV";
            return DBConnect.ExecuteNonQuery(sql,
                DBConnect.Param("@HoTen", sv.HoTen),
                DBConnect.Param("@NgaySinh", sv.NgaySinh),
                DBConnect.Param("@GioiTinh", sv.GioiTinh),
                DBConnect.Param("@DiaChi", DBConnect.NullIfEmpty(sv.DiaChi)),
                DBConnect.Param("@SDT", DBConnect.NullIfEmpty(sv.SDT)),
                DBConnect.Param("@Email", DBConnect.NullIfEmpty(sv.Email)),
                DBConnect.Param("@MaLop", sv.MaLop),
                DBConnect.Param("@MaSV", sv.MaSV));
        }

        public int Delete(string maSV)
        {
            return DBConnect.ExecuteNonQuery("DELETE FROM SinhVien WHERE MaSV = @MaSV",
                DBConnect.Param("@MaSV", maSV));
        }
    }
}
