using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Controls
{
    /// <summary>
    /// TextBox bọc trong RoundedPanel có padding thoáng và đổi màu viền khi focus.
    /// </summary>
    public sealed class ModernTextBox : RoundedPanel
    {
        public TextBox InnerTextBox { get; }
        public Color FocusBorderColor { get; set; } = UiPalette.Blue;

        [AllowNull]
        public override string Text
        {
            get => InnerTextBox.Text;
            set => InnerTextBox.Text = value ?? string.Empty;
        }

        public string PlaceholderText
        {
            get => InnerTextBox.PlaceholderText;
            set => InnerTextBox.PlaceholderText = value;
        }

        public bool UseSystemPasswordChar
        {
            get => InnerTextBox.UseSystemPasswordChar;
            set => InnerTextBox.UseSystemPasswordChar = value;
        }

        public ModernTextBox(bool multiline = false, int height = 36, Font? textFont = null)
        {
            CornerRadius = 8;
            FillColor = UiPalette.InputBg;
            BorderColor = UiPalette.BorderInput;
            BorderThickness = 1;
            Height = height;
            Padding = multiline ? new Padding(10, 8, 10, 8) : new Padding(10, 7, 10, 6);

            InnerTextBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Multiline = multiline,
                ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
                WordWrap = multiline,
                BackColor = UiPalette.InputBg,
                ForeColor = UiPalette.TextPrimary,
                Font = textFont ?? UiFonts.Body
            };

            InnerTextBox.Enter += (_, _) =>
            {
                BorderColor = FocusBorderColor;
                BorderThickness = 2;
                Invalidate();
            };

            InnerTextBox.Leave += (_, _) =>
            {
                BorderColor = UiPalette.BorderInput;
                BorderThickness = 1;
                Invalidate();
            };

            Controls.Add(InnerTextBox);
            Click += (_, _) => InnerTextBox.Focus();
        }
    }
}
