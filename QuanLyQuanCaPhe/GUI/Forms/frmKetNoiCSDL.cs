using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.DAL;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    /// <summary>Cho phép nhập tên SQL Server nếu máy không có LocalDB mặc định.</summary>
    public partial class frmKetNoiCSDL : Form
    {
        public frmKetNoiCSDL()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _txtServer.Text = GetCurrentServer();
            _btnTest.Click += BtnTest_Click;
            _btnSave.Click += BtnSave_Click;
        }

        private static string GetCurrentServer()
        {
            try
            {
                return DatabaseHelper.Server;
            }
            catch
            {
                return @"(localdb)\MSSQLLocalDB";
            }
        }

        private void BtnTest_Click(object sender, EventArgs e)
        {
            string server = _txtServer.Text.Trim();
            if (server.Length == 0)
            {
                SetMessage("Vui lòng nhập tên máy chủ SQL Server.", Theme.Danger);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                string message;
                bool ok = DatabaseHelper.TestServer(server, out message);
                SetMessage(message, ok ? Theme.Success : Theme.Danger);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string server = _txtServer.Text.Trim();
            if (server.Length == 0)
            {
                SetMessage("Vui lòng nhập tên máy chủ SQL Server.", Theme.Danger);
                return;
            }

            Cursor = Cursors.WaitCursor;
            _btnSave.Enabled = false;
            try
            {
                string message;
                if (!DatabaseHelper.TestServer(server, out message))
                {
                    SetMessage(message, Theme.Danger);
                    return;
                }

                DatabaseHelper.SaveServerOverride(server);
                DatabaseInitializer.Reset();
                DatabaseInitializer.EnsureCreated();

                SetMessage("Kết nối thành công. Đang mở phần mềm...", Theme.Success);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DatabaseConnectionException ex)
            {
                SetMessage(ex.GetDetailedMessage(), Theme.Danger);
            }
            catch (Exception ex)
            {
                SetMessage("Không khởi tạo được cơ sở dữ liệu: " + ex.Message, Theme.Danger);
            }
            finally
            {
                Cursor = Cursors.Default;
                _btnSave.Enabled = true;
            }
        }

        private void SetMessage(string text, Color color)
        {
            _lblMessage.Text = text;
            _lblMessage.ForeColor = color;
        }
    }
}
