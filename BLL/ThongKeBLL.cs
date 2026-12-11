using System;
using System.Data;
using DAL;

namespace BLL
{
    public class ThongKeBLL
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public DataTable SoLuongTheoKhoa() { return dal.SoLuongTheoKhoa(); }

        public DataTable SoLuongTheoLop() { return dal.SoLuongTheoLop(); }

        public DataTable TyLeQuaMon() { return dal.TyLeQuaMon(); }

        public DataTable DanhSachSinhVien() { return dal.DanhSachSinhVien(); }

        public DataTable BangDiem() { return dal.BangDiem(); }
    }
}
