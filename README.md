# Phần mềm quản lý quán cà phê T1

Phần mềm quản lý quán cà phê được xây dựng bằng **C# Windows Forms**, **.NET 10** và **SQL Server** (mặc định LocalDB). Dự án phục vụ đồ án môn Lập trình .NET, được phát triển theo nhóm 3 thành viên.

> **Lưu ý:** Toàn bộ nhóm dùng chung schema đã chốt trong `Database/ScriptDB.sql`, chạy trên **.NET 10** (`net10.0-windows`) và mở bằng `QuanLyQuanCaPhe.sln`. Cơ sở dữ liệu được phần mềm **tự động tạo** ngay lần chạy đầu tiên. Không tự ý thay đổi cấu trúc DB, tên bảng/cột hoặc namespace khi chưa trao đổi với nhóm.

---

## 1. Mục tiêu dự án

Xây dựng ứng dụng desktop hỗ trợ các nghiệp vụ cơ bản của quán cà phê:

- Đăng nhập và quản lý nhân viên (kèm tài khoản & phân quyền).
- Quản lý khu vực, bàn, **thẻ số** và thực đơn (loại món, món). Thẻ số là vật mang khách cầm theo: nhân viên giao món đúng bàn nhờ thẻ, khách mang thẻ ra quầy khi thanh toán.
- Quản lý khách hàng và nhà cung cấp.
- Lập phiếu nhập hàng, cập nhật tồn kho.
- Lập hóa đơn bán hàng, trừ tồn kho, tích điểm khách hàng.
- Tra cứu hóa đơn, in hóa đơn và thống kê doanh thu.

Phạm vi được giữ ở mức vừa phải để nhóm có thể hoàn thành, tích hợp và kiểm thử đúng hạn.

## 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| Ngôn ngữ | C# 14 (mặc định của .NET 10 SDK) |
| Giao diện | Windows Forms (dựng giao diện bằng code, không dùng Designer) |
| Nền tảng | .NET 10 (`net10.0-windows`) |
| Cơ sở dữ liệu | Microsoft SQL Server (mặc định LocalDB `(localdb)\MSSQLLocalDB`) |
| Kết nối DB | Microsoft.Data.SqlClient (ADO.NET), tham số hóa truy vấn |
| In ấn | `System.Drawing.Printing` + GDI+ vẽ hóa đơn |
| IDE | Visual Studio 2022 (17.12 trở lên) hoặc mới hơn, có .NET 10 SDK |
| Quản lý mã nguồn | Git và GitHub |

Tất cả thành viên nên dùng cùng **.NET 10 SDK** và phiên bản Visual Studio mở được file `QuanLyQuanCaPhe.sln` để tránh lỗi tương thích. Máy chưa có IDE vẫn có thể build/chạy bằng dòng lệnh `dotnet`.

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
- Khởi tạo kiến trúc Solution 3 tầng (`GUI`, `BUS`, `DAL`, `DTO`), cấu hình .NET 10 (`net10.0-windows`), file `QuanLyQuanCaPhe.sln` và tầng kết nối SQL Server (`DatabaseHelper`, `DatabaseInitializer`).
- Thiết kế, chuẩn hóa và quản lý cơ sở dữ liệu dùng chung (`Database/ScriptDB.sql`) và các lớp `DTO` nền tảng.
- Xây dựng chức năng **Đăng nhập** (`frmDangNhap` — đối chiếu mật khẩu SHA-256, kiểm tra trạng thái "Đang làm", lấy vai trò), **Cấu hình kết nối CSDL** (`frmKetNoiCSDL`), **Màn hình chính** (`frmMain` — điều hướng các form nghiệp vụ, phân quyền Quản lý/Nhân viên, đăng xuất), **Quản lý Nhân viên** (`frmNhanVien` — CRUD, tìm kiếm, cấp/đổi mật khẩu) và **Thống kê** (`frmThongKe` — doanh thu, biểu đồ, món bán chạy, hình thức thanh toán).
- Điều phối Git/GitHub, review code, merge các nhánh của thành viên 2 & 3 vào `main`, kiểm thử tích hợp và duy trì tài liệu `README.md`.

| Form | Thư mục / Namespace | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmDangNhap` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `TaiKhoan`, `NhanVien`, `VaiTro` | Đăng nhập bằng `TenDangNhap`/`MatKhau` (băm SHA-256), kiểm tra `TrangThai = N'Đang làm'`, lấy vai trò |
| `frmKetNoiCSDL` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | — | Cấu hình lại máy chủ SQL Server khi máy khác không dùng LocalDB mặc định |
| `frmMain` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `TaiKhoan` (phiên đăng nhập) | Màn hình chính, nhúng các form nghiệp vụ vào panel nội dung, ẩn mục quản lý với tài khoản nhân viên, đăng xuất |
| `frmNhanVien` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `NhanVien`, `TaiKhoan`, `VaiTro` | CRUD & tìm kiếm nhân viên, kiểm tra trùng tên đăng nhập, cấp/đổi mật khẩu, chặn xóa quản lý cuối cùng |
| `frmThongKe` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `HoaDon`, `ChiTietHoaDon`, `The`, `Mon` | Doanh thu theo ngày (biểu đồ GDI+), số hóa đơn, món bán ra, thẻ đang dùng, trung bình hóa đơn, món bán chạy, hình thức thanh toán |

**Danh sách file phụ trách:**
- **Solution & Tài liệu:** `QuanLyQuanCaPhe.sln`, `.gitignore`, `README.md`, `QuanLyQuanCaPhe/QuanLyQuanCaPhe.csproj`, `App.config`.
- **Database:** `Database/ScriptDB.sql` (chủ trì), `DAL/DatabaseHelper.cs`, `DAL/DatabaseInitializer.cs`.
- **DTO:** `DTO/TaiKhoanDTO.cs`, `DTO/NhanVienDTO.cs`, `DTO/CaiDatDTO.cs` (và giữ đồng bộ toàn bộ thư mục `DTO/`).
- **DAL:** `DAL/TaiKhoanDAL.cs`, `DAL/NhanVienDAL.cs`, `DAL/CaiDatDAL.cs`, `DAL/ThongKeDAL.cs`.
- **BUS:** `BUS/MatKhau.cs`, `BUS/TaiKhoanBUS.cs`, `BUS/NhanVienBUS.cs`, `BUS/CaiDatBUS.cs`, `BUS/ThongKeBUS.cs`.
- **GUI:**
  - `Program.cs` 
  - `GUI/Session.cs`, `GUI/Theme.cs`, `GUI/Utils.cs`
  - `GUI/Controls/UiGrid.cs`, `GUI/Controls/BarChart.cs`, `GUI/Controls/BufferedPanel.cs`, `GUI/Controls/LampRoom.cs`
  - `GUI/Forms/frmDangNhap.cs`, `GUI/Forms/frmKetNoiCSDL.cs`
  - `GUI/Forms/frmMain.cs`
  - `GUI/Forms/frmNhanVien.cs`
  - `GUI/Forms/frmThongKe.cs`

---

### Thành viên 2: Quản lý Danh mục, Sản phẩm & Nhà cung cấp (`feature/product-management`)

**Công việc đảm nhận:**
- Xây dựng trọn bộ CRUD, tìm kiếm và kiểm tra ràng buộc khóa ngoại trước khi xóa cho 3 phân hệ: **Thực đơn** (món & loại món), **Thẻ số, Bàn & khu vực** và **Nhà cung cấp**.
- Hiển thị tồn kho (`Mon.SoLuongTon`) và giá nhập (`Mon.GiaNhap`) trên màn hình thực đơn; hai cột này do nghiệp vụ nhập/bán hàng cập nhật tự động.

| Form | Thư mục / Namespace | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmThucDon` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `Mon`, `LoaiMon` | CRUD & tìm kiếm món (`TenMon`, `MaLoai`, `Gia`, `GiaNhap`, `SoLuongTon`, `DonViTinh`, `MoTa`, `TrangThai`), CRUD loại món, chặn xóa khi còn dữ liệu liên quan |
| `frmQuanLyThe` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `The`, `Ban`, `KhuVuc` | CRUD & tìm kiếm thẻ số (`SoThe`, `MaBan?`, `TrangThai` `Ở quầy`/`Đang sử dụng`, `GhiChu`), gán/thu hồi thẻ cho bàn, đồng bộ trạng thái; tab **Bàn (vị trí)** CRUD bàn (`TenBan`, `MaKhuVuc`, `SoCho`), tab **Khu vực** CRUD khu vực và chặn xóa khu vực còn bàn |
| `frmNhaCungCap` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `NhaCungCap` | CRUD & tìm kiếm nhà cung cấp (`TenNCC`, `DienThoai`, `DiaChi`, `GhiChu`, `TrangThai`), chặn xóa nếu đã có phiếu nhập |

