using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    // Kiểm tra dữ liệu nhập, báo lỗi bằng dấu chấm than đỏ (ErrorProvider)
    public class KiemTra
    {
        private readonly ErrorProvider _ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private readonly HashSet<Control> _daGan = new HashSet<Control>();

        public bool SoNguyen(TextBox txt, string ten, int min, out int kq)
        {
            string s = txt.Text.Trim();
            kq = 0;

            if (s.Length == 0)
                return Loi(txt, $"{ten} không được để trống.");

            if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out kq))
                return Loi(txt, $"{ten} chỉ được nhập chữ số (số nguyên).");

            if (kq < min)
                return Loi(txt, $"{ten} phải từ {min} trở lên.");

            return HopLe(txt);
        }

        public bool SoDienThoai(TextBox txt)
        {
            string s = txt.Text.Trim();

            if (s.Length == 0)
                return Loi(txt, "Số điện thoại không được để trống.");

            // Di động: 10 số bắt đầu bằng 0. Cố định: 11 số bắt đầu bằng 02.
            if (!Regex.IsMatch(s, @"^(0[0-9]{9}|02[0-9]{9})$"))
                return Loi(txt, "Số điện thoại phải gồm 10 số bắt đầu bằng 0 (hoặc 11 số bắt đầu bằng 02).");

            return HopLe(txt);
        }

        // Xóa toàn bộ dấu chấm than
        public void XoaLoi() => _ep.Clear();

        private bool Loi(Control c, string thongBao)
        {
            // Người dùng sửa lại nội dung thì dấu lỗi tự mất
            if (_daGan.Add(c))
                c.TextChanged += (s, e) => _ep.SetError(c, "");

            _ep.SetIconPadding(c, 2);
            _ep.SetError(c, thongBao);
            return false;
        }

        private bool HopLe(Control c)
        {
            _ep.SetError(c, "");
            return true;
        }
    }
}
