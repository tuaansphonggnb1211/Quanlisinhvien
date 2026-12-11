using System;
using System.Data;
using DTO;

namespace DAL
{
    public class MonHocDAL
    {
        public DataTable GetAll()
        {
            return DBConnect.GetDataTable("SELECT MaMon, TenMon, SoTinChi FROM MonHoc ORDER BY MaMon");
        }

        public bool Exists(string maMon)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM MonHoc WHERE MaMon = @MaMon",
                DBConnect.Param("@MaMon", maMon));
            return Convert.ToInt32(o) > 0;
        }

        public int CountKetQua(string maMon)
        {
            object o = DBConnect.ExecuteScalar("SELECT COUNT(*) FROM KetQuaHocTap WHERE MaMon = @MaMon",
                DBConnect.Param("@MaMon", maMon));
            return Convert.ToInt32(o);
        }

        public int Insert(MonHocDTO mon)
        {
            return DBConnect.ExecuteNonQuery(
                "INSERT INTO MonHoc (MaMon, TenMon, SoTinChi) VALUES (@MaMon, @TenMon, @SoTinChi)",
                DBConnect.Param("@MaMon", mon.MaMon),
                DBConnect.Param("@TenMon", mon.TenMon),
                DBConnect.Param("@SoTinChi", mon.SoTinChi));
        }

        public int Update(MonHocDTO mon)
        {
            return DBConnect.ExecuteNonQuery(
                "UPDATE MonHoc SET TenMon = @TenMon, SoTinChi = @SoTinChi WHERE MaMon = @MaMon",
                DBConnect.Param("@TenMon", mon.TenMon),
                DBConnect.Param("@SoTinChi", mon.SoTinChi),
                DBConnect.Param("@MaMon", mon.MaMon));
        }

        public int Delete(string maMon)
        {
            return DBConnect.ExecuteNonQuery("DELETE FROM MonHoc WHERE MaMon = @MaMon",
                DBConnect.Param("@MaMon", maMon));
        }
    }
}
