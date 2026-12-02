
# Phần mềm quản lý quán cà phê T1

Phần mềm quản lý quán cà phê được xây dựng bằng **C# Windows Forms**, **.NET Framework 4.8** và **SQL Server** (mặc định LocalDB). Dự án phục vụ đồ án môn Lập trình .NET, được phát triển theo nhóm 3 thành viên.

> **Lưu ý:** Toàn bộ nhóm dùng chung schema đã chốt trong `Database/ScriptDB.sql`, chạy trên `.NET Framework 4.8` và mở bằng `QuanLyQuanCaPhe.sln`. Cơ sở dữ liệu được phần mềm **tự động tạo** ngay lần chạy đầu tiên. Không tự ý thay đổi cấu trúc DB, tên bảng/cột hoặc namespace khi chưa trao đổi với nhóm.

---

## 1. Mục tiêu dự án

Xây dựng ứng dụng desktop hỗ trợ các nghiệp vụ cơ bản của quán cà phê:

- Đăng nhập và quản lý nhân viên (kèm tài khoản & phân quyền).
- Quản lý khu vực, bàn và thực đơn (loại món, món).
- Quản lý khách hàng và nhà cung cấp.
- Lập phiếu nhập hàng, cập nhật tồn kho.
- Lập hóa đơn bán hàng, trừ tồn kho, tích điểm khách hàng.
- Tra cứu hóa đơn, in hóa đơn và thống kê doanh thu.

Phạm vi được giữ ở mức vừa phải để nhóm có thể hoàn thành, tích hợp và kiểm thử đúng hạn.

## 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| Ngôn ngữ | C# 7.3 |
| Giao diện | Windows Forms (dựng giao diện bằng code, không dùng Designer) |
| Nền tảng | .NET Framework 4.8 |
| Cơ sở dữ liệu | Microsoft SQL Server (mặc định LocalDB `(localdb)\MSSQLLocalDB`) |
| Kết nối DB | ADO.NET (`System.Data.SqlClient`), tham số hóa truy vấn |
| In ấn | `System.Drawing.Printing` + GDI+ vẽ hóa đơn |
| IDE | Visual Studio 2019/2022 (workload .NET desktop development) |
| Quản lý mã nguồn | Git và GitHub |

Tất cả thành viên nên dùng cùng .NET Framework 4.8 và phiên bản Visual Studio mở được file `QuanLyQuanCaPhe.sln` để tránh lỗi tương thích.

## 3. Phân công thành viên, phạm vi chức năng và danh sách file

Dự án được chia cho **3 thành viên**. Mỗi thành viên chịu trách nhiệm xuyên suốt cả 3 tầng (`GUI`, `BUS`, `DAL`) và các lớp `DTO` liên quan cho phân hệ của mình, đồng thời đảm nhận **tối thiểu 3 lớp kế thừa `System.Windows.Forms.Form`**.

| Thành viên | Họ và tên | Vai trò chính | Nhánh Git |
| :--- | :--- | :--- | :--- |
| **Thành viên 1** | *Hoàng Nghĩa Bảo* | Trưởng nhóm, Hệ thống, Database & Tích hợp | `feature/system-management` |
| **Thành viên 2** | *Đặng Cao Thành Đạt* | Quản lý Danh mục, Sản phẩm & Nhà cung cấp | `feature/product-management` |
| **Thành viên 3** | *Phạm Tuấn Thành* | Quản lý Khách hàng & Giao dịch Nhập / Bán hàng | `feature/sales-inventory` |

---

### Thành viên 1: Trưởng nhóm -- Hệ thống, Database & Tích hợp (`feature/system-management`)

**Công việc đảm nhận:**
- Khởi tạo kiến trúc Solution 3 tầng (`GUI`, `BUS`, `DAL`, `DTO`), cấu hình .NET Framework 4.8, file `QuanLyQuanCaPhe.sln` và tầng kết nối SQL Server (`DatabaseHelper`, `DatabaseInitializer`).
- Thiết kế, chuẩn hóa và quản lý cơ sở dữ liệu dùng chung (`Database/ScriptDB.sql`) và các lớp `DTO` nền tảng.
- Xây dựng chức năng **Đăng nhập** (`frmDangNhap` — đối chiếu mật khẩu SHA-256, kiểm tra trạng thái "Đang làm", lấy vai trò), **Cấu hình kết nối CSDL** (`frmKetNoiCSDL`), **Màn hình chính** (`frmMain` — điều hướng các form nghiệp vụ, phân quyền Quản lý/Nhân viên, đăng xuất), **Quản lý Nhân viên** (`frmNhanVien` — CRUD, tìm kiếm, cấp/đổi mật khẩu) và **Thống kê** (`frmThongKe` — doanh thu, biểu đồ, món bán chạy, hình thức thanh toán).
- Điều phối Git/GitHub, review code, merge các nhánh của thành viên 2 & 3 vào `main`, kiểm thử tích hợp và duy trì tài liệu `README.md`.

