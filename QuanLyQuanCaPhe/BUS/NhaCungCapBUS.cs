using System;
using System.Data;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        // ----------------------------------------------------------
        // Lấy toàn bộ
        // ----------------------------------------------------------
        public DataTable GetAll() => _dal.GetAll();

        // ----------------------------------------------------------
        // Tìm kiếm (nếu keyword rỗng thì trả về toàn bộ)
        // ----------------------------------------------------------
        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _dal.GetAll();
            return _dal.Search(keyword.Trim());
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Insert(NhaCungCapDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: true);
                if (!valid) return (false, msg);

                // Chuẩn hóa dữ liệu trước khi ghi
                dto.TenNCC = dto.TenNCC.Trim();
                dto.DienThoai = dto.DienThoai?.Trim();
                dto.DiaChi = dto.DiaChi?.Trim();
                dto.GhiChu = dto.GhiChu?.Trim();
                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                    dto.TrangThai = "Đang hợp tác";
                if (dto.NgayTao == default)
                    dto.NgayTao = DateTime.Now;

                _dal.Insert(dto);
                return (true, "Thêm nhà cung cấp thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm nhà cung cấp: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Update(NhaCungCapDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: false);
                if (!valid) return (false, msg);

                dto.TenNCC = dto.TenNCC.Trim();
                dto.DienThoai = dto.DienThoai?.Trim();
                dto.DiaChi = dto.DiaChi?.Trim();
                dto.GhiChu = dto.GhiChu?.Trim();
                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                    dto.TrangThai = "Đang hợp tác";

                _dal.Update(dto);
                return (true, "Cập nhật nhà cung cấp thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật nhà cung cấp: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Xóa — có kiểm tra ràng buộc phiếu nhập
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Xoa(int maNCC)
        {
            try
            {
                if (maNCC <= 0)
                    return (false, "Mã nhà cung cấp không hợp lệ.");

                if (_dal.KiemTraCoPhieuNhap(maNCC))
                    return (false, "Nhà cung cấp này đã có phiếu nhập, không thể xóa!");

                _dal.Delete(maNCC);
                return (true, "Xóa nhà cung cấp thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa nhà cung cấp: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Hàm kiểm tra dữ liệu đầu vào dùng chung
        // ----------------------------------------------------------
        private (bool Ok, string Msg) Validate(NhaCungCapDTO dto, bool isInsert)
        {
            if (dto == null)
                return (false, "Dữ liệu nhà cung cấp không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenNCC))
                return (false, "Tên nhà cung cấp không được để trống.");

            if (dto.TenNCC.Trim().Length > 150)
                return (false, "Tên nhà cung cấp không được vượt quá 150 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.DienThoai) && dto.DienThoai.Trim().Length > 20)
                return (false, "Số điện thoại không được vượt quá 20 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.DiaChi) && dto.DiaChi.Trim().Length > 200)
                return (false, "Địa chỉ không được vượt quá 200 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.TrangThai) &&
                dto.TrangThai != "Đang hợp tác" && dto.TrangThai != "Ngừng hợp tác")
                return (false, "Trạng thái chỉ có thể là 'Đang hợp tác' hoặc 'Ngừng hợp tác'.");

            if (!isInsert && dto.MaNCC <= 0)
                return (false, "Mã nhà cung cấp không hợp lệ để cập nhật.");

            return (true, string.Empty);
        }
    }
}