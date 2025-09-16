using System;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollManagtSystem
{
    public class PaymentsForm : Form
    {
        private readonly TextBox _txtSearch = new() { PlaceholderText = "Search by client, case, method..." };
        private readonly Button _btnSearch = new() { Text = "Search", Width = 90 };
        private readonly Button _btnAdd = new() { Text = "Add Payment" };
        private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private readonly Panel _container = new() { Dock = DockStyle.Fill, Padding = new Padding(25, 15, 25, 25) };
        private readonly Label _lblTitle = new() { Text = "Payments", AutoSize = true };
        private readonly Panel _headerLine = new() { Height = 1, Dock = DockStyle.Top, BackColor = Color.Goldenrod };

        private readonly Color _bg = Color.FromArgb(12, 12, 12);
        private readonly Color _panelBorder = Color.FromArgb(184, 158, 68); // subtle gold border
        private readonly Color _cardBg = Color.FromArgb(18, 18, 18);
        private readonly Color _tableHeaderBg = Color.FromArgb(191, 147, 15); // gold header
        private readonly Color _tableAltRow = Color.FromArgb(28, 30, 34);
        private readonly Color _accent = Color.Goldenrod;
        private readonly Font _titleFont = new("Segoe UI", 20, FontStyle.Bold);
        private readonly Font _headerFont = new("Segoe UI", 11, FontStyle.Bold);
        private readonly Font _cellFont = new("Segoe UI", 10, FontStyle.Regular);

        public PaymentsForm()
        {
            Text = "Payments";
            Width = 1100;
            Height = 650;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = _bg;
            Font = _cellFont;
            ForeColor = Color.Gainsboro;
            BuildLayout();
            ConfigureGrid();
            Load += (_, _) => SeedSample();
            _btnSearch.Click += (_, _) => ApplyFilter();
            _btnAdd.Click += (_, _) => AddPayment();
        }

        private void BuildLayout()
        {
            Controls.Add(_container);

            // Title row
            var titlePanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(5, 10, 5, 5) };
            _lblTitle.Font = _titleFont;
            _lblTitle.ForeColor = Color.Gold;
            titlePanel.Controls.Add(_lblTitle);
            _lblTitle.Location = new Point(5, 20);
            _container.Controls.Add(titlePanel);
            _container.Controls.Add(_headerLine);

            // Search + button row
            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(0, 10, 0, 0) };
            var searchBoxWidth = 380;
            _txtSearch.Width = searchBoxWidth;
            StyleTextBox(_txtSearch);
            StyleButton(_btnSearch, _accent, Color.Black);
            StyleButton(_btnAdd, _accent, Color.Black);
            _btnAdd.Width = 130;
            _btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchPanel.Controls.Add(_txtSearch);
            searchPanel.Controls.Add(_btnSearch);
            searchPanel.Controls.Add(_btnAdd);
            _txtSearch.Location = new Point(0, 8);
            _btnSearch.Location = new Point(_txtSearch.Right + 8, 8);
            _btnAdd.Location = new Point(searchPanel.Width - _btnAdd.Width, 8);
            searchPanel.Resize += (_, _) => _btnAdd.Location = new Point(searchPanel.Width - _btnAdd.Width, 8);
            _container.Controls.Add(searchPanel);

            // Table wrapper with border
            var tableWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = _panelBorder };
            var inner = new Panel { Dock = DockStyle.Fill, BackColor = _cardBg, Padding = new Padding(0) };
            tableWrapper.Controls.Add(inner);
            inner.Controls.Add(_grid);
            _container.Controls.Add(tableWrapper);
        }

        private void ConfigureGrid()
        {
            _grid.EnableHeadersVisualStyles = false;
            _grid.BackgroundColor = _cardBg;
            _grid.BorderStyle = BorderStyle.None;
            _grid.GridColor = Color.FromArgb(60, 60, 60);
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 38;
            _grid.RowTemplate.Height = 34;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = _tableHeaderBg;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            _grid.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = _tableHeaderBg;
            _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            _grid.DefaultCellStyle.BackColor = _cardBg;
            _grid.DefaultCellStyle.ForeColor = Color.Gainsboro;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 60, 80);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.AlternatingRowsDefaultCellStyle.BackColor = _tableAltRow;

            _grid.Columns.Clear();
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "id", HeaderText = "ID", Width = 60, FillWeight = 8 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "client", HeaderText = "Client", FillWeight = 18 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "case", HeaderText = "Case", FillWeight = 18 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "amount", HeaderText = "Amount", FillWeight = 12 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "date", HeaderText = "Date", FillWeight = 12 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "method", HeaderText = "Method", FillWeight = 12 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "status", HeaderText = "Status", FillWeight = 10 });
            var actionCol = new DataGridViewButtonColumn { Name = "actions", HeaderText = "Actions", Text = "View", UseColumnTextForButtonValue = true, FillWeight = 10 };
            _grid.Columns.Add(actionCol);

            _grid.CellContentClick += Grid_CellContentClick;
        }

        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _grid.Columns[e.ColumnIndex].Name == "actions")
            {
                var id = _grid.Rows[e.RowIndex].Cells[0].Value?.ToString();
                MessageBox.Show($"View payment #{id}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SeedSample()
        {
            _grid.Rows.Clear();
            _grid.Rows.Add("1", "Acme Corp", "Contract Review", 1500.00m.ToString("C2"), DateTime.Today.ToShortDateString(), "Bank Transfer", "Paid");
            _grid.Rows.Add("2", "John Smith", "Injury Claim", 500.00m.ToString("C2"), DateTime.Today.AddDays(-2).ToShortDateString(), "Card", "Pending");
            _grid.Rows.Add("3", "Acme Corp", "MSA Update", 300.00m.ToString("C2"), DateTime.Today.AddDays(-10).ToShortDateString(), "Cash", "Unpaid");
        }

        private void ApplyFilter()
        {
            var term = _txtSearch.Text.Trim().ToLowerInvariant();
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.IsNewRow) continue;
                bool match = term.Length == 0;
                if (!match)
                {
                    for (int i = 0; i < _grid.Columns.Count - 1; i++) // exclude actions column
                    {
                        var val = row.Cells[i].Value?.ToString()?.ToLowerInvariant();
                        if (!string.IsNullOrEmpty(val) && val.Contains(term)) { match = true; break; }
                    }
                }
                row.Visible = match;
            }
        }

        private void AddPayment()
        {
            using var dlg = new AddPaymentDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var p = dlg.Result;
                _grid.Rows.Add(p.Id.ToString(), p.Client, p.Case, p.Amount.ToString("C2"), p.Date.ToShortDateString(), p.Method, p.Status);
            }
        }

        private static void StyleTextBox(TextBox tb)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.FromArgb(30, 30, 30);
            tb.ForeColor = Color.Gainsboro;
        }

        private static void StyleButton(Button btn, Color back, Color fore)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = back;
            btn.ForeColor = fore;
            btn.Height = 34;
        }

        // Simple dialog for adding a payment (in-memory only)
        private class AddPaymentDialog : Form
        {
            private readonly TextBox _txtClient = new();
            private readonly TextBox _txtCase = new();
            private readonly NumericUpDown _numAmount = new() { DecimalPlaces = 2, Maximum = 1_000_000, Width = 120 };
            private readonly DateTimePicker _dtDate = new();
            private readonly ComboBox _cmbMethod = new() { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly ComboBox _cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly Button _btnOk = new() { Text = "Save" };
            private readonly Button _btnCancel = new() { Text = "Cancel" };
            public PaymentResult Result { get; private set; } = new();
            public AddPaymentDialog()
            {
                Text = "Add Payment";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = MinimizeBox = false;
                ClientSize = new Size(420, 320);
                _cmbMethod.Items.AddRange(new object[] { "Cash", "Bank Transfer", "Card" });
                _cmbStatus.Items.AddRange(new object[] { "Pending", "Paid", "Unpaid" });
                _cmbMethod.SelectedIndex = 0; _cmbStatus.SelectedIndex = 0;
                BuildLayout();
                _btnOk.Click += (_, _) => { if (ValidateInput()) { DialogResult = DialogResult.OK; Close(); } };
                _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            }
            private void BuildLayout()
            {
                var tbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                void Row(string label, Control c)
                {
                    int r = tbl.RowCount; tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    tbl.Controls.Add(new Label { Text = label, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, r);
                    c.Dock = DockStyle.Fill; tbl.Controls.Add(c, 1, r); tbl.RowCount++;
                }
                Row("Client", _txtClient);
                Row("Case", _txtCase);
                Row("Amount", _numAmount);
                Row("Date", _dtDate);
                Row("Method", _cmbMethod);
                Row("Status", _cmbStatus);
                var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
                buttons.Controls.AddRange(new Control[] { _btnOk, _btnCancel });
                Row("", buttons);
                Controls.Add(tbl);
            }
            private bool ValidateInput()
            {
                if (string.IsNullOrWhiteSpace(_txtClient.Text)) { MessageBox.Show("Client required"); return false; }
                Result = new PaymentResult
                {
                    Id = Guid.NewGuid(),
                    Client = _txtClient.Text.Trim(),
                    Case = _txtCase.Text.Trim(),
                    Amount = _numAmount.Value,
                    Date = _dtDate.Value.Date,
                    Method = _cmbMethod.SelectedItem?.ToString() ?? "",
                    Status = _cmbStatus.SelectedItem?.ToString() ?? ""
                };
                return true;
            }
        }

        private record PaymentResult
        {
            public Guid Id { get; init; }
            public string Client { get; init; } = string.Empty;
            public string Case { get; init; } = string.Empty;
            public decimal Amount { get; init; }
            public DateTime Date { get; init; }
            public string Method { get; init; } = string.Empty;
            public string Status { get; init; } = string.Empty;
        }
    }
}
