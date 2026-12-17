using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;
using System;
using System.Data;
using System.Threading;

namespace QuanLyQuanCaPhe.BUS
{
    // ============================================================
    //  LoaiMonBUS
    // ============================================================
    public class LoaiMonBUS
    {
        private readonly LoaiMonDAL _dal = new LoaiMonDAL();

        public DataTable GetAll() => _dal.GetAll();

        // ----------------------------------------------------------
        // Thêm loại món
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Insert(LoaiMonDTO dto)
        {
            try
            {
                if (dto == null)
                    return (false, "Dữ liệu loại món không hợp lệ.");

                if (string.IsNullOrWhiteSpace(dto.TenLoai))
                    return (false, "Tên loại món không được để trống.");

                dto.TenLoai = dto.TenLoai.Trim();

                if (dto.TenLoai.Length > 100)
                    return (false, "Tên loại món không được vượt quá 100 ký tự.");

                if (_dal.ExistsName(dto.TenLoai))
                    return (false, "Tên loại món đã tồn tại.");

                _dal.Insert(dto);
                return (true, "Thêm loại món thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm loại món: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật loại món
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Update(LoaiMonDTO dto)
        {
            try
            {
                if (dto == null || dto.MaLoai <= 0)
                    return (false, "Mã loại món không hợp lệ.");

                if (string.IsNullOrWhiteSpace(dto.TenLoai))
                    return (false, "Tên loại món không được để trống.");

                dto.TenLoai = dto.TenLoai.Trim();

                if (dto.TenLoai.Length > 100)
                    return (false, "Tên loại món không được vượt quá 100 ký tự.");

                if (_dal.ExistsName(dto.TenLoai, dto.MaLoai))
                    return (false, "Tên loại món đã tồn tại.");

                _dal.Update(dto);
                return (true, "Cập nhật loại món thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật loại món: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Xóa loại món — chặn nếu còn món trực thuộc
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Xoa(int maLoai)
        {
            try
            {
                if (maLoai <= 0)
                    return (false, "Mã loại món không hợp lệ.");

                if (_dal.KiemTraCoMon(maLoai))
                    return (false, "Loại món này đang có món ăn trực thuộc, không thể xóa!");

                _dal.Delete(maLoai);
                return (true, "Xóa loại món thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa loại món: " + ex.Message);
            }
        }
    }

    // ============================================================
    //  MonBUS
    // ============================================================
    public class MonBUS
    {
        private readonly MonDAL _dal = new MonDAL();

        public DataTable GetAll() => _dal.GetAll();

        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _dal.GetAll();
            return _dal.Search(keyword.Trim());
        }

        // ----------------------------------------------------------
        // Thêm món
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Insert(MonDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: true);
                if (!valid) return (false, msg);

                dto.TenMon = dto.TenMon.Trim();
                dto.DonViTinh = dto.DonViTinh?.Trim();
                dto.HinhAnh = dto.HinhAnh?.Trim();

                if (_dal.ExistsNameInLoai(dto.TenMon, dto.MaLoai))
                    return (false, "Tên món đã tồn tại trong loại này.");

                _dal.Insert(dto);
                return (true, "Thêm món thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm món: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật món
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Update(MonDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: false);
                if (!valid) return (false, msg);

                dto.TenMon = dto.TenMon.Trim();
                dto.DonViTinh = dto.DonViTinh?.Trim();
                dto.HinhAnh = dto.HinhAnh?.Trim();

                if (_dal.ExistsNameInLoai(dto.TenMon, dto.MaLoai, dto.MaMon))
                    return (false, "Tên món đã tồn tại trong loại này.");

                _dal.Update(dto);
                return (true, "Cập nhật món thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật món: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Xóa món — chặn nếu đã có trong ChiTietHoaDon
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Xoa(int maMon)
        {
            try
            {
                if (maMon <= 0)
                    return (false, "Mã món không hợp lệ.");

                if (_dal.KiemTraMonDaBan(maMon))
                    return (false, "Món này đã được bán trong hóa đơn, không thể xóa!");

                _dal.Delete(maMon);
                return (true, "Xóa món thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa món: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Validate dùng chung
        // ----------------------------------------------------------
        private (bool Ok, string Msg) Validate(MonDTO dto, bool isInsert)
        {
            if (dto == null)
                return (false, "Dữ liệu món không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenMon))
                return (false, "Tên món không được để trống.");

            if (dto.TenMon.Trim().Length > 150)
                return (false, "Tên món không được vượt quá 150 ký tự.");

            if (dto.MaLoai <= 0)
                return (false, "Vui lòng chọn loại món.");

            if (dto.Gia < 0)
                return (false, "Đơn giá phải lớn hơn hoặc bằng 0.");

            if (!string.IsNullOrWhiteSpace(dto.DonViTinh) && dto.DonViTinh.Trim().Length > 50)
                return (false, "Đơn vị tính không được vượt quá 50 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.HinhAnh) && dto.HinhAnh.Trim().Length > 255)
                return (false, "Đường dẫn hình ảnh không được vượt quá 255 ký tự.");

            if (!isInsert && dto.MaMon <= 0)
                return (false, "Mã món không hợp lệ để cập nhật.");

            return (true, string.Empty);
        }
    }
}