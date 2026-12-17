using System;
using System.Data;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class TheBUS
    {
        private readonly TheDAL _dal = new TheDAL();

        public static readonly string[] TrangThaiHopLe =
        {
            "Ở quầy", "Đang sử dụng"
        };

        public DataTable GetAll() => _dal.GetAll();

        // ----------------------------------------------------------
        // Thêm thẻ
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Them(TheDTO the)
        {
            if (the.SoThe <= 0) return (false, "Số thẻ phải lớn hơn 0!");

            // Kiểm tra trùng số thẻ trước khi thêm
            if (_dal.KiemTraTrungSoThe(the.SoThe))
                return (false, "Số thẻ này đã tồn tại, vui lòng nhập số khác!");

            try
            {
                return _dal.Insert(the) > 0 ? (true, "Thêm thành công!") : (false, "Thêm thất bại!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi: " + ex.Message);
            }
        }

        public (bool Ok, string Msg) Sua(TheDTO the)
        {
            if (the.SoThe <= 0) return (false, "Số thẻ phải lớn hơn 0!");

            // Kiểm tra trùng (trừ chính nó ra)
            if (_dal.KiemTraTrungSoThe(the.SoThe, the.MaThe))
                return (false, "Số thẻ này đã tồn tại, vui lòng nhập số khác!");

            try
            {
                return _dal.Update(the) > 0 ? (true, "Sửa thành công!") : (false, "Sửa thất bại!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi: " + ex.Message);
            }
        }
        public (bool Ok, string Msg) GanThe(int maThe, int maBan)
        {
            return _dal.GanTheChoBan(maThe, maBan) > 0 ? (true, "Gán thẻ thành công!") : (false, "Gán thẻ thất bại!");
        }
        public (bool Ok, string Msg) Insert(TheDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: true);
                if (!valid) return (false, msg);

                if (_dal.ExistsSoThe(dto.SoThe))
                    return (false, "Số thẻ này đã tồn tại!");

                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                    dto.TrangThai = "Ở quầy";
                dto.GhiChu = dto.GhiChu?.Trim();

                // Nếu thêm thẻ ở trạng thái "Đang sử dụng" thì phải có bàn
                if (dto.TrangThai == "Đang sử dụng" && dto.MaBan.HasValue)
                {
                    int theKhac = _dal.TimTheDangDungBan(dto.MaBan.Value);
                    if (theKhac > 0)
                        return (false, "Bàn này đang có thẻ khác sử dụng!");
                }

                _dal.Insert(dto);
                return (true, "Thêm thẻ thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm thẻ: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật thẻ
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Update(TheDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: false);
                if (!valid) return (false, msg);

                if (_dal.ExistsSoThe(dto.SoThe, dto.MaThe))
                    return (false, "Số thẻ này đã tồn tại!");

                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                    dto.TrangThai = "Ở quầy";
                dto.GhiChu = dto.GhiChu?.Trim();

                // Nếu cập nhật sang "Đang sử dụng" trên bàn có sẵn thẻ khác → chặn
                if (dto.TrangThai == "Đang sử dụng" && dto.MaBan.HasValue)
                {
                    int theKhac = _dal.TimTheDangDungBan(dto.MaBan.Value, dto.MaThe);
                    if (theKhac > 0)
                        return (false, "Bàn này đang có thẻ khác sử dụng!");
                }

                _dal.Update(dto);
                return (true, "Cập nhật thẻ thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật thẻ: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Xóa thẻ — chặn nếu thẻ đã có hóa đơn
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Xoa(int maThe)
        {
            try
            {
                if (maThe <= 0)
                    return (false, "Mã thẻ không hợp lệ.");

                if (_dal.KiemTraTheDaDung(maThe))
                    return (false, "Thẻ này đã được sử dụng trong hóa đơn, không thể xóa!");

                _dal.Delete(maThe);
                return (true, "Xóa thẻ thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa thẻ: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Gán thẻ cho bàn — có kiểm tra nghiệp vụ
        // ----------------------------------------------------------
        public (bool Ok, string Msg) GanTheChoBan(int maThe, int maBan)
        {
            try
            {
                if (maThe <= 0)
                    return (false, "Mã thẻ không hợp lệ.");
                if (maBan <= 0)
                    return (false, "Vui lòng chọn bàn để gán thẻ.");

                // Kiểm tra bàn có thẻ khác đang sử dụng hay không
                int theKhac = _dal.TimTheDangDungBan(maBan, maThe);
                if (theKhac > 0)
                    return (false, "Bàn này đang có thẻ khác sử dụng!");

                _dal.GanTheChoBan(maThe, maBan);
                return (true, "Gán thẻ cho bàn thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi gán thẻ: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Thu hồi thẻ — đưa về trạng thái 'Ở quầy'
        // ----------------------------------------------------------
        public (bool Ok, string Msg) ThuHoiThe(int maThe)
        {
            try
            {
                if (maThe <= 0)
                    return (false, "Mã thẻ không hợp lệ.");

                _dal.ThuHoiThe(maThe);
                return (true, "Thu hồi thẻ thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thu hồi thẻ: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Validate dùng chung
        // ----------------------------------------------------------
        private (bool Ok, string Msg) Validate(TheDTO dto, bool isInsert)
        {
            if (dto == null)
                return (false, "Dữ liệu thẻ không hợp lệ.");

            if (dto.SoThe <= 0)
                return (false, "Số thẻ phải là số nguyên dương.");

            if (!string.IsNullOrWhiteSpace(dto.TrangThai) &&
                Array.IndexOf(TrangThaiHopLe, dto.TrangThai) < 0)
                return (false, "Trạng thái thẻ không hợp lệ. Chỉ chấp nhận: "
                               + string.Join(", ", TrangThaiHopLe));

            // Nhất quán trạng thái ↔ MaBan:
            //  - 'Đang sử dụng'  → bắt buộc phải có MaBan
            //  - 'Ở quầy'        → bắt buộc MaBan phải NULL
            if (dto.TrangThai == "Đang sử dụng" && !dto.MaBan.HasValue)
                return (false, "Thẻ ở trạng thái 'Đang sử dụng' phải được gán cho bàn.");

            if (dto.TrangThai == "Ở quầy" && dto.MaBan.HasValue)
                return (false, "Thẻ ở trạng thái 'Ở quầy' không được gán cho bàn. " +
                               "Vui lòng dùng chức năng 'Gán thẻ cho bàn'.");

            if (!string.IsNullOrWhiteSpace(dto.GhiChu) && dto.GhiChu.Trim().Length > 255)
                return (false, "Ghi chú không được vượt quá 255 ký tự.");

            if (!isInsert && dto.MaThe <= 0)
                return (false, "Mã thẻ không hợp lệ để cập nhật.");

            return (true, string.Empty);
        }
    }
}