using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Printing
{
    public static class InvoicePrinter
    {
        public static void XemTruoc(IWin32Window owner, string tieuDe, string thongTin,
            IReadOnlyList<(string Ten, int SoLuong, decimal Gia)> mon, decimal tong)
        {
            using var document = new PrintDocument { DocumentName = tieuDe };
            using var title = new Font("Segoe UI", 13, FontStyle.Bold);
            using var font = new Font("Segoe UI", 9);
            using var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap };
            using var infoFormat = new StringFormat { Trimming = StringTrimming.Word };
            int index = 0;
            document.BeginPrint += (_, _) => index = 0;
            document.PrintPage += (_, e) =>
            {
                Rectangle area = e.MarginBounds;
                Graphics graphics = e.Graphics;
                float y = area.Top;
                float line = font.GetHeight(graphics) + 7;
                graphics.DrawString(tieuDe, title, Brushes.Black, area.Left, y);
                y += title.GetHeight(graphics) + 10;
                string infoText = thongTin ?? string.Empty;
                float infoHeight = string.IsNullOrEmpty(infoText)
                    ? line
                    : Math.Max(line, graphics.MeasureString(infoText, font, area.Width, infoFormat).Height);
                if (!string.IsNullOrEmpty(infoText))
                {
                    graphics.DrawString(infoText, font, Brushes.Black,
                        new RectangleF(area.Left, y, area.Width, infoHeight + 2f), infoFormat);
                }
                y += infoHeight + line;
                while (index < mon.Count && y + line * 2 < area.Bottom)
                {
                    var dong = mon[index++];
                    float le = area.Width * .48f;
                    graphics.DrawString(dong.Ten,font,Brushes.Black,
                        new RectangleF(area.Left,y,le,line),format);
                    graphics.DrawString($"{dong.SoLuong} × {dong.Gia:N0} = {dong.Gia * dong.SoLuong:N0} đ",
                        font,Brushes.Black,new RectangleF(area.Left+le,y,area.Width-le,line),format);
                    y += line;
                }

                e.HasMorePages = index < mon.Count;
                if (!e.HasMorePages)
                    graphics.DrawString($"Tổng: {tong:N0} đ", title, Brushes.Black, area.Left, y + 8);
            };

            using var preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 850,
                Height = 630,
                StartPosition = FormStartPosition.CenterParent
            };
            preview.ShowDialog(owner);
        }
    }
}