**Danh sách file phụ trách:**
- **DTO:** `DTO/NhaCungCapDTO.cs`, `DTO/TheDTO.cs` (món, loại món, bàn, khu vực hiển thị qua `DataTable` do DAL trả về).
- **DAL:** `DAL/ThucDonDAL.cs`, `DAL/BanDAL.cs`, `DAL/KhuVucDAL.cs`, `DAL/TheDAL.cs`, `DAL/NhaCungCapDAL.cs`.
- **BUS:** `BUS/ThucDonBUS.cs`, `BUS/BanBUS.cs`, `BUS/KhuVucBUS.cs`, `BUS/TheBUS.cs`, `BUS/NhaCungCapBUS.cs`.
- **GUI:**
  - `GUI/Forms/frmThucDon.cs`
  - `GUI/Forms/frmQuanLyThe.cs`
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
| `frmBanHang` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `The`, `HoaDon`, `ChiTietHoaDon`, `Mon`, `KhachHang`, `Ban`, `NhanVien` | Chọn **thẻ số** (thẻ ở quầy phải chọn bàn trước khi gọi món), gọi món, thanh toán (`Chưa thanh toán` → `Đã thanh toán`), **trừ `Mon.SoLuongTon`**, cộng điểm khách hàng và **thu hồi thẻ về quầy** trong transaction |
| `frmHoaDon` | `GUI/Forms/` (`QuanLyQuanCaPhe.GUI.Forms`) | `HoaDon`, `ChiTietHoaDon`, `The`, `KhachHang`, `Ban` | Lọc theo ngày/trạng thái/từ khóa (mã hóa đơn, thẻ, bàn, khách hàng, nhân viên), cột **Thẻ • Bàn**, xem chi tiết, in hóa đơn/tạm tính, hủy hóa đơn (thu hồi thẻ) |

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

## 4. Kế hoạch làm việc nhóm và bàn giao file

Nhóm làm việc theo nguyên tắc **bàn giao qua GitHub**: mỗi thành viên commit và push lên nhánh của mình, sau đó thông báo cho người nhận biết nhánh, commit và những file đã thay đổi. Không gửi file rời qua chat, không copy file trực tiếp vào máy nhau.

Thứ tự bàn giao bắt buộc:

```text
Thành viên 1 (khung dự án + CSDL + kết nối + giao diện dùng chung)
        │  gửi trước cho cả nhóm
        ▼
Thành viên 2 (danh mục: món, thẻ số, bàn, khu vực, nhà cung cấp)
        │  gửi Ban/Mon/NhaCungCap cho Thành viên 3 dùng
        ▼
Thành viên 3 (khách hàng + nhập hàng + bán hàng + hóa đơn)
        │  gửi nghiệp vụ cho Thành viên 1 tích hợp
        ▼
Thành viên 1 (frmMain, phân quyền, thống kê, kiểm thử cuối, merge main)
```

Thành viên 2 và Thành viên 3 có thể làm song song sau khi nhận Mốc 1, nhưng **Thành viên 3 không được hoàn thiện phần nhập hàng/bán hàng trước khi Thành viên 2 bàn giao `TheBUS/DAL`, `BanBUS/DAL`, `ThucDonBUS/DAL`, `NhaCungCapBUS/DAL`**.

### 4.1. Các mốc tiến độ và điều kiện kiểm tra trước khi đi tiếp