| Form | Thư mục / Namespace | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmDangNhap` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `TaiKhoan`, `NhanVien`, `VaiTro` | Đăng nhập bằng `TenDangNhap`/`MatKhau` (băm SHA-256), kiểm tra `TrangThai = N'Đang làm'`, lấy vai trò |
| `frmKetNoiCSDL` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | — | Cấu hình lại máy chủ SQL Server khi máy khác không dùng LocalDB mặc định |
| `frmMain` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `TaiKhoan` (phiên đăng nhập) | Màn hình chính, nhúng các form nghiệp vụ vào panel nội dung, ẩn mục quản lý với tài khoản nhân viên, đăng xuất |
| `frmNhanVien` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `NhanVien`, `TaiKhoan`, `VaiTro` | CRUD & tìm kiếm nhân viên, kiểm tra trùng tên đăng nhập, cấp/đổi mật khẩu, chặn xóa quản lý cuối cùng |
| `frmThongKe` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `HoaDon`, `ChiTietHoaDon`, `Ban`, `Mon` | Doanh thu theo ngày (biểu đồ GDI+), số hóa đơn, món bán ra, bàn đang dùng, trung bình hóa đơn, món bán chạy, hình thức thanh toán |

**Danh sách file phụ trách:**
- **Solution & Tài liệu:** `QuanLyQuanCaPhe.sln`, `.gitignore`, `README.md`, `QuanLyQuanCaPhe/QuanLyQuanCaPhe.csproj`, `App.config`.
- **Database:** `Database/ScriptDB.sql` (chủ trì), `DAL/DatabaseHelper.cs`, `DAL/DatabaseInitializer.cs`.
- **DTO:** `DTO/TaiKhoanDTO.cs`, `DTO/NhanVienDTO.cs`, `DTO/CaiDatDTO.cs` (và giữ đồng bộ toàn bộ thư mục `DTO/`).
- **DAL:** `DAL/TaiKhoanDAL.cs`, `DAL/NhanVienDAL.cs`, `DAL/CaiDatDAL.cs`, `DAL/ThongKeDAL.cs`.
- **BUS:** `BUS/MatKhau.cs`, `BUS/TaiKhoanBUS.cs`, `BUS/NhanVienBUS.cs`, `BUS/CaiDatBUS.cs`, `BUS/ThongKeBUS.cs`.
- **GUI:**
  - `Program.cs` (điểm khởi chạy, chế độ `--selftest`)
  - `GUI/Session.cs`, `GUI/Theme.cs`, `GUI/Utils.cs`
  - `GUI/Controls/UiGrid.cs`, `GUI/Controls/BarChart.cs`, `GUI/Controls/BufferedPanel.cs`
  - `GUI/Forms/frmDangNhap.cs`, `GUI/Forms/frmKetNoiCSDL.cs`
  - `GUI/Forms/frmMain.cs`
  - `GUI/Forms/frmNhanVien.cs`
  - `GUI/Forms/frmThongKe.cs`

---

### Thành viên 2: Quản lý Danh mục, Sản phẩm & Nhà cung cấp (`feature/product-management`)

**Công việc đảm nhận:**
- Xây dựng trọn bộ CRUD, tìm kiếm và kiểm tra ràng buộc khóa ngoại trước khi xóa cho 3 phân hệ: **Thực đơn** (món & loại món), **Bàn & khu vực** và **Nhà cung cấp**.
- Hiển thị tồn kho (`Mon.SoLuongTon`) và giá nhập (`Mon.GiaNhap`) trên màn hình thực đơn; hai cột này do nghiệp vụ nhập/bán hàng cập nhật tự động.

| Form | Thư mục / Namespace | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmThucDon` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `Mon`, `LoaiMon` | CRUD & tìm kiếm món (`TenMon`, `MaLoai`, `Gia`, `GiaNhap`, `SoLuongTon`, `DonViTinh`, `MoTa`, `TrangThai`), CRUD loại món, chặn xóa khi còn dữ liệu liên quan |
| `frmQuanLyBan` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `Ban`, `KhuVuc` | CRUD & tìm kiếm bàn (`TenBan`, `MaKhuVuc`, `SoCho`, `TrangThai`), CRUD khu vực, chặn xóa khu vực còn bàn, nút đồng bộ trạng thái bàn |
| `frmNhaCungCap` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `NhaCungCap` | CRUD & tìm kiếm nhà cung cấp (`TenNCC`, `DienThoai`, `DiaChi`, `GhiChu`, `TrangThai`), chặn xóa nếu đã có phiếu nhập |

