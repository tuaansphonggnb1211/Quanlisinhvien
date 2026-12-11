# Xây dựng hệ thống quản lý sinh viên EPU

Phần mềm desktop quản lý sinh viên viết bằng **C# WinForms** theo mô hình **3 lớp (GUI - BLL - DAL)**, dữ liệu lưu trên **SQL Server**.

## 📌 Giới thiệu đề tài

- **Học phần:** Lập trình .NET
- **Khoa:** Công nghệ thông tin - Trường Đại học Điện Lực (EPU)
- **Lớp:** D19CNPM3
- **Đề tài:** Xây dựng hệ thống quản lý sinh viên EPU

## 👥 Thành viên và phân công nhiệm vụ

| STT | Thành viên | Mã sinh viên | Vai trò chính | Giao diện phụ trách | Nhánh Git |
| :-: | :--- | :--- | :--- | :--- | :--- |
| 1 | Phạm Tuân Phong | 24810310267 | Đăng nhập, phân quyền, đổi mật khẩu, danh mục Khoa và Lớp | `FrmLogin`, `FrmMain`, `FrmDoiMatKhau`, `FrmKhoa`, `FrmLop` | `feature/auth-khoa-lop` |
| 2 | Lê Trí Thành | 24810310257 | Quản lý sinh viên, kiểm tra dữ liệu nhập | `FrmSinhVien` | `feature/quanly-sinhvien` |
| 3 | Phạm Hoàng Anh | 24810310201 | Môn học, nhập điểm, thống kê và xuất Excel | `FrmMonHoc`, `FrmNhapDiem`, `FrmThongKe` | `feature/monhoc-diem-thongke` |

## 🛠️ Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (.NET Framework 4.8) |
| Cơ sở dữ liệu | SQL Server (truy cập bằng ADO.NET, `System.Data.SqlClient`) |
| Thư viện | ClosedXML 0.102.2 (xuất file Excel) |
| Công cụ | Visual Studio, SQL Server Management Studio (SSMS), Git và GitHub |

## 🏗️ Kiến trúc 3 lớp

```
GUI  (Windows Forms)   ->   BLL  (Nghiệp vụ, kiểm tra dữ liệu)   ->   DAL  (Truy vấn SQL)   ->   SQL Server
                  \________________ DTO (đối tượng truyền dữ liệu giữa các lớp) ________________/
```

```
Quanlisinhvien/
├── DTO/                  Các lớp dữ liệu: TaiKhoanDTO, KhoaDTO, LopDTO, SinhVienDTO, MonHocDTO, KetQuaHocTapDTO
├── DAL/                  Truy cập CSDL: DBConnect, TaiKhoanDAL, KhoaDAL, LopDAL, SinhVienDAL, MonHocDAL, KetQuaHocTapDAL, ThongKeDAL
├── BLL/                  Nghiệp vụ: TaiKhoanBLL, KhoaBLL, LopBLL, SinhVienBLL, MonHocBLL, KetQuaHocTapBLL, ThongKeBLL, InputValidator
├── GUI/                  Giao diện WinForms, Program.cs, App.config
├── QLSV.sln              Solution mở bằng Visual Studio
├── QuanLySinhVien.sql    Script tạo CSDL, bảng và dữ liệu mẫu
└── README.md
```

## ✨ Chức năng chính

- **Đăng nhập, đăng xuất, đổi mật khẩu.** Mật khẩu được lưu dưới dạng mã băm SHA-256, không lưu dạng chữ thường.
- **Quản lý Khoa, Lớp, Môn học** (thêm, sửa, xóa, xem danh sách).
- **Quản lý sinh viên:** thêm, sửa, xóa, tìm kiếm theo từ khóa, lọc theo Khoa và Lớp.
- **Nhập điểm** theo Lớp và Môn học, tự tính điểm tổng kết và xếp loại.
- **Thống kê** và **xuất Excel (.xlsx)**:
  - Số lượng sinh viên theo Khoa
  - Số lượng sinh viên theo Lớp
  - Tỷ lệ qua môn theo môn học
  - Danh sách sinh viên
  - Bảng điểm

### Phân quyền

| Vai trò | Quyền hạn |
| :--- | :--- |
| `Admin` (Giáo vụ) | Toàn quyền, thấy đầy đủ menu Danh mục (Khoa, Lớp, Môn học) |
| `User` (Giảng viên / Sinh Viên) | Chỉ xem thông tin và tra cứu điểm, không thấy menu Danh mục |