| Mốc | Thời gian dự kiến | Người gửi | File/hạng mục bàn giao | Người nhận | Điều kiện kiểm tra để được đi tiếp |
| :---: | :--- | :--- | :--- | :--- | :--- |
| **M1** | Ngày 1–2 | Thành viên 1 | `QuanLyQuanCaPhe.sln`, `QuanLyQuanCaPhe.csproj`, `Database/ScriptDB.sql`, `DAL/DatabaseHelper.cs`, `DAL/DatabaseInitializer.cs`, toàn bộ `DTO/` nền tảng, `GUI/Theme.cs`, `GUI/Utils.cs`, `GUI/Session.cs`, `Program.cs`, `frmDangNhap`, `frmKetNoiCSDL`, khung `frmMain` | Cả nhóm | Cả 3 máy clone được repo, `dotnet build` không lỗi, chạy lên tự tạo CSDL, đăng nhập `admin/123456` được, test các chức năng thành công. **Chưa đạt thì chưa ai viết form mới.** |
| **M2** | Ngày 3–5 | Thành viên 2 | `ThucDonBUS/DAL`, `KhuVucBUS/DAL`, `TheBUS/DAL`, `TheDTO`, `BanBUS/DAL`, `frmThucDon`, `frmQuanLyThe` | Thành viên 1, Thành viên 3 | Build sạch; CRUD món/loại món/thẻ/bàn/khu vực chạy được; chặn xóa khu vực còn bàn, chặn xóa món đã bán, chặn xóa thẻ đã có hóa đơn; mỗi bàn tối đa một thẻ (`UX_The_MaBan`), số thẻ không trùng; `TrangThai` thẻ/bàn đúng quy ước. Thành viên 3 nhận `TheBUS/DAL`, `BanBUS/DAL`, `ThucDonBUS/DAL` để làm bán hàng. |
| **M3** | Ngày 4–7 | Thành viên 2 | `NhaCungCapBUS/DAL`, `NhaCungCapDTO`, `frmNhaCungCap` | Thành viên 1, Thành viên 3 | CRUD nhà cung cấp chạy được; chặn xóa NCC đã có phiếu nhập; trạng thái `Đang hợp tác`/`Ngừng hợp tác` đúng. **Thành viên 3 chỉ bắt đầu `frmNhapHang` sau khi nhận mốc này.** |
| **M4** | Ngày 5–8 | Thành viên 3 | `KhachHangDTO/BUS/DAL`, `frmKhachHang` | Thành viên 1 | Build sạch; CRUD & tìm kiếm khách hàng; chặn xóa khách hàng đã có hóa đơn; cột `DiemTichLuy` hiển thị đúng. |
| **M5** | Ngày 7–10 | Thành viên 3 | `PhieuNhapDTO`, `ChiTietPhieuNhapDTO`, `NhapHangBUS/DAL`, `frmNhapHang` | Thành viên 1 | Tạo phiếu `Chờ xác nhận`; xác nhận phiếu phải tăng `Mon.SoLuongTon` và cập nhật `Mon.GiaNhap`; hủy phiếu không đổi tồn kho; tổng tiền đúng. |
| **M6** | Ngày 9–12 | Thành viên 3 | `HoaDonDTO`, `ChiTietHoaDonDTO`, `BanHangBUS/DAL`, `HoaDonBUS/DAL`, `frmBanHang`, `frmHoaDon`, `GUI/Printing/InvoicePrinter.cs` | Thành viên 1 | Chọn thẻ, gán thẻ cho bàn, thêm món, tăng/giảm/xóa, thanh toán; trừ tồn kho đúng; không bán vượt tồn; cộng điểm khách hàng đúng; thẻ về `Ở quầy`, bàn về `Trống`; in hóa đơn có dòng thẻ, bàn, khách hàng. |
| **M7** | Ngày 11–13 | Thành viên 1 | `ThongKeBUS/DAL`, `frmThongKe`; rà soát `GUI/Navigation/PageCatalog.cs` (menu, phân quyền), `Program.cs` , `README.md` | Cả nhóm | Tất cả form mở được từ `frmMain`; tài khoản nhân viên chỉ thấy Bán hàng/Khách hàng/Hóa đơn; thống kê khớp dữ liệu. |
| **M8** | Ngày 13–14 | Cả nhóm | Kiểm thử cuối, sửa lỗi, merge `develop` → `main` | Cả nhóm | Checklist mục 12 hoàn tất; không còn lỗi build; `main` chạy được trên máy sạch. |

> **Quy ước tích hợp form:** mỗi mốc chỉ thêm đúng một dòng `new PageItem(...)` vào `GUI/Navigation/PageCatalog.cs`; **không sửa `frmMain.cs`**. Chi tiết ở mục 10.

Quy tắc chung: **mốc trước chưa kiểm tra đạt thì không bắt đầu công việc phụ thuộc vào mốc đó**. Nếu phát hiện lỗi ở mốc trước, người phát hiện báo lại người gửi kèm thông báo lỗi; người gửi sửa và push lại, không tự sửa file của người khác.

### 4.2. Ai phụ trách file nào, ai kiểm tra file nào

| Nhóm file | Người viết chính | Người kiểm tra (review) | Người sử dụng/tích hợp |
| :--- | :--- | :--- | :--- |
| `Database/ScriptDB.sql`, `DatabaseHelper`, `DatabaseInitializer`, `.csproj`, `.sln`, `App.config` | Thành viên 1 | Thành viên 2, Thành viên 3 (review schema) | Cả nhóm |
| `Program.cs`, `GUI/Theme.cs`, `GUI/Utils.cs`, `GUI/Session.cs`, `GUI/Controls/*` | Thành viên 1 | Thành viên 2, Thành viên 3 | Cả nhóm |
| `frmMain`, `frmDangNhap`, `frmKetNoiCSDL`, `frmNhanVien`, `frmThongKe` + `TaiKhoan/NhanVien/ThongKe/CaiDat BUS-DAL-DTO` | Thành viên 1 | Thành viên 3 (kiểm thử nghiệp vụ) | Cả nhóm |
| `GUI/Navigation/PageItem.cs`, `GUI/Navigation/PageCatalog.cs` | Thành viên 1 (khung); mỗi thành viên thêm dòng đăng ký form của mình | Thành viên 1 | Cả nhóm |
| `frmThucDon`, `frmQuanLyThe`, `frmNhaCungCap` + `ThucDon/Ban/KhuVuc/The/NhaCungCap BUS-DAL`, `TheDTO`, `NhaCungCapDTO` | Thành viên 2 | Thành viên 1 | Thành viên 3 (nhập/bán hàng) |
| `frmKhachHang`, `frmNhapHang`, `frmBanHang`, `frmHoaDon`, `InvoicePrinter` + `KhachHang/NhapHang/BanHang/HoaDon BUS-DAL`, các DTO giao dịch | Thành viên 3 | Thành viên 1 | Thành viên 1 (thống kê), Thành viên 2 (chỉ đọc) |
| `README.md` | Thành viên 1 | Cả nhóm | Cả nhóm |

### 4.3. Mẫu thông báo khi bàn giao

Khi push xong, gửi vào nhóm nội dung ngắn gọn:

```text
Đã push nhánh: feature/product-management
Commit: <mã commit>
Chức năng: CRUD thực đơn (thẻ số/bàn xem ở form Quản lý thẻ)
File thay đổi:
- BUS/ThucDonBUS.cs, DAL/ThucDonDAL.cs
- GUI/Forms/frmThucDon.cs
Đã tự kiểm tra: build OK, thêm/sửa/xóa món OK, xóa món đã bán bị chặn
Đề nghị: Thành viên 3 pull develop để dùng BanBUS/DAL; Thành viên 1 review trước khi merge.
```

