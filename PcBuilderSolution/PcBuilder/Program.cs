namespace PcBuilder;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Theme.SetDark(SettingsStore.Load().DarkMode);   // remember the last theme
        Application.Run(new MainForm());
    }
}