### Quy tắc nghiệp vụ

- **Điểm tổng kết** = 30% điểm quá trình + 70% điểm thi (hệ 10, làm tròn 2 chữ số).
- **Xếp loại:** A (từ 8.5), B (từ 7.0), C (từ 5.5), D (từ 4.0), còn lại F.
- Điểm nhập vào phải nằm trong khoảng 0 đến 10 (nhập số thập phân bằng dấu `.`).
- Số điện thoại gồm 10 số bắt đầu bằng 0 hoặc +84 kèm 9 số; email phải đúng định dạng.
- Không cho xóa dữ liệu còn liên kết: không xóa Khoa còn Lớp, Lớp còn sinh viên, sinh viên hoặc môn học còn điểm.

## ⚙️ Cài đặt và chạy chương trình

**Yêu cầu:** Windows, Visual Studio 2022 (có workload *.NET desktop development*), .NET Framework 4.8, SQL Server (bản Express hoặc LocalDB cũng được) và SSMS.

### Bước 1: Lấy mã nguồn

```powershell
git clone https://github.com/tuaansphonggnb1211/Quanlisinhvien.git
cd Quanlisinhvien
```

### Bước 2: Tạo cơ sở dữ liệu

Cách 1: mở `QuanLySinhVien.sql` bằng SSMS, kết nối vào SQL Server rồi bấm **Execute (F5)**.

Cách 2: dùng dòng lệnh (máy có `sqlcmd`):

```powershell
sqlcmd -S . -E -f 65001 -i QuanLySinhVien.sql
```

Script tạo database `QuanLySinhVien` cùng các bảng `TaiKhoan`, `Khoa`, `Lop`, `SinhVien`, `MonHoc`, `KetQuaHocTap` và dữ liệu mẫu.

> ⚠️ Script xóa và tạo lại toàn bộ các bảng, nên chạy lại sẽ mất dữ liệu bạn đã nhập.

### Bước 3: Cấu hình chuỗi kết nối

Mở `GUI/App.config` và kiểm tra:

```xml
<add name="QLSVConnection"
     connectionString="Data Source=.;Initial Catalog=QuanLySinhVien;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

Đổi `Data Source` cho khớp với SQL Server trên máy bạn:

| Máy bạn dùng | Giá trị `Data Source` |
| :--- | :--- |
| SQL Server mặc định | `.` |
| SQL Server Express | `.\SQLEXPRESS` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

### Bước 4: Chạy chương trình

1. Mở `QLSV.sln` bằng Visual Studio.
2. Chuột phải project **GUI**, chọn **Set as Startup Project**.
3. Nhấn **F5** (lần đầu Visual Studio tự tải thư viện ClosedXML).

### Tài khoản mẫu

| Tên đăng nhập | Mật khẩu | Vai trò |
| :--- | :--- | :--- |
| `admin` | `123456` | Admin (toàn quyền) |
| `user` | `123456` | User (chỉ xem) |

## 🌿 Quy trình làm việc với Git

Mỗi thành viên làm trên một nhánh riêng, đẩy lên rồi gộp bằng Pull Request:

```
feature/...  ->  develop  ->  master
```

- `master`: bản hoàn chỉnh, ổn định.
- `develop`: nơi gộp code các thành viên trước khi đưa sang `master`.
- `feature/...`: nhánh riêng của từng thành viên (xem cột "Nhánh Git" ở bảng phân công).

Sau khi kéo code mới về (`git pull`), mỗi thành viên cần chạy lại file `QuanLySinhVien.sql` trên máy của mình và chỉnh `Data Source` trong `App.config` cho khớp với SQL Server của máy đó. Dữ liệu không đồng bộ qua Git, mỗi máy giữ dữ liệu riêng.

## ❓ Lỗi thường gặp

| Hiện tượng | Cách xử lý |
| :--- | :--- |
| Báo lỗi `Cannot open database "QuanLySinhVien"` | Chưa chạy file `QuanLySinhVien.sql` |
| Báo lỗi `A network-related or instance-specific error` | `Data Source` trong `App.config` chưa đúng tên SQL Server |
| Đăng nhập báo sai tên hoặc mật khẩu | Chưa chạy lại file SQL mới, hoặc `Initial Catalog` chưa là `QuanLySinhVien` |
| Không chạy được bằng VS Code | Dự án dùng .NET Framework 4.8 (WinForms), hãy mở và chạy bằng Visual Studio |
