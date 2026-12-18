using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;
using QuanLyQuanCaPhe.GUI.Controls;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    /// <summary>
    /// Màn hình đăng nhập: nửa trái là cảnh quán cà phê có đèn thả trần (bấm/kéo dây để bật tắt),
    /// nửa phải là thẻ đăng nhập. Đèn tắt thì cả phòng và thẻ cùng tối đi.
    /// </summary>
    public partial class frmDangNhap : Form
    {
        private readonly LampRoom _room;

        private bool _sanSang;
        private bool _dangKhoiTao;
        private bool _cardSang = true;
        private float _lastSpill = -1f;

        public frmDangNhap()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _root.Controls.Remove(_panelTraiDesign);
            _panelTraiDesign.Dispose();

            _room = new LampRoom { Dock = DockStyle.Fill, Margin = Padding.Empty };
            _room.LightChanged += delegate { };
            _room.FrameRendered += Room_FrameRendered;
            _root.Controls.Add(_room, 0, 0);

            _panelPhai.Resize += delegate { CenterCard(); };
            _panelPhai.Paint += PanelPhai_Paint;

            _card.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(_cardSang ? Theme.Border : Theme.NightBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _card.Width - 1, _card.Height - 1);
                }
            };

            _chkHienMatKhau.CheckedChanged += delegate
            {
                _txtMatKhau.UseSystemPasswordChar = !_chkHienMatKhau.Checked;
            };
            _btnDangNhap.Click += BtnDangNhap_Click;
            _lblTrangThai.Click += LblTrangThai_Click;
            _btnCauHinh.Click += BtnCauHinh_Click;

            Load += FrmDangNhap_Load;
            Shown += delegate { CenterCard(); };
        }

        private void Room_FrameRendered(object sender, EventArgs e)
        {
            float level = _room.LightLevel;
            if (Math.Abs(level - _lastSpill) > 0.01f)
            {
                _lastSpill = level;
                _panelPhai.Invalidate();
            }

            bool shouldBeLit = level > 0.5f;
            if (shouldBeLit != _cardSang)
            {
                ApplyStyle(shouldBeLit);
            }
        }

        private void PanelPhai_Paint(object sender, PaintEventArgs e)
        {
            float level = _room == null ? 0f : _room.LightLevel;
            if (level <= 0.01f)
            {
                return;
            }

            Rectangle rect = _panelPhai.ClientRectangle;
            if (rect.Width <= 1 || rect.Height <= 1)
            {
                return;
            }

            using (var brush = new LinearGradientBrush(rect,
                Color.FromArgb((int)(74f * level), 255, 197, 110),
                Color.FromArgb(0, 255, 197, 110), 0f))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void ApplyStyle(bool lit)
        {
            _cardSang = lit;

            _panelPhai.BackColor = lit ? Color.FromArgb(251, 248, 243) : Theme.NightPanel;
            _card.BackColor = lit ? Color.White : Theme.NightCard;
            _card.Invalidate();

            Color text = lit ? Theme.Text : Theme.NightText;
            Color muted = lit ? Theme.Muted : Theme.NightMuted;
            Color field = lit ? Color.White : Theme.NightField;

            _lblTitle.ForeColor = text;
            _lblSub.ForeColor = muted;
            _lblUser.ForeColor = text;
            _lblPass.ForeColor = text;
            _lblDemoTitle.ForeColor = muted;
            _lblDemo.ForeColor = text;
            _divider.BackColor = lit ? Theme.Border : Theme.NightBorder;
            _chkHienMatKhau.ForeColor = muted;

            _txtTenDangNhap.BackColor = field;
            _txtTenDangNhap.ForeColor = text;
            _txtMatKhau.BackColor = field;
            _txtMatKhau.ForeColor = text;

            _btnDangNhap.BackColor = lit ? Theme.Accent : Theme.NightAccent;
            _btnDangNhap.ForeColor = lit ? Color.White : Theme.NightAccentText;
            _btnDangNhap.FlatAppearance.BorderColor = lit ? Theme.Accent : Theme.NightBorder;
            _btnDangNhap.FlatAppearance.MouseOverBackColor = lit ? Theme.AccentDark : Color.FromArgb(88, 66, 48);

            _btnCauHinh.BackColor = lit ? Color.White : Theme.NightField;
            _btnCauHinh.ForeColor = lit ? Theme.Text : Theme.NightText;
            _btnCauHinh.FlatAppearance.BorderColor = lit ? Theme.Border : Theme.NightBorder;
            _btnCauHinh.FlatAppearance.MouseOverBackColor = lit
                ? Color.FromArgb(249, 244, 236)
                : Color.FromArgb(40, 32, 26);
        }

        private async void FrmDangNhap_Load(object sender, EventArgs e)
        {
            CenterCard();
            if (DatabaseInitializer.IsReady)
            {
                SetSanSang();
                return;
            }
            await ChuanBiCoSoDuLieuAsync();
        }

        private async Task ChuanBiCoSoDuLieuAsync()
        {
            if (_dangKhoiTao)
            {
                return;
            }

            _dangKhoiTao = true;
            _sanSang = false;
            _btnDangNhap.Enabled = false;
            _btnCauHinh.Enabled = false;
            _lblTrangThai.Tag = null;
            _lblTrangThai.Cursor = Cursors.Default;
            SetTrangThai("Đang kết nối và chuẩn bị cơ sở dữ liệu...", Theme.Accent);

            try
            {
                await Task.Run(delegate { DatabaseInitializer.EnsureCreated(); });
                SetSanSang();
            }
            catch (Exception ex)
            {
                _sanSang = false;
                _lblTrangThai.Tag = ex;
                _lblTrangThai.Cursor = Cursors.Hand;
                SetTrangThai("Không kết nối được cơ sở dữ liệu.\nBấm vào đây để xem chi tiết hoặc cấu hình kết nối.", Theme.Danger);
                _btnDangNhap.Enabled = false;
                _btnCauHinh.Enabled = true;
            }
            finally
            {
                _dangKhoiTao = false;
            }
        }

        private void SetSanSang()
        {
            _sanSang = true;
            _lblTrangThai.Tag = null;
            _lblTrangThai.Cursor = Cursors.Default;
            SetTrangThai("Sẵn sàng đăng nhập  •  " + DatabaseHelper.Server, Theme.Success);
            _btnDangNhap.Enabled = true;
            _btnCauHinh.Enabled = true;
            if (_txtTenDangNhap.Text.Length == 0)
            {
                _txtTenDangNhap.Focus();
            }
        }

        private void SetTrangThai(string text, Color color)
        {
            _lblTrangThai.Text = text;
            _lblTrangThai.ForeColor = color;
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            if (!_sanSang || _dangKhoiTao)
            {
                return;
            }

            string tenDangNhap = _txtTenDangNhap.Text.Trim();
            string matKhau = _txtMatKhau.Text;

            if (tenDangNhap.Length == 0)
            {
                SetTrangThai("Vui lòng nhập tên đăng nhập.", Theme.Danger);
                _txtTenDangNhap.Focus();
                return;
            }
            if (matKhau.Length == 0)
            {
                SetTrangThai("Vui lòng nhập mật khẩu.", Theme.Danger);
                _txtMatKhau.Focus();
                return;
            }

            UseWaitCursor = true;
            _btnDangNhap.Enabled = false;
            try
            {
                TaiKhoanDTO taiKhoan = TaiKhoanBUS.DangNhap(tenDangNhap, matKhau);

                if (taiKhoan == null)
                {
                    SetTrangThai("Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã nghỉ làm.", Theme.Danger);
                    _txtMatKhau.SelectAll();
                    _txtMatKhau.Focus();
                    return;
                }

                Session.Clear();
                Session.MaNV = taiKhoan.MaNV;
                Session.TenNV = taiKhoan.TenNV;
                Session.TenDangNhap = taiKhoan.TenDangNhap;
                Session.MaVaiTro = taiKhoan.MaVaiTro;
                Session.TenVaiTro = taiKhoan.TenVaiTro;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                SetTrangThai("Lỗi đăng nhập: " + ex.Message, Theme.Danger);
            }
            finally
            {
                UseWaitCursor = false;
                if (!IsDisposed)
                {
                    _btnDangNhap.Enabled = _sanSang;
                }
            }
        }

        private void BtnCauHinh_Click(object sender, EventArgs e)
        {
            using (var form = new frmKetNoiCSDL())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    SetSanSang();
                }
            }
        }

        private void LblTrangThai_Click(object sender, EventArgs e)
        {
            Exception error = _lblTrangThai.Tag as Exception;
            if (error == null)
            {
                return;
            }

            string message = error is DatabaseConnectionException
                ? ((DatabaseConnectionException)error).GetDetailedMessage()
                : error.ToString();

            using (var form = new Form())
            {
                form.Text = "Chi tiết lỗi kết nối";
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new Size(760, 420);
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowInTaskbar = false;
                form.BackColor = Color.White;

                var text = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Both,
                    Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 9f),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Text = message
                };

                var close = Theme.CreateButton("Đóng", true);
                close.Dock = DockStyle.Bottom;
                close.Height = 42;
                close.DialogResult = DialogResult.OK;

                form.Controls.Add(text);
                form.Controls.Add(close);
                form.AcceptButton = close;
                form.CancelButton = close;
                form.ShowDialog(this);
            }
        }

        private void CenterCard()
        {
            if (_panelPhai == null || _card == null)
            {
                return;
            }
            _card.Left = Math.Max(16, (_panelPhai.ClientSize.Width - _card.Width) / 2);
            _card.Top = Math.Max(16, (_panelPhai.ClientSize.Height - _card.Height) / 2);
        }
    }
}
