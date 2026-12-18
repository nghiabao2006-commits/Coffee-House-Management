using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.GUI.Controls;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmThongKe : Form
    {
        private static readonly CultureInfo ViCulture =
            CultureInfo.GetCultureInfo("vi-VN");

        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private readonly DateTimePicker _dtpTuNgay = Theme.CreateDatePicker();
        private readonly DateTimePicker _dtpDenNgay = Theme.CreateDatePicker();
        private readonly BarChart _chart = new BarChart();
        private readonly UiGrid _gridTopMon = new UiGrid();
        private readonly UiGrid _gridThanhToan = new UiGrid();

        private readonly Label _lblDoanhThu =
            Theme.CreateBoldLabel("0 đ", 15f, Theme.Text);
        private readonly Label _lblSoHoaDon =
            Theme.CreateBoldLabel("0", 15f, Theme.Text);
        private readonly Label _lblSoMon =
            Theme.CreateBoldLabel("0", 15f, Theme.Text);
        private readonly Label _lblTrungBinh =
            Theme.CreateBoldLabel("0 đ", 15f, Theme.Text);
        private readonly Label _lblTheDangDung =
            Theme.CreateBoldLabel("0 / 0", 15f, Theme.Text);
        private readonly Label _lblStatus =
            Theme.CreateLabel(string.Empty, 9.5f, Theme.Muted);

        public frmThongKe()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            Controls.Clear();
            Text = "Thống kê";
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            Font = Theme.Font(10f);
            DoubleBuffered = true;

            BuildUi();
            Load += (_, _) => RunSafe(LoadReport);
        }

        private void BuildUi()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(18),
                BackColor = Theme.Background
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Hàng lọc ngày
            var filter = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            Label lblTu = Theme.CreateLabel("Từ ngày:", 9.5f, Theme.Muted);
            lblTu.AutoSize = true;
            lblTu.Margin = new Padding(0, 8, 6, 0);

            _dtpTuNgay.Format = DateTimePickerFormat.Custom;
            _dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            _dtpTuNgay.Width = 120;
            _dtpTuNgay.Margin = new Padding(0, 4, 12, 4);

            Label lblDen = Theme.CreateLabel("Đến ngày:", 9.5f, Theme.Muted);
            lblDen.AutoSize = true;
            lblDen.Margin = new Padding(0, 8, 6, 0);

            _dtpDenNgay.Format = DateTimePickerFormat.Custom;
            _dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            _dtpDenNgay.Width = 120;
            _dtpDenNgay.Margin = new Padding(0, 4, 12, 4);

            _dtpTuNgay.Value = DateTime.Today.AddDays(-6);
            _dtpDenNgay.Value = DateTime.Today;

            filter.Controls.Add(lblTu);
            filter.Controls.Add(_dtpTuNgay);
            filter.Controls.Add(lblDen);
            filter.Controls.Add(_dtpDenNgay);

            AddFilterButton(filter, "Xem thống kê", true, LoadReport);
            AddFilterButton(filter, "Hôm nay", false, () =>
            {
                _dtpTuNgay.Value = DateTime.Today;
                _dtpDenNgay.Value = DateTime.Today;
                LoadReport();
            });
            AddFilterButton(filter, "7 ngày", false, () =>
            {
                _dtpTuNgay.Value = DateTime.Today.AddDays(-6);
                _dtpDenNgay.Value = DateTime.Today;
                LoadReport();
            });
            AddFilterButton(filter, "Tháng này", false, () =>
            {
                DateTime today = DateTime.Today;
                _dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
                _dtpDenNgay.Value = today;
                LoadReport();
            });

            // Hàng KPI
            var kpi = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 5,
                Margin = new Padding(0, 0, 0, 10)
            };
            for (int i = 0; i < 5; i++)
            {
                kpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            }

            kpi.Controls.Add(CreateKpiCard("Doanh thu", _lblDoanhThu), 0, 0);
            kpi.Controls.Add(CreateKpiCard("Số hóa đơn", _lblSoHoaDon), 1, 0);
            kpi.Controls.Add(CreateKpiCard("Số món bán ra", _lblSoMon), 2, 0);
            kpi.Controls.Add(CreateKpiCard("Trung bình hóa đơn", _lblTrungBinh), 3, 0);
            kpi.Controls.Add(CreateKpiCard("Thẻ đang dùng", _lblTheDangDung), 4, 0);

            // Biểu đồ doanh thu
            var chartCard = Theme.CreateCard();
            chartCard.Dock = DockStyle.Fill;
            chartCard.Padding = new Padding(12);
            chartCard.Margin = new Padding(0, 0, 0, 10);

            Label chartTitle =
                Theme.CreateBoldLabel("Doanh thu theo ngày", 12f, Theme.Text);
            chartTitle.Dock = DockStyle.Top;
            chartTitle.AutoSize = false;
            chartTitle.Height = 26;

            _chart.Dock = DockStyle.Fill;

            chartCard.Controls.Add(_chart);
            chartCard.Controls.Add(chartTitle);

            // Hai bảng dưới
            var bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            bottom.Controls.Add(
                CreateGridCard(
                    "Món bán chạy (Top 10)",
                    _gridTopMon,
                    new Padding(0, 0, 8, 0)),
                0,
                0);

            bottom.Controls.Add(
                CreateGridCard(
                    "Hình thức thanh toán",
                    _gridThanhToan,
                    Padding.Empty),
                1,
                0);

            _lblStatus.Dock = DockStyle.Fill;
            _lblStatus.AutoSize = false;
            _lblStatus.Height = 26;
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            root.Controls.Add(filter, 0, 0);
            root.Controls.Add(kpi, 0, 1);
            root.Controls.Add(chartCard, 0, 2);
            root.Controls.Add(bottom, 0, 3);
            root.Controls.Add(_lblStatus, 0, 4);

            Controls.Add(root);
        }

        private void AddFilterButton(
            Control parent,
            string text,
            bool primary,
            Action action)
        {
            Button button = Theme.CreateButton(text, primary);
            button.AutoSize = true;
            button.Height = 34;
            button.Margin = new Padding(0, 4, 8, 4);
            button.Click += (_, _) => RunSafe(action);
            parent.Controls.Add(button);
        }

        private static Panel CreateKpiCard(string title, Label value)
        {
            Panel card = Theme.CreateCard();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 8, 0);
            card.Padding = new Padding(12);

            Label lblTitle = Theme.CreateLabel(title, 9f, Theme.Muted);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.AutoSize = false;
            lblTitle.Height = 22;

            value.Dock = DockStyle.Fill;
            value.AutoSize = false;
            value.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(value);
            card.Controls.Add(lblTitle);
            return card;
        }

        private static Panel CreateGridCard(
            string title,
            UiGrid grid,
            Padding margin)
        {
            Panel card = Theme.CreateCard();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(12);
            card.Margin = margin;

            Label lblTitle = Theme.CreateBoldLabel(title, 11f, Theme.Text);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.AutoSize = false;
            lblTitle.Height = 26;

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            Theme.StyleGrid(grid);

            card.Controls.Add(grid);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void LoadReport()
        {
            if (!Session.IsQuanLy)
            {
                MessageBox.Show(
                    OwnerWindow(),
                    "Chỉ quản lý được phép xem thống kê.",
                    "Không có quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime tuNgay = _dtpTuNgay.Value.Date;
            DateTime denNgay = _dtpDenNgay.Value.Date;

            ThongKeTongQuan kpi =
                _bus.LayTongQuan(tuNgay, denNgay, Session.IsQuanLy);

            _lblDoanhThu.Text = Utils.Money(kpi.TongDoanhThu);
            _lblSoHoaDon.Text = kpi.SoHoaDon.ToString("N0", ViCulture);
            _lblSoMon.Text = kpi.SoMonBanRa.ToString("N0", ViCulture);
            _lblTrungBinh.Text = Utils.Money(kpi.TrungBinhHoaDon);
            _lblTheDangDung.Text = $"{kpi.TheDangDung} / {kpi.TongSoThe}";

            DataTable theoNgay =
                _bus.LayDoanhThuTheoNgay(tuNgay, denNgay, Session.IsQuanLy);

            var bars = new List<BarChart.BarItem>();
            foreach (DataRow row in theoNgay.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                bars.Add(new BarChart.BarItem
                {
                    Label = ngay.ToString("dd/MM"),
                    Value = Convert.ToDecimal(row["DoanhThu"])
                });
            }
            _chart.SetData(bars);

            DataTable topMon =
                _bus.LayMonBanChay(tuNgay, denNgay, Session.IsQuanLy, 10);
            _gridTopMon.DataSource = topMon;
            ConfigureGridColumn(_gridTopMon, "TenMon", "Tên món", 52f, false, false);
            ConfigureGridColumn(_gridTopMon, "SoLuongBan", "Số lượng", 20f, true, true);
            ConfigureGridColumn(_gridTopMon, "DoanhThu", "Doanh thu (đ)", 28f, true, true);

            DataTable thanhToan =
                _bus.LayTheoPhuongThucThanhToan(tuNgay, denNgay, Session.IsQuanLy);
            _gridThanhToan.DataSource = thanhToan;
            ConfigureGridColumn(_gridThanhToan, "PhuongThuc", "Phương thức", 44f, false, false);
            ConfigureGridColumn(_gridThanhToan, "SoHoaDon", "Số đơn", 22f, true, true);
            ConfigureGridColumn(_gridThanhToan, "DoanhThu", "Doanh thu (đ)", 34f, true, true);

            _lblStatus.Text =
                $"Thống kê hóa đơn đã thanh toán từ {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}.";
        }

        private static void ConfigureGridColumn(
            DataGridView grid,
            string name,
            string header,
            float fillWeight,
            bool alignRight,
            bool formatNumber)
        {
            DataGridViewColumn column = grid.Columns[name];
            if (column == null)
            {
                return;
            }

            column.HeaderText = header;
            column.FillWeight = fillWeight;
            column.MinimumWidth = 80;

            if (alignRight)
            {
                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (formatNumber)
            {
                column.DefaultCellStyle.Format = "N0";
                column.DefaultCellStyle.FormatProvider = ViCulture;
            }
        }

        private IWin32Window OwnerWindow()
        {
            if (TopLevel)
            {
                return this;
            }

            return Parent?.FindForm() ?? (IWin32Window)this;
        }

        private void RunSafe(Action action)
        {
            try
            {
                action();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    OwnerWindow(),
                    ex.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    OwnerWindow(),
                    "Không tải được dữ liệu thống kê từ SQL Server.",
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}