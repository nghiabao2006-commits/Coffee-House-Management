using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    /// <summary>
    /// Form modal nhỏ: chọn bàn để gán cho 1 thẻ.
    /// Trả về MaBanChon qua property khi user bấm "Đồng ý".
    /// </summary>
    public partial class frmGanTheChoBan : Form
    {
        public int MaBanChon { get; private set; } = 0;

        public frmGanTheChoBan() : this(1, Array.Empty<BanDTO>())
        {
        }

        public frmGanTheChoBan(int soThe, IEnumerable<BanDTO> danhSachBan)
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _lblTitle.Text = $"Gán thẻ số {soThe} cho bàn:";
            _cboBan.DisplayMember = "Display";
            _cboBan.ValueMember = "MaBan";
            _cboBan.DataSource = danhSachBan
                .Select(b => new
                {
                    b.MaBan,
                    Display = b.TenBan +
                              (string.IsNullOrEmpty(b.TenKhuVuc) ? "" : $"  ({b.TenKhuVuc})")
                })
                .ToList();

            _btnOk.Click += (s, e) =>
            {
                if (_cboBan.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn bàn.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MaBanChon = Convert.ToInt32(_cboBan.SelectedValue);
                DialogResult = DialogResult.OK;
                Close();
            };

            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }
    }
}