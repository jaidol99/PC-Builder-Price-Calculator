using System.Runtime.InteropServices;

namespace PcBuilder;

// Light/dark theme for every form. Call Theme.Apply(form) after InitializeComponent().
// Light mode simply resets controls to the normal Windows look.
public static class Theme
{
    public static bool IsDark { get; private set; }
    public static event Action? Changed;

    private static readonly Color DarkBack = Color.FromArgb(32, 32, 32);
    private static readonly Color DarkPanel = Color.FromArgb(43, 43, 43);
    private static readonly Color DarkInput = Color.FromArgb(58, 58, 58);
    private static readonly Color DarkBorder = Color.FromArgb(95, 95, 95);
    private static readonly Color DarkHover = Color.FromArgb(75, 75, 75);
    private static readonly Color DarkText = Color.FromArgb(240, 240, 240);
    private static readonly Color DarkAccent = Color.FromArgb(0, 120, 215);

    public static void SetDark(bool dark)
    {
        if (IsDark == dark) return;
        IsDark = dark;
        Changed?.Invoke();
    }

    public static void Apply(Form form)
    {
        form.SuspendLayout();
        ApplyControl(form);
        form.ResumeLayout(true);

        form.HandleCreated -= OnHandleCreated;
        form.HandleCreated += OnHandleCreated;
        if (form.IsHandleCreated) SetTitleBar(form);
        form.Invalidate(true);
    }

    private static void ApplyControl(Control c)
    {
        switch (c)
        {
            case DataGridView grid:
                StyleGrid(grid);
                return;
            case ToolStrip strip:
                StyleToolStrip(strip);
                return;
            case Button button:
                StyleButton(button);
                return;
            case ComboBox combo:
                combo.FlatStyle = IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                SetColors(combo, DarkInput);
                return;
            case NumericUpDown numeric:
                numeric.BorderStyle = IsDark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                SetColors(numeric, DarkInput);
                return;
            case TextBox textBox:
                textBox.BorderStyle = IsDark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                SetColors(textBox, DarkInput);
                return;
            case LinkLabel link:
                SetColors(link, DarkBack);
                link.LinkColor = IsDark ? Color.FromArgb(100, 170, 255) : SystemColors.HotTrack;
                link.ActiveLinkColor = IsDark ? Color.FromArgb(150, 200, 255) : Color.Red;
                link.VisitedLinkColor = link.LinkColor;
                return;
        }

        // Forms, panels, group boxes, labels...
        SetColors(c, DarkBack);
        foreach (Control child in c.Controls)
            ApplyControl(child);
    }

    private static void SetColors(Control c, Color darkBack)
    {
        if (IsDark)
        {
            c.BackColor = darkBack;
            c.ForeColor = DarkText;
        }
        else
        {
            c.ResetBackColor();
            c.ResetForeColor();
        }
    }

    private static void StyleButton(Button b)
    {
        if (IsDark)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = DarkBorder;
            b.FlatAppearance.MouseOverBackColor = DarkHover;
            b.FlatAppearance.MouseDownBackColor = DarkAccent;
            b.BackColor = DarkInput;
            b.ForeColor = DarkText;
        }
        else
        {
            b.FlatStyle = FlatStyle.Standard;
            b.FlatAppearance.BorderColor = Color.Empty;
            b.FlatAppearance.MouseOverBackColor = Color.Empty;
            b.FlatAppearance.MouseDownBackColor = Color.Empty;
            b.ResetBackColor();
            b.UseVisualStyleBackColor = true;
            b.ResetForeColor();
        }
    }

    private static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = IsDark ? BorderStyle.None : BorderStyle.FixedSingle;
        g.BackgroundColor = IsDark ? DarkPanel : SystemColors.AppWorkspace;
        g.GridColor = IsDark ? DarkBorder : SystemColors.ControlDark;
        g.EnableHeadersVisualStyles = !IsDark;
        g.ColumnHeadersBorderStyle = IsDark
            ? DataGridViewHeaderBorderStyle.Single
            : DataGridViewHeaderBorderStyle.Raised;

        var cell = g.DefaultCellStyle;
        cell.BackColor = IsDark ? DarkInput : SystemColors.Window;
        cell.ForeColor = IsDark ? DarkText : SystemColors.ControlText;
        cell.SelectionBackColor = IsDark ? DarkAccent : SystemColors.Highlight;
        cell.SelectionForeColor = IsDark ? Color.White : SystemColors.HighlightText;

        var head = g.ColumnHeadersDefaultCellStyle;
        head.BackColor = IsDark ? DarkHover : SystemColors.Control;
        head.ForeColor = IsDark ? DarkText : SystemColors.WindowText;
        head.SelectionBackColor = IsDark ? DarkHover : SystemColors.Highlight;
        head.SelectionForeColor = IsDark ? DarkText : SystemColors.HighlightText;
    }

    private static void StyleToolStrip(ToolStrip t)
    {
        if (IsDark)
        {
            t.Renderer = new ToolStripProfessionalRenderer(new DarkColors()) { RoundedEdges = false };
            t.BackColor = DarkPanel;
            t.ForeColor = DarkText;
        }
        else
        {
            t.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            t.ResetBackColor();
            t.ResetForeColor();
        }

        foreach (ToolStripItem item in t.Items)
            item.ForeColor = IsDark ? DarkText : SystemColors.ControlText;
    }

    // Colors used by the dark tool bar.
    private sealed class DarkColors : ProfessionalColorTable
    {
        public DarkColors() { UseSystemColors = false; }

        public override Color ToolStripGradientBegin => DarkPanel;
        public override Color ToolStripGradientMiddle => DarkPanel;
        public override Color ToolStripGradientEnd => DarkPanel;
        public override Color ToolStripBorder => DarkBorder;
        public override Color ToolStripDropDownBackground => DarkPanel;
        public override Color OverflowButtonGradientBegin => DarkPanel;
        public override Color OverflowButtonGradientMiddle => DarkPanel;
        public override Color OverflowButtonGradientEnd => DarkPanel;

        public override Color ButtonSelectedHighlight => DarkHover;
        public override Color ButtonSelectedGradientBegin => DarkHover;
        public override Color ButtonSelectedGradientMiddle => DarkHover;
        public override Color ButtonSelectedGradientEnd => DarkHover;
        public override Color ButtonSelectedBorder => DarkBorder;

        public override Color ButtonPressedGradientBegin => DarkAccent;
        public override Color ButtonPressedGradientMiddle => DarkAccent;
        public override Color ButtonPressedGradientEnd => DarkAccent;
        public override Color ButtonPressedBorder => DarkBorder;

        public override Color ButtonCheckedHighlight => DarkHover;
        public override Color ButtonCheckedGradientBegin => DarkHover;
        public override Color ButtonCheckedGradientMiddle => DarkHover;
        public override Color ButtonCheckedGradientEnd => DarkHover;

        public override Color SeparatorDark => DarkBorder;
        public override Color SeparatorLight => DarkPanel;
    }

    // Makes the window title bar dark too (Windows 10 1809+ / Windows 11).
    private static void OnHandleCreated(object? sender, EventArgs e)
    {
        if (sender is Form f) SetTitleBar(f);
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private static void SetTitleBar(Form f)
    {
        try
        {
            int value = IsDark ? 1 : 0;
            if (DwmSetWindowAttribute(f.Handle, 20, ref value, sizeof(int)) != 0)
                DwmSetWindowAttribute(f.Handle, 19, ref value, sizeof(int));
        }
        catch { /* older Windows: ignore */ }
    }
}
