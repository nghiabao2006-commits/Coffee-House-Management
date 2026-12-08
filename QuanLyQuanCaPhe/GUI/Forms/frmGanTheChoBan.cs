using System;
using System.Collections.Generic;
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
    public class frmGanTheChoBan : Form
    {
        public int MaBanChon { get; private set; } = 0;

        private readonly ComboBox _cboBan = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        public frmGanTheChoBan(int soThe, IEnumerable<BanDTO> danhSachBan)
        {
            Text = "Gán thẻ cho bàn";
            Width = 440;
            Height = 220;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            var lbl = Theme.CreateLabel($"Gán thẻ số {soThe} cho bàn:", 11, Color.Black);
            lbl.SetBounds(20, 25, 380, 25);
            Controls.Add(lbl);

            _cboBan.SetBounds(20, 60, 380, 28);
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
            Controls.Add(_cboBan);

            var btnOk = Theme.CreateButton("Đồng ý", true);
            btnOk.SetBounds(200, 120, 100, 36);
            btnOk.Click += (s, e) =>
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
            Controls.Add(btnOk);

            var btnCancel = Theme.CreateButton("Hủy", false);
            btnCancel.SetBounds(310, 120, 90, 36);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);

            CancelButton = btnCancel;
            AcceptButton = btnOk;
        }
    }
}