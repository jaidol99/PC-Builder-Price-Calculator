namespace PcBuilder;

// The layout of this form lives in SettingsForm.Designer.cs (editable visually).
public partial class SettingsForm : Form
{
    public AppSettings Settings { get; }

    public SettingsForm(AppSettings current)
    {
        InitializeComponent();

        Settings = new AppSettings
        {
            SerpApiKey = current.SerpApiKey,
            CountryCode = current.CountryCode,
            DarkMode = current.DarkMode
        };
        txtKey.Text = current.SerpApiKey;
        txtCountry.Text = current.CountryCode;

        // Make only the "serpapi.com" part of the text clickable.
        var start = linkInfo.Text.IndexOf("serpapi.com", StringComparison.Ordinal);
        if (start >= 0) linkInfo.LinkArea = new LinkArea(start, "serpapi.com".Length);

        Theme.Apply(this);
    }

    private void linkInfo_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(
            new System.Diagnostics.ProcessStartInfo("https://serpapi.com") { UseShellExecute = true });
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        Settings.SerpApiKey = txtKey.Text.Trim();
        var code = txtCountry.Text.Trim().ToLowerInvariant();
        Settings.CountryCode = code.Length == 2 ? code : "ph";
    }
}
