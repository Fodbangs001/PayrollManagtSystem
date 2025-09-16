using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PayrollManagtSystem
{
    public class ClientsForm : Form
    {
        // Theming
        private readonly Color _bg = Color.FromArgb(12, 12, 12);
        private readonly Color _panelBorder = Color.FromArgb(184, 158, 68);
        private readonly Color _cardBg = Color.FromArgb(18, 18, 18);
        private readonly Color _tableHeaderBg = Color.FromArgb(191, 147, 15);
        private readonly Color _tableAltRow = Color.FromArgb(28, 30, 34);
        private readonly Font _titleFont = new("Segoe UI", 22, FontStyle.Bold);
        private readonly Font _headerFont = new("Segoe UI", 11, FontStyle.Bold);
        private readonly Font _cellFont = new("Segoe UI", 10, FontStyle.Regular);

        private readonly Panel _container = new() { Dock = DockStyle.Fill, Padding = new Padding(25, 15, 25, 25) };
        private readonly Label _lblTitle = new() { Text = "Clients", AutoSize = true };
        private readonly Panel _headerLine = new() { Height = 1, Dock = DockStyle.Top, BackColor = Color.Goldenrod };
        private readonly TextBox _txtSearch = new() { PlaceholderText = "Search clients by name, email, phone, company..." };
        private readonly Button _btnSearch = new() { Text = "Search", Width = 90 };
        private readonly Button _btnAdd = new() { Text = "Add New Client" };
        private readonly DataGridView _grid = new() 
        { 
            Dock = DockStyle.Fill, 
            ReadOnly = true, 
            AllowUserToAddRows = false, 
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, 
            MultiSelect = false,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            RowTemplate = { MinimumHeight = 35 }
        };

        public ClientsForm()
        {
            Text = "Clients";
            Width = 1100;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bg;
            Font = _cellFont;
            ForeColor = Color.Gainsboro;

            BuildLayout();
            ConfigureGrid();
            LoadSampleData();
        }

        private void BuildLayout()
        {
            Controls.Add(_container);

            var titlePanel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(5, 10, 5, 5) };
            _lblTitle.Font = _titleFont;
            _lblTitle.ForeColor = Color.Gold;
            _lblTitle.Location = new Point(5, 18);
            titlePanel.Controls.Add(_lblTitle);
            _container.Controls.Add(titlePanel);
            _container.Controls.Add(_headerLine);

            // Search bar panel with more spacing
            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(0, 15, 0, 10) };
            _txtSearch.Width = 420;
            _txtSearch.Height = 32;
            StyleTextBox(_txtSearch);
            StyleButton(_btnSearch, _tableHeaderBg, Color.Black);
            StyleButton(_btnAdd, _tableHeaderBg, Color.Black);
            _btnAdd.Width = 150;
            searchPanel.Controls.AddRange(new Control[] { _txtSearch, _btnSearch, _btnAdd });
            _txtSearch.Location = new Point(0, 8);
            _btnSearch.Location = new Point(_txtSearch.Right + 8, 8);
            _btnAdd.Location = new Point(searchPanel.Width - _btnAdd.Width, 8);
            searchPanel.Resize += (_, _) => _btnAdd.Location = new Point(searchPanel.Width - _btnAdd.Width, 8);
            _container.Controls.Add(searchPanel);

            // Grid panel with border
            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = _panelBorder };
            var gridInner = new Panel { Dock = DockStyle.Fill, BackColor = _cardBg, Padding = new Padding(1) };
            gridPanel.Controls.Add(gridInner);
            gridInner.Controls.Add(_grid);
            _container.Controls.Add(gridPanel);
        }

        private void ConfigureGrid()
        {
            _grid.EnableHeadersVisualStyles = false;
            _grid.BackgroundColor = _cardBg;
            _grid.BorderStyle = BorderStyle.None;
            _grid.GridColor = Color.FromArgb(45, 45, 45);
            _grid.ColumnHeadersHeight = 40;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = _tableHeaderBg;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            _grid.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            _grid.DefaultCellStyle.BackColor = _cardBg;
            _grid.DefaultCellStyle.ForeColor = Color.Gainsboro;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 60, 80);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.DefaultCellStyle.Padding = new Padding(10, 5, 5, 5);
            _grid.AlternatingRowsDefaultCellStyle.BackColor = _tableAltRow;

            _grid.Columns.Clear();
            _grid.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { Name = "name", HeaderText = "Name", FillWeight = 25 },
                new DataGridViewTextBoxColumn { Name = "email", HeaderText = "Email", FillWeight = 25 },
                new DataGridViewTextBoxColumn { Name = "phone", HeaderText = "Phone", FillWeight = 20 },
                new DataGridViewTextBoxColumn { Name = "company", HeaderText = "Company", FillWeight = 20 },
                new DataGridViewButtonColumn { 
                    Name = "actions", 
                    HeaderText = "Actions", 
                    FillWeight = 10,
                    UseColumnTextForButtonValue = false,
                    CellTemplate = new DataGridViewButtonCell()
                }
            });

            _grid.CellPainting += (s, e) => {
                if (e.ColumnIndex >= 0 && _grid.Columns[e.ColumnIndex].Name == "actions" && e.RowIndex >= 0)
                {
                    e.PaintBackground(e.CellBounds, true);
                    var btnBounds = new Rectangle(e.CellBounds.X + 2, e.CellBounds.Y + 2, 
                                               e.CellBounds.Width - 4, e.CellBounds.Height - 4);
                    using (var b = new SolidBrush(_tableHeaderBg))
                    {
                        e.Graphics.FillRectangle(b, btnBounds);
                    }
                    TextRenderer.DrawText(e.Graphics, "View", _cellFont, btnBounds, 
                                        Color.Black, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    e.Handled = true;
                }
            };
        }

        private void LoadSampleData()
        {
            _grid.Rows.Add("Test User", "test@example.com", "+1234567890", "Test Company");
            _grid.Rows.Add("John Smith", "john@smith.com", "+0987654321", "Smith Corp");
            _grid.Rows.Add("Alice Johnson", "alice@email.com", "+1122334455", "Johnson LLC");
            
            _txtSearch.TextChanged += (_, _) => {
                string search = _txtSearch.Text.ToLower();
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    bool visible = false;
                    for (int i = 0; i < row.Cells.Count - 1; i++)
                    {
                        if (row.Cells[i].Value?.ToString()?.ToLower()?.Contains(search) ?? false)
                        {
                            visible = true;
                            break;
                        }
                    }
                    row.Visible = visible || string.IsNullOrWhiteSpace(search);
                }
            };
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
            btn.Height = 32;
            btn.Cursor = Cursors.Hand;
        }
    }
}
