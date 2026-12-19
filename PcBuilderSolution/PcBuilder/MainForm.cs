using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace PcBuilder;

public class MainForm : Form
{
    private static readonly CultureInfo Peso = new("en-PH");
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    private readonly BindingList<PartItem> _items = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _txtBuildName = new();
    private readonly ComboBox _cboCategory = new();
    private readonly TextBox _txtName = new();
    private readonly NumericUpDown _numPrice = new();
    private readonly NumericUpDown _numQty = new();
    private readonly Label _lblTotal = new();
    private readonly Label _lblCount = new();

    private string? _currentFile;
    private bool _dirty;

    public MainForm()
    {
        Text = "PC Builder - Price Calculator";
        Size = new Size(900, 560);
        MinimumSize = new Size(780, 460);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
        _items.ListChanged += (_, _) => { _dirty = true; RefreshTotals(); };
        RefreshTotals();
        _dirty = false;
    }

    // ---------- UI ----------
    private void BuildUi()
    {
        // Toolbar
        var tool = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        tool.Items.Add(MakeButton("New", (_, _) => NewBuild()));
        tool.Items.Add(MakeButton("Open / Import...", (_, _) => OpenBuild()));
        tool.Items.Add(MakeButton("Save", (_, _) => SaveBuild(false)));
        tool.Items.Add(MakeButton("Save As...", (_, _) => SaveBuild(true)));
        tool.Items.Add(new ToolStripSeparator());
        tool.Items.Add(MakeButton("Remove Selected (out of stock)", (_, _) => RemoveSelected()));
        tool.Items.Add(MakeButton("Clear All", (_, _) => ClearAll()));

        // Build name row
        var namePanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 8, 8, 0) };
        namePanel.Controls.Add(new Label { Text = "Build name:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        _txtBuildName.Text = "My PC Build";
        _txtBuildName.Width = 260;
        _txtBuildName.TextChanged += (_, _) => _dirty = true;
        namePanel.Controls.Add(_txtBuildName);

        // Add-component row
        var add = new GroupBox { Text = "Add component", Dock = DockStyle.Top, Height = 72, Padding = new Padding(8) };
        var addFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };

        _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCategory.Items.AddRange(new object[]
        {
            "CPU", "Motherboard", "RAM", "GPU", "Storage (SSD/HDD)",
            "Power Supply", "Case", "CPU Cooler", "Case Fans", "Monitor", "Peripherals", "Other"
        });
        _cboCategory.SelectedIndex = 0;
        _cboCategory.Width = 130;

        _txtName.Width = 220;
        _numPrice.DecimalPlaces = 2;
        _numPrice.Maximum = 10_000_000;
        _numPrice.ThousandsSeparator = true;
        _numPrice.Width = 110;
        _numQty.Minimum = 1;
        _numQty.Maximum = 99;
        _numQty.Value = 1;
        _numQty.Width = 50;

        var btnAdd = new Button { Text = "Add", AutoSize = true };
        btnAdd.Click += (_, _) => AddComponent();
        AcceptButton = btnAdd;

        addFlow.Controls.AddRange(new Control[]
        {
            Lbl("Category:"), _cboCategory,
            Lbl("Name:"), _txtName,
            Lbl("Price (₱):"), _numPrice,
            Lbl("Qty:"), _numQty,
            btnAdd
        });
        add.Controls.Add(addFlow);

        // Grid
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = true;
        _grid.DataSource = _items;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = true;
        _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.DataBindingComplete += (_, _) => FormatGrid();
        _grid.CellEndEdit += (_, _) => { _dirty = true; _grid.Invalidate(); RefreshTotals(); };
        _grid.DataError += (_, e) =>
        {
            MessageBox.Show("Invalid value. Please enter a valid number.", "Invalid input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.ThrowException = false;
        };

        // Bottom total bar
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 46 };
        _lblCount.AutoSize = true;
        _lblCount.Location = new Point(12, 14);
        _lblTotal.AutoSize = false;
        _lblTotal.Dock = DockStyle.Right;
        _lblTotal.Width = 360;
        _lblTotal.TextAlign = ContentAlignment.MiddleRight;
        _lblTotal.Font = new Font(Font.FontFamily, 14f, FontStyle.Bold);
        _lblTotal.Padding = new Padding(0, 0, 12, 0);
        bottom.Controls.Add(_lblCount);
        bottom.Controls.Add(_lblTotal);

        // Order matters for docking: Fill first, then others.
        Controls.Add(_grid);
        Controls.Add(bottom);
        Controls.Add(add);
        Controls.Add(namePanel);
        Controls.Add(tool);

        FormClosing += (_, e) =>
        {
            if (!ConfirmDiscard()) e.Cancel = true;
        };
    }

    private static Label Lbl(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(8, 6, 2, 0) };

    private static ToolStripButton MakeButton(string text, EventHandler onClick)
    {
        var b = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text };
        b.Click += onClick;
        return b;
    }

    private void FormatGrid()
    {
        if (_grid.Columns.Count == 0) return;
        _grid.Columns[nameof(PartItem.Price)].DefaultCellStyle.Format = "N2";
        _grid.Columns[nameof(PartItem.Price)].HeaderText = "Price (₱)";
        _grid.Columns[nameof(PartItem.Subtotal)].DefaultCellStyle.Format = "N2";
        _grid.Columns[nameof(PartItem.Subtotal)].HeaderText = "Subtotal (₱)";
        _grid.Columns[nameof(PartItem.Subtotal)].ReadOnly = true;
        _grid.Columns[nameof(PartItem.Quantity)].HeaderText = "Qty";
        _grid.Columns[nameof(PartItem.Quantity)].FillWeight = 40;
        _grid.Columns[nameof(PartItem.Name)].FillWeight = 160;
    }

    // ---------- Actions ----------
    private void AddComponent()
    {
        var name = _txtName.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Please enter a component name.", "Missing name",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            _txtName.Focus();
            return;
        }

        _items.Add(new PartItem
        {
            Category = _cboCategory.Text,
            Name = name,
            Price = _numPrice.Value,
            Quantity = (int)_numQty.Value
        });

        _txtName.Clear();
        _numPrice.Value = 0;
        _numQty.Value = 1;
        _txtName.Focus();
    }

    private void RemoveSelected()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Select one or more components to remove.", "Nothing selected",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var toRemove = _grid.SelectedRows.Cast<DataGridViewRow>()
            .Select(r => r.DataBoundItem as PartItem)
            .Where(p => p != null).Cast<PartItem>().ToList();

        var names = string.Join("\n", toRemove.Select(p => $"• {p.Name}"));
        if (MessageBox.Show($"Remove these components from the list?\n\n{names}",
                "Remove components", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        foreach (var p in toRemove) _items.Remove(p);
    }

    private void ClearAll()
    {
        if (_items.Count == 0) return;
        if (MessageBox.Show("Remove ALL components from the list?", "Clear all",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            _items.Clear();
    }

    private void RefreshTotals()
    {
        var total = _items.Sum(i => i.Subtotal);
        var parts = _items.Sum(i => i.Quantity);
        _lblTotal.Text = $"Total: {total.ToString("C2", Peso)}";
        _lblCount.Text = $"{_items.Count} component(s), {parts} piece(s)";
    }

    // ---------- File handling ----------
    private bool ConfirmDiscard()
    {
        if (!_dirty || _items.Count == 0) return true;
        var r = MessageBox.Show("You have unsaved changes. Discard them?", "Unsaved changes",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        return r == DialogResult.Yes;
    }

    private void NewBuild()
    {
        if (!ConfirmDiscard()) return;
        _items.Clear();
        _txtBuildName.Text = "My PC Build";
        _currentFile = null;
        _dirty = false;
    }

    private void SaveBuild(bool saveAs)
    {
        var path = _currentFile;
        if (saveAs || path == null)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "PC Build files (*.pcbuild)|*.pcbuild|JSON files (*.json)|*.json",
                FileName = string.IsNullOrWhiteSpace(_txtBuildName.Text) ? "MyBuild" : _txtBuildName.Text.Trim()
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            path = dlg.FileName;
        }

        try
        {
            var data = new BuildFile { BuildName = _txtBuildName.Text.Trim(), Items = _items.ToList() };
            File.WriteAllText(path, JsonSerializer.Serialize(data, JsonOpts));
            _currentFile = path;
            _dirty = false;
            MessageBox.Show($"Saved to:\n{path}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not save file.\n\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenBuild()
    {
        if (!ConfirmDiscard()) return;

        using var dlg = new OpenFileDialog
        {
            Filter = "PC Build files (*.pcbuild;*.json)|*.pcbuild;*.json|All files (*.*)|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            var data = JsonSerializer.Deserialize<BuildFile>(File.ReadAllText(dlg.FileName))
                       ?? throw new InvalidDataException("File is empty.");

            _items.RaiseListChangedEvents = false;
            _items.Clear();
            foreach (var item in data.Items.Where(i => i != null))
            {
                if (item.Quantity < 1) item.Quantity = 1;
                if (item.Price < 0) item.Price = 0;
                _items.Add(item);
            }
            _items.RaiseListChangedEvents = true;
            _items.ResetBindings();

            _txtBuildName.Text = data.BuildName;
            _currentFile = dlg.FileName;
            RefreshTotals();
            _dirty = false;
        }
        catch (Exception ex)
        {
            _items.RaiseListChangedEvents = true;
            MessageBox.Show($"Could not open this file. It may not be a valid PC build file.\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