Người nhận có trách nhiệm:

1. `git checkout develop` và `git pull origin develop` (hoặc nhánh được báo).
2. Build lại trên máy mình.
3. Kiểm tra đúng phạm vi được bàn giao trong 5–10 phút.
4. Trả lời "đạt" hoặc báo lỗi kèm nội dung lỗi. Chỉ khi người nhận xác nhận đạt thì công việc phụ thuộc mới được bắt đầu.

## 5. Danh mục loại món ban đầu

Dữ liệu mẫu dùng đúng **5 loại món** dưới đây. `MaLoai` là cột `IDENTITY` nên trên một database mới tạo, mã sẽ là **1 đến 5** theo đúng thứ tự chèn:

| Mã loại (`MaLoai`) | Tên loại (`TenLoai`) | Mô tả (`MoTa`) | Số món mẫu | Các món mẫu |
| :---: | :--- | :--- | :---: | :--- |
| **1** | Cà phê Việt Nam | Các món cà phê pha phin truyền thống | 4 | Cà phê đen đá, Cà phê sữa đá, Bạc xỉu, Cà phê muối |
| **2** | Cà phê Ý | Espresso, Latte, Cappuccino và các món pha máy | 5 | Espresso, Americano, Cappuccino, Latte, Mocha |
| **3** | Trà & Trà sữa | Trà trái cây, trà sữa và matcha | 4 | Trà đào cam sả, Trà sữa trân châu, Trà xanh matcha, Trà chanh |
| **4** | Nước ép & Sinh tố | Đồ uống từ trái cây tươi | 4 | Nước cam, Nước ép dưa hấu, Sinh tố bơ, Sinh tố xoài |
| **5** | Bánh ngọt | Bánh dùng kèm cà phê và trà | 4 | Bánh croissant, Tiramisu, Bánh mì que, Cookie bơ |

Quy ước khi làm việc với loại món:

- `MaLoai` **không nhập tay** trên form; form `frmThucDon` hiển thị danh sách loại món trong ComboBox và lưu `MaLoai` được chọn.
- Khi viết script hoặc câu SQL mẫu, **không hard-code `MaLoai = 1..5`**; hãy tra theo tên, ví dụ:
  `SET @MaLoai = (SELECT MaLoai FROM dbo.LoaiMon WHERE TenLoai = N'Cà phê Ý');`
- Nếu database đã được tạo trước đó và người dùng đã thêm loại mới, mã của 5 loại gốc vẫn giữ nguyên (1–5), các loại thêm sau nhận mã tiếp theo (6, 7, ...).
- Dữ liệu mẫu chỉ được chèn **một lần** (đánh dấu bằng khóa `DaKhoiTao` trong bảng `CaiDat`). Muốn thêm loại món về sau, dùng chức năng **Thực đơn → Loại món** trong phần mềm, không sửa trực tiếp database.
- `LoaiMon` do **Thành viên 2** phụ trách ghi; Thành viên 1 (thống kê) và Thành viên 3 (bán hàng/nhập hàng) chỉ đọc.

## 6. Cấu trúc Solution và thư mục

Cấu trúc thực tế đã thống nhất (một project duy nhất, tách thư mục theo tầng):