**Danh sách file phụ trách:**
- **DTO:** `DTO/NhaCungCapDTO.cs` (món, loại món, bàn, khu vực hiển thị qua `DataTable` do DAL trả về).
- **DAL:** `DAL/ThucDonDAL.cs`, `DAL/BanDAL.cs`, `DAL/KhuVucDAL.cs`, `DAL/NhaCungCapDAL.cs`.
- **BUS:** `BUS/ThucDonBUS.cs`, `BUS/BanBUS.cs`, `BUS/KhuVucBUS.cs`, `BUS/NhaCungCapBUS.cs`.
- **GUI:**
  - `GUI/Forms/frmThucDon.cs`
  - `GUI/Forms/frmQuanLyBan.cs`
  - `GUI/Forms/frmNhaCungCap.cs`

---

### Thành viên 3: Quản lý Khách hàng & Giao dịch Nhập / Bán hàng (`feature/sales-inventory`)

**Công việc đảm nhận:**
- Xây dựng chức năng **Quản lý Khách hàng** (CRUD & tìm kiếm, điểm tích lũy).
- Xây dựng nghiệp vụ **Nhập hàng** và **Bán hàng** dùng SQL transaction để đảm bảo lưu phiếu/hóa đơn, chi tiết và cập nhật tồn kho (`Mon.SoLuongTon`) nhất quán, không cho bán vượt tồn kho.
- Xây dựng nghiệp vụ tích điểm: khi thanh toán hóa đơn có chọn khách hàng, cộng điểm `TongTien / 10.000` vào `KhachHang.DiemTichLuy`.
- Xây dựng màn hình **Hóa đơn** (tra cứu, xem chi tiết, in, hủy) và bộ in hóa đơn `InvoicePrinter`.

