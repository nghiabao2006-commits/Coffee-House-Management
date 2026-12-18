using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmGanTheChoBan
    {
        private IContainer components = null;

        private Label _lblTitle;
        private ComboBox _cboBan;
        private Button _btnOk;
        private Button _btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            _lblTitle = new Label();
            _cboBan = new ComboBox();
            _btnOk = new Button();
            _btnCancel = new Button();

            SuspendLayout();

            // _lblTitle
            _lblTitle.AutoSize = true;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.Font = new Font("Segoe UI", 11F);
            _lblTitle.ForeColor = Color.Black;
            _lblTitle.Location = new Point(20, 25);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(210, 20);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Gán thẻ số 1 cho bàn:";

            // _cboBan
            _cboBan.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboBan.Font = new Font("Segoe UI", 10F);
            _cboBan.FormattingEnabled = true;
            _cboBan.Location = new Point(20, 60);
            _cboBan.Name = "_cboBan";
            _cboBan.Size = new Size(380, 25);
            _cboBan.TabIndex = 1;

            // _btnOk
            _btnOk.BackColor = Color.FromArgb(198, 151, 79);
            _btnOk.Cursor = Cursors.Hand;
            _btnOk.FlatAppearance.BorderSize = 0;
            _btnOk.FlatStyle = FlatStyle.Flat;
            _btnOk.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnOk.ForeColor = Color.White;
            _btnOk.Location = new Point(200, 120);
            _btnOk.Name = "_btnOk";
            _btnOk.Size = new Size(100, 36);
            _btnOk.TabIndex = 2;
            _btnOk.Text = "Đồng ý";
            _btnOk.UseVisualStyleBackColor = false;

            // _btnCancel
            _btnCancel.BackColor = Color.White;
            _btnCancel.Cursor = Cursors.Hand;
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnCancel.FlatAppearance.BorderSize = 1;
            _btnCancel.FlatStyle = FlatStyle.Flat;
            _btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnCancel.ForeColor = Color.FromArgb(56, 43, 36);
            _btnCancel.Location = new Point(310, 120);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(90, 36);
            _btnCancel.TabIndex = 3;
            _btnCancel.Text = "Hủy";
            _btnCancel.UseVisualStyleBackColor = false;

            // frmGanTheChoBan
            AcceptButton = _btnOk;
            BackColor = Color.FromArgb(247, 243, 236);
            CancelButton = _btnCancel;
            ClientSize = new Size(424, 181);
            Controls.Add(_lblTitle);
            Controls.Add(_cboBan);
            Controls.Add(_btnOk);
            Controls.Add(_btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmGanTheChoBan";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gán thẻ cho bàn";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
