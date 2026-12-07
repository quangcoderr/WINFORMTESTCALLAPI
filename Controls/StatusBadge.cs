using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Controls
{
    /// <summary>
    /// Huy hiệu trạng thái bo tròn tự giãn chiều rộng theo nội dung chữ.
    /// </summary>
    public sealed class StatusBadge : RoundedPanel
    {
        private readonly Label _label;

        [AllowNull]
        public override string Text
        {
            get => _label.Text;
            set
            {
                _label.Text = value ?? string.Empty;
                UpdateAutoWidth();
                Invalidate();
            }
        }

        public StatusBadge(string text, Color backColor, Color foreColor, Font? font = null)
        {
            CornerRadius = 12;
            FillColor = backColor;
            BorderColor = Color.Transparent;
            BorderThickness = 0;
            Padding = new Padding(10, 3, 10, 3);
            Height = 26;

            _label = new Label
            {
                Text = text,
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = foreColor,
                BackColor = Color.Transparent,
                Font = font ?? UiFonts.SmallSemiBold,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(_label);
            UpdateAutoWidth();
        }

        public void SetState(string text, Color backColor, Color foreColor)
        {
            FillColor = backColor;
            _label.ForeColor = foreColor;
            _label.Text = text;
            UpdateAutoWidth();
            Invalidate();
        }

        private void UpdateAutoWidth()
        {
            var size = TextRenderer.MeasureText(_label.Text, _label.Font, Size.Empty, TextFormatFlags.NoPrefix);
            Width = Math.Max(78, size.Width + Padding.Horizontal + 16);
        }
    }
}