| Form | Thư mục / Namespace | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmKhachHang` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `KhachHang`, `HoaDon` | CRUD & tìm kiếm khách hàng (`TenKH`, `SoDienThoai`, `DiaChi`, `DiemTichLuy`, `TrangThai`), chặn xóa nếu đã có hóa đơn |
| `frmNhapHang` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `PhieuNhap`, `ChiTietPhieuNhap`, `Mon`, `NhaCungCap`, `NhanVien` | Lập phiếu nhập, thêm món/số lượng/giá nhập, xác nhận (`Chờ xác nhận` → `Đã xác nhận`) và **cộng `Mon.SoLuongTon`, cập nhật `GiaNhap`** trong transaction |
| `frmBanHang` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `HoaDon`, `ChiTietHoaDon`, `Mon`, `KhachHang`, `Ban`, `NhanVien` | Lập hóa đơn theo bàn (hỗ trợ khách lẻ `MaKH NULL`), gọi món, thanh toán (`Chưa thanh toán` → `Đã thanh toán`), **trừ `Mon.SoLuongTon`**, cộng điểm khách hàng trong transaction |
| `frmHoaDon` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `HoaDon`, `ChiTietHoaDon`, `KhachHang`, `Ban` | Lọc theo ngày/trạng thái/từ khóa (mã hóa đơn, bàn, khách hàng, nhân viên), xem chi tiết, in hóa đơn/tạm tính, hủy hóa đơn chưa thanh toán |

**Danh sách file phụ trách:**
- **DTO:** `DTO/KhachHangDTO.cs`, `DTO/PhieuNhapDTO.cs`, `DTO/ChiTietPhieuNhapDTO.cs`, `DTO/HoaDonDTO.cs`, `DTO/ChiTietHoaDonDTO.cs`.
- **DAL:** `DAL/KhachHangDAL.cs`, `DAL/NhapHangDAL.cs`, `DAL/BanHangDAL.cs`, `DAL/HoaDonDAL.cs`.
- **BUS:** `BUS/KhachHangBUS.cs`, `BUS/NhapHangBUS.cs`, `BUS/BanHangBUS.cs`, `BUS/HoaDonBUS.cs`.
- **GUI:**
  - `GUI/Forms/frmKhachHang.cs`
  - `GUI/Forms/frmNhapHang.cs`
  - `GUI/Forms/frmBanHang.cs`
  - `GUI/Forms/frmHoaDon.cs`
  - `GUI/Printing/InvoicePrinter.cs`

Phân công trên là phân công chính. Các thành viên vẫn phối hợp khi chức năng của mình sử dụng dữ liệu do thành viên khác quản lý.

## 4. Danh mục loại món ban đầu

Dự án sử dụng 5 loại món để dữ liệu demo gọn và dễ kiểm thử:

| Mã loại | Tên loại |
| :--- | :--- |
| `MaLoai` tự tăng | Cà phê Việt Nam |
| | Cà phê Ý |
| | Trà & Trà sữa |
| | Nước ép & Sinh tố |
| | Bánh ngọt |

Có thể bổ sung loại món sau khi cả nhóm thống nhất. Mỗi món thuộc một loại; một loại có thể có nhiều món.

## 5. Cấu trúc Solution và thư mục

Cấu trúc thực tế đã thống nhất (một project duy nhất, tách thư mục theo tầng):

```text
coffee/
├── QuanLyQuanCaPhe.sln
│
├── Database/
│   └── ScriptDB.sql               # Schema + dữ liệu mẫu (nhúng vào assembly khi build)
│
├── QuanLyQuanCaPhe/
│   ├── Program.cs                 # Điểm khởi chạy, chế độ --selftest
│   ├── App.config
│   │
│   ├── DTO/                       # Data Transfer Object
│   │   ├── TaiKhoanDTO.cs
│   │   ├── NhanVienDTO.cs
│   │   ├── KhachHangDTO.cs
│   │   ├── NhaCungCapDTO.cs
│   │   ├── PhieuNhapDTO.cs
│   │   ├── ChiTietPhieuNhapDTO.cs
│   │   ├── HoaDonDTO.cs
│   │   ├── ChiTietHoaDonDTO.cs
│   │   └── CaiDatDTO.cs
│   │
│   ├── DAL/                       # Data Access Layer
│   │   ├── DatabaseHelper.cs      # Kết nối, Query/Execute/Scalar, tham số hóa
│   │   ├── DatabaseInitializer.cs # Tự tạo CSDL từ ScriptDB.sql
│   │   ├── TaiKhoanDAL.cs
│   │   ├── NhanVienDAL.cs
│   │   ├── KhuVucDAL.cs
│   │   ├── BanDAL.cs
│   │   ├── ThucDonDAL.cs
│   │   ├── KhachHangDAL.cs
│   │   ├── NhaCungCapDAL.cs
│   │   ├── NhapHangDAL.cs
│   │   ├── BanHangDAL.cs
│   │   ├── HoaDonDAL.cs
│   │   ├── ThongKeDAL.cs
│   │   └── CaiDatDAL.cs
│   │
│   ├── BUS/                       # Business Logic Layer
│   │   ├── MatKhau.cs             # Băm mật khẩu SHA-256
│   │   ├── TaiKhoanBUS.cs
│   │   ├── NhanVienBUS.cs
│   │   ├── KhuVucBUS.cs
│   │   ├── BanBUS.cs
│   │   ├── ThucDonBUS.cs
│   │   ├── KhachHangBUS.cs
│   │   ├── NhaCungCapBUS.cs
│   │   ├── NhapHangBUS.cs
│   │   ├── BanHangBUS.cs
│   │   ├── HoaDonBUS.cs
│   │   ├── ThongKeBUS.cs
│   │   └── CaiDatBUS.cs
│   │
│   └── GUI/                       # Presentation Layer
│       ├── Session.cs             # Phiên đăng nhập hiện tại
│       ├── Theme.cs               # Màu sắc, font, control dùng chung
│       ├── Utils.cs               # Định dạng tiền, ngày, mã hóa đơn
│       ├── Controls/
│       │   ├── UiGrid.cs
│       │   ├── BarChart.cs
│       │   └── BufferedPanel.cs
│       ├── Printing/
│       │   └── InvoicePrinter.cs
│       └── Forms/
│           ├── frmDangNhap.cs
│           ├── frmKetNoiCSDL.cs
│           ├── frmMain.cs
│           ├── frmBanHang.cs
│           ├── frmQuanLyBan.cs
│           ├── frmThucDon.cs
│           ├── frmKhachHang.cs
│           ├── frmNhaCungCap.cs
│           ├── frmNhapHang.cs
│           ├── frmNhanVien.cs
│           ├── frmHoaDon.cs
│           └── frmThongKe.cs
│
└── README.md
```

Mỗi form chỉ gồm **một file `.cs`** vì giao diện được dựng hoàn toàn bằng code (`BuildUi()`), không dùng Designer/`.resx`:

| Quy ước | Nội dung |
| :--- | :--- |
| `frmXxx.cs` | Vừa dựng giao diện vừa xử lý sự kiện, chỉ gọi BUS |
| `Theme.cs` | Hàm tạo control dùng chung: `CreateCard`, `CreateButton`, `StyleGrid`... |
| `Utils.cs` | `Money`, `DateTimeText`, `InvoiceCode`, `ShortMoney`... |

Quy ước Namespace theo thư mục:

| Thư mục | Namespace |
| :--- | :--- |
| `GUI/Forms/` | `QuanLyQuanCaPhe.GUI.Forms` |
| `GUI/Controls/` | `QuanLyQuanCaPhe.GUI.Controls` |
| `GUI/Printing/` | `QuanLyQuanCaPhe.GUI.Printing` |
| `BUS/` | `QuanLyQuanCaPhe.BUS` |
| `DAL/` | `QuanLyQuanCaPhe.DAL` |
| `DTO/` | `QuanLyQuanCaPhe.DTO` |

### Ý nghĩa các tầng

- **GUI (Presentation):** hiển thị form, nhận thao tác người dùng và gọi BUS.
- **BUS (Business Logic):** kiểm tra dữ liệu và xử lý quy tắc nghiệp vụ.
- **DAL (Data Access):** thực hiện truy vấn SQL Server bằng ADO.NET.
- **DTO (Data Transfer Object):** các lớp đối tượng truyền dữ liệu giữa các tầng, khớp với các cột trong `Database/ScriptDB.sql`.

Luồng phụ thuộc:

```text
GUI  ->  BUS  ->  DAL  ->  SQL Server
 |        |        |
 └─ DTO ◄─┴─ DTO ◄─┘
