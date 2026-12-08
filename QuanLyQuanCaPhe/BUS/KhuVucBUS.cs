using System;
using System.Data;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class KhuVucBUS
    {
        private readonly KhuVucDAL _dal = new KhuVucDAL();

        public DataTable GetAll() => _dal.GetAll();

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Them(KhuVucDTO kv)
        {
            if (string.IsNullOrWhiteSpace(kv.TenKhuVuc))
                return (false, "Tên khu vực không được để trống!");

            // Kiểm tra trùng tên
            if (_dal.KiemTraTrungTenKhuVuc(kv.TenKhuVuc))
                return (false, "Tên khu vực này đã tồn tại, vui lòng nhập tên khác!");

            return _dal.Insert(kv) > 0 ? (true, "Thêm khu vực thành công!") : (false, "Thêm khu vực thất bại!");
        }

        public (bool Ok, string Msg) Sua(KhuVucDTO kv)
        {
            if (string.IsNullOrWhiteSpace(kv.TenKhuVuc))
                return (false, "Tên khu vực không được để trống!");

            // Kiểm tra trùng tên (trừ chính khu vực đang sửa ra)
            if (_dal.KiemTraTrungTenKhuVuc(kv.TenKhuVuc, kv.MaKhuVuc))
                return (false, "Tên khu vực này đã tồn tại, vui lòng nhập tên khác!");

            return _dal.Update(kv) > 0 ? (true, "Sửa khu vực thành công!") : (false, "Sửa khu vực thất bại!");
        }
        public (bool Ok, string Msg) Insert(KhuVucDTO dto)
        {
            try
            {
                if (dto == null)
                    return (false, "Dữ liệu khu vực không hợp lệ.");

                if (string.IsNullOrWhiteSpace(dto.TenKhuVuc))
                    return (false, "Tên khu vực không được để trống.");

                dto.TenKhuVuc = dto.TenKhuVuc.Trim();

                if (dto.TenKhuVuc.Length > 100)
                    return (false, "Tên khu vực không được vượt quá 100 ký tự.");

                if (_dal.ExistsName(dto.TenKhuVuc))
                    return (false, "Tên khu vực đã tồn tại.");

                _dal.Insert(dto);
                return (true, "Thêm khu vực thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm khu vực: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Update(KhuVucDTO dto)
        {
            try
            {
                if (dto == null || dto.MaKhuVuc <= 0)
                    return (false, "Mã khu vực không hợp lệ.");

                if (string.IsNullOrWhiteSpace(dto.TenKhuVuc))
                    return (false, "Tên khu vực không được để trống.");

                dto.TenKhuVuc = dto.TenKhuVuc.Trim();

                if (dto.TenKhuVuc.Length > 100)
                    return (false, "Tên khu vực không được vượt quá 100 ký tự.");

                if (_dal.ExistsName(dto.TenKhuVuc, dto.MaKhuVuc))
                    return (false, "Tên khu vực đã tồn tại.");

                _dal.Update(dto);
                return (true, "Cập nhật khu vực thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật khu vực: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Xóa — chặn nếu khu vực còn bàn
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Xoa(int maKhuVuc)
        {
            try
            {
                if (maKhuVuc <= 0)
                    return (false, "Mã khu vực không hợp lệ.");

                if (_dal.KiemTraCoBan(maKhuVuc))
                    return (false, "Khu vực này đang có bàn, không thể xóa!");

                _dal.Delete(maKhuVuc);
                return (true, "Xóa khu vực thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa khu vực: " + ex.Message);
            }
        }
    }
}