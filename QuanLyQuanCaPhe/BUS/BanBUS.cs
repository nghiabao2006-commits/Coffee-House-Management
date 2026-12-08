using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;
using System;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace QuanLyQuanCaPhe.BUS
{
    public class BanBUS
    {

       
        public System.Data.DataTable GetBanTrong()
        {
            // Giả sử DAL có hàm GetBanTrong hoặc bạn lấy tất cả bàn có trạng thái 'Trống'
            return _dal.GetBanTrong();
        }

        public (bool Ok, string Msg) Them(BanDTO ban)
        {
            if (string.IsNullOrWhiteSpace(ban.TenBan))
                return (false, "Tên bàn không được để trống!");
            if (ban.MaKhuVuc <= 0)
                return (false, "Vui lòng chọn khu vực!");

            // Kiểm tra trùng tên trong cùng khu vực
            if (_dal.KiemTraTrungTenBan(ban.TenBan, ban.MaKhuVuc))
                return (false, "Tên bàn này đã tồn tại trong khu vực được chọn!");

            return _dal.Insert(ban) > 0 ? (true, "Thêm bàn thành công!") : (false, "Thêm bàn thất bại!");
        }

        public (bool Ok, string Msg) Sua(BanDTO ban)
        {
            if (string.IsNullOrWhiteSpace(ban.TenBan))
                return (false, "Tên bàn không được để trống!");
            if (ban.MaKhuVuc <= 0)
                return (false, "Vui lòng chọn khu vực!");

            // Kiểm tra trùng tên (trừ chính bàn đang sửa ra)
            if (_dal.KiemTraTrungTenBan(ban.TenBan, ban.MaKhuVuc, ban.MaBan))
                return (false, "Tên bàn này đã tồn tại trong khu vực được chọn!");

            return _dal.Update(ban) > 0 ? (true, "Sửa bàn thành công!") : (false, "Sửa bàn thất bại!");
        }
        private readonly BanDAL _dal = new BanDAL();

        // Trạng thái hợp lệ của bàn — dùng chung cho Insert/Update/UpdateTrangThai
        public static readonly string[] TrangThaiHopLe =
        {
            "Trống", "Đang sử dụng", "Đã đặt"
        };

        public DataTable GetAll() => _dal.GetAll();

        public DataTable GetByKhuVuc(int maKhuVuc)
        {
            if (maKhuVuc <= 0) return _dal.GetAll();
            return _dal.GetByKhuVuc(maKhuVuc);
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------

        public (bool Ok, string Msg) Insert(BanDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: true);
                if (!valid) return (false, msg);

                dto.TenBan = dto.TenBan.Trim();
                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                    dto.TrangThai = "Trống";

                if (_dal.ExistsNameInKhuVuc(dto.TenBan, dto.MaKhuVuc))
                    return (false, "Tên bàn đã tồn tại trong khu vực này.");

                _dal.Insert(dto);
                return (true, "Thêm bàn thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm bàn: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Update(BanDTO dto)
        {
            try
            {
                var (valid, msg) = Validate(dto, isInsert: false);
                if (!valid) return (false, msg);

                dto.TenBan = dto.TenBan.Trim();
                if (string.IsNullOrWhiteSpace(dto.TrangThai))
                    dto.TrangThai = "Trống";

                if (_dal.ExistsNameInKhuVuc(dto.TenBan, dto.MaKhuVuc, dto.MaBan))
                    return (false, "Tên bàn đã tồn tại trong khu vực này.");

                _dal.Update(dto);
                return (true, "Cập nhật bàn thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật bàn: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public (bool Ok, string Msg) Xoa(int maBan)
        {
            try
            {
                if (maBan <= 0)
                    return (false, "Mã bàn không hợp lệ.");

                _dal.Delete(maBan);
                return (true, "Xóa bàn thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa bàn (bàn có thể đang được dùng trong hóa đơn): "
                               + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Cập nhật nhanh trạng thái bàn (Trống / Đang sử dụng / Đã đặt)
        // ----------------------------------------------------------
        public (bool Ok, string Msg) UpdateTrangThai(int maBan, string trangThai)
        {
            try
            {
                if (maBan <= 0)
                    return (false, "Mã bàn không hợp lệ.");

                if (string.IsNullOrWhiteSpace(trangThai))
                    return (false, "Trạng thái bàn không được để trống.");

                if (Array.IndexOf(TrangThaiHopLe, trangThai) < 0)
                    return (false, "Trạng thái bàn không hợp lệ. Chỉ chấp nhận: "
                                   + string.Join(", ", TrangThaiHopLe));

                _dal.UpdateTrangThai(maBan, trangThai);
                return (true, "Cập nhật trạng thái bàn thành công.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi cập nhật trạng thái bàn: " + ex.Message);
            }
        }

        // ----------------------------------------------------------
        // Validate dùng chung
        // ----------------------------------------------------------
        private (bool Ok, string Msg) Validate(BanDTO dto, bool isInsert)
        {
            if (dto == null)
                return (false, "Dữ liệu bàn không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenBan))
                return (false, "Tên bàn không được để trống.");

            if (dto.TenBan.Trim().Length > 50)
                return (false, "Tên bàn không được vượt quá 50 ký tự.");

            if (dto.MaKhuVuc <= 0)
                return (false, "Vui lòng chọn khu vực cho bàn.");

            if (!string.IsNullOrWhiteSpace(dto.TrangThai) &&
                Array.IndexOf(TrangThaiHopLe, dto.TrangThai) < 0)
                return (false, "Trạng thái bàn không hợp lệ. Chỉ chấp nhận: "
                               + string.Join(", ", TrangThaiHopLe));

            if (!isInsert && dto.MaBan <= 0)
                return (false, "Mã bàn không hợp lệ để cập nhật.");

            return (true, string.Empty);
        }
    }
}