using System;
using System.Data;
using DTO;

namespace DAL
{
    public class KhoaDAL
    {
        public DataTable GetAll()
        {
            return DBConnect.GetDataTable("SELECT MaKhoa, TenKhoa FROM Khoa ORDER BY MaKhoa");
        }

        public bool Exists(string maKhoa)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Khoa WHERE MaKhoa = @MaKhoa",
                DBConnect.Param("@MaKhoa", maKhoa));
            return Convert.ToInt32(o) > 0;
        }

        public int CountLop(string maKhoa)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Lop WHERE MaKhoa = @MaKhoa",
                DBConnect.Param("@MaKhoa", maKhoa));
            return Convert.ToInt32(o);
        }

        public int Insert(KhoaDTO khoa)
        {
            return DBConnect.ExecuteNonQuery("INSERT INTO Khoa (MaKhoa, TenKhoa) VALUES (@MaKhoa, @TenKhoa)",
                DBConnect.Param("@MaKhoa", khoa.MaKhoa),
                DBConnect.Param("@TenKhoa", khoa.TenKhoa));
        }

        public int Update(KhoaDTO khoa)
        {
            return DBConnect.ExecuteNonQuery("UPDATE Khoa SET TenKhoa = @TenKhoa WHERE MaKhoa = @MaKhoa",
                DBConnect.Param("@TenKhoa", khoa.TenKhoa),
                DBConnect.Param("@MaKhoa", khoa.MaKhoa));
        }

        public int Delete(string maKhoa)
        {
            return DBConnect.ExecuteNonQuery("DELETE FROM Khoa WHERE MaKhoa = @MaKhoa",
                DBConnect.Param("@MaKhoa", maKhoa));
        }
    }
}
