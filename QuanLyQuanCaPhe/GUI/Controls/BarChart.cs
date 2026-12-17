using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanCaPhe.GUI;

namespace QuanLyQuanCaPhe.GUI.Controls
{
    public sealed class BarChart : Control
    {
        public sealed class BarItem
        {
            public string Label { get; set; }
            public decimal Value { get; set; }
        }

        private IReadOnlyList<BarItem> _items = Array.Empty<BarItem>();

        public BarChart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.Card;
        }

        public void SetData(IEnumerable<BarItem> items)
        {
            _items = items?.ToList() ?? new List<BarItem>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle area = ClientRectangle;
            area.Inflate(-24, -24);

            if (area.Width <= 0 || area.Height <= 0)
            {
                return;
            }

            using (var axisPen = new Pen(Theme.Border))
            {
                g.DrawLine(axisPen, area.Left, area.Bottom, area.Right, area.Bottom);
            }

            using var labelFont = Theme.Font(8f);
            using var valueFont = Theme.Font(7.5f);
            using var emptyFont = Theme.Font(9f);

            if (_items.Count == 0)
            {
                TextRenderer.DrawText(
                    g,
                    "Chưa có dữ liệu",
                    emptyFont,
                    area,
                    Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            decimal max = Math.Max(1m, _items.Max(x => x.Value));
            float gap = 8f;
            float barWidth = Math.Max(
                4f,
                (area.Width - gap * (_items.Count + 1)) / _items.Count);
            float chartHeight = Math.Max(24f, area.Height - 28f);

            for (int i = 0; i < _items.Count; i++)
            {
                BarItem item = _items[i];
                float height = (float)(item.Value / max) * chartHeight;

                var rect = new RectangleF(
                    area.Left + gap + i * (barWidth + gap),
                    area.Bottom - height,
                    barWidth,
                    height);

                using (var brush = new SolidBrush(Theme.Accent))
                {
                    g.FillRectangle(brush, rect);
                }

                TextRenderer.DrawText(
                    g,
                    item.Label ?? string.Empty,
                    labelFont,
                    new Rectangle(
                        (int)rect.Left - 4,
                        area.Bottom + 4,
                        (int)barWidth + 8,
                        18),
                    Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);

                if (item.Value > 0)
                {
                    int valueY = Math.Max(area.Top, (int)rect.Top - 18);

                    TextRenderer.DrawText(
                        g,
                        Utils.ShortMoney(item.Value),
                        valueFont,
                        new Rectangle(
                            (int)rect.Left - 8,
                            valueY,
                            (int)barWidth + 16,
                            16),
                        Theme.Text,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }
}