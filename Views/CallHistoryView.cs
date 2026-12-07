using System;
using System.ComponentModel;
using System.Windows.Forms;
using EidVerify.WinForms.Controls;
using EidVerify.WinForms.Models;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Views
{
    /// <summary>
    /// Màn hình lịch sử các lượt gọi API trong phiên hiện tại kèm khung đối chiếu Request/Response JSON.
    /// </summary>
    public sealed class CallHistoryView : UserControl
    {
        private readonly BindingList<CallHistoryItem> _items = new();

        private Label _lblCount = null!;
        private DataGridView _grid = null!;
        private JsonCodeViewer _jsonReq = null!;
        private JsonCodeViewer _jsonResp = null!;

        public event Action<int>? CountChanged;

        public CallHistoryView()
        {
            Dock = DockStyle.Fill;
            BackColor = UiPalette.AppBg;
            DoubleBuffered = true;

            BuildLayout();
        }

        public void AddEntry(CallHistoryItem item)
        {
            _items.Insert(0, item);
            UpdateCountLabel();

            if (_grid.Rows.Count > 0)
            {
                _grid.ClearSelection();
                _grid.Rows[0].Selected = true;
            }
        }

        private void BuildLayout()
        {
            var rows = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UiPalette.AppBg
            };
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            rows.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            rows.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            rows.Controls.Add(BuildHistoryTableCard(), 0, 0);
            rows.Controls.Add(BuildJsonComparisonRow(), 0, 1);

            Controls.Add(rows);
        }

        private Control BuildHistoryTableCard()
        {
            var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 12) };

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = UiPalette.CardBg };
            _lblCount = new Label
            {
                Text = "Lịch sử gọi trong phiên: 0 lượt",
                Dock = DockStyle.Left,
                AutoSize = true,
                ForeColor = UiPalette.TextPrimary,
                Font = UiFonts.SectionTitle,
                Padding = new Padding(0, 6, 0, 0)
            };

            var btnClear = new RoundedButton
            {
                Text = "Xóa lịch sử",
                Dock = DockStyle.Right,
                Width = 112,
                CornerRadius = 8,
                NormalColor = UiPalette.SubtleSurface,
                HoverColor = UiPalette.RedSoft,
                BorderColor = UiPalette.BorderSubtle,
                ForeColor = UiPalette.TextSecondary,
                Font = UiFonts.SmallSemiBold
            };
            btnClear.Click += (_, _) => ClearAll();

            toolbar.Controls.Add(_lblCount);
            toolbar.Controls.Add(btnClear);

            _grid = CreateHistoryGrid();

            var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0), BackColor = UiPalette.CardBg };
            gridHost.Controls.Add(_grid);

            card.Controls.Add(gridHost);
            card.Controls.Add(toolbar);
            return card;
        }

        private DataGridView CreateHistoryGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = UiPalette.CardBg,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = UiPalette.BorderSubtle,
                EnableHeadersVisualStyles = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                RowTemplate = { Height = 36 },
                DataSource = _items
            };

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = UiPalette.SubtleSurface,
                ForeColor = UiPalette.TextSecondary,
                Font = UiFonts.LabelSemiBold,
                Padding = new Padding(8, 0, 8, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = UiPalette.CardBg,
                ForeColor = UiPalette.TextPrimary,
                SelectionBackColor = UiPalette.BlueSoft,
                SelectionForeColor = UiPalette.BlueText,
                Font = UiFonts.BodyMedium,
                Padding = new Padding(8, 0, 8, 0)
            };

            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = UiPalette.AlternatingRowBg,
                ForeColor = UiPalette.TextPrimary,
                SelectionBackColor = UiPalette.BlueSoft,
                SelectionForeColor = UiPalette.BlueText,
                Padding = new Padding(8, 0, 8, 0)
            };

            grid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Thời gian", DataPropertyName = nameof(CallHistoryItem.TimestampLocal), FillWeight = 13, DefaultCellStyle = { Format = "HH:mm:ss" } },
                new DataGridViewTextBoxColumn { Name = "ColMode", HeaderText = "Chế độ", DataPropertyName = nameof(CallHistoryItem.Mode), FillWeight = 13 },
                new DataGridViewTextBoxColumn { HeaderText = "CCCD", DataPropertyName = nameof(CallHistoryItem.MaskedIdCard), FillWeight = 16 },
                new DataGridViewTextBoxColumn { Name = "ColHttp", HeaderText = "HTTP", DataPropertyName = nameof(CallHistoryItem.HttpStatusText), FillWeight = 10 },
                new DataGridViewTextBoxColumn { HeaderText = "Kết quả", DataPropertyName = nameof(CallHistoryItem.OutcomeSummary), FillWeight = 24 },
                new DataGridViewTextBoxColumn { HeaderText = "ms", DataPropertyName = nameof(CallHistoryItem.ElapsedMs), FillWeight = 8 },
                new DataGridViewTextBoxColumn { HeaderText = "Endpoint", DataPropertyName = nameof(CallHistoryItem.EndpointUrl), FillWeight = 34 }
            });

            grid.CellFormatting += OnCellFormatting;
            grid.SelectionChanged += (_, _) => DisplaySelectedDetail();
            return grid;
        }

        private Control BuildJsonComparisonRow()
        {
            var columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = UiPalette.AppBg,
                Margin = new Padding(0)
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 12));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _jsonReq = new JsonCodeViewer(dualMode: false, singleTitle: "Request JSON đã gửi") { Dock = DockStyle.Fill };
            _jsonResp = new JsonCodeViewer(dualMode: false, singleTitle: "Response JSON nhận được") { Dock = DockStyle.Fill };

            columns.Controls.Add(_jsonReq, 0, 0);
            columns.Controls.Add(_jsonResp, 2, 0);
            return columns;
        }

        private void OnCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value is null || e.CellStyle is null)
            {
                return;
            }

            var colName = _grid.Columns[e.ColumnIndex].Name;
            var text = e.Value.ToString() ?? string.Empty;

            if (colName == "ColMode")
            {
                e.CellStyle.Font = UiFonts.SmallSemiBold;
                e.CellStyle.ForeColor = text == "MOCK" ? UiPalette.EmeraldText : UiPalette.BlueText;
            }
            else if (colName == "ColHttp")
            {
                e.CellStyle.Font = UiFonts.MonoBold;
                e.CellStyle.ForeColor = text == "200" ? UiPalette.EmeraldText : UiPalette.RedText;
            }
        }

        private void DisplaySelectedDetail()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return;
            }

            if (_grid.SelectedRows[0].DataBoundItem is CallHistoryItem item)
            {
                _jsonReq.SetSingleText(item.RequestJson);
                _jsonResp.SetSingleText(item.ResponseJson);
            }
        }

        private void ClearAll()
        {
            _items.Clear();
            _jsonReq.SetSingleText(string.Empty);
            _jsonResp.SetSingleText(string.Empty);
            UpdateCountLabel();
        }

        private void UpdateCountLabel()
        {
            _lblCount.Text = $"Lịch sử gọi trong phiên: {_items.Count} lượt";
            CountChanged?.Invoke(_items.Count);
        }
    }
}
