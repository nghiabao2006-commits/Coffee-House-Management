using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Controls
{
    /// <summary>
    /// Cảnh căn phòng: bàn cà phê, tách cà phê và đèn thả trần bật/tắt bằng dây kéo.
    /// Toàn bộ được vẽ trên khung ảo 648x720 rồi co giãn theo kích thước control.
    /// </summary>
    public class LampRoom : Control
    {
        private const float VW = 648f;
        private const float VH = 720f;

        private const float LampX = 330f;
        private const float ShadeTop = 60f;
        private const float ShadeBottom = 150f;
        private const float BulbY = 168f;
        private const float BulbR = 21f;
        private const float CordX = 392f;
        private const float CordTop = 146f;
        private const float CordBottom = 272f;
        private const float CupX = 310f;
        private const float CupRimY = 442f;

        private readonly Timer _timer;
        private Bitmap _scene;
        private Bitmap _lamp;
        private Bitmap _lightImage;

        private float _level = 1f;
        private float _target = 1f;
        private float _flickerTime = -1f;
        private float _steamTime;
        private int _steamTick;
        private bool _dragging;
        private bool _pullToggled;
        private float _pressY;
        private float _pull;
        private float _scale = 1f;
        private float _offX;
        private float _offY;

        public LampRoom()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(12, 9, 8);

            _scene = BuildScene();
            _lamp = BuildLamp();
            _lightImage = BuildLightImage();

            _timer = new Timer { Interval = 20 };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        /// <summary>Đèn đang bật hay tắt (theo trạng thái đích).</summary>
        public bool IsOn
        {
            get { return _target > 0.5f; }
        }

        /// <summary>Độ sáng hiện tại 0..1, đã tính cả nhấp nháy khi bật.</summary>
        public float LightLevel
        {
            get { return _level * FlickerFactor(); }
        }

        public event EventHandler LightChanged;
        public event EventHandler FrameRendered;

        public void SetLight(bool on)
        {
            if (on == IsOn)
            {
                return;
            }

            _target = on ? 1f : 0f;
            if (on)
            {
                _flickerTime = 0f;
            }

            EventHandler handler = LightChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        public void Toggle()
        {
            SetLight(!IsOn);
        }

        private float FlickerFactor()
        {
            if (_flickerTime < 0f)
            {
                return 1f;
            }

            float t = _flickerTime;
            if (t < 0.06f) return 1f;
            if (t < 0.12f) return 0.30f;
            if (t < 0.18f) return 0.95f;
            if (t < 0.24f) return 0.50f;
            return 1f;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            bool repaint = false;
            float dt = _timer.Interval / 1000f;

            if (Math.Abs(_level - _target) > 0.001f)
            {
                float step = dt / 0.55f;
                _level = _level < _target
                    ? Math.Min(_target, _level + step)
                    : Math.Max(_target, _level - step);
                repaint = true;
            }

            if (_flickerTime >= 0f)
            {
                _flickerTime += dt;
                if (_flickerTime > 0.26f)
                {
                    _flickerTime = -1f;
                }
                repaint = true;
            }

            _steamTick++;
            if (_level > 0.02f && _steamTick % 2 == 0)
            {
                _steamTime += dt * 2f;
                repaint = true;
            }

            if (repaint)
            {
                Invalidate();
                EventHandler handler = FrameRendered;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
        }

        private void UpdateLayout()
        {
            if (Width <= 0 || Height <= 0)
            {
                return;
            }

            _scale = Math.Min(Width / VW, Height / VH);
            _offX = (Width - VW * _scale) / 2f;
            _offY = (Height - VH * _scale) / 2f;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var back = new SolidBrush(Color.FromArgb(12, 9, 8)))
            {
                g.FillRectangle(back, ClientRectangle);
            }

            UpdateLayout();
            var dest = new RectangleF(_offX, _offY, VW * _scale, VH * _scale);

            float brightness = 0.32f + 0.68f * _level;
            DrawScaled(g, _scene, dest, brightness);

            float light = _level * FlickerFactor();
            if (light > 0.01f)
            {
                DrawScaled(g, _lightImage, dest, 1f, (int)(255 * Math.Min(1f, light)));
            }

            DrawScaled(g, _lamp, dest, brightness);

            GraphicsState state = g.Save();
            g.TranslateTransform(_offX, _offY);
            g.ScaleTransform(_scale, _scale);

            DrawLampShine(g, light);
            DrawBulb(g, light);
            DrawSteam(g, light);
            DrawCord(g);

            g.Restore(state);
        }

        private static void DrawScaled(Graphics g, Image image, RectangleF dest, float brightness, int alpha = 255)
        {
            var matrix = new ColorMatrix(new[]
            {
                new[] { brightness, 0f, 0f, 0f, 0f },
                new[] { 0f, brightness, 0f, 0f, 0f },
                new[] { 0f, 0f, brightness, 0f, 0f },
                new[] { 0f, 0f, 0f, alpha / 255f, 0f },
                new[] { 0f, 0f, 0f, 0f, 1f }
            });

            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix);
                g.DrawImage(image,
                    new[]
                    {
                        new PointF(dest.Left, dest.Top),
                        new PointF(dest.Right, dest.Top),
                        new PointF(dest.Left, dest.Bottom)
                    },
                    new RectangleF(0, 0, image.Width, image.Height),
                    GraphicsUnit.Pixel,
                    attributes);
            }
        }

        private void DrawLampShine(Graphics g, float light)
        {
            if (light <= 0.02f)
            {
                return;
            }

            var inner = new RectangleF(LampX - 70f, ShadeBottom - 7f, 140f, 14f);
            FillEllipse(g, inner, Blend(Color.FromArgb(52, 34, 16), Color.FromArgb(255, 232, 182), light));
        }

        private static void DrawBulb(Graphics g, float light)
        {
            var rect = new RectangleF(LampX - BulbR, BulbY - BulbR, BulbR * 2f, BulbR * 2f);

            if (light <= 0.05f)
            {
                FillEllipse(g, rect, Color.FromArgb(43, 36, 31));
                FillEllipse(g, new RectangleF(LampX - 13f, BulbY - 13f, 26f, 26f), Color.FromArgb(30, 25, 21));
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                float r = BulbR + 6f + i * 10f;
                int alpha = (int)((48f - i * 14f) * light);
                if (alpha > 0)
                {
                    FillEllipse(g, new RectangleF(LampX - r, BulbY - r, r * 2f, r * 2f),
                        Color.FromArgb(alpha, 255, 214, 140));
                }
            }

            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                using (var brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(LampX, BulbY - 4f);
                    brush.CenterColor = Color.FromArgb(255, 255, 255, 252);
                    brush.SurroundColors = new[] { Color.FromArgb(255, 255, 216, 141) };
                    g.FillPath(brush, path);
                }
            }
        }

        private void DrawSteam(Graphics g, float light)
        {
            if (light <= 0.05f)
            {
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                float t = (_steamTime * 0.28f + i * 0.34f) % 1f;
                float alpha = (float)Math.Sin(t * Math.PI) * 0.40f * light;
                if (alpha <= 0.01f)
                {
                    continue;
                }

                float x = CupX - 12f + i * 12f;
                float sway = (float)Math.Sin(t * 5f + i) * 5f;
                float top = CupRimY - 10f - t * 54f;

                using (var pen = new Pen(Color.FromArgb((int)(alpha * 255), 255, 255, 255), 3.2f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                })
                {
                    g.DrawBezier(pen,
                        new PointF(x, CupRimY - 6f),
                        new PointF(x + sway - 7f, CupRimY - 26f - t * 24f),
                        new PointF(x + sway + 7f, top - 12f),
                        new PointF(x + sway, top));
                }
            }
        }

        private void DrawCord(Graphics g)
        {
            float beadY = CordBottom + _pull;

            using (var pen = new Pen(Color.FromArgb(184, 146, 88), 2f))
            {
                g.DrawLine(pen, CordX, CordTop, CordX, beadY - 1f);
            }

            var bead = new RectangleF(CordX - 7f, beadY, 14f, 30f);
            using (var path = new GraphicsPath())
            {
                path.AddArc(bead.X, bead.Y, 14f, 14f, 180f, 180f);
                path.AddArc(bead.X, bead.Y + 16f, 14f, 14f, 0f, 180f);
                path.CloseFigure();

                using (var brush = new LinearGradientBrush(bead,
                    Color.FromArgb(126, 88, 42), Color.FromArgb(247, 222, 178), 0f))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(126, 88, 42), Color.FromArgb(201, 154, 82),
                            Color.FromArgb(247, 222, 178), Color.FromArgb(185, 135, 63)
                        },
                        Positions = new[] { 0f, 0.35f, 0.6f, 1f }
                    };
                    g.FillPath(brush, path);
                }

                using (var pen = new Pen(Color.FromArgb(126, 88, 42), 1f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            UpdateLayout();
            PointF v = ToVirtual(e.Location);
            var hit = new RectangleF(CordX - 12f, CordTop - 8f, 24f, CordBottom - CordTop + 46f);
            if (hit.Contains(v))
            {
                _dragging = true;
                _pullToggled = false;
                _pressY = v.Y;
                Capture = true;
                Cursor = Cursors.Hand;
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            UpdateLayout();

            if (!_dragging)
            {
                PointF hover = ToVirtual(e.Location);
                var hit = new RectangleF(CordX - 12f, CordTop - 8f, 24f, CordBottom - CordTop + 46f);
                Cursor = hit.Contains(hover) ? Cursors.Hand : Cursors.Default;
                return;
            }

            float dy = ToVirtual(e.Location).Y - _pressY;
            _pull = Math.Max(0f, Math.Min(26f, dy));

            if (!_pullToggled && dy > 22f)
            {
                _pullToggled = true;
                Toggle();
            }

            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!_dragging)
            {
                return;
            }

            if (!_pullToggled && e.Button == MouseButtons.Left)
            {
                Toggle();
            }

            _dragging = false;
            _pull = 0f;
            Capture = false;
            Invalidate();
        }

        private PointF ToVirtual(Point point)
        {
            if (_scale <= 0f)
            {
                return point;
            }

            return new PointF((point.X - _offX) / _scale, (point.Y - _offY) / _scale);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Stop();
                _timer.Dispose();
                if (_scene != null) _scene.Dispose();
                if (_lamp != null) _lamp.Dispose();
                if (_lightImage != null) _lightImage.Dispose();
            }

            base.Dispose(disposing);
        }

        private static Color Blend(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        private static void FillEllipse(Graphics g, RectangleF rect, Color color)
        {
            using (var brush = new SolidBrush(color))
            {
                g.FillEllipse(brush, rect);
            }
        }

        private static void FillSoftEllipse(Graphics g, RectangleF rect, Color color)
        {
            for (int i = 0; i < 3; i++)
            {
                var r = new RectangleF(rect.X - i * 6f, rect.Y - i * 3f,
                    rect.Width + i * 12f, rect.Height + i * 6f);
                FillEllipse(g, r, Color.FromArgb(color.A / 3, color));
            }
        }

        private static Bitmap BuildScene()
        {
            var bmp = new Bitmap((int)VW, (int)VH);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var brush = new LinearGradientBrush(new RectangleF(0, 0, VW, 600f),
                    Color.FromArgb(51, 36, 29), Color.FromArgb(24, 17, 16), 90f))
                {
                    g.FillRectangle(brush, 0f, 0f, VW, 600f);
                }

                using (var brush = new LinearGradientBrush(new RectangleF(0, 596f, VW, 124f),
                    Color.FromArgb(35, 24, 19), Color.FromArgb(16, 11, 9), 90f))
                {
                    g.FillRectangle(brush, 0f, 596f, VW, 124f);
                }

                using (var brush = new LinearGradientBrush(new RectangleF(0, 592f, VW, 4f),
                    Color.Transparent, Color.Transparent, 0f))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(0, 74, 53, 39), Color.FromArgb(230, 74, 53, 39),
                            Color.FromArgb(0, 74, 53, 39)
                        },
                        Positions = new[] { 0f, 0.45f, 1f }
                    };
                    g.FillRectangle(brush, 0f, 592f, VW, 4f);
                }

                FillSoftEllipse(g, new RectangleF(215f, 644f, 220f, 24f), Color.FromArgb(120, 0, 0, 0));

                using (var path = new GraphicsPath())
                {
                    var baseRect = new RectangleF(255f, 640f, 140f, 26f);
                    path.AddEllipse(baseRect);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(58, 40, 25);
                        brush.SurroundColors = new[] { Color.FromArgb(21, 14, 11) };
                        g.FillPath(brush, path);
                    }
                }

                using (var brush = new LinearGradientBrush(new RectangleF(316f, 548f, 16f, 100f),
                    Color.FromArgb(36, 24, 17), Color.FromArgb(30, 20, 15), 0f))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(36, 24, 17), Color.FromArgb(74, 52, 35),
                            Color.FromArgb(74, 52, 35), Color.FromArgb(30, 20, 15)
                        },
                        Positions = new[] { 0f, 0.42f, 0.6f, 1f }
                    };
                    g.FillRectangle(brush, 316f, 548f, 16f, 100f);
                }

                var edge = new RectangleF(165f, 520f, 330f, 56f);
                using (var brush = new LinearGradientBrush(edge, Color.FromArgb(36, 24, 17), Color.FromArgb(23, 15, 11), 90f))
                {
                    g.FillEllipse(brush, edge);
                }

                var top = new RectangleF(165f, 492f, 330f, 78f);
                using (var brush = new LinearGradientBrush(top, Color.FromArgb(106, 76, 51), Color.FromArgb(51, 35, 26), 90f))
                {
                    g.FillEllipse(brush, top);
                }

                var sheen = new RectangleF(205f, 502f, 150f, 34f);
                using (var brush = new LinearGradientBrush(sheen, Color.FromArgb(38, 255, 228, 190), Color.FromArgb(0, 255, 228, 190), 90f))
                {
                    g.FillEllipse(brush, sheen);
                }

                DrawCup(g);
            }

            return bmp;
        }

        private static void DrawCup(Graphics g)
        {
            const float rimR = 32f;
            const float ry = 9.5f;
            const float baseR = 24f;
            float baseY = CupRimY + 48f;

            FillSoftEllipse(g, new RectangleF(CupX - 54f, CupRimY + 52f, 108f, 22f), Color.FromArgb(105, 0, 0, 0));

            var saucer = new RectangleF(CupX - 50f, CupRimY + 44f, 100f, 28f);
            using (var brush = new LinearGradientBrush(saucer,
                Color.FromArgb(246, 241, 231), Color.FromArgb(190, 177, 158), 90f))
            {
                g.FillEllipse(brush, saucer);
            }

            var inner = new RectangleF(CupX - 42f, CupRimY + 47f, 84f, 21f);
            using (var brush = new LinearGradientBrush(inner,
                Color.FromArgb(255, 253, 248), Color.FromArgb(229, 220, 205), 90f))
            {
                g.FillEllipse(brush, inner);
            }

            var dip = new RectangleF(CupX - 26f, CupRimY + 50f, 52f, 13f);
            using (var brush = new LinearGradientBrush(dip,
                Color.FromArgb(219, 208, 190), Color.FromArgb(245, 238, 226), 90f))
            {
                g.FillEllipse(brush, dip);
            }

            FillEllipse(g, new RectangleF(CupX - baseR, baseY - 4f, baseR * 2f, 10f),
                Color.FromArgb(206, 194, 175));

            var body = new GraphicsPath();
            body.AddLine(CupX - rimR, CupRimY, CupX + rimR, CupRimY);
            body.AddBezier(CupX + rimR, CupRimY, CupX + rimR + 1.5f, CupRimY + 24f,
                CupX + baseR + 2f, baseY - 12f, CupX + baseR, baseY);
            body.AddBezier(CupX + baseR, baseY, CupX + baseR * 0.5f, baseY + 7f,
                CupX - baseR * 0.5f, baseY + 7f, CupX - baseR, baseY);
            body.AddBezier(CupX - baseR, baseY, CupX - baseR - 2f, baseY - 12f,
                CupX - rimR - 1.5f, CupRimY + 24f, CupX - rimR, CupRimY);
            body.CloseFigure();

            using (var brush = new LinearGradientBrush(
                new RectangleF(CupX - rimR, CupRimY, rimR * 2f, baseY - CupRimY),
                Color.FromArgb(255, 254, 251), Color.FromArgb(201, 188, 170), 0f))
            {
                brush.InterpolationColors = new ColorBlend
                {
                    Colors = new[]
                    {
                        Color.FromArgb(255, 254, 251), Color.FromArgb(244, 236, 224),
                        Color.FromArgb(226, 215, 198), Color.FromArgb(201, 188, 170)
                    },
                    Positions = new[] { 0f, 0.42f, 0.78f, 1f }
                };
                g.FillPath(brush, body);
            }

            using (var pen = new Pen(Color.FromArgb(247, 240, 229), 6.5f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            })
            {
                g.DrawBezier(pen,
                    new PointF(CupX + rimR - 2f, CupRimY + 4f),
                    new PointF(CupX + rimR + 20f, CupRimY - 3f),
                    new PointF(CupX + rimR + 21f, CupRimY + 31f),
                    new PointF(CupX + rimR - 3f, CupRimY + 35f));
            }

            using (var pen = new Pen(Color.FromArgb(70, 150, 128, 104), 1.6f))
            {
                g.DrawBezier(pen,
                    new PointF(CupX + rimR, CupRimY + 7f),
                    new PointF(CupX + rimR + 15f, CupRimY + 2f),
                    new PointF(CupX + rimR + 16f, CupRimY + 28f),
                    new PointF(CupX + rimR - 1f, CupRimY + 31f));
            }

            var shine = new RectangleF(CupX - rimR + 7f, CupRimY + 8f, 7f, baseY - CupRimY - 16f);
            using (var brush = new LinearGradientBrush(shine,
                Color.FromArgb(150, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f))
            {
                g.FillEllipse(brush, shine);
            }

            var rim = new RectangleF(CupX - rimR, CupRimY - ry, rimR * 2f, ry * 2f);
            using (var brush = new LinearGradientBrush(rim,
                Color.FromArgb(255, 253, 249), Color.FromArgb(231, 221, 205), 90f))
            {
                g.FillEllipse(brush, rim);
            }

            var wall = new RectangleF(CupX - rimR + 3.5f, CupRimY - ry + 2.5f,
                rimR * 2f - 7f, ry * 2f - 5f);
            FillEllipse(g, wall, Color.FromArgb(226, 216, 200));

            var coffee = new RectangleF(CupX - 26f, CupRimY - 6.5f, 52f, 13f);
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(coffee);
                using (var brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(138, 90, 49);
                    brush.SurroundColors = new[] { Color.FromArgb(58, 31, 14) };
                    g.FillPath(brush, path);
                }
            }

            using (var pen = new Pen(Color.FromArgb(110, 199, 154, 106), 1.2f))
            {
                g.DrawEllipse(pen, coffee);
            }
        }

        private static Bitmap BuildLamp()
        {
            var bmp = new Bitmap((int)VW, (int)VH);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var brush = new SolidBrush(Color.FromArgb(44, 33, 26)))
                {
                    g.FillRectangle(brush, LampX - 34f, 0f, 68f, 8f);
                }

                using (var pen = new Pen(Color.FromArgb(66, 49, 42), 4f))
                {
                    g.DrawLine(pen, LampX, 8f, LampX, ShadeTop);
                }

                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(new[]
                    {
                        new PointF(LampX - 52f, ShadeTop),
                        new PointF(LampX + 52f, ShadeTop),
                        new PointF(LampX + 78f, ShadeBottom),
                        new PointF(LampX - 78f, ShadeBottom)
                    });

                    using (var brush = new LinearGradientBrush(
                        new RectangleF(LampX - 78f, ShadeTop, 156f, ShadeBottom - ShadeTop),
                        Color.FromArgb(108, 71, 31), Color.FromArgb(233, 186, 116), 0f))
                    {
                        brush.InterpolationColors = new ColorBlend
                        {
                            Colors = new[]
                            {
                                Color.FromArgb(95, 63, 28), Color.FromArgb(176, 126, 62),
                                Color.FromArgb(233, 186, 116), Color.FromArgb(168, 117, 56),
                                Color.FromArgb(95, 63, 28)
                            },
                            Positions = new[] { 0f, 0.3f, 0.52f, 0.78f, 1f }
                        };
                        g.FillPath(brush, path);
                    }
                }

                var rim = new RectangleF(LampX - 78f, ShadeBottom - 10f, 156f, 20f);
                using (var brush = new LinearGradientBrush(rim,
                    Color.FromArgb(92, 60, 26), Color.FromArgb(69, 45, 20), 90f))
                {
                    g.FillEllipse(brush, rim);
                }
            }

            return bmp;
        }

        private static Bitmap BuildLightImage()
        {
            var bmp = new Bitmap((int)VW, (int)VH);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(LampX - 210f, BulbY - 210f, 420f, 420f);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterPoint = new PointF(LampX, BulbY);
                        brush.CenterColor = Color.FromArgb(150, 255, 199, 112);
                        brush.SurroundColors = new[] { Color.FromArgb(0, 255, 199, 112) };
                        g.FillPath(brush, path);
                    }
                }

                float[] spreads = { 1f, 0.94f, 0.88f };
                foreach (float spread in spreads)
                {
                    var cone = new GraphicsPath();
                    cone.AddPolygon(new[]
                    {
                        new PointF(LampX - 12f * spread, BulbY + 14f),
                        new PointF(LampX + 12f * spread, BulbY + 14f),
                        new PointF(LampX + 336f * spread, VH),
                        new PointF(LampX - 336f * spread, VH)
                    });

                    var area = new RectangleF(0f, BulbY + 12f, VW, VH - BulbY - 12f);
                    using (var brush = new LinearGradientBrush(area,
                        Color.FromArgb(26, 255, 197, 110), Color.FromArgb(0, 255, 197, 110), 90f))
                    {
                        GraphicsState state = g.Save();
                        g.SetClip(cone, CombineMode.Replace);
                        g.FillRectangle(brush, area);
                        g.Restore(state);
                    }
                }

                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(LampX - 300f, VH - 96f, 600f, 170f);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(70, 255, 190, 110);
                        brush.SurroundColors = new[] { Color.FromArgb(0, 255, 190, 110) };
                        g.FillPath(brush, path);
                    }
                }
            }

            return bmp;
        }
    }
}
