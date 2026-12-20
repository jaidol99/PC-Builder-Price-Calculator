using System.ComponentModel;

namespace PcBuilder;

// The layout of this form lives in PriceSearchForm.Designer.cs (editable visually).
public partial class PriceSearchForm : Form
{
    private readonly AppSettings _settings;
    private readonly PriceSearchService _service = new();
    private readonly BindingList<PriceResult> _results = new();

    public PriceResult? Selected { get; private set; }

    public PriceSearchForm(AppSettings settings, string initialQuery)
    {
        InitializeComponent();
        _settings = settings;

        gridResults.AutoGenerateColumns = false;   // columns are defined in the Designer
        gridResults.DataSource = _results;
        txtQuery.Text = initialQuery;

        Theme.Apply(this);
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        var query = txtQuery.Text.Trim();
        if (query.Length == 0) return;

        btnSearch.Enabled = false;
        lblStatus.Text = "Searching...";
        try
        {
            var found = await _service.SearchAsync(query, _settings);
            _results.Clear();
            foreach (var r in found) _results.Add(r);
            lblStatus.Text = found.Count == 0
                ? "No results found. Try a simpler name."
                : $"{found.Count} result(s). Online prices change, so double-check before buying.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Search failed.";
            MessageBox.Show($"Could not get prices.\n\n{ex.Message}", "Search error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnSearch.Enabled = true;
        }
    }

    private void btnUse_Click(object? sender, EventArgs e) => UseSelected();

    private void gridResults_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) UseSelected();
    }

    private void UseSelected()
    {
        if (gridResults.CurrentRow?.DataBoundItem is not PriceResult picked)
        {
            MessageBox.Show("Select a result first.", "Nothing selected",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        Selected = picked;
        DialogResult = DialogResult.OK;
        Close();
    }
}
