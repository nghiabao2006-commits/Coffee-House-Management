using System;
using System.Data;
using System.Text.RegularExpressions;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public DataTable LayDanhSachVaiTro(bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);
            return _dal.LayDanhSachVaiTro();
        }

        public DataTable TimKiem(string tuKhoa, bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);
            return _dal.TimKiem((tuKhoa ?? string.Empty).Trim());
        }

        public int Them(NhanVienDTO nv, string matKhau, bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);

            NhanVienDTO hopLe = ChuanHoaVaKiemTra(nv);
            string mk = (matKhau ?? string.Empty).Trim();

            if (mk.Length < 4 || mk.Length > 64)
            {
                throw new InvalidOperationException("Mật khẩu phải từ 4 đến 64 ký tự.");
            }

            if (_dal.TonTaiTenDangNhap(hopLe.TenDangNhap))
            {
                throw new InvalidOperationException("Tên đăng nhập này đã được sử dụng.");
            }

            return _dal.Them(hopLe, MatKhau.Bam(mk));
        }

        public void CapNhat(
            NhanVienDTO nv,
            string matKhauMoi,
            int maNVDangNhap,
            bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);

            if (nv == null || nv.MaNV <= 0)
            {
                throw new InvalidOperationException("Chọn nhân viên hợp lệ để cập nhật.");
            }

            NhanVienDTO hopLe = ChuanHoaVaKiemTra(nv);

            if (hopLe.MaNV == maNVDangNhap &&
                (hopLe.MaVaiTro != 1 || hopLe.TrangThai != "Đang làm"))
            {
                throw new InvalidOperationException(
                    "Không thể tự hạ quyền hoặc tự chuyển tài khoản đang đăng nhập sang Nghỉ việc.");
            }

            if (_dal.TonTaiTenDangNhap(hopLe.TenDangNhap, hopLe.MaNV))
            {
                throw new InvalidOperationException("Tên đăng nhập này đã được sử dụng.");
            }

            string matKhauBam = null;
            if (!string.IsNullOrEmpty(matKhauMoi))
            {
                string mk = matKhauMoi.Trim();
                if (mk.Length < 4 || mk.Length > 64)
                {
                    throw new InvalidOperationException("Mật khẩu mới phải từ 4 đến 64 ký tự.");
                }

                matKhauBam = MatKhau.Bam(mk);
            }

            _dal.CapNhat(hopLe, matKhauBam);
        }

        public void DoiMatKhau(int maNV, string matKhauMoi, bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);

            if (maNV <= 0)
            {
                throw new InvalidOperationException("Chọn nhân viên hợp lệ.");
            }

            string mk = (matKhauMoi ?? string.Empty).Trim();
            if (mk.Length < 4 || mk.Length > 64)
            {
                throw new InvalidOperationException("Mật khẩu mới phải từ 4 đến 64 ký tự.");
            }

            _dal.DoiMatKhau(maNV, MatKhau.Bam(mk));
        }

        public void Xoa(int maNV, int maNVDangNhap, bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);

            if (maNV <= 0)
            {
                throw new InvalidOperationException("Chọn nhân viên hợp lệ để xóa.");
            }

            if (maNV == maNVDangNhap)
            {
                throw new InvalidOperationException("Không thể xóa tài khoản đang đăng nhập.");
            }

            _dal.Xoa(maNV);
        }

        private static NhanVienDTO ChuanHoaVaKiemTra(NhanVienDTO nv)
        {
            if (nv == null)
            {
                throw new InvalidOperationException("Thiếu thông tin nhân viên.");
            }

            string ten = (nv.TenNV ?? string.Empty).Trim();
            string tenDangNhap = (nv.TenDangNhap ?? string.Empty).Trim();
            string dienThoai = Regex.Replace(
                nv.DienThoai ?? string.Empty,
                @"[\s.\-]",
                string.Empty);
            string diaChi = (nv.DiaChi ?? string.Empty).Trim();
            string trangThai = (nv.TrangThai ?? "Đang làm").Trim();

            if (ten.Length == 0 || ten.Length > 100)
            {
                throw new InvalidOperationException(
                    "Tên nhân viên không được để trống và tối đa 100 ký tự.");
            }

            if (tenDangNhap.Length < 3 || tenDangNhap.Length > 50 ||
                !Regex.IsMatch(tenDangNhap, @"^[A-Za-z0-9_.\-]+$"))
            {
                throw new InvalidOperationException(
                    "Tên đăng nhập phải từ 3 đến 50 ký tự và chỉ gồm chữ không dấu, số hoặc _, ., -.");
            }

            if (nv.MaVaiTro <= 0)
            {
                throw new InvalidOperationException("Vui lòng chọn vai trò cho nhân viên.");
            }

            if (dienThoai.Length > 0 &&
                !Regex.IsMatch(dienThoai, @"^\+?[0-9]{7,14}$"))
            {
                throw new InvalidOperationException("Số điện thoại không hợp lệ.");
            }

            if (diaChi.Length > 200)
            {
                throw new InvalidOperationException("Địa chỉ tối đa 200 ký tự.");
            }

            if (trangThai != "Đang làm" && trangThai != "Nghỉ việc")
            {
                throw new InvalidOperationException(
                    "Trạng thái chỉ nhận \"Đang làm\" hoặc \"Nghỉ việc\".");
            }

            return new NhanVienDTO
            {
                MaNV = nv.MaNV,
                TenNV = ten,
                TenDangNhap = tenDangNhap,
                MaVaiTro = nv.MaVaiTro,
                TenVaiTro = nv.TenVaiTro,
                DienThoai = dienThoai.Length == 0 ? null : dienThoai,
                DiaChi = diaChi.Length == 0 ? null : diaChi,
                NgayVaoLam = nv.NgayVaoLam,
                TrangThai = trangThai
            };
        }

        private static void YeuCauQuanLy(bool laQuanLy)
        {
            if (!laQuanLy)
            {
                throw new InvalidOperationException(
                    "Chỉ quản lý được phép thực hiện thao tác này.");
            }
        }
    }
}