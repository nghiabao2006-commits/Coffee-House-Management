using System;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Navigation
{
    /// <summary>Một trang nghiệp vụ có thể mở từ frmMain.</summary>
    public sealed class PageItem
    {
        public PageItem(string key, Func<Form> create, bool chiQuanLy)
        {
            Key = key;
            Create = create;
            ChiQuanLy = chiQuanLy;
        }

        public string Key { get; }

        public Func<Form> Create { get; }

        /// <summary>True nếu trang chỉ dành cho tài khoản Quản lý.</summary>
        public bool ChiQuanLy { get; }
    }
}
