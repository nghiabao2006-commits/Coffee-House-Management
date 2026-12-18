using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmMain
    {
        private IContainer components = null;

        private TableLayoutPanel _root;
        private TableLayoutPanel _sidebar;
        private Panel _brand;
        private Panel _logoPanel;
        private Label _lblBrand;
        private Label _lblBrandSub;
        private FlowLayoutPanel _nav;
        private Button _btnNavPreview1;
        private Button _btnNavPreview2;
        private Button _btnNavPreview3;
        private Panel _userPanel;
        private Panel _avatarPanel;
        private Label _lblUserName;
        private Label _lblUserRole;
        private Button _btnLogout;
        private TableLayoutPanel _right;
        private Panel _header;
        private Label _lblPageTitle;
        private Label _lblDate;
        private Panel _content;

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
            _root = new TableLayoutPanel();
            _sidebar = new TableLayoutPanel();
            _brand = new Panel();
            _logoPanel = new Panel();
            _lblBrand = new Label();
            _lblBrandSub = new Label();
            _nav = new FlowLayoutPanel();
            _btnNavPreview1 = new Button();
            _btnNavPreview2 = new Button();
            _btnNavPreview3 = new Button();
            _userPanel = new Panel();
            _avatarPanel = new Panel();
            _lblUserName = new Label();
            _lblUserRole = new Label();
            _btnLogout = new Button();
            _right = new TableLayoutPanel();
            _header = new Panel();
            _lblPageTitle = new Label();
            _lblDate = new Label();
            _content = new Panel();

            _root.SuspendLayout();
            _sidebar.SuspendLayout();
            _brand.SuspendLayout();
            _nav.SuspendLayout();
            _userPanel.SuspendLayout();
            _right.SuspendLayout();
            _header.SuspendLayout();
            SuspendLayout();

            // _root
            _root.ColumnCount = 2;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 232F));
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _root.Controls.Add(_sidebar, 0, 0);
            _root.Controls.Add(_right, 1, 0);
            _root.Dock = DockStyle.Fill;
            _root.Location = new Point(0, 0);
            _root.Margin = new Padding(0);
            _root.Name = "_root";
            _root.RowCount = 1;
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _root.Size = new Size(1280, 740);
            _root.TabIndex = 0;

            // _sidebar
            _sidebar.BackColor = Color.FromArgb(46, 33, 27);
            _sidebar.ColumnCount = 1;
            _sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _sidebar.Controls.Add(_brand, 0, 0);
            _sidebar.Controls.Add(_nav, 0, 1);
            _sidebar.Controls.Add(_userPanel, 0, 2);
            _sidebar.Dock = DockStyle.Fill;
            _sidebar.Location = new Point(0, 0);
            _sidebar.Margin = new Padding(0);
            _sidebar.Name = "_sidebar";
            _sidebar.RowCount = 3;
            _sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            _sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            _sidebar.Size = new Size(232, 740);
            _sidebar.TabIndex = 0;

            // _brand
            _brand.BackColor = Color.FromArgb(46, 33, 27);
            _brand.Controls.Add(_logoPanel);
            _brand.Controls.Add(_lblBrand);
            _brand.Controls.Add(_lblBrandSub);
            _brand.Dock = DockStyle.Fill;
            _brand.Location = new Point(0, 0);
            _brand.Margin = new Padding(0);
            _brand.Name = "_brand";
            _brand.Size = new Size(232, 104);
            _brand.TabIndex = 0;

            // _logoPanel
            _logoPanel.BackColor = Color.FromArgb(198, 151, 79);
            _logoPanel.Location = new Point(20, 22);
            _logoPanel.Name = "_logoPanel";
            _logoPanel.Size = new Size(46, 46);
            _logoPanel.TabIndex = 0;

            // _lblBrand
            _lblBrand.AutoSize = true;
            _lblBrand.BackColor = Color.Transparent;
            _lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _lblBrand.ForeColor = Color.White;
            _lblBrand.Location = new Point(76, 26);
            _lblBrand.Name = "_lblBrand";
            _lblBrand.Size = new Size(106, 25);
            _lblBrand.TabIndex = 1;
            _lblBrand.Text = "COFFEE T1";

            // _lblBrandSub
            _lblBrandSub.AutoSize = true;
            _lblBrandSub.BackColor = Color.Transparent;
            _lblBrandSub.Font = new Font("Segoe UI", 7.5F);
            _lblBrandSub.ForeColor = Color.FromArgb(196, 174, 154);
            _lblBrandSub.Location = new Point(78, 52);
            _lblBrandSub.Name = "_lblBrandSub";
            _lblBrandSub.Size = new Size(124, 13);
            _lblBrandSub.TabIndex = 2;
            _lblBrandSub.Text = "QUẢN LÝ QUÁN CÀ PHÊ";

            // _nav
            _nav.BackColor = Color.FromArgb(46, 33, 27);
            _nav.Controls.Add(_btnNavPreview1);
            _nav.Controls.Add(_btnNavPreview2);
            _nav.Controls.Add(_btnNavPreview3);
            _nav.Dock = DockStyle.Fill;
            _nav.FlowDirection = FlowDirection.TopDown;
            _nav.Location = new Point(0, 104);
            _nav.Margin = new Padding(0);
            _nav.Name = "_nav";
            _nav.Padding = new Padding(12);
            _nav.Size = new Size(232, 512);
            _nav.TabIndex = 1;
            _nav.WrapContents = false;

            // Preview nav buttons (replaced dynamically at runtime from PageCatalog)
            _btnNavPreview1.BackColor = Color.FromArgb(198, 151, 79);
            _btnNavPreview1.FlatAppearance.BorderSize = 0;
            _btnNavPreview1.FlatStyle = FlatStyle.Flat;
            _btnNavPreview1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnNavPreview1.ForeColor = Color.FromArgb(46, 33, 27);
            _btnNavPreview1.Location = new Point(12, 12);
            _btnNavPreview1.Margin = new Padding(0, 0, 0, 2);
            _btnNavPreview1.Name = "_btnNavPreview1";
            _btnNavPreview1.Padding = new Padding(14, 0, 0, 0);
            _btnNavPreview1.Size = new Size(208, 36);
            _btnNavPreview1.TabIndex = 0;
            _btnNavPreview1.Text = "Trang chủ";
            _btnNavPreview1.TextAlign = ContentAlignment.MiddleLeft;
            _btnNavPreview1.UseVisualStyleBackColor = false;

            _btnNavPreview2.BackColor = Color.FromArgb(46, 33, 27);
            _btnNavPreview2.FlatAppearance.BorderSize = 0;
            _btnNavPreview2.FlatStyle = FlatStyle.Flat;
            _btnNavPreview2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnNavPreview2.ForeColor = Color.FromArgb(233, 221, 207);
            _btnNavPreview2.Location = new Point(12, 50);
            _btnNavPreview2.Margin = new Padding(0, 0, 0, 2);
            _btnNavPreview2.Name = "_btnNavPreview2";
            _btnNavPreview2.Padding = new Padding(14, 0, 0, 0);
            _btnNavPreview2.Size = new Size(208, 36);
            _btnNavPreview2.TabIndex = 1;
            _btnNavPreview2.Text = "Bán hàng";
            _btnNavPreview2.TextAlign = ContentAlignment.MiddleLeft;
            _btnNavPreview2.UseVisualStyleBackColor = false;

            _btnNavPreview3.BackColor = Color.FromArgb(46, 33, 27);
            _btnNavPreview3.FlatAppearance.BorderSize = 0;
            _btnNavPreview3.FlatStyle = FlatStyle.Flat;
            _btnNavPreview3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnNavPreview3.ForeColor = Color.FromArgb(233, 221, 207);
            _btnNavPreview3.Location = new Point(12, 88);
            _btnNavPreview3.Margin = new Padding(0, 0, 0, 2);
            _btnNavPreview3.Name = "_btnNavPreview3";
            _btnNavPreview3.Padding = new Padding(14, 0, 0, 0);
            _btnNavPreview3.Size = new Size(208, 36);
            _btnNavPreview3.TabIndex = 2;
            _btnNavPreview3.Text = "Hóa đơn · Thống kê · ...";
            _btnNavPreview3.TextAlign = ContentAlignment.MiddleLeft;
            _btnNavPreview3.UseVisualStyleBackColor = false;

            // _userPanel
            _userPanel.BackColor = Color.FromArgb(46, 33, 27);
            _userPanel.Controls.Add(_avatarPanel);
            _userPanel.Controls.Add(_lblUserName);
            _userPanel.Controls.Add(_lblUserRole);
            _userPanel.Controls.Add(_btnLogout);
            _userPanel.Dock = DockStyle.Fill;
            _userPanel.Location = new Point(0, 616);
            _userPanel.Margin = new Padding(0);
            _userPanel.Name = "_userPanel";
            _userPanel.Size = new Size(232, 124);
            _userPanel.TabIndex = 2;

            // _avatarPanel
            _avatarPanel.BackColor = Color.FromArgb(92, 66, 52);
            _avatarPanel.Location = new Point(18, 18);
            _avatarPanel.Name = "_avatarPanel";
            _avatarPanel.Size = new Size(42, 42);
            _avatarPanel.TabIndex = 0;

            // _lblUserName
            _lblUserName.AutoEllipsis = true;
            _lblUserName.BackColor = Color.Transparent;
            _lblUserName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblUserName.ForeColor = Color.White;
            _lblUserName.Location = new Point(70, 18);
            _lblUserName.Name = "_lblUserName";
            _lblUserName.Size = new Size(146, 20);
            _lblUserName.TabIndex = 1;
            _lblUserName.Text = "Quản trị viên";

            // _lblUserRole
            _lblUserRole.BackColor = Color.Transparent;
            _lblUserRole.Font = new Font("Segoe UI", 8.5F);
            _lblUserRole.ForeColor = Color.FromArgb(196, 174, 154);
            _lblUserRole.Location = new Point(70, 38);
            _lblUserRole.Name = "_lblUserRole";
            _lblUserRole.Size = new Size(146, 18);
            _lblUserRole.TabIndex = 2;
            _lblUserRole.Text = "Quản lý";

            // _btnLogout
            _btnLogout.BackColor = Color.FromArgb(64, 46, 38);
            _btnLogout.Cursor = Cursors.Hand;
            _btnLogout.FlatAppearance.BorderSize = 0;
            _btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(82, 58, 46);
            _btnLogout.FlatStyle = FlatStyle.Flat;
            _btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _btnLogout.ForeColor = Color.FromArgb(233, 221, 207);
            _btnLogout.Location = new Point(18, 74);
            _btnLogout.Name = "_btnLogout";
            _btnLogout.Size = new Size(196, 32);
            _btnLogout.TabIndex = 3;
            _btnLogout.Text = "Đăng xuất";
            _btnLogout.UseVisualStyleBackColor = false;

            // _right
            _right.ColumnCount = 1;
            _right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _right.Controls.Add(_header, 0, 0);
            _right.Controls.Add(_content, 0, 1);
            _right.Dock = DockStyle.Fill;
            _right.Location = new Point(232, 0);
            _right.Margin = new Padding(0);
            _right.Name = "_right";
            _right.RowCount = 2;
            _right.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            _right.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _right.Size = new Size(1048, 740);
            _right.TabIndex = 1;

            // _header
            _header.BackColor = Color.White;
            _header.Controls.Add(_lblPageTitle);
            _header.Controls.Add(_lblDate);
            _header.Dock = DockStyle.Fill;
            _header.Location = new Point(0, 0);
            _header.Margin = new Padding(0);
            _header.Name = "_header";
            _header.Size = new Size(1048, 74);
            _header.TabIndex = 0;

            // _lblPageTitle
            _lblPageTitle.AutoSize = true;
            _lblPageTitle.BackColor = Color.Transparent;
            _lblPageTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            _lblPageTitle.ForeColor = Color.FromArgb(56, 43, 36);
            _lblPageTitle.Location = new Point(24, 20);
            _lblPageTitle.Name = "_lblPageTitle";
            _lblPageTitle.Size = new Size(125, 31);
            _lblPageTitle.TabIndex = 0;
            _lblPageTitle.Text = "Trang chủ";

            // _lblDate
            _lblDate.BackColor = Color.Transparent;
            _lblDate.Dock = DockStyle.Right;
            _lblDate.Font = new Font("Segoe UI", 9.5F);
            _lblDate.ForeColor = Color.FromArgb(130, 116, 106);
            _lblDate.Location = new Point(708, 0);
            _lblDate.Name = "_lblDate";
            _lblDate.Padding = new Padding(0, 0, 24, 0);
            _lblDate.Size = new Size(340, 74);
            _lblDate.TabIndex = 1;
            _lblDate.Text = "Thứ sáu, 18/12/2026";
            _lblDate.TextAlign = ContentAlignment.MiddleRight;

            // _content
            _content.BackColor = Color.FromArgb(247, 243, 236);
            _content.Dock = DockStyle.Fill;
            _content.Location = new Point(0, 74);
            _content.Margin = new Padding(0);
            _content.Name = "_content";
            _content.Padding = new Padding(20);
            _content.Size = new Size(1048, 666);
            _content.TabIndex = 1;

            // frmMain
            BackColor = Color.FromArgb(247, 243, 236);
            ClientSize = new Size(1280, 740);
            Controls.Add(_root);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1024, 680);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phần mềm quản lý quán cà phê T1";
            WindowState = FormWindowState.Maximized;

            _root.ResumeLayout(false);
            _sidebar.ResumeLayout(false);
            _brand.ResumeLayout(false);
            _brand.PerformLayout();
            _nav.ResumeLayout(false);
            _userPanel.ResumeLayout(false);
            _right.ResumeLayout(false);
            _header.ResumeLayout(false);
            _header.PerformLayout();
            ResumeLayout(false);
        }
    }
}
