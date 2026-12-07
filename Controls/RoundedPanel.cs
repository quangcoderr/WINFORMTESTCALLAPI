using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Controls
{
    /// <summary>
    /// Card container bo góc mượt (GDI+ AntiAlias) có viền mảnh, tự đồng bộ màu nền cha ở 4 góc bo.
    /// </summary>
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 12;
        public Color FillColor { get; set; } = UiPalette.CardBg;
        public Color BorderColor { get; set; } = UiPalette.BorderSubtle;
        public int BorderThickness { get; set; } = 1;
        public Color LeftAccentColor { get; set; } = Color.Transparent;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var outerColor = ResolveOuterBackColor(Parent);
            using var bgBrush = new SolidBrush(outerColor);
            e.Graphics.FillRectangle(bgBrush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = UiPalette.CreateRoundedPath(bounds, CornerRadius);
            using var fillBrush = new SolidBrush(FillColor);
            e.Graphics.FillPath(fillBrush, path);

            if (LeftAccentColor != Color.Transparent)
            {
                e.Graphics.SetClip(path);
                using var accentBrush = new SolidBrush(LeftAccentColor);
                e.Graphics.FillRectangle(accentBrush, 0, 0, 5, Height);
                e.Graphics.ResetClip();
            }

            if (BorderThickness > 0 && BorderColor != Color.Transparent)
            {
                using var pen = new Pen(BorderColor, BorderThickness);
                e.Graphics.DrawPath(pen, path);
            }
        }

        internal static Color ResolveOuterBackColor(Control? parent)
        {
            var current = parent;
            while (current is not null)
            {
                if (current is RoundedPanel rp && rp.FillColor.A == 255)
                {
                    return rp.FillColor;
                }

                if (current.BackColor.A == 255 && current.BackColor != Color.Transparent)
                {
                    return current.BackColor;
                }

                current = current.Parent;
            }

            return UiPalette.AppBg;
        }
    }
}
