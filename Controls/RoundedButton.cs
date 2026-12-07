using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Controls
{
    /// <summary>
    /// Nút bấm bo góc hiện đại có hiệu ứng hover/pressed, không lộ góc trắng trên nền tối và không cắt chữ ở DPI cao.
    /// </summary>
    public sealed class RoundedButton : Control
    {
        private bool _isHovered;
        private bool _isPressed;

        public int CornerRadius { get; set; } = 8;
        public Color NormalColor { get; set; } = UiPalette.Blue;
        public Color HoverColor { get; set; } = UiPalette.BlueDark;
        public Color BorderColor { get; set; } = Color.Transparent;
        public Color DisabledColor { get; set; } = UiPalette.TextMutedOnDark;

        public RoundedButton()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            Font = UiFonts.BodySemiBold;
            Size = new Size(140, 38);
            SetStyle(
                ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.Selectable
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var outerColor = RoundedPanel.ResolveOuterBackColor(Parent);
            using var bgBrush = new SolidBrush(outerColor);
            e.Graphics.FillRectangle(bgBrush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            var bg = !Enabled
                ? DisabledColor
                : _isPressed
                    ? ControlPaint.Dark(HoverColor, 0.08f)
                    : _isHovered
                        ? HoverColor
                        : NormalColor;

            using var path = UiPalette.CreateRoundedPath(rect, CornerRadius);
            using var brush = new SolidBrush(bg);
            e.Graphics.FillPath(brush, path);

            if (BorderColor != Color.Transparent)
            {
                using var pen = new Pen(BorderColor, 1);
                e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                Enabled ? ForeColor : UiPalette.AppBg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
