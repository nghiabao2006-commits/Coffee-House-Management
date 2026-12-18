using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmKetNoiCSDL
    {
        private IContainer components = null;

        private Label _lblTitle;
        private Label _lblDescription;
        private Label _lblServer;
        private TextBox _txtServer;
        private Label _lblNote;
        private Label _lblMessage;
        private Button _btnTest;
        private Button _btnSave;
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
            _lblDescription = new Label();
            _lblServer = new Label();
            _txtServer = new TextBox();
            _lblNote = new Label();
            _lblMessage = new Label();
            _btnTest = new Button();
            _btnSave = new Button();
            _btnCancel = new Button();

            SuspendLayout();

            // _lblTitle
            _lblTitle.AutoSize = true;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(56, 43, 36);
            _lblTitle.Location = new Point(28, 22);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(218, 30);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Kết nối cơ sở dữ liệu";

            // _lblDescription
            _lblDescription.AutoSize = true;
            _lblDescription.BackColor = Color.Transparent;
            _lblDescription.Font = new Font("Segoe UI", 9.5F);
            _lblDescription.ForeColor = Color.FromArgb(130, 116, 106);
            _lblDescription.Location = new Point(28, 58);
            _lblDescription.MaximumSize = new Size(484, 0);
            _lblDescription.Name = "_lblDescription";
            _lblDescription.Size = new Size(462, 34);
            _lblDescription.TabIndex = 1;
            _lblDescription.Text = "Phần mềm dùng SQL Server LocalDB mặc định. Nếu máy bạn dùng SQL Server Express,\nhãy nhập tên máy chủ bên dưới (ví dụ: .\\SQLEXPRESS).";

            // _lblServer
            _lblServer.AutoSize = true;
            _lblServer.BackColor = Color.Transparent;
            _lblServer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblServer.ForeColor = Color.FromArgb(56, 43, 36);
            _lblServer.Location = new Point(28, 108);
            _lblServer.Name = "_lblServer";
            _lblServer.Size = new Size(165, 17);
            _lblServer.TabIndex = 2;
            _lblServer.Text = "Tên máy chủ SQL Server";

            // _txtServer
            _txtServer.BorderStyle = BorderStyle.FixedSingle;
            _txtServer.Font = new Font("Segoe UI", 10F);
            _txtServer.ForeColor = Color.FromArgb(56, 43, 36);
            _txtServer.Location = new Point(28, 132);
            _txtServer.Name = "_txtServer";
            _txtServer.Size = new Size(484, 25);
            _txtServer.TabIndex = 3;
            _txtServer.Text = "(localdb)\\MSSQLLocalDB";

            // _lblNote
            _lblNote.AutoSize = true;
            _lblNote.BackColor = Color.Transparent;
            _lblNote.Font = new Font("Segoe UI", 8.5F);
            _lblNote.ForeColor = Color.FromArgb(130, 116, 106);
            _lblNote.Location = new Point(28, 162);
            _lblNote.Name = "_lblNote";
            _lblNote.Size = new Size(340, 15);
            _lblNote.TabIndex = 4;
            _lblNote.Text = "Xác thực Windows (Integrated Security) được dùng tự động.";

            // _lblMessage
            _lblMessage.AutoSize = true;
            _lblMessage.BackColor = Color.Transparent;
            _lblMessage.Font = new Font("Segoe UI", 9F);
            _lblMessage.ForeColor = Color.FromArgb(130, 116, 106);
            _lblMessage.Location = new Point(28, 190);
            _lblMessage.MaximumSize = new Size(484, 42);
            _lblMessage.Name = "_lblMessage";
            _lblMessage.Size = new Size(0, 15);
            _lblMessage.TabIndex = 5;

            // _btnTest
            _btnTest.BackColor = Color.White;
            _btnTest.Cursor = Cursors.Hand;
            _btnTest.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnTest.FlatAppearance.BorderSize = 1;
            _btnTest.FlatStyle = FlatStyle.Flat;
            _btnTest.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnTest.ForeColor = Color.FromArgb(56, 43, 36);
            _btnTest.Location = new Point(28, 250);
            _btnTest.Name = "_btnTest";
            _btnTest.Size = new Size(150, 36);
            _btnTest.TabIndex = 6;
            _btnTest.Text = "Kiểm tra kết nối";
            _btnTest.UseVisualStyleBackColor = false;

            // _btnSave
            _btnSave.BackColor = Color.FromArgb(198, 151, 79);
            _btnSave.Cursor = Cursors.Hand;
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.FlatStyle = FlatStyle.Flat;
            _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnSave.ForeColor = Color.White;
            _btnSave.Location = new Point(188, 250);
            _btnSave.Name = "_btnSave";
            _btnSave.Size = new Size(150, 36);
            _btnSave.TabIndex = 7;
            _btnSave.Text = "Lưu và kết nối";
            _btnSave.UseVisualStyleBackColor = false;

            // _btnCancel
            _btnCancel.BackColor = Color.White;
            _btnCancel.Cursor = Cursors.Hand;
            _btnCancel.DialogResult = DialogResult.Cancel;
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnCancel.FlatAppearance.BorderSize = 1;
            _btnCancel.FlatStyle = FlatStyle.Flat;
            _btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnCancel.ForeColor = Color.FromArgb(56, 43, 36);
            _btnCancel.Location = new Point(348, 250);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(100, 36);
            _btnCancel.TabIndex = 8;
            _btnCancel.Text = "Hủy";
            _btnCancel.UseVisualStyleBackColor = false;

            // frmKetNoiCSDL
            AcceptButton = _btnSave;
            BackColor = Color.FromArgb(247, 243, 236);
            CancelButton = _btnCancel;
            ClientSize = new Size(540, 330);
            Controls.Add(_lblTitle);
            Controls.Add(_lblDescription);
            Controls.Add(_lblServer);
            Controls.Add(_txtServer);
            Controls.Add(_lblNote);
            Controls.Add(_lblMessage);
            Controls.Add(_btnTest);
            Controls.Add(_btnSave);
            Controls.Add(_btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmKetNoiCSDL";
            Padding = new Padding(28);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cấu hình kết nối SQL Server";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