```

Không để GUI truy vấn SQL trực tiếp. Không đặt mật khẩu database trong mã nguồn được đẩy lên GitHub.

## 6. Cơ sở dữ liệu dùng chung

Cả nhóm sử dụng **một database SQL Server có tên `QuanLyQuanCaPheT1`** theo script `Database/ScriptDB.sql`. Chi tiết từng cột và ràng buộc xem trực tiếp trong script.

### Tóm tắt 13 bảng

| STT | Bảng | Khóa chính | Khóa ngoại | Cột chính & ràng buộc quan trọng |
| :-: | :--- | :--- | :--- | :--- |
| 1 | `VaiTro` | `MaVaiTro` | — | `TenVaiTro` (`Quản lý`, `Nhân viên`) |
| 2 | `NhanVien` | `MaNV` (IDENTITY) | `MaVaiTro` → `VaiTro` | `TenNV`, `TenDangNhap` (UQ), `MatKhau` (băm), `DienThoai?`, `NgayVaoLam`, `TrangThai` (`Đang làm`/`Nghỉ việc`) |
| 3 | `KhuVuc` | `MaKhuVuc` | — | `TenKhuVuc` (UQ) |
| 4 | `Ban` | `MaBan` | `MaKhuVuc` → `KhuVuc` | `TenBan` (UQ trong khu vực), `SoCho`, `TrangThai` (`Trống`/`Đang sử dụng`) |
| 5 | `LoaiMon` | `MaLoai` | — | `TenLoai` (UQ), `MoTa?` |
| 6 | `Mon` | `MaMon` | `MaLoai` → `LoaiMon` | `TenMon` (IDX), `Gia >= 0`, `GiaNhap >= 0`, `SoLuongTon >= 0` (mặc định 100), `DonViTinh`, `TrangThai` (1 = đang bán) |
| 7 | `KhachHang` | `MaKH` (IDENTITY) | — | `TenKH` (IDX), `SoDienThoai?` (IDX), `DiaChi?`, `DiemTichLuy >= 0`, `TrangThai` (`Đang hoạt động`/`Ngừng hoạt động`), `NgayTao` |
| 8 | `NhaCungCap` | `MaNCC` (IDENTITY) | — | `TenNCC`, `DienThoai?`, `DiaChi?`, `GhiChu?`, `TrangThai` (`Đang hợp tác`/`Ngừng hợp tác`), `NgayTao` |
| 9 | `PhieuNhap` | `MaPN` (IDENTITY) | `MaNCC` → `NhaCungCap`, `MaNV` → `NhanVien` | `NgayNhap` (IDX), `TongTien >= 0`, `TrangThai` (`Chờ xác nhận`/`Đã xác nhận`/`Đã hủy`), `GhiChu?` |
| 10 | `ChiTietPhieuNhap` | `MaCTPN` (IDENTITY) | `MaPN` → `PhieuNhap` (CASCADE), `MaMon` → `Mon` | `SoLuong > 0`, `DonGiaNhap >= 0`, `ThanhTien` (computed persisted), UQ(`MaPN`, `MaMon`) |
| 11 | `HoaDon` | `MaHD` (IDENTITY) | `MaBan` → `Ban`, `MaNV` → `NhanVien`, `MaKH?` → `KhachHang` | `NgayLap` (IDX), `TongTien >= 0`, `GiamGia >= 0`, `ThanhTien` (computed), `PhuongThucThanhToan?` (`Tiền mặt`/`Chuyển khoản`), `TrangThai` (`Chưa thanh toán`/`Đã thanh toán`/`Đã hủy`) |
| 12 | `ChiTietHoaDon` | `MaCT` (IDENTITY) | `MaHD` → `HoaDon` (CASCADE), `MaMon` → `Mon` | `SoLuong > 0`, `DonGia >= 0`, `ThanhTien` (computed), UQ(`MaHD`, `MaMon`) |
| 13 | `CaiDat` | `Khoa` | — | `GiaTri` — thông tin quán, khóa `DaKhoiTao` đánh dấu đã chèn dữ liệu mẫu |

> Ký hiệu `?` biểu thị cột cho phép `NULL`, `UQ` là `UNIQUE`, `IDX` là `INDEX`, `IDENTITY` là khóa tự tăng.

**Quy tắc quan trọng:** Một người phụ trách quản lý `Database/ScriptDB.sql` (Thành viên 1). Khi cần sửa bảng hoặc cột, phải trao đổi với cả nhóm, cập nhật đồng thời script, tài liệu và các lớp `DTO` rồi thông báo trước khi các thành viên cập nhật code.

### Tự khởi tạo và nâng cấp database

Phần mềm tự lo toàn bộ việc tạo database, không cần chạy script bằng tay:

1. `DatabaseInitializer.EnsureCreated()` chạy khi khởi động: xác định máy chủ SQL Server khả dụng (chuỗi kết nối trong `App.config` → LocalDB → `.\SQLEXPRESS`...) và ghi nhớ vào `%APPDATA%\QuanLyQuanCaPheT1\server.txt`.
2. Tạo database `QuanLyQuanCaPheT1` nếu chưa có.
3. Chạy phần tạo bảng ở **mọi lần khởi động** — an toàn nhờ `IF OBJECT_ID(...) IS NULL` và các khối nâng cấp `IF COL_LENGTH(...) IS NULL ALTER TABLE ...` nên máy đã có database cũ vẫn tự bổ sung cột/bảng mới (`Mon.GiaNhap`, `Mon.SoLuongTon`, `KhachHang`, `NhaCungCap`, `PhieuNhap`, `ChiTietPhieuNhap`, `HoaDon.MaKH`...).
4. Chỉ chèn dữ liệu mẫu **một lần**: nếu bảng `CaiDat` chưa có khóa `DaKhoiTao` thì chạy phần dữ liệu mẫu trong một transaction và ghi khóa này.

Nếu máy có database tạo từ bản cũ và muốn làm lại từ đầu: xóa database `QuanLyQuanCaPheT1` trong SQL Server (hoặc chạy `DROP DATABASE`) rồi mở lại phần mềm.

### Kết nối SQL Server

Chuỗi kết nối mặc định nằm trong `QuanLyQuanCaPhe/App.config`. Nếu máy không dùng LocalDB, bấm **Cấu hình kết nối SQL Server** ở màn hình đăng nhập (`frmKetNoiCSDL`) và nhập tên máy chủ phù hợp (ví dụ `.\SQLEXPRESS`).

## 7. Quy trình nghiệp vụ cần thống nhất

### Nhập hàng

1. Chọn nhà cung cấp (`NhaCungCap`, chỉ hiện các nhà cung cấp "Đang hợp tác").
2. Tạo phiếu nhập (`PhieuNhap`, trạng thái mặc định `Chờ xác nhận`).
3. Thêm món, số lượng và đơn giá nhập (`ChiTietPhieuNhap`); tăng/giảm số lượng, đổi giá, xóa dòng đều được khi phiếu còn `Chờ xác nhận`.
4. Tính tổng tiền (`TongTien`).
5. Xác nhận phiếu nhập (`Chờ xác nhận` → `Đã xác nhận`).
6. Lưu phiếu nhập, chi tiết phiếu nhập, **cộng `Mon.SoLuongTon`** và gán `Mon.GiaNhap` theo đơn giá nhập mới trong cùng một SQL transaction (lỗi thì `ROLLBACK`).

Chỉ cập nhật tồn kho khi phiếu nhập được xác nhận thành công. Phiếu đã xác nhận không sửa được; phiếu chưa xác nhận có thể hủy.

### Bán hàng

1. Chọn bàn (`Ban`) và khách hàng (`KhachHang`, có thể để "Khách lẻ" = `MaKH NULL`).
2. Chọn món từ thực đơn; món hết hàng (`SoLuongTon = 0`) bị vô hiệu hóa.
3. Đưa món vào hóa đơn (`ChiTietHoaDon`); hệ thống tự tạo hóa đơn nếu bàn chưa có.
4. Kiểm tra tồn kho khi thêm món, tăng số lượng và khi thanh toán; không cho bán số lượng lớn hơn `Mon.SoLuongTon`.
5. Tính tổng tiền, giảm giá, thành tiền.
6. Xác nhận thanh toán (`Chưa thanh toán` → `Đã thanh toán`).
7. Lưu hóa đơn, chi tiết hóa đơn, **trừ `Mon.SoLuongTon`**, cộng điểm tích lũy cho khách hàng (1 điểm / 10.000 đ) và đưa bàn về `Trống` trong cùng một SQL transaction (lỗi thì `ROLLBACK`).

## 8. Quy ước Git và GitHub

### Nhánh Git

```text
main
└── develop
    ├── feature/system-management
    ├── feature/product-management
    └── feature/sales-inventory
