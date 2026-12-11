using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class KetQuaHocTapDAL
    {
        /// <summary>
        /// Lấy danh sách toàn bộ sinh viên của lớp kèm điểm của môn đã chọn
        /// (sinh viên chưa có điểm sẽ có các cột điểm = NULL).
        /// </summary>
        public DataTable GetBangDiem(string maLop, string maMon)
        {
            string sql =
                "SELECT sv.MaSV, sv.HoTen, kq.DiemQuaTrinh, kq.DiemThi, kq.DiemTongKet, kq.XepLoai " +
                "FROM SinhVien sv " +
                "LEFT JOIN KetQuaHocTap kq ON kq.MaSV = sv.MaSV AND kq.MaMon = @MaMon " +
                "WHERE sv.MaLop = @MaLop " +
                "ORDER BY sv.MaSV";
            return DBConnect.GetDataTable(sql,
                DBConnect.Param("@MaMon", maMon),
                DBConnect.Param("@MaLop", maLop));
        }

        /// <summary>Lưu (thêm mới hoặc cập nhật) danh sách điểm trong một transaction.</summary>
        public int SaveList(List<KetQuaHocTapDTO> list)
        {
            const string sql =
                "IF EXISTS (SELECT 1 FROM KetQuaHocTap WHERE MaSV = @MaSV AND MaMon = @MaMon) " +
                "    UPDATE KetQuaHocTap SET DiemQuaTrinh = @DiemQuaTrinh, DiemThi = @DiemThi, " +
                "           DiemTongKet = @DiemTongKet, XepLoai = @XepLoai " +
                "    WHERE MaSV = @MaSV AND MaMon = @MaMon " +
                "ELSE " +
                "    INSERT INTO KetQuaHocTap (MaSV, MaMon, DiemQuaTrinh, DiemThi, DiemTongKet, XepLoai) " +
                "    VALUES (@MaSV, @MaMon, @DiemQuaTrinh, @DiemThi, @DiemTongKet, @XepLoai)";

            int count = 0;
            using (SqlConnection conn = DBConnect.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (KetQuaHocTapDTO kq in list)
                        {
                            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.Add(DBConnect.Param("@MaSV", kq.MaSV));
                                cmd.Parameters.Add(DBConnect.Param("@MaMon", kq.MaMon));
                                cmd.Parameters.Add(DBConnect.Param("@DiemQuaTrinh", kq.DiemQuaTrinh));
                                cmd.Parameters.Add(DBConnect.Param("@DiemThi", kq.DiemThi));
                                cmd.Parameters.Add(DBConnect.Param("@DiemTongKet", kq.DiemTongKet));
                                cmd.Parameters.Add(DBConnect.Param("@XepLoai", kq.XepLoai));
                                cmd.ExecuteNonQuery();
                                count++;
                            }
                        }
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            return count;
        }
    }
}