```text
Coffee-House-Management/
├── QuanLyQuanCaPhe.sln
│
├── Database/
│   └── ScriptDB.sql               # Schema + dữ liệu mẫu (nhúng vào assembly khi build)
│
├── QuanLyQuanCaPhe/
│   ├── QuanLyQuanCaPhe.csproj     # SDK-style, net10.0-windows, WinForms + Microsoft.Data.SqlClient
│   ├── Program.cs                 
│   ├── App.config                 # Chuỗi kết nối mặc định (CoffeeDb)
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
│   │   ├── TheDTO.cs
│   │   └── CaiDatDTO.cs
│   │
│   ├── DAL/                       # Data Access Layer
│   │   ├── DatabaseHelper.cs      # Kết nối, Query/Execute/Scalar, tham số hóa
│   │   ├── DatabaseInitializer.cs # Tự tạo CSDL từ ScriptDB.sql
│   │   ├── TaiKhoanDAL.cs
│   │   ├── NhanVienDAL.cs
│   │   ├── KhuVucDAL.cs
│   │   ├── BanDAL.cs
│   │   ├── TheDAL.cs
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
│   │   ├── TheBUS.cs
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
│           ├── frmQuanLyThe.cs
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

Dự án dùng **SDK-style project** (`Microsoft.NET.Sdk`), nên mọi file `.cs` trong thư mục dự án được tự động đưa vào biên dịch: thêm form mới chỉ cần tạo file đúng thư mục, không phải sửa `QuanLyQuanCaPhe.csproj` như bản .NET Framework cũ. Gói NuGet duy nhất cần thiết là `Microsoft.Data.SqlClient` (khai báo sẵn trong csproj, tự khôi phục khi build).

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

## 7. Cơ sở dữ liệu dùng chung

Cả nhóm sử dụng **một database SQL Server có tên `QuanLyQuanCaPheT1`** theo script `Database/ScriptDB.sql`. Chi tiết từng cột và ràng buộc xem trực tiếp trong script.

### Tóm tắt 14 bảng

| STT | Bảng | Khóa chính | Khóa ngoại | Cột chính & ràng buộc quan trọng |
| :-: | :--- | :--- | :--- | :--- |
| 1 | `VaiTro` | `MaVaiTro` | — | `TenVaiTro` (`Quản lý`, `Nhân viên`) |
| 2 | `NhanVien` | `MaNV` (IDENTITY) | `MaVaiTro` → `VaiTro` | `TenNV`, `TenDangNhap` (UQ), `MatKhau` (băm), `DienThoai?`, `NgayVaoLam`, `TrangThai` (`Đang làm`/`Nghỉ việc`) |
| 3 | `KhuVuc` | `MaKhuVuc` | — | `TenKhuVuc` (UQ) |
| 4 | `Ban` | `MaBan` | `MaKhuVuc` → `KhuVuc` | `TenBan` (UQ trong khu vực), `SoCho`, `TrangThai` (`Trống`/`Đang sử dụng` — suy ra từ thẻ đang gán); dữ liệu mẫu có 14 bàn + 1 bàn `Mang đi` (0 chỗ) cho hóa đơn mang về |
| 5 | `The` | `MaThe` (IDENTITY) | `MaBan?` → `Ban` | `SoThe` (UQ), `MaBan?` (UQ khi khác `NULL` — mỗi bàn tối đa một thẻ, `UX_The_MaBan`), `TrangThai` (`Ở quầy`/`Đang sử dụng`), `GhiChu?` |
| 6 | `LoaiMon` | `MaLoai` | — | `TenLoai` (UQ), `MoTa?` |
| 7 | `Mon` | `MaMon` | `MaLoai` → `LoaiMon` | `TenMon` (IDX), `Gia >= 0`, `GiaNhap >= 0`, `SoLuongTon >= 0` (mặc định 100), `DonViTinh`, `TrangThai` (1 = đang bán), `HinhAnh?` (đường dẫn tương đối tới file ảnh) |
| 8 | `KhachHang` | `MaKH` (IDENTITY) | — | `TenKH` (IDX), `SoDienThoai?` (IDX), `DiaChi?`, `DiemTichLuy >= 0`, `TrangThai` (`Đang hoạt động`/`Ngừng hoạt động`), `NgayTao` |
| 9 | `NhaCungCap` | `MaNCC` (IDENTITY) | — | `TenNCC`, `DienThoai?`, `DiaChi?`, `GhiChu?`, `TrangThai` (`Đang hợp tác`/`Ngừng hợp tác`), `NgayTao` |
| 10 | `PhieuNhap` | `MaPN` (IDENTITY) | `MaNCC` → `NhaCungCap`, `MaNV` → `NhanVien` | `NgayNhap` (IDX), `TongTien >= 0`, `TrangThai` (`Chờ xác nhận`/`Đã xác nhận`/`Đã hủy`), `GhiChu?` |
| 11 | `ChiTietPhieuNhap` | `MaCTPN` (IDENTITY) | `MaPN` → `PhieuNhap` (CASCADE), `MaMon` → `Mon` | `SoLuong > 0`, `DonGiaNhap >= 0`, `ThanhTien` (computed persisted), UQ(`MaPN`, `MaMon`) |
| 12 | `HoaDon` | `MaHD` (IDENTITY) | `MaBan?` → `Ban` (`NULL` = hóa đơn mang về), `MaThe?` → `The`, `MaNV` → `NhanVien`, `MaKH?` → `KhachHang` | `NgayLap` (IDX), `MaThe?` (IDX cùng `TrangThai`), `TongTien >= 0`, `GiamGia >= 0`, `ThanhTien` (computed), `PhuongThucThanhToan?` (`Tiền mặt`/`Chuyển khoản`), `TrangThai` (`Chưa thanh toán`/`Đã thanh toán`/`Đã hủy`) |
| 13 | `ChiTietHoaDon` | `MaCT` (IDENTITY) | `MaHD` → `HoaDon` (CASCADE), `MaMon` → `Mon` | `SoLuong > 0`, `DonGia >= 0`, `ThanhTien` (computed), UQ(`MaHD`, `MaMon`) |
| 14 | `CaiDat` | `Khoa` | — | `GiaTri` — thông tin quán; khóa `DaKhoiTao` đánh dấu đã chèn dữ liệu mẫu, khóa `SchemaVersion` ghi phiên bản cấu trúc |

> Ký hiệu `?` biểu thị cột cho phép `NULL`, `UQ` là `UNIQUE`, `IDX` là `INDEX`, `IDENTITY` là khóa tự tăng.

**Quy tắc quan trọng:** Một người phụ trách quản lý `Database/ScriptDB.sql` (Thành viên 1). Khi cần sửa bảng hoặc cột, phải trao đổi với cả nhóm, cập nhật đồng thời script, tài liệu và các lớp `DTO` rồi thông báo trước khi các thành viên cập nhật code. Vì phần cấu trúc chạy ở mọi lần khởi động còn phần dữ liệu mẫu chỉ chạy một lần, mọi thay đổi phải idempotent (`IF COL_LENGTH(...) IS NULL`, `IF NOT EXISTS (...)`) và tăng khóa `SchemaVersion` trong `CaiDat`.

### Tự khởi tạo và nâng cấp database

Phần mềm tự lo toàn bộ việc tạo database, không cần chạy script bằng tay:

1. `DatabaseInitializer.EnsureCreated()` chạy khi khởi động: xác định máy chủ SQL Server khả dụng (chuỗi kết nối trong `App.config` → LocalDB → `.\SQLEXPRESS`...) và ghi nhớ vào `%APPDATA%\QuanLyQuanCaPheT1\server.txt`.
2. Tạo database `QuanLyQuanCaPheT1` nếu chưa có.
3. Chạy phần tạo bảng ở **mọi lần khởi động** — an toàn nhờ `IF OBJECT_ID(...) IS NULL` và các khối nâng cấp `IF COL_LENGTH(...) IS NULL ALTER TABLE ...` nên máy đã có database cũ vẫn tự bổ sung cột/bảng mới (`Mon.GiaNhap`, `Mon.SoLuongTon`, `KhachHang`, `NhaCungCap`, `PhieuNhap`, `ChiTietPhieuNhap`, `HoaDon.MaKH`, bảng `The`, `HoaDon.MaThe` cùng FK `FK_HoaDon_The` và index `IX_HoaDon_MaThe`, `HoaDon.MaBan` cho phép `NULL` để bán mang về...).
4. Chỉ chèn dữ liệu mẫu **một lần**: nếu bảng `CaiDat` chưa có khóa `DaKhoiTao` thì chạy phần dữ liệu mẫu trong một transaction và ghi khóa này.
5. Với database cũ, script tự tạo **20 thẻ số** (nếu chưa có) và gán thẻ cho các hóa đơn còn `Chưa thanh toán` để dữ liệu không bị lệch mô hình. Bàn được suy trạng thái từ thẻ: có thẻ `Đang sử dụng` ⇒ `Đang sử dụng`, ngược lại ⇒ `Trống`.
6. Với database cũ, script tự bổ sung khu vực và bàn **`Mang đi`** (bàn 0 chỗ, dùng cho hóa đơn mang về) và ghi khóa `SchemaVersion` vào `CaiDat`. Hóa đơn mang về dùng bàn `Mang đi` để truy vấn thống kê theo bàn vẫn dùng `INNER JOIN`; `HoaDon.MaBan = NULL` chỉ dùng khi cần tách hẳn khỏi sơ đồ bàn.

Nếu máy có database tạo từ bản cũ và muốn làm lại từ đầu: xóa database `QuanLyQuanCaPheT1` trong SQL Server (hoặc chạy `DROP DATABASE`) rồi mở lại phần mềm.

#### Quy tắc cập nhật `ScriptDB.sql`

Script chạy theo **hai chế độ khác nhau**, nên mọi thay đổi phải theo đúng 3 quy tắc sau:

| Quy tắc | Lý do |
| :--- | :--- |
| **1. Không sửa `CREATE TABLE` của bảng đã tồn tại.** Muốn thêm cột, viết khối nâng cấp ở phần cấu trúc: `IF COL_LENGTH(N'dbo.X', N'Cot') IS NULL ALTER TABLE dbo.X ADD Cot ...` | Phần cấu trúc chạy mỗi lần khởi động và bỏ qua bảng đã có, nên sửa `CREATE TABLE` không tới được máy đã cài |
| **2. Không thêm dữ liệu mẫu vào phần sau dấu `-- ===== PHAN DU LIEU MAU =====`.** Dữ liệu cần cho database cũ phải viết ở phần cấu trúc với `IF NOT EXISTS (...) INSERT ...` | Phần dữ liệu mẫu chỉ chạy một lần (khóa `DaKhoiTao`); máy đã cài sẽ không nhận dòng mới |
| **3. Mọi câu lệnh phải idempotent** (chạy lại nhiều lần không lỗi, không nhân đôi dữ liệu) và **tăng `SchemaVersion`** trong `CaiDat` | Phần cấu trúc chạy ở mọi lần mở app; một câu lệnh không idempotent sẽ làm cả 3 máy không vào được phần mềm |

Kiểm tra sau khi sửa: chạy trên **database trắng** (xóa `QuanLyQuanCaPheT1` rồi mở app) và trên **database cũ đang có dữ liệu** (mở app 2 lần liên tiếp), sau đó chạy `--selftest` phải ra `KẾT QUẢ: OK`.

**Ảnh món:** cột `Mon.HinhAnh` lưu **đường dẫn tương đối** tới file ảnh, ví dụ `Images/Mon/ca-phe-sua-da.jpg`; để `NULL` thì giao diện dùng ảnh mặc định. Repo chưa có file ảnh nào — Thành viên 2 thêm thư mục `Images/Mon/` khi làm `frmThucDon` và khai báo `<Content Include="Images\**\*" CopyToOutputDirectory="PreserveNewest" />` trong `.csproj`.

### Kết nối SQL Server

Chuỗi kết nối mặc định nằm trong `QuanLyQuanCaPhe/App.config`. Nếu máy không dùng LocalDB, bấm **Cấu hình kết nối SQL Server** ở màn hình đăng nhập (`frmKetNoiCSDL`) và nhập tên máy chủ phù hợp (ví dụ `.\SQLEXPRESS`).

## 8. Quy trình nghiệp vụ cần thống nhất

### Nhập hàng

1. Chọn nhà cung cấp (`NhaCungCap`, chỉ hiện các nhà cung cấp "Đang hợp tác").
2. Tạo phiếu nhập (`PhieuNhap`, trạng thái mặc định `Chờ xác nhận`).
3. Thêm món, số lượng và đơn giá nhập (`ChiTietPhieuNhap`); tăng/giảm số lượng, đổi giá, xóa dòng đều được khi phiếu còn `Chờ xác nhận`.
4. Tính tổng tiền (`TongTien`).
5. Xác nhận phiếu nhập (`Chờ xác nhận` → `Đã xác nhận`).
6. Lưu phiếu nhập, chi tiết phiếu nhập, **cộng `Mon.SoLuongTon`** và gán `Mon.GiaNhap` theo đơn giá nhập mới trong cùng một SQL transaction (lỗi thì `ROLLBACK`).

Chỉ cập nhật tồn kho khi phiếu nhập được xác nhận thành công. Phiếu đã xác nhận không sửa được; phiếu chưa xác nhận có thể hủy.

### Bán hàng

1. Nhân viên chọn **thẻ số** ở cột "Khu vực & Thẻ số" (`The`, lọc theo khu vực; thẻ `Ở quầy` hiển thị rõ để cấp cho khách).
2. Nếu thẻ còn `Ở quầy`, chọn bàn trống ở ô **Cấp thẻ cho bàn** (`Ban.TrangThai = 'Trống'`); khi khách gọi món đầu tiên, hệ thống tạo hóa đơn và gán thẻ cho bàn (`HoaDon.MaThe`, `The.MaBan`, `The.TrangThai = 'Đang sử dụng'`). Mỗi bàn chỉ có một thẻ (`UX_The_MaBan`).
3. Chọn khách hàng (`KhachHang`, có thể để "Khách lẻ" = `MaKH NULL`).
4. Chọn món từ thực đơn; món hết hàng (`SoLuongTon = 0`) bị vô hiệu hóa. Thẻ đang phục vụ được mở lại đơn cũ (không tạo trùng hóa đơn).
5. Đưa món vào hóa đơn (`ChiTietHoaDon`); kiểm tra tồn kho khi thêm món, tăng số lượng và khi thanh toán; không cho bán vượt `Mon.SoLuongTon`.
6. Tính tổng tiền, giảm giá, thành tiền. Có thể in **phiếu tạm tính** (chưa thanh toán).
7. Xác nhận thanh toán (`Chưa thanh toán` → `Đã thanh toán`).
8. Lưu hóa đơn, chi tiết hóa đơn, **trừ `Mon.SoLuongTon`**, cộng điểm tích lũy cho khách hàng (1 điểm / 10.000 đ), **thu hồi thẻ về quầy** (`The.MaBan = NULL`, `The.TrangThai = 'Ở quầy'`) và đưa bàn về `Trống` trong cùng một SQL transaction (lỗi thì `ROLLBACK`).

**Quy trình thẻ số tại quán:** khách gọi món → nhân viên chọn thẻ và cấp cho bàn trên phần mềm → giao thẻ cho khách/gắn tại bàn để nhân viên biết bàn khi bưng món → khách mang thẻ ra quầy thanh toán → nhân viên thanh toán, thẻ tự thu hồi về quầy. Hủy đơn hoặc xóa món cuối cùng cũng thu hồi thẻ. Màn hình **Quản lý thẻ** cho phép thêm/sửa/xóa thẻ, gán thẻ sang bàn khác, thu hồi thủ công và đồng bộ trạng thái.

## 9. Quy ước Git và GitHub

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
git clone https://github.com/nghiabao2006-commits/Coffee-House-Management.git
cd Coffee-House-Management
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
- Không commit thư mục build (`bin/`, `obj/`, `.vs/`) .
- Không commit mật khẩu, token hoặc connection string chứa thông tin bí mật.

## 10. Quy trình tích hợp Form

1. Thành viên hoàn thiện form và các lớp BUS/DAL/DTO liên quan.
2. Tạo file `.cs` đúng thư mục quy ước; với SDK-style project không cần sửa csproj, chỉ cần build thử trên máy cá nhân.
3. Tự kiểm thử chức năngs.
4. Commit và push lên feature branch.
5. Tạo Pull Request vào `develop`.
6. Người phụ trách tích hợp review thay đổi.
7. Merge khi code đã build được và không làm hỏng chức năng hiện có.
8. Cả nhóm lấy bản `develop` mới và kiểm thử tích hợp.

`frmMain` là form điều hướng chính. Các form chức năng được nhúng vào panel nội dung bằng `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill` và `Show()` để giao diện toàn ứng dụng đồng nhất.

`frmMain` chỉ đọc danh sách trang từ `GUI/Navigation/PageCatalog.cs`. Khi thêm form mới, **không sửa `frmMain.cs`**; chỉ thêm một dòng `new PageItem(...)` vào `PageCatalog.Create()`:

```csharp
new PageItem("Tên trang", () => new frmTenForm(), true),
```

- Tham số thứ ba `true`: chỉ tài khoản Quản lý thấy.
- `false`: cả Quản lý và Nhân viên thấy.
- Form phải có constructor không tham số, hoặc dùng lambda để truyền tham số.
- Form nên nằm trong namespace `QuanLyQuanCaPhe.GUI.Forms`.

Sau khi thêm, build và kiểm tra: đăng nhập `admin` thấy trang mới; đăng nhập `nhanvien` không thấy nếu đặt `true`; form mở trong panel nội dung, không mở cửa sổ rời.

### 10.1. Phân quyền Quản lý / Nhân viên

Phân quyền gồm hai lớp:

1. **Lớp trang:** `PageCatalog` quyết định ai thấy trang nào qua `ChiQuanLy`.
2. **Lớp thao tác:** form nào cho nhân viên mở thì chủ form phải ẩn/khóa các nút nhạy cảm và kiểm tra lại trong sự kiện click.

Ma trận đề xuất:

| Chức năng | Quản lý | Nhân viên | Cách thực hiện |
| :--- | :---: | :---: | :--- |
| Thực đơn: thêm/sửa/xóa món, sửa giá bán | Có | Không | `ChiQuanLy = true` cho `frmThucDon` |
| Thẻ số/bàn/khu vực: CRUD | Có | Không | `ChiQuanLy = true` cho `frmQuanLyThe` |
| Nhà cung cấp | Có | Không | `ChiQuanLy = true` cho `frmNhaCungCap` |
| Nhập hàng | Có | Không | `ChiQuanLy = true` cho `frmNhapHang` |
| Nhân viên | Có | Không | `ChiQuanLy = true` cho `frmNhanVien` |
| Thống kê | Có | Không | `ChiQuanLy = true` cho `frmThongKe` |
| Bán hàng | Có | Có | `ChiQuanLy = false`; form chỉ đọc giá, không có ô sửa giá |
| Khách hàng | Có | Có (thêm/sửa/tìm; không xóa) | `ChiQuanLy = false`; ẩn nút xóa khi `!Session.IsQuanLy` |
| Hóa đơn | Có | Có (xem/in; không hủy) | `ChiQuanLy = false`; ẩn nút hủy khi `!Session.IsQuanLy` |
| Trang chủ | Có | Có | Luôn hiển thị |

Quy ước:

- **Giá bán chỉ được sửa ở `frmThucDon`.** `frmBanHang` đọc `Mon.Gia` và không có chức năng sửa giá; như vậy nhân viên bán hàng không thể đổi giá.
- Thêm/sửa/xóa món, loại món, nhà cung cấp, nhân viên, thống kê: chỉ Quản lý.
- Nhân viên được bán hàng, thêm/sửa/tìm khách hàng, xem/in hóa đơn; không được xóa khách hàng và không được hủy hóa đơn.
- Nếu một form cho nhân viên mở nhưng có nút nhạy cảm, chủ form phải ẩn nút và kiểm tra lại trong handler:

```csharp
if (!Session.IsQuanLy)
{
    MessageBox.Show("Chỉ quản lý được phép thực hiện thao tác này.",
        "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
}
```

- Không nên để tầng `BUS` gọi trực tiếp `Session` (tầng GUI). Nếu cần chặn ở BUS, truyền cờ `isQuanLy` từ form xuống BUS.
- Ẩn menu chỉ là phân quyền giao diện; với thao tác quan trọng vẫn nên kiểm tra lại trong handler.

## 11. Quy ước code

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

## 12. Checklist trước khi hoàn thành

### Môi trường

- [ ] Cả 3 máy cài Visual Studio (hoặc .NET 10 SDK) và workload .NET Desktop Development.
- [ ] Cả 3 máy có .NET 10 SDK (10.0.4xx trở lên) và SQL Server (hoặc LocalDB).
- [ ] Clone được repository và mở được `QuanLyQuanCaPhe.sln`.
- [ ] Build thành công ở cấu hình `Release` (`dotnet build -c Release`).
- [ ] Chạy kiểm thử chức năng.

### Database

- [ ] `Database/ScriptDB.sql` là nguồn sự thật duy nhất về schema và dữ liệu mẫu.
- [ ] Các PK/FK, kiểu dữ liệu, `DTO` và form khớp schema đã thống nhất.
- [ ] Cả nhóm kết nối được database trên máy mình.
- [ ] Không lưu mật khẩu thật trong Git.

### Chức năng

- [ ] Đăng nhập đúng/sai và phân quyền Quản lý/Nhân viên.
- [ ] CRUD nhân viên, thực đơn, thẻ số/bàn/khu vực, nhà cung cấp, khách hàng.
- [ ] Tìm kiếm dữ liệu ở các màn hình danh mục.
- [ ] Nhập hàng xác nhận cập nhật tồn kho và giá nhập đúng.
- [ ] Bán hàng trừ tồn kho đúng, không cho bán vượt tồn kho.
- [ ] Thanh toán có chọn khách hàng cộng điểm tích lũy đúng.
- [ ] Dữ liệu hóa đơn, chi tiết hóa đơn và phiếu nhập nhất quán.
- [ ] In hóa đơn hiển thị đủ thẻ, bàn, khách hàng, nhân viên, món.

### Tích hợp

- [ ] Tất cả form được mở từ `frmMain`.
- [ ] Mỗi thành viên sở hữu tối thiểu 3 lớp kế thừa `Form`.
- [ ] Không có lỗi build, không có lỗi kết nối database.
- [ ] Kiểm thử luồng nhập hàng và bán hàng từ đầu đến cuối.
- [ ] Nhánh `main` chứa phiên bản ổn định.

## 13. Hướng dẫn chạy dự án

1. Cài **.NET 10 SDK** (10.0.4xx trở lên) và Visual Studio 2022 (17.12+) hoặc mới hơn với workload **.NET desktop development**.
2. Cài SQL Server 2017+ hoặc SQL Server LocalDB (đi kèm Visual Studio).
3. Clone repository về máy.
4. Mở `QuanLyQuanCaPhe.sln` bằng Visual Studio và nhấn `F5`, hoặc chạy bằng dòng lệnh:

```bash
dotnet build QuanLyQuanCaPhe.sln -c Release
dotnet run --project QuanLyQuanCaPhe -c Release
```

5. Lần chạy đầu tiên phần mềm tự tạo database và dữ liệu mẫu (mất vài giây).
6. Nếu máy không có LocalDB/SQL Server mặc định, bấm **Cấu hình kết nối SQL Server** ở màn hình đăng nhập và nhập máy chủ phù hợp.

File thực thi sau khi build nằm tại:

```text
QuanLyQuanCaPhe\bin\Release\net10.0-windows\QuanLyQuanCaPhe.exe
```

Nếu copy thư mục build sang máy khác (không cài Visual Studio/.NET SDK), máy đó cần cài **.NET Desktop Runtime 10** tương ứng. Khi nộp bài nên chạy `dotnet publish -c Release` để lấy thư mục phát hành đầy đủ.

### Kiểm tra tự động

```bash
cd QuanLyQuanCaPhe\bin\Release\net10.0-windows
QuanLyQuanCaPhe.exe --selftest
```

Kết quả ghi vào `selftest.log` cạnh file chạy; dòng cuối là `KẾT QUẢ: OK` nếu mọi bước thành công. Hiện tại `Program.cs` chỉ kiểm tra kết nối/khởi tạo CSDL, số lượng một số dữ liệu nền và đăng nhập mẫu đúng/sai (M1). Lệnh này **chưa kiểm thử** khách hàng, nhập hàng, bán hàng, hóa đơn, tồn kho, thẻ/bàn hoặc in hóa đơn; cũng **không tạo hay dọn dữ liệu giao dịch thử**.

**Lưu ý về dữ liệu:** Selftest gọi `DatabaseInitializer.EnsureCreated()`. Nếu CSDL chưa tồn tại, chương trình có thể tạo `QuanLyQuanCaPheT1`, áp dụng schema và thêm dữ liệu mẫu; trên CSDL đã khởi tạo, phần còn lại của selftest chỉ đọc dữ liệu và thử đăng nhập. Chỉ chạy trên CSDL phát triển/kiểm thử đã xác định; không dùng lệnh này như bằng chứng kiểm thử M4–M6.

### Tài khoản đăng nhập mẫu

| Tên đăng nhập | Mật khẩu | Vai trò |
| :--- | :--- | :--- |
| `admin` | `123456` | Quản lý (toàn quyền) |
| `nhanvien` | `123456` | Nhân viên (chỉ Bán hàng, Khách hàng, Hóa đơn) |
| `nhanvien2` | `123456` | Nhân viên |

## 14. Kết quả kiểm thử

| STT | Trường hợp kiểm thử | Kết quả mong đợi | Kết quả |
| :-: | :--- | :--- | :--- |
| 1 | Đăng nhập đúng `admin/123456` | Vào màn hình Thống kê với đầy đủ menu | ✅ |
| 2 | Đăng nhập sai mật khẩu | Báo lỗi, không cho vào | ✅ |
| 3 | Đăng nhập tài khoản "Nghỉ việc" | Báo lỗi |  |
| 4 | Nhân viên đăng nhập | Ẩn Quản lý thẻ, Thực đơn, Nhà cung cấp, Nhập hàng, Nhân viên, Thống kê | ✅ |
| 5 | Chọn thẻ ở quầy, chọn bàn, thêm món | Hóa đơn mới được tạo, thẻ `Đang sử dụng` gắn đúng bàn, bàn chuyển `Đang sử dụng` | ✅ |
| 6 | Giảm số lượng / xóa món | Tổng tiền cập nhật đúng |  |
| 7 | Thêm món vượt tồn kho | Báo "chỉ còn ... trong kho", không cho thêm |  |
| 8 | Thanh toán có chọn khách hàng | Hóa đơn `Đã thanh toán`, thẻ về `Ở quầy`, bàn về `Trống`, cộng điểm đúng |  |
| 9 | Xác nhận phiếu nhập | Tồn kho tăng đúng số lượng, giá nhập cập nhật |  |
| 10 | Hủy phiếu nhập chưa xác nhận | Phiếu chuyển `Đã hủy`, tồn kho không đổi |  |
| 11 | In hóa đơn | Hộp thoại xem trước đủ thông tin, có dòng thẻ + bàn và tên khách hàng |  |
| 12 | Thêm nhân viên trùng tên đăng nhập | Báo "Tên đăng nhập này đã được sử dụng" | ✅ |
| 13 | Xóa quản lý duy nhất | Bị chặn kèm thông báo | ✅ |
| 14 | Xóa khu vực còn bàn / xóa món đã bán / xóa thẻ đã dùng | Bị chặn, gợi ý chuyển trạng thái hoặc thu hồi thẻ | ✅ |
| 15 | Thống kê theo khoảng ngày | Doanh thu, số hóa đơn, biểu đồ khớp dữ liệu | ✅ |
| 16 | Tải source về máy khác | Tự tạo CSDL và chạy được | ✅ |

## 15. Nguyên tắc phối hợp của nhóm

1. Thống nhất thiết kế database (`Database/ScriptDB.sql`) trước khi code chức năng phụ thuộc vào dữ liệu.
2. Thống nhất tên bảng, tên cột, namespace, tên form và quy ước code.
3. Mỗi thành viên chịu trách nhiệm hoàn thiện cả GUI, BUS, DAL và DTO trong phạm vi được giao.
4. Thành viên phụ trách tích hợp không tự ý thay đổi code của người khác khi chưa trao đổi.
5. Mọi thay đổi ảnh hưởng đến toàn hệ thống (schema, `Theme`, `Utils`, `Session`, `frmMain`) phải được thông báo trong nhóm.
6. Thường xuyên tích hợp và kiểm thử, không đợi đến sát ngày nộp mới ghép code.

**Mục tiêu cuối cùng:** Cả nhóm cùng phát triển một ứng dụng `QuanLyQuanCaPhe` thống nhất, dùng chung một schema SQL Server (`Database/ScriptDB.sql`) và có thể clone repository về máy bất kỳ thành viên nào để build và chạy theo hướng dẫn trên.