```

- `main`: phiên bản ổn định, dùng để bàn giao/demo.
- `develop`: nhánh tích hợp chức năng.
- `feature/...`: nhánh làm việc riêng của từng thành viên.

### Lần đầu lấy project

```bash
git clone https://github.com/nghiabao2006-commits/coffee.git
cd coffee
```

### Tạo nhánh cá nhân

Ví dụ thành viên 2:

```bash
git checkout develop
git pull origin develop
git checkout -b feature/product-management
```

### Lưu và đẩy code

```bash
git status
git add .
git commit -m "Add supplier management form"
git push -u origin feature/product-management
```

### Cập nhật code mới từ nhóm

Trước khi bắt đầu làm việc:

```bash
git checkout develop
git pull origin develop
git checkout feature/product-management
git merge develop
```

Nếu phát sinh conflict, đọc và giải quyết từng file, kiểm tra build trong Visual Studio rồi mới commit.

### Quy tắc làm việc nhóm

- Không push trực tiếp lên `main`.
- Không tự ý merge khi chưa review.
- Không cùng sửa một form hoặc một file cấu hình nếu chưa trao đổi.
- Commit theo từng chức năng nhỏ, thông điệp commit rõ ràng.
- Không commit thư mục build (`bin/`, `obj/`, `.vs/`) hoặc file `selftest.log`.
- Không commit mật khẩu, token hoặc connection string chứa thông tin bí mật.

## 9. Quy trình tích hợp Form

1. Thành viên hoàn thiện form và các lớp BUS/DAL/DTO liên quan.
2. Thêm file `.cs` vào `QuanLyQuanCaPhe.csproj` (ItemGroup `Compile`) và build thử trên máy cá nhân.
3. Tự kiểm thử chức năng, chạy `--selftest`.
4. Commit và push lên feature branch.
5. Tạo Pull Request vào `develop`.
6. Người phụ trách tích hợp review thay đổi.
7. Merge khi code đã build được và không làm hỏng chức năng hiện có.
8. Cả nhóm lấy bản `develop` mới và kiểm thử tích hợp.

`frmMain` là form điều hướng chính. Các form chức năng được nhúng vào panel nội dung bằng `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill` và `Show()` để giao diện toàn ứng dụng đồng nhất. Khi thêm form mới, cần bổ sung một mục trong `AddNavButton`, một `case` trong `ShowPage` và cập nhật danh sách ẩn với tài khoản nhân viên (nếu cần).

## 10. Quy ước code

- Dùng PascalCase cho class, method, property: `BanHangBUS`, `GetOrCreateInvoice()`, `SoLuongTon`.
- Tên form bắt đầu bằng `frm`: `frmNhapHang`.
- Tên lớp nghiệp vụ kết thúc bằng `BUS`: `NhapHangBUS`.
- Tên lớp truy cập dữ liệu kết thúc bằng `DAL`: `NhapHangDAL`.
- Tên lớp dữ liệu kết thúc bằng `DTO`: `PhieuNhapDTO`.
- Tên bảng và tên cột phải khớp đúng `Database/ScriptDB.sql`.
- Dùng parameterized query (`DatabaseHelper.P`), không nối chuỗi trực tiếp để tạo câu SQL từ dữ liệu người dùng.
- Kiểm tra dữ liệu đầu vào ở BUS và hiển thị thông báo lỗi tiếng Việt dễ hiểu.
- Đóng/dispose connection, command và reader đúng cách; ưu tiên `using`.
- Không để một form chứa toàn bộ câu SQL và nghiệp vụ.
- Giao diện dùng chung `Theme` (màu, font, control) và thông báo bằng tiếng Việt.

## 11. Checklist trước khi hoàn thành

### Môi trường

- [ ] Cả 3 máy cài Visual Studio và workload .NET Desktop Development.
- [ ] Cả 3 máy có .NET Framework 4.8 và SQL Server (hoặc LocalDB).
- [ ] Clone được repository và mở được `QuanLyQuanCaPhe.sln`.
- [ ] Build thành công ở cấu hình `Release`.
- [ ] Chạy `QuanLyQuanCaPhe.exe --selftest` ra `KẾT QUẢ: OK`.

### Database

- [ ] `Database/ScriptDB.sql` là nguồn sự thật duy nhất về schema và dữ liệu mẫu.
- [ ] Các PK/FK, kiểu dữ liệu, `DTO` và form khớp schema đã thống nhất.
- [ ] Cả nhóm kết nối được database trên máy mình.
- [ ] Không lưu mật khẩu thật trong Git.

### Chức năng

- [ ] Đăng nhập đúng/sai và phân quyền Quản lý/Nhân viên.
- [ ] CRUD nhân viên, thực đơn, bàn/khu vực, nhà cung cấp, khách hàng.
- [ ] Tìm kiếm dữ liệu ở các màn hình danh mục.
- [ ] Nhập hàng xác nhận cập nhật tồn kho và giá nhập đúng.
- [ ] Bán hàng trừ tồn kho đúng, không cho bán vượt tồn kho.
- [ ] Thanh toán có chọn khách hàng cộng điểm tích lũy đúng.
- [ ] Dữ liệu hóa đơn, chi tiết hóa đơn và phiếu nhập nhất quán.
- [ ] In hóa đơn hiển thị đủ bàn, khách hàng, nhân viên, món.

### Tích hợp

- [ ] Tất cả form được mở từ `frmMain`.
- [ ] Mỗi thành viên sở hữu tối thiểu 3 lớp kế thừa `Form`.
- [ ] Không có lỗi build, không có lỗi kết nối database.
- [ ] Kiểm thử luồng nhập hàng và bán hàng từ đầu đến cuối.
- [ ] Nhánh `main` chứa phiên bản ổn định.

## 12. Hướng dẫn chạy dự án

1. Cài Visual Studio 2019/2022 với workload **.NET desktop development**.
2. Cài SQL Server 2017+ hoặc SQL Server LocalDB (đi kèm Visual Studio).
3. Clone repository về máy.
4. Mở `QuanLyQuanCaPhe.sln` bằng Visual Studio.
5. Nhấn `F5` để chạy. Lần chạy đầu tiên phần mềm tự tạo database và dữ liệu mẫu (mất vài giây).
6. Nếu máy không có LocalDB/SQL Server mặc định, bấm **Cấu hình kết nối SQL Server** ở màn hình đăng nhập và nhập máy chủ phù hợp.

### Kiểm tra tự động

```
QuanLyQuanCaPhe.exe --selftest
```

Kết quả ghi vào `selftest.log` cạnh file chạy; dòng cuối là `KẾT QUẢ: OK` nếu mọi bước thành công. Selftest kiểm tra: kết nối, dữ liệu mẫu, đăng nhập, tạo phiếu nhập (tồn kho tăng đúng, giá nhập cập nhật), tạo hóa đơn có khách hàng (tồn kho giảm đúng, điểm tích lũy cộng đúng) và thanh toán (bàn về `Trống`), sau đó dọn dữ liệu thử.

### Tài khoản đăng nhập mẫu

| Tên đăng nhập | Mật khẩu | Vai trò |
| :--- | :--- | :--- |
| `admin` | `123456` | Quản lý (toàn quyền) |
| `nhanvien` | `123456` | Nhân viên (chỉ Bán hàng, Khách hàng, Hóa đơn) |
| `nhanvien2` | `123456` | Nhân viên |

## 13. Kết quả kiểm thử

| STT | Trường hợp kiểm thử | Kết quả mong đợi | Kết quả |
| :-: | :--- | :--- | :--- |
| 1 | Đăng nhập đúng `admin/123456` | Vào màn hình Thống kê với đầy đủ menu | :) |
| 2 | Đăng nhập sai mật khẩu | Báo lỗi, không cho vào |  |
| 3 | Đăng nhập tài khoản "Nghỉ việc" | Báo lỗi |  |
| 4 | Nhân viên đăng nhập | Ẩn Quản lý bàn, Thực đơn, Nhà cung cấp, Nhập hàng, Nhân viên, Thống kê |  |
| 5 | Chọn bàn trống, thêm món | Hóa đơn mới được tạo, bàn chuyển `Đang sử dụng` |  |
| 6 | Giảm số lượng / xóa món | Tổng tiền cập nhật đúng |  |
| 7 | Thêm món vượt tồn kho | Báo "chỉ còn ... trong kho", không cho thêm |  |
| 8 | Thanh toán có chọn khách hàng | Hóa đơn `Đã thanh toán`, bàn về `Trống`, cộng điểm đúng |  |
| 9 | Xác nhận phiếu nhập | Tồn kho tăng đúng số lượng, giá nhập cập nhật |  |
| 10 | Hủy phiếu nhập chưa xác nhận | Phiếu chuyển `Đã hủy`, tồn kho không đổi |  |
| 11 | In hóa đơn | Hộp thoại xem trước đủ thông tin, có tên khách hàng |  |
| 12 | Thêm nhân viên trùng tên đăng nhập | Báo "Tên đăng nhập này đã được sử dụng" |  |
| 13 | Xóa quản lý duy nhất | Bị chặn kèm thông báo |  |
| 14 | Xóa khu vực còn bàn / xóa món đã bán | Bị chặn, gợi ý chuyển trạng thái |  |
| 15 | Thống kê theo khoảng ngày | Doanh thu, số hóa đơn, biểu đồ khớp dữ liệu |  |
| 16 | Tải source về máy khác | Tự tạo CSDL và chạy được | Đạt (kiểm tra bằng `--selftest`) |

## 14. Nguyên tắc phối hợp của nhóm

1. Thống nhất thiết kế database (`Database/ScriptDB.sql`) trước khi code chức năng phụ thuộc vào dữ liệu.
2. Thống nhất tên bảng, tên cột, namespace, tên form và quy ước code.
3. Mỗi thành viên chịu trách nhiệm hoàn thiện cả GUI, BUS, DAL và DTO trong phạm vi được giao.
4. Thành viên phụ trách tích hợp không tự ý thay đổi code của người khác khi chưa trao đổi.
5. Mọi thay đổi ảnh hưởng đến toàn hệ thống (schema, `Theme`, `Utils`, `Session`, `frmMain`) phải được thông báo trong nhóm.
6. Thường xuyên tích hợp và kiểm thử, không đợi đến sát ngày nộp mới ghép code.

**Mục tiêu cuối cùng:** Cả nhóm cùng phát triển một ứng dụng `QuanLyQuanCaPhe` thống nhất, dùng chung một schema SQL Server (`Database/ScriptDB.sql`) và có thể clone repository về máy bất kỳ thành viên nào để build và chạy theo hướng dẫn trên.
