using System;
using System.Data;
using DTO;

namespace DAL
{
    public class LopDAL
    {
        private const string SelectLop =
            "SELECT l.MaLop, l.TenLop, l.MaKhoa, k.TenKhoa FROM Lop l " +
            "INNER JOIN Khoa k ON l.MaKhoa = k.MaKhoa ";

        public DataTable GetAll()
        {
            return DBConnect.GetDataTable(SelectLop + "ORDER BY l.MaLop");
        }

        public DataTable GetByKhoa(string maKhoa)
        {
            return DBConnect.GetDataTable(SelectLop + "WHERE l.MaKhoa = @MaKhoa ORDER BY l.MaLop",
                DBConnect.Param("@MaKhoa", maKhoa));
        }

        public bool Exists(string maLop)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Lop WHERE MaLop = @MaLop",
                DBConnect.Param("@MaLop", maLop));
            return Convert.ToInt32(o) > 0;
        }

        public int CountSinhVien(string maLop)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM SinhVien WHERE MaLop = @MaLop",
                DBConnect.Param("@MaLop", maLop));
            return Convert.ToInt32(o);
        }

        public int Insert(LopDTO lop)
        {
            return DBConnect.ExecuteNonQuery(
                "INSERT INTO Lop (MaLop, TenLop, MaKhoa) VALUES (@MaLop, @TenLop, @MaKhoa)",
                DBConnect.Param("@MaLop", lop.MaLop),
                DBConnect.Param("@TenLop", lop.TenLop),
                DBConnect.Param("@MaKhoa", lop.MaKhoa));
        }

        public int Update(LopDTO lop)
        {
            return DBConnect.ExecuteNonQuery(
                "UPDATE Lop SET TenLop = @TenLop, MaKhoa = @MaKhoa WHERE MaLop = @MaLop",
                DBConnect.Param("@TenLop", lop.TenLop),
                DBConnect.Param("@MaKhoa", lop.MaKhoa),
                DBConnect.Param("@MaLop", lop.MaLop));
        }

        public int Delete(string maLop)
        {
            return DBConnect.ExecuteNonQuery("DELETE FROM Lop WHERE MaLop = @MaLop",
                DBConnect.Param("@MaLop", maLop));
        }
    }
}
