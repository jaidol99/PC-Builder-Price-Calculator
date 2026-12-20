using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace PcBuilder;

// The layout of this form lives in MainForm.Designer.cs, so you can
// edit it visually: double-click MainForm.cs in Solution Explorer.
public partial class MainForm : Form
{
    private static readonly CultureInfo Peso = new("en-PH");
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    private readonly BindingList<PartItem> _items = new();
    private string? _currentFile;
    private bool _dirty;

    public MainForm()
    {
        InitializeComponent();

        cboCategory.SelectedIndex = 0;
        grid.AutoGenerateColumns = false;   // columns are defined in the Designer
        grid.DataSource = _items;
        _items.ListChanged += (_, _) => { _dirty = true; RefreshTotals(); };

        tsbDarkMode.Checked = Theme.IsDark;
        Theme.Apply(this);
        Theme.Changed += OnThemeChanged;
        FormClosed += (_, _) => Theme.Changed -= OnThemeChanged;

        RefreshTotals();
        _dirty = false;
    }

    private void OnThemeChanged() => Theme.Apply(this);

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!ConfirmDiscard()) e.Cancel = true;
        base.OnFormClosing(e);
    }

    // ---------- Event handlers (wired in the Designer) ----------
    private void tsbNew_Click(object? sender, EventArgs e) => NewBuild();
    private void tsbOpen_Click(object? sender, EventArgs e) => OpenBuild();
    private void tsbSave_Click(object? sender, EventArgs e) => SaveBuild(false);
    private void tsbSaveAs_Click(object? sender, EventArgs e) => SaveBuild(true);
    private void tsbRemove_Click(object? sender, EventArgs e) => RemoveSelected();
    private void tsbClear_Click(object? sender, EventArgs e) => ClearAll();
    private void tsbSettings_Click(object? sender, EventArgs e) => OpenSettings();
    private void btnAdd_Click(object? sender, EventArgs e) => AddComponent();
    private void btnSearch_Click(object? sender, EventArgs e) => SearchOnline();
    private void txtBuildName_TextChanged(object? sender, EventArgs e) => _dirty = true;

    private void tsbDarkMode_Click(object? sender, EventArgs e)
    {
        Theme.SetDark(tsbDarkMode.Checked);   // raises Changed -> re-applies the theme
        try
        {
            var settings = SettingsStore.Load();
            settings.DarkMode = Theme.IsDark;
            SettingsStore.Save(settings);
        }
        catch { /* not critical if the setting can't be saved */ }
    }

    private void grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        _dirty = true;
        grid.Invalidate();
        RefreshTotals();
    }

    private void grid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        MessageBox.Show("Invalid value. Please enter a valid number.", "Invalid input",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        e.ThrowException = false;
    }

    // ---------- Actions ----------
    private void AddComponent()
    {
        var name = txtName.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Please enter a component name.", "Missing name",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtName.Focus();
            return;
        }

        _items.Add(new PartItem
        {
            Category = cboCategory.Text,
            Name = name,
            Price = numPrice.Value,
            Quantity = (int)numQty.Value
        });

        txtName.Clear();
        numPrice.Value = 0;
        numQty.Value = 1;
        txtName.Focus();
    }

    // Opens the online price search. The chosen product fills the name and price
    // boxes, so you can still pick the category and quantity before clicking Add.
    private void SearchOnline()
    {
        var settings = SettingsStore.Load();
        if (string.IsNullOrWhiteSpace(settings.SerpApiKey))
        {
            MessageBox.Show("To search online prices, enter your SerpApi key first.", "API key needed",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (!OpenSettings()) return;
            settings = SettingsStore.Load();
            if (string.IsNullOrWhiteSpace(settings.SerpApiKey)) return;
        }

        using var dlg = new PriceSearchForm(settings, txtName.Text.Trim());
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Selected is null) return;

        txtName.Text = dlg.Selected.Title;
        if (dlg.Selected.Price.HasValue)
            numPrice.Value = Math.Min(numPrice.Maximum, Math.Max(0, dlg.Selected.Price.Value));
        else
            MessageBox.Show("This result has no price listed. Please type the price yourself.", "No price",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool OpenSettings()
    {
        using var dlg = new SettingsForm(SettingsStore.Load());
        if (dlg.ShowDialog(this) != DialogResult.OK) return false;
        SettingsStore.Save(dlg.Settings);
        return true;
    }

    private void RemoveSelected()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Select one or more components to remove.", "Nothing selected",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var toRemove = grid.SelectedRows.Cast<DataGridViewRow>()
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
        lblTotal.Text = $"Total: {total.ToString("C2", Peso)}";
        lblCount.Text = $"{_items.Count} component(s), {parts} piece(s)";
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
        txtBuildName.Text = "My PC Build";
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
                FileName = string.IsNullOrWhiteSpace(txtBuildName.Text) ? "MyBuild" : txtBuildName.Text.Trim()
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            path = dlg.FileName;
        }

        try
        {
            var data = new BuildFile { BuildName = txtBuildName.Text.Trim(), Items = _items.ToList() };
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

            txtBuildName.Text = data.BuildName;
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
